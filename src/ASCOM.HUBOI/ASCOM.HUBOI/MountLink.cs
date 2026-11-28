using System;
using System.IO;
using System.IO.Ports;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ASCOM.HUBOI;

public sealed class MountLink
{
	private const string WifiHost = "192.168.5.1";

	private const int WifiPort = 7100;

	private const int MaxFrameLength = 256;

	private const int StopTimeoutMs = 2000;

	private const int ReopenWindowMs = 10000;

	private const int ReopenAttempts = 25;

	private const int ReopenDelayMs = 200;

	private static readonly Encoding WireEncoding = Encoding.GetEncoding(1252);

	private readonly object gate = new object();

	private readonly object writeLock = new object();

	private SerialPort serial;

	private TcpClient tcp;

	private volatile Stream stream;

	private CancellationTokenSource cancellation;

	private Task readTask;

	private Task pollTask;

	private Action<string> replyHandler;

	private Action<string> errorHandler;

	private string lastClosedPort;

	private int lastClosedTick;

	public bool Connected => stream != null;

	public void Open(bool useWifi, string portName, Action<string> onReply, Action<string> onError)
	{
		lock (gate)
		{
			if (stream != null)
			{
				return;
			}
			Stream opened;
			if (useWifi)
			{
				TcpClient client = new TcpClient();
				try
				{
					client.Connect(WifiHost, WifiPort);
				}
				catch (Exception)
				{
					client.Close();
					throw;
				}
				tcp = client;
				opened = client.GetStream();
			}
			else
			{
				SerialPort port = new SerialPort(portName, 115200, Parity.None, 8, StopBits.One);
				port.Handshake = Handshake.None;
				port.DtrEnable = true;
				port.RtsEnable = false;
				port.Encoding = WireEncoding;
				port.WriteTimeout = 1000;
				bool justClosed = portName == lastClosedPort && unchecked(Environment.TickCount - lastClosedTick) < ReopenWindowMs;
				int attempts = justClosed ? ReopenAttempts : 1;
				for (int attempt = 1; ; attempt++)
				{
					try
					{
						port.Open();
						break;
					}
					catch (UnauthorizedAccessException) when (attempt < attempts)
					{
						Thread.Sleep(ReopenDelayMs);
					}
					catch (Exception)
					{
						port.Dispose();
						throw;
					}
				}
				port.DiscardInBuffer();
				serial = port;
				opened = port.BaseStream;
			}
			replyHandler = onReply;
			errorHandler = onError;
			cancellation = new CancellationTokenSource();
			CancellationToken token = cancellation.Token;
			stream = opened;
			readTask = Task.Run(() => ReadLoopAsync(opened, token));
		}
	}

	public void StartPolling(Func<CancellationToken, Task> pollLoop)
	{
		lock (gate)
		{
			if (cancellation == null || pollTask != null)
			{
				return;
			}
			CancellationToken token = cancellation.Token;
			pollTask = Task.Run(() => pollLoop(token));
		}
	}

	public void Send(string command)
	{
		Stream current = stream;
		if (current == null)
		{
			throw new NotConnectedException("The mount is not connected");
		}
		byte[] bytes = WireEncoding.GetBytes(command);
		lock (writeLock)
		{
			current.Write(bytes, 0, bytes.Length);
		}
	}

	public void Close()
	{
		lock (gate)
		{
			if (cancellation == null)
			{
				return;
			}
			cancellation.Cancel();
			WaitQuietly(pollTask);
			stream = null;
			if (serial != null)
			{
				try
				{
					serial.Close();
				}
				catch (Exception)
				{
				}
			}
			if (tcp != null)
			{
				try
				{
					tcp.Close();
				}
				catch (Exception)
				{
				}
			}
			WaitQuietly(readTask);
			if (serial != null)
			{
				lastClosedPort = serial.PortName;
				lastClosedTick = Environment.TickCount;
				serial.Dispose();
			}
			serial = null;
			tcp = null;
			readTask = null;
			pollTask = null;
			cancellation.Dispose();
			cancellation = null;
		}
	}

	private static void WaitQuietly(Task task)
	{
		if (task == null)
		{
			return;
		}
		try
		{
			task.Wait(StopTimeoutMs);
		}
		catch (Exception)
		{
		}
	}

	private async Task ReadLoopAsync(Stream source, CancellationToken token)
	{
		byte[] buffer = new byte[256];
		StringBuilder frame = new StringBuilder();
		bool faulted = false;
		while (!token.IsCancellationRequested)
		{
			int count;
			try
			{
				count = await source.ReadAsync(buffer, 0, buffer.Length, token).ConfigureAwait(false);
				faulted = false;
			}
			catch (Exception ex)
			{
				if (token.IsCancellationRequested)
				{
					break;
				}
				if (!faulted)
				{
					faulted = true;
					Report(ex.Message);
				}
				count = -1;
			}
			if (count <= 0)
			{
				try
				{
					await Task.Delay((count < 0) ? 500 : 20, token).ConfigureAwait(false);
				}
				catch (OperationCanceledException)
				{
					break;
				}
				continue;
			}
			for (int i = 0; i < count; i++)
			{
				char c = (char)buffer[i];
				if (c != '#')
				{
					if (frame.Length < MaxFrameLength)
					{
						frame.Append(c);
					}
					continue;
				}
				string text = frame.ToString();
				frame.Clear();
				int start = text.IndexOf(':');
				if (start >= 0)
				{
					Dispatch(text.Substring(start + 1));
				}
			}
		}
	}

	private void Dispatch(string reply)
	{
		Action<string> handler = replyHandler;
		if (handler == null)
		{
			return;
		}
		try
		{
			handler(reply);
		}
		catch (Exception ex)
		{
			Report(ex.Message);
		}
	}

	private void Report(string message)
	{
		Action<string> handler = errorHandler;
		if (handler == null)
		{
			return;
		}
		try
		{
			handler(message);
		}
		catch (Exception)
		{
		}
	}
}

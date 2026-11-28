using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ASCOM.HUBOI.Properties;
using ASCOM.Utilities;

namespace ASCOM.HUBOI;

public static class SharedResources
{
	private static readonly object lockObject = new object();

	private static readonly MountLink s_link = new MountLink();

	private static int s_z = 0;

	private static TraceLogger traceLogger;

	public static bool bIsPark = false;

	public static bool bIsTracking = false;

	public static double rabeforesync = 0.0;

	public static double decbeforesync = 0.0;

	public static double ra = 0.0;

	public static double dec = 0.0;

	public static double alt = 0.0;

	public static double az = 0.0;

	public static double dbTargetRA = 0.0;

	public static double dbTargetDEC = 0.0;

	public static bool bIsSlewing = false;

	public static double dbSiderealTime = 0.0;

	public static double dbSiteLongitude = 0.0;

	public static double dbSiteLatitude = 0.0;

	public static int nPierSide = -1;

	public static bool bIsPulseGuiding = false;

	public static bool bIsAtHome = false;

	public static double dbGuideSpeed = 0.0;

	public static int nSlewSpeed1 = 0;

	public static int nSlewSpeed2 = 0;

	public static int nSlewSpeed3 = 0;

	public static double dbSlewSpeed1Deg = 0.0;

	public static double dbSlewSpeed2Deg = 0.0;

	public static double dbSlewSpeed3Deg = 0.0;

	public static int nTrackingRate = 1;

	public static int nForcePierFlip = 0;

	public static int nForcePierFlipCB = 0;

	public static double dbRaAxisAngle = 0.0;

	public static bool bIsTargetDeclinationSet = false;

	public static bool bIsTargetRightAscensionSet = false;

	public static double dbSiteElevation = 0.0;

	private static Dictionary<string, DeviceHardware> connectedDevices = new Dictionary<string, DeviceHardware>();

	public static TraceLogger tl
	{
		get
		{
			if (traceLogger == null)
			{
				traceLogger = new TraceLogger("", "HuboiFix");
				traceLogger.Enabled = Settings.Default.Trace;
			}
			return traceLogger;
		}
	}

	public static MountLink Link => s_link;

	public static string VersionText => "v2.0.17 fix " + System.Diagnostics.FileVersionInfo.GetVersionInfo(Application.ExecutablePath).FileBuildPart;

	public static int connections
	{
		get
		{
			return s_z;
		}
		set
		{
			s_z = value;
		}
	}

	public static bool Connected
	{
		get
		{
			return Link.Connected;
		}
		set
		{
			lock (lockObject)
			{
				if (value)
				{
					if (s_z == 0)
					{
						bool useWifi = GetWiFi() == 1;
						try
						{
							Link.Open(useWifi, GetComPort(), Server.s_MainForm.HandleReply, Server.s_MainForm.ReportLinkError);
						}
						catch (Exception ex)
						{
							tl.LogMessage("Mount link not opened", ex.Message);
							throw new NotConnectedException("Cannot connect to the mount on " + (useWifi ? "WiFi" : GetComPort()) + ": " + ex.Message);
						}
					}
					s_z++;
					return;
				}
				s_z--;
				if (s_z <= 0)
				{
					s_z = 0;
					Link.Close();
				}
			}
		}
	}

	public static bool GetTrace()
	{
		return Settings.Default.Trace;
	}

	public static void SetTrace(bool enabled)
	{
		Settings.Default.Trace = enabled;
		Settings.Default.Save();
		tl.Enabled = enabled;
	}

	public static string GetMountType()
	{
		return Settings.Default.MountType;
	}

	public static void SetMountType(string strMountType)
	{
		Settings.Default.MountType = strMountType;
		Settings.Default.Save();
	}

	public static int GetWiFi()
	{
		return Settings.Default.WiFi;
	}

	public static void SetWifi(int nWifi)
	{
		Settings.Default.WiFi = nWifi;
		Settings.Default.Save();
	}

	public static string GetComPort()
	{
		return Settings.Default.CommPort;
	}

	public static void SetComPort(string strComPort)
	{
		Settings.Default.CommPort = strComPort;
		Settings.Default.Save();
	}

	public static int GetDefaultParking()
	{
		return Settings.Default.Default_Parking;
	}

	public static void SetDefaultParking(int parking)
	{
		Settings.Default.Default_Parking = parking;
		Settings.Default.Save();
	}

	public static double GetSiteElevation()
	{
		return Settings.Default.Site_Elevation;
	}

	public static void SetSiteElevation(double dbElevation)
	{
		Settings.Default.Site_Elevation = dbElevation;
		Settings.Default.Save();
		dbSiteElevation = dbElevation;
	}

	public static void Connect(string deviceId)
	{
		lock (lockObject)
		{
			if (!connectedDevices.ContainsKey(deviceId))
			{
				connectedDevices.Add(deviceId, new DeviceHardware());
			}
			connectedDevices[deviceId].count++;
		}
	}

	public static void Disconnect(string deviceId)
	{
		lock (lockObject)
		{
			if (connectedDevices.ContainsKey(deviceId))
			{
				connectedDevices[deviceId].count--;
				if (connectedDevices[deviceId].count <= 0)
				{
					connectedDevices.Remove(deviceId);
				}
			}
		}
	}

	public static bool IsConnected(string deviceId)
	{
		if (connectedDevices.ContainsKey(deviceId))
		{
			return connectedDevices[deviceId].count > 0;
		}
		return false;
	}
}

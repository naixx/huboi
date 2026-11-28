using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ASCOM.HUBOI.Properties;

namespace ASCOM.HUBOI;

public class frmMain : Form
{
	private delegate void SetTextCallback(string text);

	public string strReceivedData = "";

	private bool bIsExtended;

	private homing homingform;

	private Parking parkingForm;

	private Location locationForm;

	private bool bIsTopMost;

	private int nReqCount;

	private bool bIsRSTSeries;

	private bool bIsParking;

	private bool bIsConnected;

	private double dbDecAxisAlignmentOffset;

	private readonly ManualResetEventSlim longitudeReady = new ManualResetEventSlim(false);

	private readonly ManualResetEventSlim latitudeReady = new ManualResetEventSlim(false);

	private readonly ManualResetEventSlim guideSpeedReady = new ManualResetEventSlim(false);

	private readonly ManualResetEventSlim pierSideReady = new ManualResetEventSlim(false);

	private readonly ManualResetEventSlim trackingReady = new ManualResetEventSlim(false);

	private int nSlowCycle;

	private int nDelay = 50;

	private int activeDecPulses;

	private int activeRaPulses;

	private string lastSendError;

	public string[] latstr = new string[3];

	public string[] longstr = new string[3];

	private IFormatProvider providerRB;

	private IContainer components;

	private GroupBox groupBox1;

	public TextBox tbLST;

	private TextBox textBox1;

	private TextBox textBox5;

	private TextBox textBox4;

	private TextBox textBox3;

	private TextBox textBox2;

	public TextBox tbAZ;

	public TextBox tbALT;

	public TextBox tbDEC;

	public TextBox tbRA;

	private TextBox textBox6;

	private PictureBox pictureBox1;

	private GroupBox groupBox3;

	private RadioButton rbSlewRateGuiding;

	private Button btnMoveAbort;

	private RadioButton rbSlewRateCentering;

	private Button btnMoveUp;

	private RadioButton rbSlewRateFind;

	private Button btnMoveLeft;

	private RadioButton rbSlewRateMax;

	private Button btnMoveRight;

	private Button btnMoveDown;

	private GroupBox groupBox8;

	private RadioButton rbMountModeling;

	private RadioButton rb1starsync;

	private GroupBox groupBox7;

	private TextBox tb_event;

	private GroupBox groupBox6;

	private TextBox textBox_temp_dec;

	private TextBox textBox_temp_ra;

	private TextBox textBox_temp_board;

	private TextBox textBox15;

	private TextBox textBox13;

	private TextBox textBox14;

	private GroupBox groupBox5;

	private TextBox textBox_input_voltage;

	private TextBox textBox16;

	private Label label_motor_ra;

	private Label label_motor_dec;

	private ProgressBar progressBar_RA;

	private TextBox textBox10;

	private TextBox textBox7;

	private ProgressBar progressBar_DEC;

	private GroupBox groupBox4;

	private Button btn_unpark;

	private Button btn_parking;

	public ListBox lb_parking;

	private Button btn_home;

	private GroupBox groupBox2;

	private TextBox tb_tcs;

	private TextBox textBox9;

	private TextBox tb_home;

	private TextBox textBox8;

	private TextBox textBox11;

	private TextBox textBox12;

	private TextBox tb_dec_motor;

	private TextBox tb_ra_motor;

	private Button btn_extend;

	private CheckBox cbTopMost;

	private CheckBox cb_ForcePierFlip;

	private GroupBox groupBox9;

	private Label label1;

	private ComboBox cb_tracking_rate;

	private RadioButton rb_track_off;

	private RadioButton rb_track_on;

	private Button btn_location;

	public frmMain()
	{
		InitializeComponent();
	}

	private void frmMain_Load(object sender, EventArgs e)
	{
		Height = 530;
		Width = 270;
		initParkingListBox();
		lb_parking.SelectedIndex = 0;
		textBox6.Text = Settings.Default.MountType + " ASCOM Driver " + SharedResources.VersionText;
		if (Settings.Default.MountType.Equals("RST-135") || Settings.Default.MountType.Equals("RST-150H") || Settings.Default.MountType.Equals("RST-300") || Settings.Default.MountType.Equals("RST-400") || Settings.Default.MountType.Equals("MC700GEII") || Settings.Default.MountType.Equals("RST-1500") || Settings.Default.MountType.Equals("RST-2000F") || Settings.Default.MountType.Equals("RST-135E"))
		{
			bIsRSTSeries = true;
		}
		if (!bIsRSTSeries)
		{
			btn_home.Visible = false;
		}
		providerRB = CultureInfo.CreateSpecificCulture("en-US");
		SharedResources.tl.LogMessage("frmMain", "Hubo-i ASCOM Driver " + SharedResources.VersionText);
		SharedResources.dbSiteElevation = Settings.Default.Site_Elevation;
		if (!Server.StartedByCOM)
		{
			Activate();
		}
	}

	private void initParkingListBox()
	{
		lb_parking.Items.Clear();
		lb_parking.Items.Add(Settings.Default.Park1_name + " / " + Settings.Default.Park1_Alt + " / " + Settings.Default.Park1_Azi);
		lb_parking.Items.Add(Settings.Default.Park2_name + " / " + Settings.Default.Park2_Alt + " / " + Settings.Default.Park2_Azi);
		lb_parking.Items.Add(Settings.Default.Park3_name + " / " + Settings.Default.Park3_Alt + " / " + Settings.Default.Park3_Azi);
	}

	public void updateStart()
	{
		SharedResources.tl.LogMessage("frmMain", "updateStart() start");
		ResetReplyFlags();
		nSlowCycle = 0;
		if (SharedResources.GetWiFi() == 1)
		{
			RainbowWrite(":AW#");
		}
		else
		{
			RainbowWrite(":AU#");
			SharedResources.tl.LogMessage("frmMain", "Request set USB mode on");
		}
		Thread.Sleep(20);
		RainbowWrite(":AR#");
		SharedResources.tl.LogMessage("frmMain", "Request protocol Rainbow");
		Thread.Sleep(20);
		RainbowWrite(":SPH#");
		Thread.Sleep(20);
		RainbowWrite(":SPE#");
		Thread.Sleep(20);
		RainbowWrite(":CU0#");
		Thread.Sleep(20);
		SharedResources.Link.StartPolling(PollLoopAsync);
		if (SharedResources.Connected)
		{
			RainbowWrite(":CR#");
			Thread.Sleep(20);
			RainbowWrite(":AV#");
			Thread.Sleep(20);
			RainbowWrite(":CU0#");
			Thread.Sleep(20);
			RainbowWrite(":CU1#");
			Thread.Sleep(20);
			RainbowWrite(":CU2#");
			Thread.Sleep(20);
			RainbowWrite(":CU3#");
			Thread.Sleep(20);
		}
		SharedResources.tl.LogMessage("frmMain", "updateStart() end");
	}

	public void UpdateStop()
	{
		SharedResources.tl.LogMessage("frmMain", "updateStop() start");
		SharedResources.Link.Close();
		SharedResources.tl.LogMessage("frmMain", "updateStop() end");
	}

	public void Unpark()
	{
		RainbowWrite(":CtA#");
		SharedResources.bIsPark = false;
	}

	public void RainbowWrite(string strTemp)
	{
		try
		{
			SharedResources.Link.Send(strTemp);
			lastSendError = null;
		}
		catch (Exception ex)
		{
			string message = ex.Message.ToString();
			if (message != lastSendError)
			{
				lastSendError = message;
				AppendEventTextBox(message);
			}
		}
	}

	private void Post(MethodInvoker action)
	{
		try
		{
			if (IsHandleCreated && !IsDisposed)
			{
				BeginInvoke(action);
			}
		}
		catch (InvalidOperationException)
		{
		}
	}

	private void SelectTrackingRate(string name)
	{
		Post(() =>
		{
			if (!cb_tracking_rate.DroppedDown)
			{
				cb_tracking_rate.SelectedItem = name;
			}
		});
	}

	private void CloseHomingForm(DialogResult result)
	{
		homing form = homingform;
		if (form != null)
		{
			try
			{
				form.BeginInvoke((MethodInvoker)(() =>
				{
					form.timer1.Stop();
					form.DialogResult = result;
					form.Close();
				}));
			}
			catch (InvalidOperationException)
			{
			}
		}
		if (result == DialogResult.OK && form != null && bIsTopMost)
		{
			Post(() =>
			{
				cbTopMost.Checked = true;
				TopMost = true;
			});
		}
	}

	public void ReportLinkError(string message)
	{
		SharedResources.tl.LogMessage("frmMain", "exception - " + message);
		AppendEventTextBox(message);
	}

	public void HandleReply(string strReceivedData)
	{
		if (strReceivedData != null)
		{
			try
			{
				SharedResources.tl.LogMessage("frmMain", "recv - " + strReceivedData);
				if (strReceivedData.Contains("GR"))
				{
					nReqCount = 0;
					strReceivedData = strReceivedData.Replace("GR", "");
					string[] array = strReceivedData.Split(':', '#');
					SharedResources.rabeforesync = (double)int.Parse(array[0]) + (double)int.Parse(array[1]) / 60.0 + double.Parse(array[2], providerRB) / 3600.0;
					double num = SharedResources.rabeforesync;
					if (num > 24.0)
					{
						num -= 24.0;
					}
					else if (num < 0.0)
					{
						num += 24.0;
					}
					SharedResources.ra = num;
					if (!bIsConnected)
					{
						AppendEventTextBox("Mount is connected");
						bIsConnected = true;
					}
					int num2 = (int)Math.Truncate(SharedResources.ra);
					int num3 = (int)Math.Truncate((SharedResources.ra - (double)num2) * 60.0);
					double num4 = ((SharedResources.ra - (double)num2) * 60.0 - (double)num3) * 60.0;
					string strRa = num2.ToString("00") + "h " + num3.ToString("00") + "m " + num4.ToString("00.0") + "s";
					Post((MethodInvoker)(() =>
					{
						tbRA.Text = strRa;
					}));
					if (SharedResources.ra < 0.0 || SharedResources.ra > 24.0)
					{
						throw new IndexOutOfRangeException();
					}
				}
				else if (strReceivedData.Contains("GD"))
				{
					strReceivedData = strReceivedData.Replace("GD", "");
					string[] array2 = strReceivedData.Split('*', '\'', '#');
					if (array2[0].Substring(0, 1) == "+")
					{
						SharedResources.decbeforesync = (double)int.Parse(array2[0]) + (double)int.Parse(array2[1]) / 60.0 + double.Parse(array2[2], providerRB) / 3600.0;
					}
					else
					{
						SharedResources.decbeforesync = (double)int.Parse(array2[0]) - (double)int.Parse(array2[1]) / 60.0 - double.Parse(array2[2], providerRB) / 3600.0;
					}
					double num5 = SharedResources.decbeforesync;
					if (num5 > 90.0)
					{
						num5 = 90.0 - (num5 - 90.0);
					}
					else if (num5 < -90.0)
					{
						num5 = -90.0 - (num5 + 90.0);
					}
					SharedResources.dec = num5;
					char c2;
					double num6;
					if (SharedResources.dec > 0.0)
					{
						c2 = '+';
						num6 = SharedResources.dec;
					}
					else
					{
						c2 = '-';
						num6 = SharedResources.dec * -1.0;
					}
					int num7 = (int)Math.Truncate(num6);
					int num8 = (int)Math.Truncate((num6 - (double)num7) * 60.0);
					double num9 = ((num6 - (double)num7) * 60.0 - (double)num8) * 60.0;
					string strDec = c2 + num7.ToString("00") + "\u02da " + num8.ToString("00") + "' " + num9.ToString("00.0") + "\"";
					Post((MethodInvoker)(() =>
					{
						tbDEC.Text = strDec;
					}));
					if (SharedResources.dec < -90.0 || SharedResources.dec > 90.0)
					{
						throw new IndexOutOfRangeException();
					}
				}
				else if (strReceivedData.Contains("GA"))
				{
					strReceivedData = strReceivedData.Replace("GA", "");
					string[] altstr = strReceivedData.Split('*', '\'', '#');
					if (altstr[0].Substring(0, 1) == "+")
					{
						SharedResources.alt = (double)int.Parse(altstr[0]) + (double)int.Parse(altstr[1]) / 60.0 + double.Parse(altstr[2], providerRB) / 3600.0;
					}
					else
					{
						SharedResources.alt = (double)int.Parse(altstr[0]) - (double)int.Parse(altstr[1]) / 60.0 - double.Parse(altstr[2], providerRB) / 3600.0;
					}
					Post((MethodInvoker)(() =>
					{
						tbALT.Text = altstr[0] + "\u02da " + altstr[1] + "' " + altstr[2] + "\"";
					}));
					if (SharedResources.alt < -90.0 || SharedResources.alt > 90.0)
					{
						throw new IndexOutOfRangeException();
					}
				}
				else if (strReceivedData.Contains("GZ"))
				{
					strReceivedData = strReceivedData.Replace("GZ", "");
					string[] azstr = strReceivedData.Split('*', '\'', '#');
					SharedResources.az = (double)int.Parse(azstr[0]) + (double)int.Parse(azstr[1]) / 60.0 + double.Parse(azstr[2], providerRB) / 3600.0;
					Post((MethodInvoker)(() =>
					{
						tbAZ.Text = azstr[0] + "\u02da " + azstr[1] + "' " + azstr[2] + "\"";
					}));
					if (SharedResources.az < 0.0 || SharedResources.az > 360.0)
					{
						throw new IndexOutOfRangeException();
					}
				}
				else if (strReceivedData.Contains("GL"))
				{
					strReceivedData = strReceivedData.Replace("GL", "");
					Post((MethodInvoker)(() =>
					{
						tbLST.Text = strReceivedData.Substring(0, 2) + "h " + strReceivedData.Substring(3, 2) + "m " + strReceivedData.Substring(6, 2) + "s";
					}));
				}
				else if (strReceivedData.Contains("GY"))
				{
					strReceivedData = strReceivedData.Replace("GY", "");
					Post((MethodInvoker)(() =>
					{
						if (strReceivedData.Substring(0, 1).Equals("O"))
						{
							tb_tcs.Text = "OK";
						}
						else
						{
							tb_tcs.Text = "check";
						}
						if (strReceivedData.Substring(2, 1).Equals("O"))
						{
							tb_dec_motor.Text = "OK";
						}
						else
						{
							tb_dec_motor.Text = "check";
						}
						if (strReceivedData.Substring(3, 1).Equals("O"))
						{
							tb_ra_motor.Text = "OK";
						}
						else
						{
							tb_ra_motor.Text = "check";
						}
					}));
				}
				else if (strReceivedData.Contains("GH"))
				{
					strReceivedData = strReceivedData.Replace("GH", "");
					Post((MethodInvoker)(() =>
					{
						if (strReceivedData.Substring(0, 1).Equals("O"))
						{
							tb_home.Text = "OK";
						}
						else
						{
							tb_home.Text = "not found";
						}
					}));
				}
				else if (strReceivedData.Contains("CH"))
				{
					strReceivedData = strReceivedData.Replace("CH", "");
					if (strReceivedData.Substring(0, 1).Equals("O"))
					{
						AppendEventTextBox("Homing end (Success)");
						SharedResources.bIsAtHome = true;
						CloseHomingForm(DialogResult.OK);
					}
					else
					{
						AppendEventTextBox("Homing end (Fail)");
						CloseHomingForm(DialogResult.Abort);
					}
					Task.Delay(1000).ContinueWith((Task _) => SharedResources.bIsSlewing = false);
				}
				else if (strReceivedData.Contains("Gt"))
				{
					strReceivedData = strReceivedData.Replace("Gt", "");
					latstr = strReceivedData.Split('*', '\'', '#');
					if (latstr[0].Substring(0, 1) == "+")
					{
						SharedResources.dbSiteLatitude = (double)int.Parse(latstr[0]) + (double)int.Parse(latstr[1]) / 60.0 + double.Parse(latstr[2], providerRB) / 3600.0;
					}
					else
					{
						SharedResources.dbSiteLatitude = (double)int.Parse(latstr[0]) - (double)int.Parse(latstr[1]) / 60.0 - double.Parse(latstr[2], providerRB) / 3600.0;
					}
					latitudeReady.Set();
					if (SharedResources.dbSiteLatitude < -90.0 || SharedResources.dbSiteLatitude > 90.0)
					{
						throw new IndexOutOfRangeException();
					}
				}
				else if (strReceivedData.Contains("Gg"))
				{
					strReceivedData = strReceivedData.Replace("Gg", "");
					longstr = strReceivedData.Split('*', '\'', '#');
					double num10 = ((!(longstr[0].Substring(0, 1) == "+")) ? ((double)int.Parse(longstr[0]) - (double)int.Parse(longstr[1]) / 60.0 - double.Parse(longstr[2], providerRB) / 3600.0) : ((double)int.Parse(longstr[0]) + (double)int.Parse(longstr[1]) / 60.0 + double.Parse(longstr[2], providerRB) / 3600.0));
					SharedResources.dbSiteLongitude = num10 * -1.0;
					longitudeReady.Set();
				}
				else if (strReceivedData.Contains("GS"))
				{
					strReceivedData = strReceivedData.Replace("GS", "");
					string[] array3 = strReceivedData.Split(':', '#');
					SharedResources.dbSiderealTime = (double)int.Parse(array3[0]) + (double)int.Parse(array3[1]) / 60.0 + double.Parse(array3[2], providerRB) / 3600.0;
					if (SharedResources.dbSiderealTime < 0.0 || SharedResources.dbSiderealTime > 24.0)
					{
						throw new IndexOutOfRangeException();
					}
				}
				else if (strReceivedData.Contains("MM"))
				{
					strReceivedData = strReceivedData.Replace("MM", "");
					SharedResources.bIsSlewing = false;
					if (strReceivedData.Substring(0, 1).Equals("0"))
					{
						if (bIsParking)
						{
							Task.Delay(1000).ContinueWith((Task _) => SharedResources.bIsPark = true);
						}
					}
					else
					{
						AppendEventTextBox("Slew ended with code " + strReceivedData.Substring(0, 1));
					}
					if (bIsParking)
					{
						bIsParking = false;
					}
				}
				else if (strReceivedData.Contains("CP"))
				{
					strReceivedData = strReceivedData.Replace("CP", "");
					string[] array4 = strReceivedData.Split('|');
					float fMotorDEC = float.Parse(array4[0], providerRB);
					float fMotorRA = float.Parse(array4[1], providerRB);
					Post((MethodInvoker)(() =>
					{
						progressBar_DEC.Value = (int)fMotorDEC;
						progressBar_RA.Value = (int)fMotorRA;
						label_motor_dec.Text = progressBar_DEC.Value + "%";
						label_motor_ra.Text = progressBar_RA.Value + "%";
					}));
				}
				else if (strReceivedData.Contains("CT"))
				{
					if (strReceivedData.Contains("CT0"))
					{
						SharedResources.nTrackingRate = 1;
						SelectTrackingRate("Sidereal");
					}
					else if (strReceivedData.Contains("CT1"))
					{
						SharedResources.nTrackingRate = 2;
						SelectTrackingRate("Sun");
					}
					else if (strReceivedData.Contains("CT2"))
					{
						SharedResources.nTrackingRate = 3;
						SelectTrackingRate("Lunar");
					}
					else if (strReceivedData.Contains("CT3"))
					{
						SharedResources.nTrackingRate = 4;
					}
					else if (!strReceivedData.Contains("CTL") && !strReceivedData.Contains("CTA") && !strReceivedData.Contains("CTR") && !strReceivedData.Contains("CTS") && !strReceivedData.Contains("CTM") && !strReceivedData.Contains("CTU"))
					{
						strReceivedData = strReceivedData.Replace("CT", "");
						string[] array5 = strReceivedData.Split('|');
						float num11 = float.Parse(array5[0], providerRB);
						float num12 = float.Parse(array5[1], providerRB);
						float num13 = float.Parse(array5[2], providerRB);
						string strTempBoard;
						if (num11 > 0f)
						{
							strTempBoard = "+" + num11.ToString("F01");
						}
						else
						{
							strTempBoard = num11.ToString("F01");
						}
						string strTempRA;
						if (num12 > 0f)
						{
							strTempRA = "+" + num12.ToString("F01");
						}
						else
						{
							strTempRA = num12.ToString("F01");
						}
						string strTempDEC;
						if (num13 > 0f)
						{
							strTempDEC = "+" + num13.ToString("F01");
						}
						else
						{
							strTempDEC = num13.ToString("F01");
						}
						Post((MethodInvoker)(() =>
						{
							textBox_temp_board.Text = strTempBoard + " ℃ ";
							textBox_temp_ra.Text = strTempRA + " ℃ ";
							textBox_temp_dec.Text = strTempDEC + " ℃ ";
						}));
					}
				}
				else if (strReceivedData.Contains("Cv"))
				{
					strReceivedData = strReceivedData.Replace("Cv", "");
					Post((MethodInvoker)(() =>
					{
						textBox_input_voltage.Text = strReceivedData + " V ";
					}));
				}
				else if (strReceivedData.Contains("CG3"))
				{
					strReceivedData = strReceivedData.Replace("CG3", "");
					dbDecAxisAlignmentOffset = double.Parse(strReceivedData.Substring(0, 9), providerRB);
				}
				else if (strReceivedData.Contains("CY"))
				{
					strReceivedData = strReceivedData.Replace("CY", "");
					SharedResources.dbRaAxisAngle = double.Parse(strReceivedData.Substring(8, 7), providerRB);
					if (double.Parse(strReceivedData.Substring(0, 7), providerRB) - dbDecAxisAlignmentOffset > 90.0)
					{
						SharedResources.nPierSide = 1;
					}
					else
					{
						SharedResources.nPierSide = 0;
					}
					pierSideReady.Set();
				}
				else if (strReceivedData.Contains("CU0"))
				{
					strReceivedData = strReceivedData.Replace("CU0=", "");
					SharedResources.dbGuideSpeed = double.Parse(strReceivedData, providerRB) * 15.0 / 3600.0;
					guideSpeedReady.Set();
				}
				else if (strReceivedData.Contains("CU1"))
				{
					strReceivedData = strReceivedData.Replace("CU1=", "");
					SharedResources.nSlewSpeed1 = int.Parse(strReceivedData);
				}
				else if (strReceivedData.Contains("CU2"))
				{
					strReceivedData = strReceivedData.Replace("CU2=", "");
					SharedResources.nSlewSpeed2 = int.Parse(strReceivedData);
				}
				else if (strReceivedData.Contains("CU3"))
				{
					strReceivedData = strReceivedData.Replace("CU3=", "");
					SharedResources.nSlewSpeed3 = int.Parse(strReceivedData);
				}
				else if (strReceivedData.Contains("CM"))
				{
					strReceivedData = strReceivedData.Replace("CM", "");
					if (!strReceivedData.Contains("F") && strReceivedData.Length > 2)
					{
						int num14 = strReceivedData.ToCharArray()[1] - 48;
						AppendEventTextBox("Star Alignment Success");
						AppendEventTextBox(num14 + " Star Matched");
					}
				}
				else if (strReceivedData.Contains("CRX"))
				{
					AppendEventTextBox("Auto Resume Off state");
				}
				else if (strReceivedData.Contains("CRR"))
				{
					AppendEventTextBox("Auto Resume On state");
				}
				else if (strReceivedData.Contains("AV"))
				{
					string strEvent = strReceivedData.Replace("AV", "");
					AppendEventTextBox("Mount Firmware Version");
					AppendEventTextBox(strEvent);
				}
				else
				{
					if (!strReceivedData.Contains("AT"))
					{
						return;
					}
					if (strReceivedData.Contains("0"))
					{
						SharedResources.bIsTracking = false;
						Post((MethodInvoker)(() =>
						{
							rb_track_off.Checked = true;
							rb_track_on.Checked = false;
						}));
					}
					else
					{
						SharedResources.bIsTracking = true;
						Post((MethodInvoker)(() =>
						{
							rb_track_off.Checked = false;
							rb_track_on.Checked = true;
						}));
					}
					trackingReady.Set();
				}
			}
			catch (Exception ex)
			{
				SharedResources.tl.LogMessage("frmMain", "exception - " + ex.Message.ToString());
			}
		}
	}

	private async Task Query(string command, CancellationToken token)
	{
		RainbowWrite(command);
		await Task.Delay(nDelay, token).ConfigureAwait(false);
	}

	private async Task PollLoopAsync(CancellationToken token)
	{
		SharedResources.tl.LogMessage("frmMain", "update() start");
		try
		{
			while (!token.IsCancellationRequested)
			{
				nDelay = ((SharedResources.GetWiFi() == 1) ? 100 : 50);
				await Query(":GR#", token).ConfigureAwait(false);
				await Query(":GD#", token).ConfigureAwait(false);
				await Query(":GA#", token).ConfigureAwait(false);
				await Query(":GZ#", token).ConfigureAwait(false);
				await Query(":GL#", token).ConfigureAwait(false);
				await Query(":CG3#", token).ConfigureAwait(false);
				await Query(":CY#", token).ConfigureAwait(false);
				await Query(":AT#", token).ConfigureAwait(false);
				await Query(":Ct?#", token).ConfigureAwait(false);
				if (nSlowCycle % 5 == 0)
				{
					await Query(":GY#", token).ConfigureAwait(false);
					if (bIsRSTSeries)
					{
						await Query(":GH#", token).ConfigureAwait(false);
					}
					await Query(":CP#", token).ConfigureAwait(false);
					if (bIsRSTSeries)
					{
						await Query(":CT#", token).ConfigureAwait(false);
					}
					await Query(":Cv#", token).ConfigureAwait(false);
				}
				if (nSlowCycle % 20 == 0)
				{
					await Query(":Gt#", token).ConfigureAwait(false);
					await Query(":Gg#", token).ConfigureAwait(false);
					await Query(":CU0#", token).ConfigureAwait(false);
				}
				nSlowCycle++;
				nReqCount++;
				await Task.Delay(100, token).ConfigureAwait(false);
				if (nReqCount > 300)
				{
					nReqCount = 0;
					AppendEventTextBox("Connection fail. Please check comm port.");
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		SharedResources.tl.LogMessage("frmMain", "update() end");
	}

	public void SlewToTargetAsync()
	{
		try
		{
			double num = SharedResources.dbTargetRA;
			if (num > 24.0)
			{
				num -= 24.0;
			}
			else if (num < 0.0)
			{
				num += 24.0;
			}
			int num2 = (int)Math.Truncate(num);
			int num3 = (int)Math.Truncate((num - (double)num2) * 60.0);
			double num4 = ((num - (double)num2) * 60.0 - (double)num3) * 60.0;
			string strTemp = ":Sr" + num2.ToString("00") + ":" + num3.ToString("00") + ":" + num4.ToString("00.0") + "#";
			RainbowWrite(strTemp);
		}
		catch
		{
		}
		try
		{
			double num5 = SharedResources.dbTargetDEC;
			if (num5 > 90.0)
			{
				num5 = 90.0 - (num5 - 90.0);
			}
			else if (num5 < -90.0)
			{
				num5 = -90.0 - (num5 + 90.0);
			}
			double num6 = Math.Abs(num5);
			char c = ((!(num5 > 0.0)) ? '-' : '+');
			int num7 = (int)Math.Truncate(num6);
			int num8 = (int)Math.Truncate((num6 - (double)num7) * 60.0);
			double num9 = ((num6 - (double)num7) * 60.0 - (double)num8) * 60.0;
			string strTemp2 = ":Sd" + c + num7.ToString("00") + "*" + num8.ToString("00") + "'" + num9.ToString("00.0") + "#";
			RainbowWrite(strTemp2);
		}
		catch
		{
		}
		AppendEventTextBox("Slew to target");
		RainbowWrite(":MS#");
		SharedResources.bIsSlewing = true;
		SharedResources.bIsAtHome = false;
	}

	public void SyncToTarget()
	{
		try
		{
			if (rb1starsync.Checked)
			{
				SharedResources.tl.LogMessage("frmMain", "1 star sync");
				AppendEventTextBox("1 star synced");
				string strTemp = ":Ck" + (SharedResources.dbTargetRA * 15.0).ToString("000.000") + SharedResources.dbTargetDEC.ToString("+00.000;-00.000;+00.000") + "#";
				RainbowWrite(strTemp);
				Delay(1000);
			}
			else
			{
				SharedResources.tl.LogMessage("frmMain", "try star alignment");
				AppendEventTextBox("Try Star Alignmnet");
				string strTemp2 = ":CN" + (SharedResources.dbTargetRA * 15.0).ToString("000.000") + SharedResources.dbTargetDEC.ToString("+00.000;-00.000;+00.000") + "#";
				RainbowWrite(strTemp2);
				Delay(1000);
			}
		}
		catch
		{
		}
	}

	public void SetTracking(bool value)
	{
		if (value)
		{
			RainbowWrite(":CtA#");
			AppendEventTextBox("Tracking On");
		}
		else
		{
			RainbowWrite(":CtL#");
			AppendEventTextBox("Tracking Off");
		}
		trackingReady.Reset();
		RainbowWrite(":AT#");
	}

	public void AbortSlew()
	{
		RainbowWrite(":Q#");
		AppendEventTextBox("Abort Slew");
	}

	public double SiderealTime()
	{
		RainbowWrite(":GS#");
		return SharedResources.dbSiderealTime;
	}

	private void AwaitFirstReply(ManualResetEventSlim ready, string request)
	{
		if (ready.IsSet)
		{
			return;
		}
		RainbowWrite(request);
		ready.Wait(1000);
	}

	private void ResetReplyFlags()
	{
		longitudeReady.Reset();
		latitudeReady.Reset();
		guideSpeedReady.Reset();
		pierSideReady.Reset();
		trackingReady.Reset();
	}

	public double SiteLongitudeGet()
	{
		AwaitFirstReply(longitudeReady, ":Gg#");
		return SharedResources.dbSiteLongitude;
	}

	public double SiteLatitudeGet()
	{
		AwaitFirstReply(latitudeReady, ":Gt#");
		return SharedResources.dbSiteLatitude;
	}

	public void PulseGuide(int Direction, int Duration)
	{
		SharedResources.tl.LogMessage("PulseGuide", "recv - Direction:" + Direction + ", Duration" + Duration);
		SharedResources.bIsPulseGuiding = true;
		RainbowWrite(":RG#");
		switch (Direction)
		{
		case 0:
			RainbowWrite(":Ms#");
			_ = EndPulseAsync(Duration, declination: true);
			break;
		case 1:
			RainbowWrite(":Mn#");
			_ = EndPulseAsync(Duration, declination: true);
			break;
		case 2:
			RainbowWrite(":Me#");
			_ = EndPulseAsync(Duration, declination: false);
			break;
		case 3:
			RainbowWrite(":Mw#");
			_ = EndPulseAsync(Duration, declination: false);
			break;
		default:
			SharedResources.bIsPulseGuiding = false;
			break;
		}
	}

	private async Task EndPulseAsync(int duration, bool declination)
	{
		if (declination)
		{
			Interlocked.Increment(ref activeDecPulses);
		}
		else
		{
			Interlocked.Increment(ref activeRaPulses);
		}
		await Task.Delay(Math.Max(0, duration)).ConfigureAwait(false);
		RainbowWrite(":Q#");
		if (declination)
		{
			Interlocked.Decrement(ref activeDecPulses);
		}
		else
		{
			Interlocked.Decrement(ref activeRaPulses);
		}
		if (Volatile.Read(ref activeDecPulses) == 0 && Volatile.Read(ref activeRaPulses) == 0)
		{
			SharedResources.bIsPulseGuiding = false;
		}
	}

	public void FindHome()
	{
		SharedResources.bIsSlewing = true;
		if (!SharedResources.Connected)
		{
			return;
		}
		AppendEventTextBox("Homing start");
		RainbowWrite(":Ch#");
		TopMost = false;
		bIsTopMost = cbTopMost.Checked;
		cbTopMost.Checked = false;
		homingform = new homing();
		switch (homingform.ShowDialog())
		{
		case DialogResult.Cancel:
			RainbowWrite(":Q#");
			homingform = null;
			if (bIsTopMost)
			{
				cbTopMost.Checked = true;
				TopMost = true;
			}
			break;
		case DialogResult.Abort:
			MessageBox.Show("Homing fail. Please try again.");
			if (bIsTopMost)
			{
				cbTopMost.Checked = true;
				TopMost = true;
			}
			break;
		}
	}

	public void SlewToAltAzAsync(double Azimuth, double Altitude)
	{
		int num = (int)Math.Truncate(Azimuth);
		int num2 = (int)Math.Truncate((Azimuth - (double)num) * 60.0);
		double num3 = ((Azimuth - (double)num) * 60.0 - (double)num2) * 60.0;
		RainbowWrite(":Sz" + num.ToString("000") + "*" + num2.ToString("00") + "'" + num3.ToString("00.0") + "#");
		double num4 = Math.Abs(Altitude);
		char c = ((!(Altitude > 0.0)) ? '-' : '+');
		int num5 = (int)Math.Truncate(num4);
		int num6 = (int)Math.Truncate((num4 - (double)num5) * 60.0);
		double num7 = ((num4 - (double)num5) * 60.0 - (double)num6) * 60.0;
		RainbowWrite(":Sa" + c + num5.ToString("00") + "*" + num6.ToString("00") + "'" + num7.ToString("00.0") + "#");
		RainbowWrite(":MA#");
		SharedResources.bIsSlewing = true;
		SharedResources.bIsAtHome = false;
	}

	public void Park()
	{
		switch (SharedResources.GetDefaultParking())
		{
		case 0:
			RainbowWrite(":Sa" + Settings.Default.Park1_Alt.Replace(" ", "").Replace("\u02da", "*") + "#");
			RainbowWrite(":Sz" + Settings.Default.Park1_Azi.Replace(" ", "").Replace("\u02da", "*") + "#");
			break;
		case 1:
			RainbowWrite(":Sa" + Settings.Default.Park2_Alt.Replace(" ", "").Replace("\u02da", "*") + "#");
			RainbowWrite(":Sz" + Settings.Default.Park2_Azi.Replace(" ", "").Replace("\u02da", "*") + "#");
			break;
		case 2:
			RainbowWrite(":Sa" + Settings.Default.Park3_Alt.Replace(" ", "").Replace("\u02da", "*") + "#");
			RainbowWrite(":Sz" + Settings.Default.Park3_Azi.Replace(" ", "").Replace("\u02da", "*") + "#");
			break;
		}
		RainbowWrite(":MA#");
		SharedResources.bIsSlewing = true;
		SharedResources.bIsAtHome = false;
		bIsParking = true;
	}

	public void SetPark()
	{
		switch (SharedResources.GetDefaultParking())
		{
		case 0:
			Settings.Default.Park1_Alt = tbALT.Text;
			Settings.Default.Park1_Azi = tbAZ.Text;
			break;
		case 1:
			Settings.Default.Park2_Alt = tbALT.Text;
			Settings.Default.Park2_Azi = tbAZ.Text;
			break;
		case 2:
			Settings.Default.Park3_Alt = tbALT.Text;
			Settings.Default.Park3_Azi = tbAZ.Text;
			break;
		}
		Settings.Default.Save();
		initParkingListBox();
	}

	public void SetForceFlip(int nForceFlip)
	{
		switch (nForceFlip)
		{
		case 0:
			SharedResources.nForcePierFlip = 0;
			RainbowWrite(":Af0#");
			break;
		case 1:
			SharedResources.nForcePierFlip = 1;
			RainbowWrite(":Af1#");
			break;
		}
	}

	public void DeterminePierFlip()
	{
		if (SharedResources.nForcePierFlipCB == 1)
		{
			SetForceFlip(1);
		}
		else if (SharedResources.dbRaAxisAngle <= 90.0 && SharedResources.nForcePierFlip == 1)
		{
			SetForceFlip(0);
		}
	}

	public void AppendEventTextBox(string strEvent)
	{
		Post((MethodInvoker)(() =>
		{
			tb_event.AppendText(DateTime.Now.ToString("HH:mm:ss - "));
			tb_event.AppendText(strEvent);
			tb_event.AppendText("\r\n");
		}));
	}

	public void SetGuideRate(double dbGuideRate)
	{
		RainbowWrite(":Cu0=" + (dbGuideRate / 0.004167).ToString("0.0") + "#");
		guideSpeedReady.Reset();
		RainbowWrite(":CU0#");
	}

	public double GetGuideSpeed()
	{
		AwaitFirstReply(guideSpeedReady, ":CU0#");
		return SharedResources.dbGuideSpeed;
	}

	public int GetSideOfPier()
	{
		AwaitFirstReply(pierSideReady, ":CY#");
		return SharedResources.nPierSide;
	}

	public void SetSiteLongitude(double dbSiteLongTemp)
	{
		double num = Math.Abs(dbSiteLongTemp);
		int num2 = (int)num;
		int num3 = (int)((num - (double)num2) * 60.0);
		int num4 = (int)((num - (double)num2 - (double)num3 / 60.0) * 3600.0);
		if (dbSiteLongTemp < 0.0)
		{
			RainbowWrite(":Sg+" + num2.ToString("000") + "*" + num3.ToString("00") + "'" + num4.ToString("00") + "#");
		}
		else
		{
			RainbowWrite(":Sg-" + num2.ToString("000") + "*" + num3.ToString("00") + "'" + num4.ToString("00") + "#");
		}
		longitudeReady.Reset();
		RainbowWrite(":Gg#");
	}

	public void SetSiteLatitude(double dbSiteLatTemp)
	{
		double num = Math.Abs(dbSiteLatTemp);
		int num2 = (int)num;
		int num3 = (int)((num - (double)num2) * 60.0);
		int num4 = (int)((num - (double)num2 - (double)num3 / 60.0) * 3600.0);
		if (dbSiteLatTemp < 0.0)
		{
			RainbowWrite(":St-" + num2.ToString("00") + "*" + num3.ToString("00") + "'" + num4.ToString("00") + "#");
		}
		else
		{
			RainbowWrite(":St+" + num2.ToString("00") + "*" + num3.ToString("00") + "'" + num4.ToString("00") + "#");
		}
		latitudeReady.Reset();
		RainbowWrite(":Gt#");
	}

	public bool GetIsTracking()
	{
		AwaitFirstReply(trackingReady, ":AT#");
		return SharedResources.bIsTracking;
	}

	private void btnMoveUp_MouseDown_1(object sender, MouseEventArgs e)
	{
		if (!SharedResources.bIsSlewing && !SharedResources.bIsPulseGuiding)
		{
			SlewRateChange();
			RainbowWrite(":Ms#");
			SharedResources.bIsAtHome = false;
		}
	}

	private void btnMoveUp_MouseUp_1(object sender, MouseEventArgs e)
	{
		if (!SharedResources.bIsSlewing && !SharedResources.bIsPulseGuiding)
		{
			RainbowWrite(":Q#");
		}
	}

	private void btnMoveDown_MouseDown_1(object sender, MouseEventArgs e)
	{
		if (!SharedResources.bIsSlewing && !SharedResources.bIsPulseGuiding)
		{
			SlewRateChange();
			RainbowWrite(":Mn#");
			SharedResources.bIsAtHome = false;
		}
	}

	private void btnMoveDown_MouseUp_1(object sender, MouseEventArgs e)
	{
		if (!SharedResources.bIsSlewing && !SharedResources.bIsPulseGuiding)
		{
			RainbowWrite(":Q#");
		}
	}

	private void btnMoveLeft_MouseDown_1(object sender, MouseEventArgs e)
	{
		if (!SharedResources.bIsSlewing && !SharedResources.bIsPulseGuiding)
		{
			SlewRateChange();
			RainbowWrite(":Me#");
			SharedResources.bIsAtHome = false;
		}
	}

	private void btnMoveLeft_MouseUp_1(object sender, MouseEventArgs e)
	{
		if (!SharedResources.bIsSlewing && !SharedResources.bIsPulseGuiding)
		{
			RainbowWrite(":Q#");
		}
	}

	private void btnMoveRight_MouseDown_1(object sender, MouseEventArgs e)
	{
		if (!SharedResources.bIsSlewing && !SharedResources.bIsPulseGuiding)
		{
			SlewRateChange();
			RainbowWrite(":Mw#");
			SharedResources.bIsAtHome = false;
		}
	}

	private void btnMoveRight_MouseUp_1(object sender, MouseEventArgs e)
	{
		if (!SharedResources.bIsSlewing && !SharedResources.bIsPulseGuiding)
		{
			RainbowWrite(":Q#");
		}
	}

	private void SlewRateChange()
	{
		SharedResources.tl.LogMessage("frmMain", "SlewRateChange()");
		if (rbSlewRateMax.Checked)
		{
			RainbowWrite(":RS#");
		}
		else if (rbSlewRateFind.Checked)
		{
			RainbowWrite(":RM#");
		}
		else if (rbSlewRateCentering.Checked)
		{
			RainbowWrite(":RC#");
		}
		else if (rbSlewRateGuiding.Checked)
		{
			RainbowWrite(":RG#");
		}
	}

	private void cbTopMost_CheckedChanged_1(object sender, EventArgs e)
	{
		SharedResources.tl.LogMessage("frmMain", "cbTopMost_CheckedChanged_1()");
		if (cbTopMost.Checked)
		{
			TopMost = true;
		}
		else
		{
			TopMost = false;
		}
	}

	private void btn_home_Click_1(object sender, EventArgs e)
	{
		SharedResources.tl.LogMessage("frmMain", "btn_home_Click_1()");
		if (!SharedResources.bIsSlewing && !SharedResources.bIsPulseGuiding)
		{
			FindHome();
		}
		else if (SharedResources.bIsSlewing)
		{
			MessageBox.Show("Please wait for the slew to finish.");
		}
		else
		{
			MessageBox.Show("Turn off the auto guide.");
		}
	}

	private void btn_unpark_Click_1(object sender, EventArgs e)
	{
		SharedResources.tl.LogMessage("frmMain", "btn_unpark_Click_1()");
		if (!SharedResources.bIsSlewing)
		{
			Unpark();
		}
		else
		{
			MessageBox.Show("Please wait for slew to stop.");
		}
	}

	private void btn_parking_Click_1(object sender, EventArgs e)
	{
		SharedResources.tl.LogMessage("frmMain", "btn_parking_Click_1()");
		if (lb_parking.SelectedIndex == -1)
		{
			MessageBox.Show("Please select parking position.");
			return;
		}
		if (lb_parking.SelectedIndex == 0)
		{
			if (MessageBox.Show("Parking to Alt:" + Settings.Default.Park1_Alt + " Azi:" + Settings.Default.Park1_Azi, "Parking", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
			{
				return;
			}
			RainbowWrite(":Sa" + Settings.Default.Park1_Alt.Replace(" ", "").Replace("\u02da", "*") + "#");
			Delay(100);
			RainbowWrite(":Sz" + Settings.Default.Park1_Azi.Replace(" ", "").Replace("\u02da", "*") + "#");
			Delay(100);
		}
		else if (lb_parking.SelectedIndex == 1)
		{
			if (MessageBox.Show("Parking to Alt:" + Settings.Default.Park2_Alt + " Azi:" + Settings.Default.Park2_Azi, "Parking", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
			{
				return;
			}
			RainbowWrite(":Sa" + Settings.Default.Park2_Alt.Replace(" ", "").Replace("\u02da", "*") + "#");
			Delay(100);
			RainbowWrite(":Sz" + Settings.Default.Park2_Azi.Replace(" ", "").Replace("\u02da", "*") + "#");
			Delay(100);
		}
		else if (lb_parking.SelectedIndex == 2)
		{
			if (MessageBox.Show("Parking to Alt:" + Settings.Default.Park3_Alt + " Azi:" + Settings.Default.Park3_Azi, "Parking", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
			{
				return;
			}
			RainbowWrite(":Sa" + Settings.Default.Park3_Alt.Replace(" ", "").Replace("\u02da", "*") + "#");
			Delay(100);
			RainbowWrite(":Sz" + Settings.Default.Park3_Azi.Replace(" ", "").Replace("\u02da", "*") + "#");
			Delay(100);
		}
		RainbowWrite(":MA#");
		SharedResources.bIsSlewing = true;
		SharedResources.bIsAtHome = false;
		bIsParking = true;
	}

	private void lb_parking_DoubleClick_1(object sender, EventArgs e)
	{
		SharedResources.tl.LogMessage("frmMain", "lb_parking_DoubleClick_1()");
		TopMost = false;
		bIsTopMost = cbTopMost.Checked;
		cbTopMost.Checked = false;
		parkingForm = new Parking(this);
		parkingForm.ShowDialog();
		if (bIsTopMost)
		{
			cbTopMost.Checked = true;
			TopMost = true;
		}
		initParkingListBox();
	}

	private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
	{
		SharedResources.tl.LogMessage("frmMain", "frmMain_FormClosing()");
		if (e.CloseReason == CloseReason.UserClosing && Server.ObjectsCount > 0)
		{
			e.Cancel = true;
			WindowState = FormWindowState.Minimized;
		}
	}

	private void btn_extend_Click_1(object sender, EventArgs e)
	{
		if (!bIsExtended)
		{
			Height = 530;
			Width = 770;
			bIsExtended = true;
			btn_extend.Text = "◀";
		}
		else
		{
			Height = 530;
			Width = 270;
			bIsExtended = false;
			btn_extend.Text = "▶";
		}
	}

	private void cb_ForcePierFlip_CheckedChanged(object sender, EventArgs e)
	{
		if (cb_ForcePierFlip.Checked)
		{
			SharedResources.nForcePierFlipCB = 1;
		}
		else
		{
			SharedResources.nForcePierFlipCB = 0;
		}
	}

	private void rb_track_on_Click(object sender, EventArgs e)
	{
		SetTracking(value: true);
	}

	private void rb_track_off_Click(object sender, EventArgs e)
	{
		SetTracking(value: false);
	}

	private void cb_tracking_rate_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (cb_tracking_rate.SelectedIndex == 0)
		{
			RainbowWrite(":CtR#");
		}
		else if (cb_tracking_rate.SelectedIndex == 1)
		{
			RainbowWrite(":CtS#");
		}
		else if (cb_tracking_rate.SelectedIndex == 2)
		{
			RainbowWrite(":CtM#");
		}
	}

	private void btn_location_Click(object sender, EventArgs e)
	{
		TopMost = false;
		bIsTopMost = cbTopMost.Checked;
		cbTopMost.Checked = false;
		locationForm = new Location(this);
		locationForm.ShowDialog();
		if (bIsTopMost)
		{
			cbTopMost.Checked = true;
			TopMost = true;
		}
	}

	private static DateTime Delay(int MS)
	{
		Thread.Sleep(MS);
		return DateTime.Now;
	}

	private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
	{
		SharedResources.tl.LogMessage("frmMain", "ControlForm_FormClosed() start");
		SharedResources.Link.Close();
		SharedResources.tl.LogMessage("frmMain", "ControlForm_FormClosed() end");
	}

	private void btnMoveAbort_Click(object sender, EventArgs e)
	{
		RainbowWrite(":Q#");
	}

	private void frmMain_Shown(object sender, EventArgs e)
	{
		if (!Server.StartedByCOM)
		{
			TopMost = true;
			TopMost = false;
		}
	}

	protected override void Dispose(bool disposing)
	{
		SharedResources.tl.LogMessage("frmMain.Designer - ", "Dispose()");
		Server.s_MainForm.UpdateStop();
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ASCOM.HUBOI.frmMain));
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.tbLST = new System.Windows.Forms.TextBox();
		this.textBox1 = new System.Windows.Forms.TextBox();
		this.textBox5 = new System.Windows.Forms.TextBox();
		this.textBox4 = new System.Windows.Forms.TextBox();
		this.textBox3 = new System.Windows.Forms.TextBox();
		this.textBox2 = new System.Windows.Forms.TextBox();
		this.tbAZ = new System.Windows.Forms.TextBox();
		this.tbALT = new System.Windows.Forms.TextBox();
		this.tbDEC = new System.Windows.Forms.TextBox();
		this.tbRA = new System.Windows.Forms.TextBox();
		this.textBox6 = new System.Windows.Forms.TextBox();
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.groupBox3 = new System.Windows.Forms.GroupBox();
		this.cb_ForcePierFlip = new System.Windows.Forms.CheckBox();
		this.rbSlewRateGuiding = new System.Windows.Forms.RadioButton();
		this.btnMoveAbort = new System.Windows.Forms.Button();
		this.rbSlewRateCentering = new System.Windows.Forms.RadioButton();
		this.btnMoveUp = new System.Windows.Forms.Button();
		this.rbSlewRateFind = new System.Windows.Forms.RadioButton();
		this.btnMoveLeft = new System.Windows.Forms.Button();
		this.rbSlewRateMax = new System.Windows.Forms.RadioButton();
		this.btnMoveRight = new System.Windows.Forms.Button();
		this.btnMoveDown = new System.Windows.Forms.Button();
		this.groupBox8 = new System.Windows.Forms.GroupBox();
		this.rbMountModeling = new System.Windows.Forms.RadioButton();
		this.rb1starsync = new System.Windows.Forms.RadioButton();
		this.groupBox7 = new System.Windows.Forms.GroupBox();
		this.tb_event = new System.Windows.Forms.TextBox();
		this.groupBox6 = new System.Windows.Forms.GroupBox();
		this.textBox_temp_dec = new System.Windows.Forms.TextBox();
		this.textBox_temp_ra = new System.Windows.Forms.TextBox();
		this.textBox_temp_board = new System.Windows.Forms.TextBox();
		this.textBox15 = new System.Windows.Forms.TextBox();
		this.textBox13 = new System.Windows.Forms.TextBox();
		this.textBox14 = new System.Windows.Forms.TextBox();
		this.groupBox5 = new System.Windows.Forms.GroupBox();
		this.textBox_input_voltage = new System.Windows.Forms.TextBox();
		this.textBox16 = new System.Windows.Forms.TextBox();
		this.label_motor_ra = new System.Windows.Forms.Label();
		this.label_motor_dec = new System.Windows.Forms.Label();
		this.progressBar_RA = new System.Windows.Forms.ProgressBar();
		this.textBox10 = new System.Windows.Forms.TextBox();
		this.textBox7 = new System.Windows.Forms.TextBox();
		this.progressBar_DEC = new System.Windows.Forms.ProgressBar();
		this.groupBox4 = new System.Windows.Forms.GroupBox();
		this.btn_unpark = new System.Windows.Forms.Button();
		this.btn_parking = new System.Windows.Forms.Button();
		this.lb_parking = new System.Windows.Forms.ListBox();
		this.btn_home = new System.Windows.Forms.Button();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.btn_location = new System.Windows.Forms.Button();
		this.tb_tcs = new System.Windows.Forms.TextBox();
		this.textBox9 = new System.Windows.Forms.TextBox();
		this.tb_home = new System.Windows.Forms.TextBox();
		this.textBox8 = new System.Windows.Forms.TextBox();
		this.textBox11 = new System.Windows.Forms.TextBox();
		this.textBox12 = new System.Windows.Forms.TextBox();
		this.tb_dec_motor = new System.Windows.Forms.TextBox();
		this.tb_ra_motor = new System.Windows.Forms.TextBox();
		this.btn_extend = new System.Windows.Forms.Button();
		this.cbTopMost = new System.Windows.Forms.CheckBox();
		this.groupBox9 = new System.Windows.Forms.GroupBox();
		this.label1 = new System.Windows.Forms.Label();
		this.cb_tracking_rate = new System.Windows.Forms.ComboBox();
		this.rb_track_off = new System.Windows.Forms.RadioButton();
		this.rb_track_on = new System.Windows.Forms.RadioButton();
		this.groupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		this.groupBox3.SuspendLayout();
		this.groupBox8.SuspendLayout();
		this.groupBox7.SuspendLayout();
		this.groupBox6.SuspendLayout();
		this.groupBox5.SuspendLayout();
		this.groupBox4.SuspendLayout();
		this.groupBox2.SuspendLayout();
		this.groupBox9.SuspendLayout();
		base.SuspendLayout();
		this.groupBox1.BackColor = System.Drawing.Color.Black;
		this.groupBox1.Controls.Add(this.tbLST);
		this.groupBox1.Controls.Add(this.textBox1);
		this.groupBox1.Controls.Add(this.textBox5);
		this.groupBox1.Controls.Add(this.textBox4);
		this.groupBox1.Controls.Add(this.textBox3);
		this.groupBox1.Controls.Add(this.textBox2);
		this.groupBox1.Controls.Add(this.tbAZ);
		this.groupBox1.Controls.Add(this.tbALT);
		this.groupBox1.Controls.Add(this.tbDEC);
		this.groupBox1.Controls.Add(this.tbRA);
		this.groupBox1.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(237, 116, 11);
		this.groupBox1.Location = new System.Drawing.Point(12, 76);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(230, 208);
		this.groupBox1.TabIndex = 16;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Mount Position";
		this.tbLST.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tbLST.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.tbLST.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tbLST.Location = new System.Drawing.Point(76, 27);
		this.tbLST.Name = "tbLST";
		this.tbLST.ReadOnly = true;
		this.tbLST.Size = new System.Drawing.Size(142, 25);
		this.tbLST.TabIndex = 29;
		this.tbLST.Text = "not connected";
		this.textBox1.BackColor = System.Drawing.Color.FromArgb(61, 0, 11);
		this.textBox1.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.textBox1.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.textBox1.Location = new System.Drawing.Point(10, 27);
		this.textBox1.Name = "textBox1";
		this.textBox1.ReadOnly = true;
		this.textBox1.Size = new System.Drawing.Size(55, 25);
		this.textBox1.TabIndex = 28;
		this.textBox1.Text = "LST";
		this.textBox5.BackColor = System.Drawing.Color.FromArgb(61, 0, 11);
		this.textBox5.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.textBox5.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.textBox5.Location = new System.Drawing.Point(10, 167);
		this.textBox5.Name = "textBox5";
		this.textBox5.ReadOnly = true;
		this.textBox5.Size = new System.Drawing.Size(55, 25);
		this.textBox5.TabIndex = 27;
		this.textBox5.Text = "AZ";
		this.textBox4.BackColor = System.Drawing.Color.FromArgb(61, 0, 11);
		this.textBox4.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.textBox4.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.textBox4.Location = new System.Drawing.Point(10, 132);
		this.textBox4.Name = "textBox4";
		this.textBox4.ReadOnly = true;
		this.textBox4.Size = new System.Drawing.Size(55, 25);
		this.textBox4.TabIndex = 26;
		this.textBox4.Text = "ALT";
		this.textBox3.BackColor = System.Drawing.Color.FromArgb(61, 0, 11);
		this.textBox3.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.textBox3.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.textBox3.Location = new System.Drawing.Point(10, 97);
		this.textBox3.Name = "textBox3";
		this.textBox3.ReadOnly = true;
		this.textBox3.Size = new System.Drawing.Size(55, 25);
		this.textBox3.TabIndex = 25;
		this.textBox3.Text = "DEC";
		this.textBox2.BackColor = System.Drawing.Color.FromArgb(61, 0, 11);
		this.textBox2.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.textBox2.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.textBox2.Location = new System.Drawing.Point(10, 62);
		this.textBox2.Name = "textBox2";
		this.textBox2.ReadOnly = true;
		this.textBox2.Size = new System.Drawing.Size(55, 25);
		this.textBox2.TabIndex = 24;
		this.textBox2.Text = "RA";
		this.tbAZ.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tbAZ.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.tbAZ.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tbAZ.Location = new System.Drawing.Point(76, 167);
		this.tbAZ.Name = "tbAZ";
		this.tbAZ.ReadOnly = true;
		this.tbAZ.Size = new System.Drawing.Size(143, 25);
		this.tbAZ.TabIndex = 22;
		this.tbAZ.Text = "not connected";
		this.tbALT.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tbALT.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.tbALT.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tbALT.Location = new System.Drawing.Point(76, 132);
		this.tbALT.Name = "tbALT";
		this.tbALT.ReadOnly = true;
		this.tbALT.Size = new System.Drawing.Size(142, 25);
		this.tbALT.TabIndex = 21;
		this.tbALT.Text = "not connected";
		this.tbDEC.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tbDEC.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.tbDEC.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tbDEC.Location = new System.Drawing.Point(76, 97);
		this.tbDEC.Name = "tbDEC";
		this.tbDEC.ReadOnly = true;
		this.tbDEC.Size = new System.Drawing.Size(142, 25);
		this.tbDEC.TabIndex = 20;
		this.tbDEC.Text = "not connected";
		this.tbRA.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tbRA.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.tbRA.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tbRA.Location = new System.Drawing.Point(76, 62);
		this.tbRA.Name = "tbRA";
		this.tbRA.ReadOnly = true;
		this.tbRA.Size = new System.Drawing.Size(142, 25);
		this.tbRA.TabIndex = 19;
		this.tbRA.Text = "not connected";
		this.textBox6.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.textBox6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.textBox6.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.textBox6.Location = new System.Drawing.Point(69, 12);
		this.textBox6.Multiline = true;
		this.textBox6.Name = "textBox6";
		this.textBox6.ReadOnly = true;
		this.textBox6.Size = new System.Drawing.Size(171, 56);
		this.textBox6.TabIndex = 18;
		this.pictureBox1.Image = ASCOM.HUBOI.Properties.Resources.ASCOM_Logo;
		this.pictureBox1.Location = new System.Drawing.Point(12, 12);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(48, 56);
		this.pictureBox1.TabIndex = 20;
		this.pictureBox1.TabStop = false;
		this.groupBox3.BackColor = System.Drawing.Color.Black;
		this.groupBox3.Controls.Add(this.cb_ForcePierFlip);
		this.groupBox3.Controls.Add(this.rbSlewRateGuiding);
		this.groupBox3.Controls.Add(this.btnMoveAbort);
		this.groupBox3.Controls.Add(this.rbSlewRateCentering);
		this.groupBox3.Controls.Add(this.btnMoveUp);
		this.groupBox3.Controls.Add(this.rbSlewRateFind);
		this.groupBox3.Controls.Add(this.btnMoveLeft);
		this.groupBox3.Controls.Add(this.rbSlewRateMax);
		this.groupBox3.Controls.Add(this.btnMoveRight);
		this.groupBox3.Controls.Add(this.btnMoveDown);
		this.groupBox3.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox3.ForeColor = System.Drawing.Color.FromArgb(237, 116, 11);
		this.groupBox3.Location = new System.Drawing.Point(12, 289);
		this.groupBox3.Name = "groupBox3";
		this.groupBox3.Size = new System.Drawing.Size(232, 159);
		this.groupBox3.TabIndex = 22;
		this.groupBox3.TabStop = false;
		this.groupBox3.Text = "Slew Control";
		this.cb_ForcePierFlip.AutoSize = true;
		this.cb_ForcePierFlip.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cb_ForcePierFlip.Location = new System.Drawing.Point(127, 134);
		this.cb_ForcePierFlip.Name = "cb_ForcePierFlip";
		this.cb_ForcePierFlip.Size = new System.Drawing.Size(99, 19);
		this.cb_ForcePierFlip.TabIndex = 15;
		this.cb_ForcePierFlip.Text = "ForcePierFlip";
		this.cb_ForcePierFlip.UseVisualStyleBackColor = true;
		this.cb_ForcePierFlip.CheckedChanged += new System.EventHandler(this.cb_ForcePierFlip_CheckedChanged);
		this.rbSlewRateGuiding.AutoSize = true;
		this.rbSlewRateGuiding.Font = new System.Drawing.Font("Arial", 11.25f);
		this.rbSlewRateGuiding.ForeColor = System.Drawing.Color.FromArgb(237, 116, 11);
		this.rbSlewRateGuiding.Location = new System.Drawing.Point(147, 101);
		this.rbSlewRateGuiding.Name = "rbSlewRateGuiding";
		this.rbSlewRateGuiding.Size = new System.Drawing.Size(64, 21);
		this.rbSlewRateGuiding.TabIndex = 3;
		this.rbSlewRateGuiding.TabStop = true;
		this.rbSlewRateGuiding.Text = "Guide";
		this.rbSlewRateGuiding.UseVisualStyleBackColor = true;
		this.btnMoveAbort.BackColor = System.Drawing.Color.WhiteSmoke;
		this.btnMoveAbort.Font = new System.Drawing.Font("MS UI Gothic", 21.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnMoveAbort.ForeColor = System.Drawing.Color.Red;
		this.btnMoveAbort.Location = new System.Drawing.Point(50, 66);
		this.btnMoveAbort.Name = "btnMoveAbort";
		this.btnMoveAbort.Size = new System.Drawing.Size(40, 40);
		this.btnMoveAbort.TabIndex = 12;
		this.btnMoveAbort.Text = "■";
		this.btnMoveAbort.UseVisualStyleBackColor = false;
		this.btnMoveAbort.Click += new System.EventHandler(this.btnMoveAbort_Click);
		this.rbSlewRateCentering.AutoSize = true;
		this.rbSlewRateCentering.Font = new System.Drawing.Font("Arial", 11.25f);
		this.rbSlewRateCentering.ForeColor = System.Drawing.Color.FromArgb(237, 116, 11);
		this.rbSlewRateCentering.Location = new System.Drawing.Point(147, 73);
		this.rbSlewRateCentering.Name = "rbSlewRateCentering";
		this.rbSlewRateCentering.Size = new System.Drawing.Size(70, 21);
		this.rbSlewRateCentering.TabIndex = 2;
		this.rbSlewRateCentering.TabStop = true;
		this.rbSlewRateCentering.Text = "Center";
		this.rbSlewRateCentering.UseVisualStyleBackColor = true;
		this.btnMoveUp.BackColor = System.Drawing.Color.WhiteSmoke;
		this.btnMoveUp.Font = new System.Drawing.Font("Arial", 20.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnMoveUp.ForeColor = System.Drawing.Color.Black;
		this.btnMoveUp.Location = new System.Drawing.Point(50, 26);
		this.btnMoveUp.Name = "btnMoveUp";
		this.btnMoveUp.Size = new System.Drawing.Size(40, 40);
		this.btnMoveUp.TabIndex = 10;
		this.btnMoveUp.Text = "▲";
		this.btnMoveUp.UseVisualStyleBackColor = false;
		this.btnMoveUp.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnMoveUp_MouseDown_1);
		this.btnMoveUp.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnMoveUp_MouseUp_1);
		this.rbSlewRateFind.AutoSize = true;
		this.rbSlewRateFind.Font = new System.Drawing.Font("Arial", 11.25f);
		this.rbSlewRateFind.ForeColor = System.Drawing.Color.FromArgb(237, 116, 11);
		this.rbSlewRateFind.Location = new System.Drawing.Point(147, 45);
		this.rbSlewRateFind.Name = "rbSlewRateFind";
		this.rbSlewRateFind.Size = new System.Drawing.Size(54, 21);
		this.rbSlewRateFind.TabIndex = 1;
		this.rbSlewRateFind.TabStop = true;
		this.rbSlewRateFind.Text = "Find";
		this.rbSlewRateFind.UseVisualStyleBackColor = true;
		this.btnMoveLeft.BackColor = System.Drawing.Color.WhiteSmoke;
		this.btnMoveLeft.Font = new System.Drawing.Font("Arial", 20.25f);
		this.btnMoveLeft.ForeColor = System.Drawing.Color.Black;
		this.btnMoveLeft.Location = new System.Drawing.Point(10, 66);
		this.btnMoveLeft.Name = "btnMoveLeft";
		this.btnMoveLeft.Size = new System.Drawing.Size(40, 40);
		this.btnMoveLeft.TabIndex = 11;
		this.btnMoveLeft.Text = "◀";
		this.btnMoveLeft.UseVisualStyleBackColor = false;
		this.btnMoveLeft.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnMoveLeft_MouseDown_1);
		this.btnMoveLeft.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnMoveLeft_MouseUp_1);
		this.rbSlewRateMax.AutoSize = true;
		this.rbSlewRateMax.Checked = true;
		this.rbSlewRateMax.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.rbSlewRateMax.ForeColor = System.Drawing.Color.FromArgb(237, 116, 11);
		this.rbSlewRateMax.Location = new System.Drawing.Point(147, 17);
		this.rbSlewRateMax.Name = "rbSlewRateMax";
		this.rbSlewRateMax.Size = new System.Drawing.Size(52, 21);
		this.rbSlewRateMax.TabIndex = 0;
		this.rbSlewRateMax.TabStop = true;
		this.rbSlewRateMax.Text = "Max";
		this.rbSlewRateMax.UseVisualStyleBackColor = true;
		this.btnMoveRight.BackColor = System.Drawing.Color.WhiteSmoke;
		this.btnMoveRight.Font = new System.Drawing.Font("Arial", 20.25f);
		this.btnMoveRight.ForeColor = System.Drawing.Color.Black;
		this.btnMoveRight.Location = new System.Drawing.Point(90, 66);
		this.btnMoveRight.Name = "btnMoveRight";
		this.btnMoveRight.Size = new System.Drawing.Size(40, 40);
		this.btnMoveRight.TabIndex = 13;
		this.btnMoveRight.Text = "▶";
		this.btnMoveRight.UseVisualStyleBackColor = false;
		this.btnMoveRight.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnMoveRight_MouseDown_1);
		this.btnMoveRight.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnMoveRight_MouseUp_1);
		this.btnMoveDown.BackColor = System.Drawing.Color.WhiteSmoke;
		this.btnMoveDown.Font = new System.Drawing.Font("Arial", 20.25f);
		this.btnMoveDown.ForeColor = System.Drawing.Color.Black;
		this.btnMoveDown.Location = new System.Drawing.Point(50, 106);
		this.btnMoveDown.Name = "btnMoveDown";
		this.btnMoveDown.Size = new System.Drawing.Size(40, 40);
		this.btnMoveDown.TabIndex = 14;
		this.btnMoveDown.Text = "▼";
		this.btnMoveDown.UseVisualStyleBackColor = false;
		this.btnMoveDown.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnMoveDown_MouseDown_1);
		this.btnMoveDown.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnMoveDown_MouseUp_1);
		this.groupBox8.BackColor = System.Drawing.Color.Black;
		this.groupBox8.Controls.Add(this.rbMountModeling);
		this.groupBox8.Controls.Add(this.rb1starsync);
		this.groupBox8.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox8.ForeColor = System.Drawing.Color.FromArgb(237, 116, 11);
		this.groupBox8.Location = new System.Drawing.Point(505, 138);
		this.groupBox8.Name = "groupBox8";
		this.groupBox8.Size = new System.Drawing.Size(230, 55);
		this.groupBox8.TabIndex = 45;
		this.groupBox8.TabStop = false;
		this.groupBox8.Text = "Sync";
		this.rbMountModeling.AutoSize = true;
		this.rbMountModeling.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.rbMountModeling.ForeColor = System.Drawing.Color.FromArgb(237, 116, 11);
		this.rbMountModeling.Location = new System.Drawing.Point(111, 24);
		this.rbMountModeling.Name = "rbMountModeling";
		this.rbMountModeling.Size = new System.Drawing.Size(111, 20);
		this.rbMountModeling.TabIndex = 2;
		this.rbMountModeling.Text = "Star Alignment";
		this.rbMountModeling.UseVisualStyleBackColor = true;
		this.rb1starsync.AutoSize = true;
		this.rb1starsync.Checked = true;
		this.rb1starsync.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.rb1starsync.ForeColor = System.Drawing.Color.FromArgb(237, 116, 11);
		this.rb1starsync.Location = new System.Drawing.Point(11, 24);
		this.rb1starsync.Name = "rb1starsync";
		this.rb1starsync.Size = new System.Drawing.Size(95, 20);
		this.rb1starsync.TabIndex = 1;
		this.rb1starsync.TabStop = true;
		this.rb1starsync.Text = "1-Star Sync";
		this.rb1starsync.UseVisualStyleBackColor = true;
		this.groupBox7.BackColor = System.Drawing.Color.Black;
		this.groupBox7.Controls.Add(this.tb_event);
		this.groupBox7.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox7.ForeColor = System.Drawing.Color.FromArgb(237, 116, 11);
		this.groupBox7.Location = new System.Drawing.Point(505, 276);
		this.groupBox7.Name = "groupBox7";
		this.groupBox7.Size = new System.Drawing.Size(230, 198);
		this.groupBox7.TabIndex = 44;
		this.groupBox7.TabStop = false;
		this.groupBox7.Text = "Event Log";
		this.tb_event.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tb_event.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.tb_event.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tb_event.Location = new System.Drawing.Point(10, 25);
		this.tb_event.Multiline = true;
		this.tb_event.Name = "tb_event";
		this.tb_event.ReadOnly = true;
		this.tb_event.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.tb_event.Size = new System.Drawing.Size(211, 156);
		this.tb_event.TabIndex = 20;
		this.tb_event.WordWrap = false;
		this.groupBox6.BackColor = System.Drawing.Color.Black;
		this.groupBox6.Controls.Add(this.textBox_temp_dec);
		this.groupBox6.Controls.Add(this.textBox_temp_ra);
		this.groupBox6.Controls.Add(this.textBox_temp_board);
		this.groupBox6.Controls.Add(this.textBox15);
		this.groupBox6.Controls.Add(this.textBox13);
		this.groupBox6.Controls.Add(this.textBox14);
		this.groupBox6.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox6.ForeColor = System.Drawing.Color.FromArgb(237, 116, 11);
		this.groupBox6.Location = new System.Drawing.Point(505, 5);
		this.groupBox6.Name = "groupBox6";
		this.groupBox6.Size = new System.Drawing.Size(230, 127);
		this.groupBox6.TabIndex = 43;
		this.groupBox6.TabStop = false;
		this.groupBox6.Text = "Temperature";
		this.textBox_temp_dec.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.textBox_temp_dec.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.textBox_temp_dec.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.textBox_temp_dec.Location = new System.Drawing.Point(134, 92);
		this.textBox_temp_dec.Name = "textBox_temp_dec";
		this.textBox_temp_dec.ReadOnly = true;
		this.textBox_temp_dec.Size = new System.Drawing.Size(87, 25);
		this.textBox_temp_dec.TabIndex = 36;
		this.textBox_temp_dec.Text = "- - ";
		this.textBox_temp_dec.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.textBox_temp_ra.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.textBox_temp_ra.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.textBox_temp_ra.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.textBox_temp_ra.Location = new System.Drawing.Point(134, 60);
		this.textBox_temp_ra.Name = "textBox_temp_ra";
		this.textBox_temp_ra.ReadOnly = true;
		this.textBox_temp_ra.Size = new System.Drawing.Size(87, 25);
		this.textBox_temp_ra.TabIndex = 35;
		this.textBox_temp_ra.Text = "- - ";
		this.textBox_temp_ra.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.textBox_temp_board.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.textBox_temp_board.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.textBox_temp_board.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.textBox_temp_board.Location = new System.Drawing.Point(133, 25);
		this.textBox_temp_board.Name = "textBox_temp_board";
		this.textBox_temp_board.ReadOnly = true;
		this.textBox_temp_board.Size = new System.Drawing.Size(87, 25);
		this.textBox_temp_board.TabIndex = 32;
		this.textBox_temp_board.Text = "- - ";
		this.textBox_temp_board.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.textBox15.BackColor = System.Drawing.Color.FromArgb(61, 0, 11);
		this.textBox15.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.textBox15.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.textBox15.Location = new System.Drawing.Point(10, 92);
		this.textBox15.Name = "textBox15";
		this.textBox15.ReadOnly = true;
		this.textBox15.Size = new System.Drawing.Size(117, 25);
		this.textBox15.TabIndex = 34;
		this.textBox15.Text = "DEC Motor";
		this.textBox13.BackColor = System.Drawing.Color.FromArgb(61, 0, 11);
		this.textBox13.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.textBox13.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.textBox13.Location = new System.Drawing.Point(10, 60);
		this.textBox13.Name = "textBox13";
		this.textBox13.ReadOnly = true;
		this.textBox13.Size = new System.Drawing.Size(117, 25);
		this.textBox13.TabIndex = 33;
		this.textBox13.Text = "RA Motor";
		this.textBox14.BackColor = System.Drawing.Color.FromArgb(61, 0, 11);
		this.textBox14.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.textBox14.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.textBox14.Location = new System.Drawing.Point(10, 25);
		this.textBox14.Name = "textBox14";
		this.textBox14.ReadOnly = true;
		this.textBox14.Size = new System.Drawing.Size(117, 25);
		this.textBox14.TabIndex = 32;
		this.textBox14.Text = "MainBoard";
		this.groupBox5.BackColor = System.Drawing.Color.Black;
		this.groupBox5.Controls.Add(this.textBox_input_voltage);
		this.groupBox5.Controls.Add(this.textBox16);
		this.groupBox5.Controls.Add(this.label_motor_ra);
		this.groupBox5.Controls.Add(this.label_motor_dec);
		this.groupBox5.Controls.Add(this.progressBar_RA);
		this.groupBox5.Controls.Add(this.textBox10);
		this.groupBox5.Controls.Add(this.textBox7);
		this.groupBox5.Controls.Add(this.progressBar_DEC);
		this.groupBox5.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox5.ForeColor = System.Drawing.Color.FromArgb(237, 116, 11);
		this.groupBox5.Location = new System.Drawing.Point(260, 5);
		this.groupBox5.Name = "groupBox5";
		this.groupBox5.Size = new System.Drawing.Size(230, 143);
		this.groupBox5.TabIndex = 42;
		this.groupBox5.TabStop = false;
		this.groupBox5.Text = "Motor Power / Input voltage";
		this.textBox_input_voltage.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.textBox_input_voltage.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.textBox_input_voltage.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.textBox_input_voltage.Location = new System.Drawing.Point(131, 102);
		this.textBox_input_voltage.Name = "textBox_input_voltage";
		this.textBox_input_voltage.ReadOnly = true;
		this.textBox_input_voltage.Size = new System.Drawing.Size(87, 25);
		this.textBox_input_voltage.TabIndex = 32;
		this.textBox_input_voltage.Text = "0 V ";
		this.textBox_input_voltage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.textBox16.BackColor = System.Drawing.Color.FromArgb(61, 0, 11);
		this.textBox16.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.textBox16.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.textBox16.Location = new System.Drawing.Point(10, 102);
		this.textBox16.Name = "textBox16";
		this.textBox16.ReadOnly = true;
		this.textBox16.Size = new System.Drawing.Size(117, 25);
		this.textBox16.TabIndex = 37;
		this.textBox16.Text = "Input Voltage";
		this.label_motor_ra.AutoSize = true;
		this.label_motor_ra.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.label_motor_ra.Location = new System.Drawing.Point(182, 34);
		this.label_motor_ra.Name = "label_motor_ra";
		this.label_motor_ra.Size = new System.Drawing.Size(29, 17);
		this.label_motor_ra.TabIndex = 36;
		this.label_motor_ra.Text = "0%";
		this.label_motor_ra.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.label_motor_dec.AutoSize = true;
		this.label_motor_dec.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.label_motor_dec.Location = new System.Drawing.Point(182, 73);
		this.label_motor_dec.Name = "label_motor_dec";
		this.label_motor_dec.Size = new System.Drawing.Size(29, 17);
		this.label_motor_dec.TabIndex = 35;
		this.label_motor_dec.Text = "0%";
		this.label_motor_dec.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.progressBar_RA.Location = new System.Drawing.Point(62, 29);
		this.progressBar_RA.Name = "progressBar_RA";
		this.progressBar_RA.Size = new System.Drawing.Size(115, 27);
		this.progressBar_RA.TabIndex = 34;
		this.textBox10.BackColor = System.Drawing.Color.FromArgb(61, 0, 11);
		this.textBox10.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.textBox10.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.textBox10.Location = new System.Drawing.Point(10, 29);
		this.textBox10.Name = "textBox10";
		this.textBox10.ReadOnly = true;
		this.textBox10.Size = new System.Drawing.Size(46, 25);
		this.textBox10.TabIndex = 33;
		this.textBox10.Text = "RA";
		this.textBox7.BackColor = System.Drawing.Color.FromArgb(61, 0, 11);
		this.textBox7.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.textBox7.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.textBox7.Location = new System.Drawing.Point(10, 67);
		this.textBox7.Name = "textBox7";
		this.textBox7.ReadOnly = true;
		this.textBox7.Size = new System.Drawing.Size(46, 25);
		this.textBox7.TabIndex = 32;
		this.textBox7.Text = "Dec";
		this.progressBar_DEC.Location = new System.Drawing.Point(62, 67);
		this.progressBar_DEC.Name = "progressBar_DEC";
		this.progressBar_DEC.Size = new System.Drawing.Size(115, 27);
		this.progressBar_DEC.TabIndex = 0;
		this.groupBox4.BackColor = System.Drawing.Color.Black;
		this.groupBox4.Controls.Add(this.btn_unpark);
		this.groupBox4.Controls.Add(this.btn_parking);
		this.groupBox4.Controls.Add(this.lb_parking);
		this.groupBox4.Controls.Add(this.btn_home);
		this.groupBox4.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox4.ForeColor = System.Drawing.Color.FromArgb(237, 116, 11);
		this.groupBox4.Location = new System.Drawing.Point(260, 362);
		this.groupBox4.Name = "groupBox4";
		this.groupBox4.Size = new System.Drawing.Size(230, 112);
		this.groupBox4.TabIndex = 41;
		this.groupBox4.TabStop = false;
		this.groupBox4.Text = "Parking / Homing";
		this.btn_unpark.BackColor = System.Drawing.Color.WhiteSmoke;
		this.btn_unpark.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btn_unpark.ForeColor = System.Drawing.Color.Black;
		this.btn_unpark.Location = new System.Drawing.Point(81, 79);
		this.btn_unpark.Name = "btn_unpark";
		this.btn_unpark.Size = new System.Drawing.Size(68, 23);
		this.btn_unpark.TabIndex = 23;
		this.btn_unpark.Text = "UnPark";
		this.btn_unpark.UseVisualStyleBackColor = false;
		this.btn_unpark.Click += new System.EventHandler(this.btn_unpark_Click_1);
		this.btn_parking.BackColor = System.Drawing.Color.WhiteSmoke;
		this.btn_parking.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btn_parking.ForeColor = System.Drawing.Color.Black;
		this.btn_parking.Location = new System.Drawing.Point(10, 79);
		this.btn_parking.Name = "btn_parking";
		this.btn_parking.Size = new System.Drawing.Size(68, 23);
		this.btn_parking.TabIndex = 22;
		this.btn_parking.Text = "Parking";
		this.btn_parking.UseVisualStyleBackColor = false;
		this.btn_parking.Click += new System.EventHandler(this.btn_parking_Click_1);
		this.lb_parking.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.lb_parking.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lb_parking.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.lb_parking.FormattingEnabled = true;
		this.lb_parking.ItemHeight = 15;
		this.lb_parking.Items.AddRange(new object[3] { "Parking 1", "Parking 2", "Parking 3" });
		this.lb_parking.Location = new System.Drawing.Point(10, 24);
		this.lb_parking.Name = "lb_parking";
		this.lb_parking.Size = new System.Drawing.Size(208, 49);
		this.lb_parking.TabIndex = 21;
		this.lb_parking.DoubleClick += new System.EventHandler(this.lb_parking_DoubleClick_1);
		this.btn_home.BackColor = System.Drawing.Color.WhiteSmoke;
		this.btn_home.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btn_home.ForeColor = System.Drawing.Color.Black;
		this.btn_home.Location = new System.Drawing.Point(153, 79);
		this.btn_home.Name = "btn_home";
		this.btn_home.Size = new System.Drawing.Size(68, 23);
		this.btn_home.TabIndex = 20;
		this.btn_home.Text = "Homing";
		this.btn_home.UseVisualStyleBackColor = false;
		this.btn_home.Click += new System.EventHandler(this.btn_home_Click_1);
		this.groupBox2.BackColor = System.Drawing.Color.Black;
		this.groupBox2.Controls.Add(this.btn_location);
		this.groupBox2.Controls.Add(this.tb_tcs);
		this.groupBox2.Controls.Add(this.textBox9);
		this.groupBox2.Controls.Add(this.tb_home);
		this.groupBox2.Controls.Add(this.textBox8);
		this.groupBox2.Controls.Add(this.textBox11);
		this.groupBox2.Controls.Add(this.textBox12);
		this.groupBox2.Controls.Add(this.tb_dec_motor);
		this.groupBox2.Controls.Add(this.tb_ra_motor);
		this.groupBox2.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox2.ForeColor = System.Drawing.Color.FromArgb(237, 116, 11);
		this.groupBox2.Location = new System.Drawing.Point(260, 154);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new System.Drawing.Size(230, 202);
		this.groupBox2.TabIndex = 40;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Mount Status";
		this.btn_location.Font = new System.Drawing.Font("Arial", 9f);
		this.btn_location.ForeColor = System.Drawing.Color.Black;
		this.btn_location.Location = new System.Drawing.Point(10, 171);
		this.btn_location.Name = "btn_location";
		this.btn_location.Size = new System.Drawing.Size(208, 23);
		this.btn_location.TabIndex = 32;
		this.btn_location.Text = "Location";
		this.btn_location.UseVisualStyleBackColor = true;
		this.btn_location.Click += new System.EventHandler(this.btn_location_Click);
		this.tb_tcs.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tb_tcs.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.tb_tcs.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tb_tcs.Location = new System.Drawing.Point(131, 64);
		this.tb_tcs.Name = "tb_tcs";
		this.tb_tcs.ReadOnly = true;
		this.tb_tcs.Size = new System.Drawing.Size(87, 25);
		this.tb_tcs.TabIndex = 31;
		this.tb_tcs.Text = "OK";
		this.textBox9.BackColor = System.Drawing.Color.FromArgb(61, 0, 11);
		this.textBox9.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.textBox9.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.textBox9.Location = new System.Drawing.Point(10, 64);
		this.textBox9.Name = "textBox9";
		this.textBox9.ReadOnly = true;
		this.textBox9.Size = new System.Drawing.Size(115, 25);
		this.textBox9.TabIndex = 30;
		this.textBox9.Text = "TCS";
		this.tb_home.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tb_home.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.tb_home.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tb_home.Location = new System.Drawing.Point(131, 27);
		this.tb_home.Name = "tb_home";
		this.tb_home.ReadOnly = true;
		this.tb_home.Size = new System.Drawing.Size(87, 25);
		this.tb_home.TabIndex = 29;
		this.tb_home.Text = "not found";
		this.textBox8.BackColor = System.Drawing.Color.FromArgb(61, 0, 11);
		this.textBox8.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.textBox8.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.textBox8.Location = new System.Drawing.Point(10, 27);
		this.textBox8.Name = "textBox8";
		this.textBox8.ReadOnly = true;
		this.textBox8.Size = new System.Drawing.Size(115, 25);
		this.textBox8.TabIndex = 28;
		this.textBox8.Text = "Home";
		this.textBox11.BackColor = System.Drawing.Color.FromArgb(61, 0, 11);
		this.textBox11.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.textBox11.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.textBox11.Location = new System.Drawing.Point(10, 138);
		this.textBox11.Name = "textBox11";
		this.textBox11.ReadOnly = true;
		this.textBox11.Size = new System.Drawing.Size(115, 25);
		this.textBox11.TabIndex = 25;
		this.textBox11.Text = "DEC Motor";
		this.textBox12.BackColor = System.Drawing.Color.FromArgb(61, 0, 11);
		this.textBox12.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.textBox12.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.textBox12.Location = new System.Drawing.Point(10, 101);
		this.textBox12.Name = "textBox12";
		this.textBox12.ReadOnly = true;
		this.textBox12.Size = new System.Drawing.Size(115, 25);
		this.textBox12.TabIndex = 24;
		this.textBox12.Text = "RA Motor";
		this.tb_dec_motor.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tb_dec_motor.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.tb_dec_motor.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tb_dec_motor.Location = new System.Drawing.Point(131, 138);
		this.tb_dec_motor.Name = "tb_dec_motor";
		this.tb_dec_motor.ReadOnly = true;
		this.tb_dec_motor.Size = new System.Drawing.Size(87, 25);
		this.tb_dec_motor.TabIndex = 20;
		this.tb_dec_motor.Text = "OK";
		this.tb_ra_motor.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tb_ra_motor.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold);
		this.tb_ra_motor.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tb_ra_motor.Location = new System.Drawing.Point(131, 101);
		this.tb_ra_motor.Name = "tb_ra_motor";
		this.tb_ra_motor.ReadOnly = true;
		this.tb_ra_motor.Size = new System.Drawing.Size(87, 25);
		this.tb_ra_motor.TabIndex = 19;
		this.tb_ra_motor.Text = "OK";
		this.btn_extend.BackColor = System.Drawing.Color.WhiteSmoke;
		this.btn_extend.Location = new System.Drawing.Point(169, 460);
		this.btn_extend.Name = "btn_extend";
		this.btn_extend.Size = new System.Drawing.Size(75, 23);
		this.btn_extend.TabIndex = 0;
		this.btn_extend.Text = "▶";
		this.btn_extend.UseVisualStyleBackColor = false;
		this.btn_extend.Click += new System.EventHandler(this.btn_extend_Click_1);
		this.cbTopMost.AutoSize = true;
		this.cbTopMost.ForeColor = System.Drawing.Color.FromArgb(237, 116, 11);
		this.cbTopMost.Location = new System.Drawing.Point(12, 463);
		this.cbTopMost.Name = "cbTopMost";
		this.cbTopMost.Size = new System.Drawing.Size(101, 19);
		this.cbTopMost.TabIndex = 46;
		this.cbTopMost.Text = "always on top";
		this.cbTopMost.UseVisualStyleBackColor = true;
		this.cbTopMost.CheckedChanged += new System.EventHandler(this.cbTopMost_CheckedChanged_1);
		this.groupBox9.BackColor = System.Drawing.Color.Black;
		this.groupBox9.Controls.Add(this.label1);
		this.groupBox9.Controls.Add(this.cb_tracking_rate);
		this.groupBox9.Controls.Add(this.rb_track_off);
		this.groupBox9.Controls.Add(this.rb_track_on);
		this.groupBox9.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox9.ForeColor = System.Drawing.Color.FromArgb(237, 116, 11);
		this.groupBox9.Location = new System.Drawing.Point(505, 199);
		this.groupBox9.Name = "groupBox9";
		this.groupBox9.Size = new System.Drawing.Size(230, 70);
		this.groupBox9.TabIndex = 46;
		this.groupBox9.TabStop = false;
		this.groupBox9.Text = "Tracking";
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(74, 32);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(47, 17);
		this.label1.TabIndex = 5;
		this.label1.Text = "Rate :";
		this.cb_tracking_rate.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.cb_tracking_rate.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.cb_tracking_rate.FormattingEnabled = true;
		this.cb_tracking_rate.Items.AddRange(new object[3] { "Sidereal", "Sun", "Lunar" });
		this.cb_tracking_rate.Location = new System.Drawing.Point(125, 29);
		this.cb_tracking_rate.Name = "cb_tracking_rate";
		this.cb_tracking_rate.Size = new System.Drawing.Size(95, 25);
		this.cb_tracking_rate.TabIndex = 4;
		this.cb_tracking_rate.SelectedIndexChanged += new System.EventHandler(this.cb_tracking_rate_SelectedIndexChanged);
		this.rb_track_off.AutoSize = true;
		this.rb_track_off.Checked = true;
		this.rb_track_off.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.rb_track_off.ForeColor = System.Drawing.Color.FromArgb(237, 116, 11);
		this.rb_track_off.Location = new System.Drawing.Point(11, 44);
		this.rb_track_off.Name = "rb_track_off";
		this.rb_track_off.Size = new System.Drawing.Size(52, 20);
		this.rb_track_off.TabIndex = 2;
		this.rb_track_off.TabStop = true;
		this.rb_track_off.Text = "OFF";
		this.rb_track_off.UseVisualStyleBackColor = true;
		this.rb_track_off.Click += new System.EventHandler(this.rb_track_off_Click);
		this.rb_track_on.AutoSize = true;
		this.rb_track_on.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.rb_track_on.ForeColor = System.Drawing.Color.FromArgb(237, 116, 11);
		this.rb_track_on.Location = new System.Drawing.Point(11, 22);
		this.rb_track_on.Name = "rb_track_on";
		this.rb_track_on.Size = new System.Drawing.Size(45, 20);
		this.rb_track_on.TabIndex = 1;
		this.rb_track_on.Text = "ON";
		this.rb_track_on.UseVisualStyleBackColor = true;
		this.rb_track_on.Click += new System.EventHandler(this.rb_track_on_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		this.BackColor = System.Drawing.Color.Black;
		base.ClientSize = new System.Drawing.Size(747, 491);
		base.Controls.Add(this.groupBox9);
		base.Controls.Add(this.btn_extend);
		base.Controls.Add(this.cbTopMost);
		base.Controls.Add(this.groupBox8);
		base.Controls.Add(this.groupBox3);
		base.Controls.Add(this.groupBox7);
		base.Controls.Add(this.textBox6);
		base.Controls.Add(this.groupBox6);
		base.Controls.Add(this.groupBox5);
		base.Controls.Add(this.pictureBox1);
		base.Controls.Add(this.groupBox4);
		base.Controls.Add(this.groupBox1);
		base.Controls.Add(this.groupBox2);
		this.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "frmMain";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Hubo-i (fixed)";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmMain_FormClosed);
		base.Load += new System.EventHandler(this.frmMain_Load);
		base.Shown += new System.EventHandler(this.frmMain_Shown);
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		this.groupBox3.ResumeLayout(false);
		this.groupBox3.PerformLayout();
		this.groupBox8.ResumeLayout(false);
		this.groupBox8.PerformLayout();
		this.groupBox7.ResumeLayout(false);
		this.groupBox7.PerformLayout();
		this.groupBox6.ResumeLayout(false);
		this.groupBox6.PerformLayout();
		this.groupBox5.ResumeLayout(false);
		this.groupBox5.PerformLayout();
		this.groupBox4.ResumeLayout(false);
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		this.groupBox9.ResumeLayout(false);
		this.groupBox9.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}

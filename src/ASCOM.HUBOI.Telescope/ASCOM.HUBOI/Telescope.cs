using System;
using System.Collections;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ASCOM.Astrometry;
using ASCOM.Astrometry.AstroUtils;
using ASCOM.Astrometry.NOVAS;
using ASCOM.DeviceInterface;
using ASCOM.Utilities;

namespace ASCOM.HUBOI;

[Guid("71dded08-8d4f-47e4-b28a-37f6d5809be9")]
[ProgId("ASCOM.HuboiFix.Telescope")]
[ServedClassName("Hubo-i (fixed)")]
[ClassInterface(ClassInterfaceType.None)]
public class Telescope : ReferenceCountedObjectBase, ITelescopeV3
{
	internal static string driverID = "ASCOM.HuboiFix.Telescope";

	private static string driverDescription = "Hubo-i (fixed)";

	internal static string comPortProfileName = "COM Port";

	internal static string comPortDefault = "COM1";

	internal static string traceStateProfileName = "Trace Level";

	internal static string traceStateDefault = "false";

	internal static string comPort;

	private bool connectedState;

	private Util utilities;

	private AstroUtils astroUtilities;

	private NOVAS31 novas;

	private readonly object novasLock = new object();

	internal static TraceLogger tl;

	public ArrayList SupportedActions
	{
		get
		{
			SharedResources.tl.LogMessage("SupportedActions Get", "Returning empty arraylist");
			return new ArrayList();
		}
	}

	public bool Connected
	{
		get
		{
			return IsConnected;
		}
		set
		{
			SharedResources.tl.LogMessage(" Connected Set", value.ToString());
			if (value == IsConnected)
			{
				return;
			}
			if (value)
			{
				SharedResources.Connected = true;
				connectedState = SharedResources.Connected;
				if (SharedResources.connections == 1)
				{
					Server.s_MainForm.updateStart();
				}
				return;
			}
			connectedState = false;
			SharedResources.Connected = false;
			SharedResources.tl.LogMessage(" Switch Connected Set", "Disconnected, " + SharedResources.connections + " connections left");
			if (SharedResources.connections == 0)
			{
				Server.s_MainForm.UpdateStop();
			}
		}
	}

	public string Description
	{
		get
		{
			SharedResources.tl.LogMessage("Description Get", driverDescription);
			return driverDescription;
		}
	}

	public string DriverInfo
	{
		get
		{
			Version version = Assembly.GetExecutingAssembly().GetName().Version;
			string text = "Hubo-i ASCOM driver " + SharedResources.VersionText + ", a fixed build of the vendor driver. Version: " + string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { version.Major, version.Minor });
			SharedResources.tl.LogMessage("DriverInfo Get", text);
			return text;
		}
	}

	public string DriverVersion
	{
		get
		{
			Version version = Assembly.GetExecutingAssembly().GetName().Version;
			string text = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { version.Major, version.Minor });
			SharedResources.tl.LogMessage("DriverVersion Get", text);
			return text;
		}
	}

	public short InterfaceVersion
	{
		get
		{
			LogMessage("InterfaceVersion Get", "3");
			return Convert.ToInt16("3");
		}
	}

	public string Name
	{
		get
		{
			string text = "Hubo-i (fixed)";
			SharedResources.tl.LogMessage("Name Get", text);
			return text;
		}
	}

	public AlignmentModes AlignmentMode
	{
		get
		{
			SharedResources.tl.LogMessage("AlignmentMode Get", AlignmentModes.algGermanPolar.ToString());
			return AlignmentModes.algGermanPolar;
		}
	}

	public double Altitude
	{
		get
		{
			SharedResources.tl.LogMessage("Altitude", SharedResources.alt.ToString());
			try
			{
				return SharedResources.alt;
			}
			catch
			{
				return 0.0;
			}
		}
	}

	public double ApertureArea
	{
		get
		{
			SharedResources.tl.LogMessage("ApertureArea Get", "Not implemented");
			throw new PropertyNotImplementedException("ApertureArea", accessorSet: false);
		}
	}

	public double ApertureDiameter
	{
		get
		{
			SharedResources.tl.LogMessage("ApertureDiameter Get", "Not implemented");
			throw new PropertyNotImplementedException("ApertureDiameter", accessorSet: false);
		}
	}

	public bool AtHome
	{
		get
		{
			SharedResources.tl.LogMessage("AtHome", "Get - " + SharedResources.bIsAtHome);
			return SharedResources.bIsAtHome;
		}
	}

	public bool AtPark
	{
		get
		{
			SharedResources.tl.LogMessage("AtPark", "Get - " + SharedResources.bIsPark);
			try
			{
				return SharedResources.bIsPark;
			}
			catch
			{
				return false;
			}
		}
	}

	public double Azimuth
	{
		get
		{
			SharedResources.tl.LogMessage("Azimuth Get", SharedResources.az.ToString());
			try
			{
				return SharedResources.az;
			}
			catch
			{
				return 0.0;
			}
		}
	}

	public bool CanFindHome
	{
		get
		{
			SharedResources.tl.LogMessage("CanFindHome", "Get - " + true);
			return true;
		}
	}

	public bool CanPark
	{
		get
		{
			SharedResources.tl.LogMessage("CanPark", "Get - " + true);
			return true;
		}
	}

	public bool CanPulseGuide
	{
		get
		{
			SharedResources.tl.LogMessage("CanPulseGuide", "Get - " + true);
			return true;
		}
	}

	public bool CanSetDeclinationRate
	{
		get
		{
			SharedResources.tl.LogMessage("CanSetDeclinationRate", "Get - " + false);
			return false;
		}
	}

	public bool CanSetGuideRates
	{
		get
		{
			SharedResources.tl.LogMessage("CanSetGuideRates", "Get - " + true);
			return true;
		}
	}

	public bool CanSetPark
	{
		get
		{
			SharedResources.tl.LogMessage("CanSetPark", "Get - " + true);
			return true;
		}
	}

	public bool CanSetPierSide
	{
		get
		{
			SharedResources.tl.LogMessage("CanSetPierSide", "Get - " + true);
			return true;
		}
	}

	public bool CanSetRightAscensionRate
	{
		get
		{
			SharedResources.tl.LogMessage("CanSetRightAscensionRate", "Get - " + false);
			return true;
		}
	}

	public bool CanSetTracking
	{
		get
		{
			SharedResources.tl.LogMessage("CanSetTracking", "Get - " + true);
			return true;
		}
	}

	public bool CanSlew
	{
		get
		{
			SharedResources.tl.LogMessage("CanSlew", "Get - " + true);
			return true;
		}
	}

	public bool CanSlewAltAz
	{
		get
		{
			SharedResources.tl.LogMessage("CanSlewAltAz", "Get - " + true);
			return true;
		}
	}

	public bool CanSlewAltAzAsync
	{
		get
		{
			SharedResources.tl.LogMessage("CanSlewAltAzAsync", "Get - " + true);
			return true;
		}
	}

	public bool CanSlewAsync
	{
		get
		{
			SharedResources.tl.LogMessage("CanSlewAsync", "Get - " + true);
			return true;
		}
	}

	public bool CanSync
	{
		get
		{
			SharedResources.tl.LogMessage("CanSync", "Get - " + true);
			return true;
		}
	}

	public bool CanSyncAltAz
	{
		get
		{
			SharedResources.tl.LogMessage("CanSyncAltAz", "Get - " + false);
			return false;
		}
	}

	public bool CanUnpark
	{
		get
		{
			SharedResources.tl.LogMessage("CanUnpark", "Get - " + true);
			return true;
		}
	}

	public double Declination
	{
		get
		{
			double dec = SharedResources.dec;
			SharedResources.tl.LogMessage("Declination", "Get - " + utilities.DegreesToDMS(dec, ":", ":"));
			return dec;
		}
	}

	public double DeclinationRate
	{
		get
		{
			double result = 0.0;
			SharedResources.tl.LogMessage("DeclinationRate", "Get - " + result);
			return result;
		}
		set
		{
			SharedResources.tl.LogMessage("DeclinationRate Set", "Not implemented");
			throw new PropertyNotImplementedException("DeclinationRate", accessorSet: true);
		}
	}

	public bool DoesRefraction
	{
		get
		{
			SharedResources.tl.LogMessage("DoesRefraction Get", false.ToString());
			return false;
		}
		set
		{
			SharedResources.tl.LogMessage("DoesRefraction Set", "Not implemented");
			throw new PropertyNotImplementedException("DoesRefraction", accessorSet: true);
		}
	}

	public EquatorialCoordinateType EquatorialSystem
	{
		get
		{
			EquatorialCoordinateType result = EquatorialCoordinateType.equTopocentric;
			SharedResources.tl.LogMessage("DeclinationRate", "Get - " + result);
			return result;
		}
	}

	public double FocalLength
	{
		get
		{
			SharedResources.tl.LogMessage("FocalLength Get", "Not implemented");
			throw new PropertyNotImplementedException("FocalLength", accessorSet: false);
		}
	}

	public double GuideRateDeclination
	{
		get
		{
			double guideSpeed = Server.s_MainForm.GetGuideSpeed();
			SharedResources.tl.LogMessage("GuideRateDeclination Get", guideSpeed.ToString());
			return guideSpeed;
		}
		set
		{
			SharedResources.tl.LogMessage("GuideRateDeclination Set", value.ToString());
			Server.s_MainForm.SetGuideRate(value);
		}
	}

	public double GuideRateRightAscension
	{
		get
		{
			double guideSpeed = Server.s_MainForm.GetGuideSpeed();
			SharedResources.tl.LogMessage("GuideRateRightAscension Get", guideSpeed.ToString());
			return guideSpeed;
		}
		set
		{
			SharedResources.tl.LogMessage("GuideRateRightAscension Set", value.ToString());
			Server.s_MainForm.SetGuideRate(value);
		}
	}

	public bool IsPulseGuiding
	{
		get
		{
			SharedResources.tl.LogMessage("IsPulseGuiding Get", SharedResources.bIsPulseGuiding.ToString());
			return SharedResources.bIsPulseGuiding;
		}
	}

	public double RightAscension
	{
		get
		{
			double ra = SharedResources.ra;
			SharedResources.tl.LogMessage("RightAscension", "Get - " + utilities.HoursToHMS(ra));
			return ra;
		}
	}

	public double RightAscensionRate
	{
		get
		{
			double result = 0.0;
			SharedResources.tl.LogMessage("RightAscensionRate", "Get - " + result);
			return result;
		}
		set
		{
			SharedResources.tl.LogMessage("RightAscensionRate Set", "Not implemented");
			throw new PropertyNotImplementedException("RightAscensionRate", accessorSet: true);
		}
	}

	public PierSide SideOfPier
	{
		get
		{
			int sideOfPier = Server.s_MainForm.GetSideOfPier();
			SharedResources.tl.LogMessage("SideOfPier Get", sideOfPier.ToString());
			switch (sideOfPier)
			{
			case 0:
				SharedResources.tl.LogMessage("SideOfPier Get", "East");
				return PierSide.pierEast;
			case 1:
				SharedResources.tl.LogMessage("SideOfPier Get", "West");
				return PierSide.pierWest;
			default:
				SharedResources.tl.LogMessage("SideOfPier Get", "Unknown");
				return PierSide.pierUnknown;
			}
		}
		set
		{
			SharedResources.tl.LogMessage("SideOfPier Set", value.ToString());
			if (value == PierSide.pierEast && SharedResources.nPierSide == 1)
			{
				if (SharedResources.dbRaAxisAngle > -90.0)
				{
					Server.s_MainForm.SetForceFlip(1);
				}
				else
				{
					Server.s_MainForm.SetForceFlip(0);
				}
				TargetRightAscension = RightAscension;
				TargetDeclination = Declination;
				SharedResources.dbTargetRA = TargetRightAscension;
				SharedResources.dbTargetDEC = TargetDeclination;
				Server.s_MainForm.SlewToTargetAsync();
			}
		}
	}

	public double SiderealTime
	{
		get
		{
			double Gst = 0.0;
			lock (novasLock)
			{
				if (novas == null)
				{
					novas = new NOVAS31();
				}
				double num = utilities.DateUTCToJulian(DateTime.UtcNow);
				novas.SiderealTime(num, 0.0, novas.DeltaT(num), GstType.GreenwichApparentSiderealTime, Method.EquinoxBased, Accuracy.Reduced, ref Gst);
			}
			Gst += SiteLongitude / 360.0 * 24.0;
			Gst %= 24.0;
			if (Gst < 0.0)
			{
				Gst = 24.0 + Gst;
			}
			SharedResources.tl.LogMessage("SiderealTime", "Get - " + Gst);
			return Gst;
		}
	}

	public double SiteElevation
	{
		get
		{
			SharedResources.tl.LogMessage("SiteElevation Get", SharedResources.dbSiteElevation.ToString());
			return SharedResources.GetSiteElevation();
		}
		set
		{
			SharedResources.tl.LogMessage("SiteElevation Set", value.ToString());
			SharedResources.SetSiteElevation(value);
		}
	}

	public double SiteLatitude
	{
		get
		{
			double result = Server.s_MainForm.SiteLatitudeGet();
			SharedResources.tl.LogMessage("SiteLatitude Get", result.ToString());
			return result;
		}
		set
		{
			if (value < -90.0 || value > 90.0)
			{
				throw new InvalidValueException();
			}
			SharedResources.tl.LogMessage("SiteLatitude Set", value.ToString());
			Server.s_MainForm.SetSiteLatitude(value);
		}
	}

	public double SiteLongitude
	{
		get
		{
			double result = Server.s_MainForm.SiteLongitudeGet();
			SharedResources.tl.LogMessage("SiteLongitude Get", result.ToString());
			return result;
		}
		set
		{
			if (value < -180.0 || value > 180.0)
			{
				throw new InvalidValueException();
			}
			SharedResources.tl.LogMessage("SiteLongitude Set", value.ToString());
			Server.s_MainForm.SetSiteLongitude(value);
		}
	}

	public short SlewSettleTime
	{
		get
		{
			SharedResources.tl.LogMessage("SlewSettleTime Get", "Not implemented");
			throw new PropertyNotImplementedException("SlewSettleTime", accessorSet: false);
		}
		set
		{
			SharedResources.tl.LogMessage("SlewSettleTime Set", "Not implemented");
			throw new PropertyNotImplementedException("SlewSettleTime", accessorSet: true);
		}
	}

	public bool Slewing
	{
		get
		{
			SharedResources.tl.LogMessage("Slewing Get", SharedResources.bIsSlewing.ToString());
			return SharedResources.bIsSlewing;
		}
	}

	public double TargetDeclination
	{
		get
		{
			if (!SharedResources.bIsTargetDeclinationSet)
			{
				throw new InvalidOperationException();
			}
			SharedResources.tl.LogMessage("TargetDeclination Get", SharedResources.dbTargetDEC.ToString());
			return SharedResources.dbTargetDEC;
		}
		set
		{
			if (value < -90.0 || value > 90.0)
			{
				throw new InvalidValueException();
			}
			SharedResources.tl.LogMessage("TargetDeclination Set", value.ToString());
			SharedResources.dbTargetDEC = value;
			SharedResources.bIsTargetDeclinationSet = true;
		}
	}

	public double TargetRightAscension
	{
		get
		{
			if (!SharedResources.bIsTargetRightAscensionSet)
			{
				throw new InvalidOperationException();
			}
			SharedResources.tl.LogMessage("TargetRightAscension Get", SharedResources.dbTargetRA.ToString());
			return SharedResources.dbTargetRA;
		}
		set
		{
			if (value < 0.0 || value > 24.0)
			{
				throw new InvalidValueException();
			}
			SharedResources.tl.LogMessage("TargetRightAscension Set", value.ToString());
			SharedResources.dbTargetRA = value;
			SharedResources.bIsTargetRightAscensionSet = true;
		}
	}

	public bool Tracking
	{
		get
		{
			bool isTracking = Server.s_MainForm.GetIsTracking();
			SharedResources.tl.LogMessage("Tracking", "Get - " + isTracking);
			return isTracking;
		}
		set
		{
			SharedResources.tl.LogMessage("Tracking Set", value.ToString());
			Server.s_MainForm.SetTracking(value);
		}
	}

	public DriveRates TrackingRate
	{
		get
		{
			SharedResources.tl.LogMessage("TrackingRate Get", SharedResources.nTrackingRate.ToString());
			if (SharedResources.nTrackingRate == 1)
			{
				SharedResources.tl.LogMessage("TrackingRate Get", "DriveRates.driveSidereal");
				return DriveRates.driveSidereal;
			}
			if (SharedResources.nTrackingRate == 2)
			{
				SharedResources.tl.LogMessage("TrackingRate Get", "DriveRates.driveSolar");
				return DriveRates.driveSolar;
			}
			if (SharedResources.nTrackingRate == 3)
			{
				SharedResources.tl.LogMessage("TrackingRate Get", "DriveRates.driveLunar");
				return DriveRates.driveLunar;
			}
			SharedResources.tl.LogMessage("TrackingRate Get", "DriveRates.driveSidereal");
			return DriveRates.driveSidereal;
		}
		set
		{
			SharedResources.tl.LogMessage("TrackingRate Set", value.ToString());
			switch (value)
			{
			case DriveRates.driveSidereal:
				Server.s_MainForm.RainbowWrite(":CtR#");
				break;
			case DriveRates.driveKing:
				throw new PropertyNotImplementedException("TrackingRate", accessorSet: true);
			case DriveRates.driveLunar:
				Server.s_MainForm.RainbowWrite(":CtM#");
				break;
			case DriveRates.driveSolar:
				Server.s_MainForm.RainbowWrite(":CtS#");
				break;
			default:
				throw new InvalidValueException();
			}
		}
	}

	public ITrackingRates TrackingRates
	{
		get
		{
			ITrackingRates trackingRates = new TrackingRates();
			SharedResources.tl.LogMessage("TrackingRates", "Get");
			foreach (DriveRates item in trackingRates)
			{
				SharedResources.tl.LogMessage("TrackingRates", "Get - " + item);
			}
			return trackingRates;
		}
	}

	public DateTime UTCDate
	{
		get
		{
			DateTime utcNow = DateTime.UtcNow;
			SharedResources.tl.LogMessage("UTCDate", "Get - " + string.Format("MM/dd/yy HH:mm:ss", utcNow));
			return utcNow;
		}
		set
		{
			SharedResources.tl.LogMessage("UTCDate Set", "Not implemented");
			throw new PropertyNotImplementedException("UTCDate", accessorSet: true);
		}
	}

	private bool IsConnected => connectedState;

	[DllImport("user32.dll")]
	public static extern bool SetForegroundWindow(IntPtr hWnd);

	public Telescope()
	{
		string text = Marshal.GenerateProgIdForType(GetType());
		tl = new TraceLogger("", "HuboiFix");
		ReadProfile();
		SharedResources.tl.LogMessage("Telescope", "Starting initialisation");
		connectedState = false;
		utilities = new Util();
		astroUtilities = new AstroUtils();
		SharedResources.tl.LogMessage("Telescope", "Completed initialisation");
	}

	public void SetupDialog()
	{
		if (SharedResources.Connected)
		{
			MessageBox.Show("Already connected, just press OK");
			return;
		}
		using SetupDialogForm setupDialogForm = new SetupDialogForm();
		setupDialogForm.WindowState = FormWindowState.Normal;
		setupDialogForm.TopMost = true;
		setupDialogForm.StartPosition = FormStartPosition.CenterScreen;
		setupDialogForm.Size = new Size(284, 235);
		setupDialogForm.Focus();
		SetForegroundWindow(setupDialogForm.Handle);
		DialogResult dialogResult = setupDialogForm.ShowDialog();
		if (dialogResult == DialogResult.OK)
		{
			WriteProfile();
		}
	}

	public string Action(string actionName, string actionParameters)
	{
		LogMessage("", "Action {0}, parameters {1} not implemented", actionName, actionParameters);
		throw new ActionNotImplementedException("Action " + actionName + " is not implemented by this driver");
	}

	public void CommandBlind(string command, bool raw)
	{
		CheckConnected("CommandBlind");
		CommandString(command, raw);
		throw new MethodNotImplementedException("CommandBlind");
	}

	public bool CommandBool(string command, bool raw)
	{
		CheckConnected("CommandBool");
		string text = CommandString(command, raw);
		throw new MethodNotImplementedException("CommandBool");
	}

	public string CommandString(string command, bool raw)
	{
		CheckConnected("CommandString");
		throw new MethodNotImplementedException("CommandString");
	}

	public void Dispose()
	{
		SharedResources.tl.LogMessage("Drive - ", "Dispose()");
		if (connectedState)
		{
			Connected = false;
		}
		if (utilities != null)
		{
			utilities.Dispose();
			utilities = null;
		}
		if (astroUtilities != null)
		{
			astroUtilities.Dispose();
			astroUtilities = null;
		}
		lock (novasLock)
		{
			if (novas != null)
			{
				novas.Dispose();
				novas = null;
			}
		}
	}

	public void AbortSlew()
	{
		SharedResources.tl.LogMessage("AbortSlew", "Server.s_MainForm.AbortSlew()");
		if (SharedResources.bIsPark)
		{
			throw new InvalidOperationException();
		}
		try
		{
			Server.s_MainForm.AbortSlew();
		}
		catch
		{
		}
	}

	public IAxisRates AxisRates(TelescopeAxes Axis)
	{
		SharedResources.tl.LogMessage("AxisRates", "Get - " + Axis);
		return new AxisRates(Axis);
	}

	public bool CanMoveAxis(TelescopeAxes Axis)
	{
		SharedResources.tl.LogMessage("CanMoveAxis", "Get - " + Axis);
		return Axis switch
		{
			TelescopeAxes.axisPrimary => true, 
			TelescopeAxes.axisSecondary => true, 
			TelescopeAxes.axisTertiary => false, 
			_ => throw new InvalidValueException("CanMoveAxis", Axis.ToString(), "0 to 2"), 
		};
	}

	public PierSide DestinationSideOfPier(double RightAscension, double Declination)
	{
		SharedResources.tl.LogMessage("DestinationSideOfPier", "MethodNotImplementedException");
		throw new MethodNotImplementedException("DestinationSideOfPier");
	}

	public void FindHome()
	{
		SharedResources.tl.LogMessage("FindHome", "");
		if (SharedResources.bIsPark)
		{
			throw new InvalidOperationException();
		}
		Server.s_MainForm.FindHome();
		while (SharedResources.bIsSlewing)
		{
			System.Threading.Thread.Sleep(20);
		}
	}

	public void MoveAxis(TelescopeAxes Axis, double Rate)
	{
		SharedResources.tl.LogMessage("MoveAxis", Axis.ToString());
		SharedResources.tl.LogMessage("MoveAxis", Rate.ToString());
		double num = Convert.ToDouble(SharedResources.nSlewSpeed3) * 15.0 / 3600.0;
		double num2 = Convert.ToDouble(SharedResources.nSlewSpeed1) * 15.0 / 3600.0;
		if (SharedResources.bIsPark)
		{
			throw new InvalidOperationException();
		}
		if (Math.Abs(Rate) > num)
		{
			SharedResources.tl.LogMessage("MoveAxis", "Rate is too high");
			SharedResources.tl.LogMessage("MoveAxis", "Speed3=" + SharedResources.nSlewSpeed3);
			SharedResources.tl.LogMessage("MoveAxis", "Max=" + num);
			throw new InvalidValueException();
		}
		if (Math.Abs(Rate) != 0.0 && Math.Abs(Rate) < num2)
		{
			SharedResources.tl.LogMessage("MoveAxis", "Rate is too low");
			SharedResources.tl.LogMessage("MoveAxis", "Speed1=" + SharedResources.nSlewSpeed1);
			SharedResources.tl.LogMessage("MoveAxis", "Min=" + num2);
			throw new InvalidValueException();
		}
		if (Rate == 0.0)
		{
			Server.s_MainForm.RainbowWrite(":Q#");
			SharedResources.bIsSlewing = false;
			return;
		}
		if (Math.Abs(Rate) == SharedResources.dbSlewSpeed1Deg)
		{
			Server.s_MainForm.RainbowWrite(":RC#");
		}
		else if (Math.Abs(Rate) == SharedResources.dbSlewSpeed2Deg)
		{
			Server.s_MainForm.RainbowWrite(":RM#");
		}
		else if (Math.Abs(Rate) == SharedResources.dbSlewSpeed3Deg)
		{
			Server.s_MainForm.RainbowWrite(":RS#");
		}
		else if (Math.Abs(Rate) >= 8.3333)
		{
			Server.s_MainForm.RainbowWrite(":Cu3=2000#");
			Server.s_MainForm.RainbowWrite(":RS#");
		}
		else if (Math.Abs(Rate) >= 2.5)
		{
			int num3 = (int)(Math.Abs(Rate) * 3600.0 / 15.0);
			Server.s_MainForm.RainbowWrite(":Cu3=" + num3.ToString("0000") + "#");
			Server.s_MainForm.RainbowWrite(":RS#");
		}
		else if (Math.Abs(Rate) >= 0.8333)
		{
			int num4 = (int)(Math.Abs(Rate) * 3600.0 / 15.0);
			Server.s_MainForm.RainbowWrite(":Cu2=" + num4.ToString("0000") + "#");
			Server.s_MainForm.RainbowWrite(":RM#");
		}
		else if (Math.Abs(Rate) >= 0.0041667)
		{
			int num5 = (int)(Math.Abs(Rate) * 3600.0 / 15.0);
			Server.s_MainForm.RainbowWrite(":Cu1=" + num5.ToString("0000") + "#");
			Server.s_MainForm.RainbowWrite(":RC#");
		}
		else
		{
			double num6 = Math.Abs(Rate) * 3600.0 / 15.0;
			Server.s_MainForm.RainbowWrite(":Cu0=" + num6.ToString("0.0") + "#");
			Server.s_MainForm.RainbowWrite(":RG#");
		}
		switch (Axis)
		{
		case TelescopeAxes.axisPrimary:
			if (Rate > 0.0)
			{
				Server.s_MainForm.RainbowWrite(":Me#");
			}
			else
			{
				Server.s_MainForm.RainbowWrite(":Mw#");
			}
			break;
		case TelescopeAxes.axisSecondary:
			if (Rate > 0.0)
			{
				Server.s_MainForm.RainbowWrite(":Ms#");
			}
			else
			{
				Server.s_MainForm.RainbowWrite(":Mn#");
			}
			break;
		default:
			throw new InvalidValueException();
		}
		SharedResources.bIsPark = false;
		SharedResources.bIsSlewing = true;
	}

	public void Park()
	{
		SharedResources.tl.LogMessage("Park", "Server.s_MainForm.Park()");
		Server.s_MainForm.Park();
	}

	public void PulseGuide(GuideDirections Direction, int Duration)
	{
		SharedResources.tl.LogMessage("PulseGuide", "Server.s_MainForm.PulseGuide()");
		if (SharedResources.bIsPark || SharedResources.bIsSlewing)
		{
			throw new InvalidOperationException();
		}
		Server.s_MainForm.PulseGuide((int)Direction, Duration);
	}

	public void SetPark()
	{
		SharedResources.tl.LogMessage("SetPark", "Server.s_MainForm.SetPark()");
		Server.s_MainForm.SetPark();
	}

	public void SlewToAltAz(double Azimuth, double Altitude)
	{
		SharedResources.tl.LogMessage("SlewToAltAz", "Server.s_MainForm.SlewToAltAzAsync()");
		if (SharedResources.bIsPark || SharedResources.bIsPulseGuiding)
		{
			throw new InvalidOperationException();
		}
		if (Azimuth < 0.0 || Azimuth > 360.0)
		{
			throw new InvalidValueException();
		}
		if (Altitude < 0.0 || Altitude > 90.0)
		{
			throw new InvalidValueException();
		}
		Server.s_MainForm.SlewToAltAzAsync(Azimuth, Altitude);
		while (SharedResources.bIsSlewing)
		{
			System.Threading.Thread.Sleep(20);
		}
	}

	public void SlewToAltAzAsync(double Azimuth, double Altitude)
	{
		SharedResources.tl.LogMessage("SlewToAltAzAsync", "Server.s_MainForm.SlewToAltAzAsync()");
		if (SharedResources.bIsPark || SharedResources.bIsPulseGuiding)
		{
			throw new InvalidOperationException();
		}
		if (Azimuth < 0.0 || Azimuth > 360.0)
		{
			throw new InvalidValueException();
		}
		if (Altitude < 0.0 || Altitude > 90.0)
		{
			throw new InvalidValueException();
		}
		Server.s_MainForm.SlewToAltAzAsync(Azimuth, Altitude);
	}

	public void SlewToCoordinates(double RightAscension, double Declination)
	{
		SharedResources.tl.LogMessage("SlewToCoordinates", "Server.s_MainForm.SlewToTargetAsync()");
		if (SharedResources.bIsPark || SharedResources.bIsPulseGuiding)
		{
			throw new InvalidOperationException();
		}
		if (RightAscension < 0.0 || RightAscension > 24.0)
		{
			throw new InvalidValueException();
		}
		if (Declination < -90.0 || Declination > 90.0)
		{
			throw new InvalidValueException();
		}
		TargetRightAscension = RightAscension;
		TargetDeclination = Declination;
		Server.s_MainForm.DeterminePierFlip();
		Server.s_MainForm.SlewToTargetAsync();
		while (SharedResources.bIsSlewing)
		{
			System.Threading.Thread.Sleep(20);
		}
	}

	public void SlewToCoordinatesAsync(double RightAscension, double Declination)
	{
		SharedResources.tl.LogMessage("SlewToCoordinatesAsync", "Server.s_MainForm.SlewToTargetAsync()");
		if (SharedResources.bIsPark || SharedResources.bIsPulseGuiding)
		{
			throw new InvalidOperationException();
		}
		if (RightAscension < 0.0 || RightAscension > 24.0)
		{
			throw new InvalidValueException();
		}
		if (Declination < -90.0 || Declination > 90.0)
		{
			throw new InvalidValueException();
		}
		TargetRightAscension = RightAscension;
		TargetDeclination = Declination;
		SharedResources.dbTargetRA = TargetRightAscension;
		SharedResources.dbTargetDEC = TargetDeclination;
		Server.s_MainForm.DeterminePierFlip();
		Server.s_MainForm.SlewToTargetAsync();
	}

	public void SlewToTarget()
	{
		SharedResources.tl.LogMessage("SlewToTarget", "Server.s_MainForm.SlewToTargetAsync()");
		if (SharedResources.bIsPark || SharedResources.bIsPulseGuiding)
		{
			throw new InvalidOperationException();
		}
		if (TargetRightAscension < 0.0 || TargetRightAscension > 24.0)
		{
			throw new InvalidValueException();
		}
		if (TargetDeclination < -90.0 || TargetDeclination > 90.0)
		{
			throw new InvalidValueException();
		}
		Server.s_MainForm.DeterminePierFlip();
		Server.s_MainForm.SlewToTargetAsync();
		while (SharedResources.bIsSlewing)
		{
			System.Threading.Thread.Sleep(20);
		}
	}

	public void SlewToTargetAsync()
	{
		SharedResources.tl.LogMessage("SlewToTargetAsync", "Server.s_MainForm.SlewToTargetAsync()");
		if (SharedResources.bIsPark || SharedResources.bIsPulseGuiding)
		{
			throw new InvalidOperationException();
		}
		if (TargetRightAscension < 0.0 || TargetRightAscension > 24.0)
		{
			throw new InvalidValueException();
		}
		if (TargetDeclination < -90.0 || TargetDeclination > 90.0)
		{
			throw new InvalidValueException();
		}
		Server.s_MainForm.DeterminePierFlip();
		Server.s_MainForm.SlewToTargetAsync();
	}

	public void SyncToAltAz(double Azimuth, double Altitude)
	{
		SharedResources.tl.LogMessage("SyncToAltAz", "Not implemented");
		throw new MethodNotImplementedException("SyncToAltAz");
	}

	public void SyncToCoordinates(double RightAscension, double Declination)
	{
		SharedResources.tl.LogMessage("SyncToCoordinates", "Server.s_MainForm.SyncToTarget()");
		if (SharedResources.bIsPark)
		{
			throw new InvalidOperationException();
		}
		if (RightAscension < 0.0 || RightAscension > 24.0)
		{
			throw new InvalidValueException();
		}
		if (Declination < -90.0 || Declination > 90.0)
		{
			throw new InvalidValueException();
		}
		TargetRightAscension = RightAscension;
		TargetDeclination = Declination;
		Server.s_MainForm.SyncToTarget();
	}

	public void SyncToTarget()
	{
		SharedResources.tl.LogMessage("SyncToTarget", "Server.s_MainForm.SyncToTarget()");
		if (SharedResources.bIsPark)
		{
			throw new InvalidOperationException();
		}
		if (TargetRightAscension < 0.0 || TargetRightAscension > 24.0)
		{
			throw new InvalidValueException();
		}
		if (TargetDeclination < -90.0 || TargetDeclination > 90.0)
		{
			throw new InvalidValueException();
		}
		Server.s_MainForm.SyncToTarget();
	}

	public void Unpark()
	{
		SharedResources.tl.LogMessage("Unpark", "Server.s_MainForm.unpark()");
		Server.s_MainForm.Unpark();
	}

	private void CheckConnected(string message)
	{
		if (!IsConnected)
		{
			throw new NotConnectedException(message);
		}
	}

	internal void ReadProfile()
	{
		try
		{
			using Profile profile = new Profile();
			profile.DeviceType = "Telescope";
			tl.Enabled = Convert.ToBoolean(profile.GetValue(driverID, traceStateProfileName, string.Empty, traceStateDefault));
			comPort = profile.GetValue(driverID, comPortProfileName, string.Empty, comPortDefault);
		}
		catch (Exception)
		{
			tl.Enabled = false;
			comPort = SharedResources.GetComPort();
		}
	}

	internal void WriteProfile()
	{
		using Profile profile = new Profile();
		profile.DeviceType = "Telescope";
		profile.WriteValue(driverID, traceStateProfileName, tl.Enabled.ToString());
		profile.WriteValue(driverID, comPortProfileName, comPort.ToString());
	}

	internal static void LogMessage(string identifier, string message, params object[] args)
	{
		string message2 = string.Format(message, args);
		SharedResources.tl.LogMessage(identifier, message2);
	}
}

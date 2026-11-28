using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace ASCOM.HUBOI.Properties;

[CompilerGenerated]
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "15.9.0.0")]
internal sealed class Settings : ApplicationSettingsBase
{
	private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());

	public static Settings Default => defaultInstance;

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("RST-135")]
	public string MountType
	{
		get
		{
			return (string)this["MountType"];
		}
		set
		{
			this["MountType"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Parking 1")]
	public string Park1_name
	{
		get
		{
			return (string)this["Park1_name"];
		}
		set
		{
			this["Park1_name"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Parking 2")]
	public string Park2_name
	{
		get
		{
			return (string)this["Park2_name"];
		}
		set
		{
			this["Park2_name"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Parking 3")]
	public string Park3_name
	{
		get
		{
			return (string)this["Park3_name"];
		}
		set
		{
			this["Park3_name"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("+00\u02da 00' 00.0\"")]
	public string Park3_Alt
	{
		get
		{
			return (string)this["Park3_Alt"];
		}
		set
		{
			this["Park3_Alt"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("090\u02da 00' 00.0\"")]
	public string Park3_Azi
	{
		get
		{
			return (string)this["Park3_Azi"];
		}
		set
		{
			this["Park3_Azi"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("COM1")]
	public string CommPort
	{
		get
		{
			return (string)this["CommPort"];
		}
		set
		{
			this["CommPort"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("0")]
	public int WiFi
	{
		get
		{
			return (int)this["WiFi"];
		}
		set
		{
			this["WiFi"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("+00\u02da 00' 00.0\"")]
	public string Park1_Alt
	{
		get
		{
			return (string)this["Park1_Alt"];
		}
		set
		{
			this["Park1_Alt"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("270\u02da 00' 00.0\"")]
	public string Park1_Azi
	{
		get
		{
			return (string)this["Park1_Azi"];
		}
		set
		{
			this["Park1_Azi"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("+00\u02da 00' 00.0\"")]
	public string Park2_Alt
	{
		get
		{
			return (string)this["Park2_Alt"];
		}
		set
		{
			this["Park2_Alt"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("180\u02da 00' 00.0\"")]
	public string Park2_Azi
	{
		get
		{
			return (string)this["Park2_Azi"];
		}
		set
		{
			this["Park2_Azi"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("0")]
	public int Default_Parking
	{
		get
		{
			return (int)this["Default_Parking"];
		}
		set
		{
			this["Default_Parking"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("0")]
	public double Site_Elevation
	{
		get
		{
			return (double)this["Site_Elevation"];
		}
		set
		{
			this["Site_Elevation"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool Trace
	{
		get
		{
			return (bool)this["Trace"];
		}
		set
		{
			this["Trace"] = value;
		}
	}

	private void SettingChangingEventHandler(object sender, SettingChangingEventArgs e)
	{
	}

	private void SettingsSavingEventHandler(object sender, CancelEventArgs e)
	{
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using MakuTweakerNew.Properties;
using MicaWPF.Controls;
using Microsoft.Win32;
using ModernWpf.Controls;

namespace MakuTweakerNew;

public class QuickSet : System.Windows.Controls.Page, IComponentConnector
{
	private MainWindow mw = (MainWindow)Application.Current.MainWindow;

	internal TextBlock label;

	internal TextBlock info;

	internal ModernWpf.Controls.ToggleSwitch t1;

	internal ModernWpf.Controls.ToggleSwitch t2;

	internal ModernWpf.Controls.ToggleSwitch t3;

	internal ModernWpf.Controls.ToggleSwitch t4;

	internal ModernWpf.Controls.ToggleSwitch t5;

	internal ModernWpf.Controls.ToggleSwitch t6;

	internal ModernWpf.Controls.ToggleSwitch t7;

	internal ModernWpf.Controls.ToggleSwitch t8;

	internal ModernWpf.Controls.ToggleSwitch t9;

	internal ModernWpf.Controls.ToggleSwitch t10;

	internal ModernWpf.Controls.ToggleSwitch t12;

	internal ModernWpf.Controls.ToggleSwitch t13;

	internal ModernWpf.Controls.ToggleSwitch t14;

	internal ModernWpf.Controls.ToggleSwitch t15;

	internal ModernWpf.Controls.ToggleSwitch t16;

	internal ModernWpf.Controls.ToggleSwitch t17;

	internal ModernWpf.Controls.ToggleSwitch t19;

	internal MicaWPF.Controls.Button start;

	private bool _contentLoaded;

	public QuickSet()
	{
		InitializeComponent();
		LoadLang();
	}

	private void start_Click(object sender, RoutedEventArgs e)
	{
		if (t1.IsOn)
		{
			Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced").SetValue("Hidden", 1);
		}
		if (t2.IsOn)
		{
			Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced").SetValue("HideFileExt", 0);
		}
		if (t3.IsOn)
		{
			Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced").SetValue("LaunchTo", 1);
		}
		if (t4.IsOn)
		{
			try
			{
				Registry.LocalMachine.DeleteSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Desktop\\NameSpace\\DelegateFolders\\{F5FB2C77-0E2F-4A16-A381-3E560C68BC83}");
				Registry.LocalMachine.DeleteSubKey("SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Desktop\\NameSpace\\DelegateFolders\\{F5FB2C77-0E2F-4A16-A381-3E560C68BC83}");
			}
			catch
			{
			}
		}
		if (t5.IsOn)
		{
			Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\HideDesktopIcons\\NewStartPanel").SetValue("{20D04FE0-3AEA-1069-A2D8-08002B30309D}", 0);
		}
		if (t6.IsOn)
		{
			try
			{
				Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\HideDesktopIcons\\NewStartPanel").SetValue("{20D04FE0-3AEA-1069-A2D8-08002B30309D}", 0);
				Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\NamingTemplates").SetValue("ShortcutNameTemplate", "%s.lnk");
			}
			catch
			{
			}
		}
		if (t7.IsOn)
		{
			try
			{
				Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced").SetValue("ShowTaskViewButton", 0);
				Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced").SetValue("TaskbarDa", 0);
				Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced").SetValue("TaskbarMn", 0);
			}
			catch
			{
			}
		}
		if (t8.IsOn)
		{
			Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\SearchSettings").SetValue("IsDynamicSearchBoxEnabled", 0);
		}
		if (t9.IsOn)
		{
			Registry.CurrentUser.CreateSubKey("Software\\Policies\\Microsoft\\Windows\\Explorer").SetValue("DisableSearchBoxSuggestions", 1);
		}
		if (t10.IsOn)
		{
			Process.Start("cmd.exe", "/c \"reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v ActiveHoursStart /t REG_DWORD /d 9 /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v ActiveHoursEnd /t REG_DWORD /d 2 /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseFeatureUpdatesStartTime /t REG_SZ /d \"2015-01-01T00:00:00Z\" /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseQualityUpdatesStartTime /t REG_SZ /d \"2015-01-01T00:00:00Z\" /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseUpdatesExpiryTime /t REG_SZ /d \"2077-01-01T00:00:00Z\" /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseFeatureUpdatesEndTime /t REG_SZ /d \"2077-01-01T00:00:00Z\" /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseQualityUpdatesEndTime /t REG_SZ /d \"2077-01-01T00:00:00Z\" /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseUpdatesStartTime /t REG_SZ /d \"2015-01-01T00:00:00Z\" /f\"");
		}
		if (t12.IsOn)
		{
			Registry.CurrentUser.CreateSubKey("Control Panel\\Accessibility\\StickyKeys").SetValue("Flags", "506");
			Registry.CurrentUser.CreateSubKey("Control Panel\\Accessibility\\Keyboard Response").SetValue("Flags", "122");
			Registry.CurrentUser.CreateSubKey("Control Panel\\Accessibility\\ToggleKeys").SetValue("Flags", "58");
		}
		if (t13.IsOn)
		{
			Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Clipboard").SetValue("EnableClipboardHistory", 1);
		}
		if (t14.IsOn)
		{
			Registry.CurrentUser.CreateSubKey("Control Panel\\Desktop").SetValue("MenuShowDelay", "50");
		}
		if (t15.IsOn)
		{
			Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager").SetValue("AutoChkTimeout", 60);
		}
		if (t16.IsOn)
		{
			Process.Start("powershell.exe", "-Command \"& dism /online /Enable-Feature /FeatureName:DirectPlay /All\"");
		}
		if (t17.IsOn)
		{
			Process.Start("powershell.exe", "-Command \"& Add-WindowsCapability -Online -Name NetFx3~~~~\"");
		}
		if (t19.IsOn)
		{
			Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\BitLocker").SetValue("PreventDeviceEncryption", 1, RegistryValueKind.DWord);
		}
		mw.RebootNotify(3);
	}

	private void LoadLang()
	{
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "base");
		Dictionary<string, Dictionary<string, string>> dictionary2 = MainWindow.Localization.LoadLocalization(language, "quick");
		label.Text = dictionary2["main"]["label"];
		info.Text = dictionary2["main"]["info"];
		start.Content = dictionary2["main"]["b"];
		t1.Header = dictionary2["main"]["t1"];
		t2.Header = dictionary2["main"]["t2"];
		t3.Header = dictionary2["main"]["t3"];
		t4.Header = dictionary2["main"]["t4"];
		t5.Header = dictionary2["main"]["t5"];
		t6.Header = dictionary2["main"]["t6"];
		t7.Header = dictionary2["main"]["t8"];
		t8.Header = dictionary2["main"]["t9"];
		t9.Header = dictionary2["main"]["t10"];
		t10.Header = dictionary2["main"]["t11"];
		t12.Header = dictionary2["main"]["t13"];
		t13.Header = dictionary2["main"]["t14"];
		t14.Header = dictionary2["main"]["t15"];
		t15.Header = dictionary2["main"]["t16"];
		t16.Header = dictionary2["main"]["t17"];
		t17.Header = dictionary2["main"]["t18"];
		t19.Header = dictionary2["main"]["t20"];
		t1.OnContent = dictionary["def"]["on"];
		t2.OnContent = dictionary["def"]["on"];
		t3.OnContent = dictionary["def"]["on"];
		t4.OnContent = dictionary["def"]["on"];
		t5.OnContent = dictionary["def"]["on"];
		t6.OnContent = dictionary["def"]["on"];
		t7.OnContent = dictionary["def"]["on"];
		t8.OnContent = dictionary["def"]["on"];
		t9.OnContent = dictionary["def"]["on"];
		t10.OnContent = dictionary["def"]["on"];
		t12.OnContent = dictionary["def"]["on"];
		t13.OnContent = dictionary["def"]["on"];
		t14.OnContent = dictionary["def"]["on"];
		t15.OnContent = dictionary["def"]["on"];
		t16.OnContent = dictionary["def"]["on"];
		t17.OnContent = dictionary["def"]["on"];
		t19.OnContent = dictionary["def"]["on"];
		t1.OffContent = dictionary["def"]["off"];
		t2.OffContent = dictionary["def"]["off"];
		t3.OffContent = dictionary["def"]["off"];
		t4.OffContent = dictionary["def"]["off"];
		t5.OffContent = dictionary["def"]["off"];
		t6.OffContent = dictionary["def"]["off"];
		t7.OffContent = dictionary["def"]["off"];
		t8.OffContent = dictionary["def"]["off"];
		t9.OffContent = dictionary["def"]["off"];
		t10.OffContent = dictionary["def"]["off"];
		t12.OffContent = dictionary["def"]["off"];
		t13.OffContent = dictionary["def"]["off"];
		t14.OffContent = dictionary["def"]["off"];
		t15.OffContent = dictionary["def"]["off"];
		t16.OffContent = dictionary["def"]["off"];
		t17.OffContent = dictionary["def"]["off"];
		t19.OffContent = dictionary["def"]["off"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.9.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MakuTweaker;V5.0.23;component/quickset.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.9.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
			label = (TextBlock)target;
			break;
		case 2:
			info = (TextBlock)target;
			break;
		case 3:
			t1 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 4:
			t2 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 5:
			t3 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 6:
			t4 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 7:
			t5 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 8:
			t6 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 9:
			t7 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 10:
			t8 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 11:
			t9 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 12:
			t10 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 13:
			t12 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 14:
			t13 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 15:
			t14 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 16:
			t15 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 17:
			t16 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 18:
			t17 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 19:
			t19 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 20:
			start = (MicaWPF.Controls.Button)target;
			start.Click += start_Click;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}

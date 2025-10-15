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

public class WindowsUpdate : System.Windows.Controls.Page, IComponentConnector
{
	private bool isLoaded = false;

	private MainWindow mw = (MainWindow)Application.Current.MainWindow;

	internal TextBlock lab;

	internal TextBlock pausel;

	internal MicaWPF.Controls.Button pause;

	internal TextBlock l7;

	internal MicaWPF.Controls.Button wupd;

	internal TextBlock blockL;

	internal ComboBox wu4;

	internal ComboBoxItem u1607;

	internal ComboBoxItem u1709;

	internal ComboBoxItem u1809;

	internal ComboBoxItem u1909;

	internal ComboBoxItem u2004;

	internal ComboBoxItem u20H2;

	internal ComboBoxItem u21H2;

	internal ComboBoxItem u22H2;

	internal ComboBoxItem u23H2;

	internal ComboBoxItem u24H2;

	internal ComboBoxItem u25H2;

	internal MicaWPF.Controls.Button block;

	internal ModernWpf.Controls.ToggleSwitch wu1;

	internal ModernWpf.Controls.ToggleSwitch wu2;

	internal ModernWpf.Controls.ToggleSwitch wu6;

	private bool _contentLoaded;

	public WindowsUpdate()
	{
		InitializeComponent();
		checkReg();
		if (Settings.Default.wu4 == 2312)
		{
			switch (checkWinVer())
			{
			case 14393:
				Settings.Default.wu4 = 0;
				break;
			case 16299:
				Settings.Default.wu4 = 1;
				break;
			case 17763:
				Settings.Default.wu4 = 2;
				break;
			case 18363:
				Settings.Default.wu4 = 3;
				break;
			case 19041:
				Settings.Default.wu4 = 4;
				break;
			case 19042:
				Settings.Default.wu4 = 5;
				break;
			case 19044:
				Settings.Default.wu4 = 6;
				break;
			case 19045:
				Settings.Default.wu4 = 7;
				break;
			case 22000:
				Settings.Default.wu4 = 6;
				break;
			case 22621:
				Settings.Default.wu4 = 7;
				break;
			case 22631:
				Settings.Default.wu4 = 8;
				break;
			case 26100:
				Settings.Default.wu4 = 9;
				break;
			case 26200:
				Settings.Default.wu4 = 10;
				break;
			}
		}
		int arg = checkWinVer();
		(Func<int, bool>, UIElement)[] array = new(Func<int, bool>, UIElement)[10]
		{
			((int b) => b > 14393, u1607),
			((int b) => b > 16299, u1709),
			((int b) => b > 17763, u1809),
			((int b) => b > 18363, u1909),
			((int b) => b > 19041, u2004),
			((int b) => b > 19042, u20H2),
			((int b) => (b > 19044 && b < 22000) || b > 22000, u21H2),
			((int b) => (b > 19045 && b < 22621) || b > 22621, u22H2),
			((int b) => b > 22631, u23H2),
			((int b) => b > 26100, u24H2)
		};
		(Func<int, bool>, UIElement)[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			var (func, uIElement) = array2[num];
			if (func(arg))
			{
				uIElement.Visibility = Visibility.Collapsed;
				uIElement.IsEnabled = false;
			}
		}
		pause.IsEnabled = !Settings.Default.b9;
		wu4.SelectedIndex = Settings.Default.wu4;
		wu6.IsOn = Settings.Default.wu6;
		LoadLang("ilovemakutweaker");
		wupd.IsEnabled = !Settings.Default.b7;
		isLoaded = true;
	}

	private void ToggleSwitch_Toggled(object sender, RoutedEventArgs e)
	{
		if (!isLoaded)
		{
			return;
		}
		Settings.Default.wu1 = wu1.IsOn;
		if (wu1.IsOn)
		{
			try
			{
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU").SetValue("NoAutoUpdate", 1);
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("DoNotConnectToWindowsUpdateInternetLocations", 1);
				return;
			}
			catch
			{
				return;
			}
		}
		try
		{
			Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU").SetValue("NoAutoUpdate", 0);
			Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("DoNotConnectToWindowsUpdateInternetLocations", 0);
		}
		catch
		{
		}
	}

	private void ToggleSwitch_Toggled_1(object sender, RoutedEventArgs e)
	{
		if (!isLoaded)
		{
			return;
		}
		Settings.Default.wu2 = wu2.IsOn;
		if (wu2.IsOn)
		{
			try
			{
				Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\HideDesktopIcons\\NewStartPanel").SetValue("{20D04FE0-3AEA-1069-A2D8-08002B30309D}", 0);
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("ExcludeWUDriversInQualityUpdate", 1);
				return;
			}
			catch
			{
				return;
			}
		}
		try
		{
			Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("ExcludeWUDriversInQualityUpdate", 0);
		}
		catch
		{
		}
	}

	private void wu4_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
	}

	private int checkWinVer()
	{
		string name = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion";
		string name2 = "CurrentBuild";
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name))
		{
			if (registryKey != null)
			{
				object value = registryKey.GetValue(name2);
				if (value != null && int.TryParse(value.ToString(), out var result))
				{
					return result;
				}
			}
		}
		return 19045;
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		Settings.Default.wu4 = wu4.SelectedIndex;
		switch (wu4.SelectedIndex)
		{
		case 0:
			Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("TargetReleaseVersionInfo", "1607");
			break;
		case 1:
			Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("TargetReleaseVersionInfo", "1709");
			break;
		case 2:
			Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("TargetReleaseVersionInfo", "1809");
			break;
		case 3:
			Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("TargetReleaseVersionInfo", "1909");
			break;
		case 4:
			Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("TargetReleaseVersionInfo", "2004");
			break;
		case 5:
			Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("TargetReleaseVersionInfo", "20H2");
			break;
		case 6:
			Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("TargetReleaseVersionInfo", "21H2");
			break;
		case 7:
			Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("TargetReleaseVersionInfo", "22H2");
			break;
		case 8:
			Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("TargetReleaseVersionInfo", "23H2");
			break;
		case 9:
			Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("TargetReleaseVersionInfo", "24H2");
			break;
		case 10:
			Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("TargetReleaseVersionInfo", "25H2");
			break;
		}
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "wu");
		mw.ChSt(dictionary["status"]["wu4"]);
	}

	private void pause_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			Process.Start("cmd.exe", "/c \"reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v ActiveHoursStart /t REG_DWORD /d 9 /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v ActiveHoursEnd /t REG_DWORD /d 2 /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseFeatureUpdatesStartTime /t REG_SZ /d \"2015-01-01T00:00:00Z\" /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseQualityUpdatesStartTime /t REG_SZ /d \"2015-01-01T00:00:00Z\" /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseUpdatesExpiryTime /t REG_SZ /d \"2077-01-01T00:00:00Z\" /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseFeatureUpdatesEndTime /t REG_SZ /d \"2077-01-01T00:00:00Z\" /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseQualityUpdatesEndTime /t REG_SZ /d \"2077-01-01T00:00:00Z\" /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseUpdatesStartTime /t REG_SZ /d \"2015-01-01T00:00:00Z\" /f\"");
			string language = Settings.Default.lang ?? "en";
			Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "wu");
			pause.IsEnabled = false;
			Settings.Default.b9 = !pause.IsEnabled;
			mw.ChSt(dictionary["status"]["wu5"]);
		}
		catch
		{
		}
	}

	private void wu6_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			Settings.Default.wu6 = wu6.IsOn;
			if (wu6.IsOn)
			{
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\ReserveManager").SetValue("ShippedWithReserves", 0);
			}
			else
			{
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\ReserveManager").SetValue("ShippedWithReserves", 1);
			}
		}
	}

	private void LoadLang(string lang)
	{
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "base");
		Dictionary<string, Dictionary<string, string>> dictionary2 = MainWindow.Localization.LoadLocalization(language, "wu");
		Dictionary<string, Dictionary<string, string>> dictionary3 = MainWindow.Localization.LoadLocalization(language, "sr");
		wu1.Header = dictionary2["main"]["wu1"];
		wu2.Header = dictionary2["main"]["wu3"];
		wu6.Header = dictionary2["main"]["wu6"];
		pausel.Text = dictionary2["main"]["wu5"];
		blockL.Text = dictionary2["main"]["wu2"];
		l7.Text = dictionary3["main"]["sr7l"];
		pause.Content = dictionary2["main"]["wu5b"];
		block.Content = dictionary2["main"]["wu6b"];
		wupd.Content = dictionary3["main"]["b4"];
		wu1.OffContent = dictionary["def"]["off"];
		wu2.OffContent = dictionary["def"]["off"];
		wu6.OffContent = dictionary["def"]["off"];
		wu1.OnContent = dictionary["def"]["on"];
		wu2.OnContent = dictionary["def"]["on"];
		wu6.OnContent = dictionary["def"]["on"];
	}

	private void checkReg()
	{
		wu1.IsOn = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU", writable: true)?.GetValue("NoAutoUpdate")?.Equals(1) == true;
		wu2.IsOn = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate", writable: true)?.GetValue("ExcludeWUDriversInQualityUpdate")?.Equals(1) == true;
		wu6.IsOn = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\ReserveManage", writable: true)?.GetValue("ShippedWithReserves")?.Equals(0) == true;
	}

	private void wupd_Click(object sender, RoutedEventArgs e)
	{
		Process.Start("cmd.exe", "/k del /f /s /q %windir%\\SoftwareDistribution\\Download\\*");
		wupd.IsEnabled = false;
		Settings.Default.b7 = !wupd.IsEnabled;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.9.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MakuTweaker;V5.0.23;component/windowsupdate.xaml", UriKind.Relative);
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
			lab = (TextBlock)target;
			break;
		case 2:
			pausel = (TextBlock)target;
			break;
		case 3:
			pause = (MicaWPF.Controls.Button)target;
			pause.Click += pause_Click;
			break;
		case 4:
			l7 = (TextBlock)target;
			break;
		case 5:
			wupd = (MicaWPF.Controls.Button)target;
			wupd.Click += wupd_Click;
			break;
		case 6:
			blockL = (TextBlock)target;
			break;
		case 7:
			wu4 = (ComboBox)target;
			wu4.SelectionChanged += wu4_SelectionChanged;
			break;
		case 8:
			u1607 = (ComboBoxItem)target;
			break;
		case 9:
			u1709 = (ComboBoxItem)target;
			break;
		case 10:
			u1809 = (ComboBoxItem)target;
			break;
		case 11:
			u1909 = (ComboBoxItem)target;
			break;
		case 12:
			u2004 = (ComboBoxItem)target;
			break;
		case 13:
			u20H2 = (ComboBoxItem)target;
			break;
		case 14:
			u21H2 = (ComboBoxItem)target;
			break;
		case 15:
			u22H2 = (ComboBoxItem)target;
			break;
		case 16:
			u23H2 = (ComboBoxItem)target;
			break;
		case 17:
			u24H2 = (ComboBoxItem)target;
			break;
		case 18:
			u25H2 = (ComboBoxItem)target;
			break;
		case 19:
			block = (MicaWPF.Controls.Button)target;
			block.Click += Button_Click;
			break;
		case 20:
			wu1 = (ModernWpf.Controls.ToggleSwitch)target;
			wu1.Toggled += ToggleSwitch_Toggled;
			break;
		case 21:
			wu2 = (ModernWpf.Controls.ToggleSwitch)target;
			wu2.Toggled += ToggleSwitch_Toggled_1;
			break;
		case 22:
			wu6 = (ModernWpf.Controls.ToggleSwitch)target;
			wu6.Toggled += wu6_Toggled;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Markup;
using MakuTweakerNew.Properties;
using MicaWPF.Controls;
using Microsoft.Win32;
using ModernWpf.Controls;

namespace MakuTweakerNew;

public class SysAndRec : System.Windows.Controls.Page, IComponentConnector
{
	private bool isLoaded = false;

	private MainWindow mw = (MainWindow)System.Windows.Application.Current.MainWindow;

	internal TextBlock label;

	internal TextBlock l3;

	internal MicaWPF.Controls.Button sfc;

	internal TextBlock l4;

	internal MicaWPF.Controls.Button dism;

	internal TextBlock l6;

	internal MicaWPF.Controls.Button temp;

	internal TextBlock l9;

	internal MicaWPF.Controls.Button report;

	internal ModernWpf.Controls.ToggleSwitch t16;

	internal ModernWpf.Controls.ToggleSwitch t10;

	internal ModernWpf.Controls.ToggleSwitch t15;

	internal ModernWpf.Controls.ToggleSwitch t14;

	internal ModernWpf.Controls.ToggleSwitch t11;

	internal ModernWpf.Controls.ToggleSwitch t13;

	internal ModernWpf.Controls.ToggleSwitch st5;

	internal ModernWpf.Controls.ToggleSwitch t18;

	internal ModernWpf.Controls.ToggleSwitch t12;

	internal ModernWpf.Controls.ToggleSwitch sr1;

	internal ModernWpf.Controls.ToggleSwitch sr4;

	internal ModernWpf.Controls.ToggleSwitch t9;

	internal ModernWpf.Controls.ToggleSwitch sr5;

	internal ModernWpf.Controls.ToggleSwitch sr6;

	private bool _contentLoaded;

	public SysAndRec()
	{
		InitializeComponent();
		sr1.IsOn = Settings.Default.sr1;
		sr4.IsOn = Settings.Default.sr4;
		sr5.IsOn = Settings.Default.sr5;
		t13.IsOn = Settings.Default.powercfgsl;
		sfc.IsEnabled = !Settings.Default.b3;
		dism.IsEnabled = !Settings.Default.b4;
		temp.IsEnabled = !Settings.Default.b6;
		checkReg();
		LoadLang();
		isLoaded = true;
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

	private void sr1_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			Settings.Default.sr1 = sr1.IsOn;
			if (sr1.IsOn)
			{
				Process.Start("cmd.exe", "/c \"bcdedit /set \"{current}\" bootmenupolicy legacy\"");
			}
			else
			{
				Process.Start("cmd.exe", "/c \"bcdedit /set \"{current}\" bootmenupolicy standard\"");
			}
		}
	}

	private void sr4_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			Settings.Default.sr4 = sr4.IsOn;
			if (sr4.IsOn)
			{
				Process.Start("cmd.exe", "/c \"bcdedit /set \"{globalsettings}\" advancedoptions true\"");
			}
			else
			{
				Process.Start("cmd.exe", "/c \"bcdedit /set \"{globalsettings}\" advancedoptions false\"");
			}
		}
	}

	private void sr5_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			Settings.Default.sr5 = sr5.IsOn;
			if (sr5.IsOn)
			{
				Process.Start("cmd.exe", "/k compact /compactos:always");
			}
			else
			{
				Process.Start("cmd.exe", "/k compact /compactos:never");
			}
			sr5.IsEnabled = false;
		}
	}

	private void sr6_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			Settings.Default.sr6 = sr6.IsOn;
			if (sr6.IsOn)
			{
				Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\BitLocker").SetValue("PreventDeviceEncryption", 1, RegistryValueKind.DWord);
			}
			else
			{
				Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\BitLocker").SetValue("PreventDeviceEncryption", 0, RegistryValueKind.DWord);
			}
		}
	}

	private void sfc_Click(object sender, RoutedEventArgs e)
	{
		Process.Start("cmd.exe", "/k sfc /scannow");
		mw.RebootNotify(3);
		sfc.IsEnabled = false;
		Settings.Default.b3 = !sfc.IsEnabled;
	}

	private void dism_Click(object sender, RoutedEventArgs e)
	{
		Process.Start("cmd.exe", "/C DISM /Online /Cleanup-Image /RestoreHealth");
		mw.RebootNotify(3);
		dism.IsEnabled = false;
		Settings.Default.b4 = !dism.IsEnabled;
	}

	private void temp_Click(object sender, RoutedEventArgs e)
	{
		Process.Start("cmd.exe", "/k del /q /f %temp%");
		temp.IsEnabled = false;
		Settings.Default.b6 = !temp.IsEnabled;
	}

	private void t9_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			Settings.Default.o9 = t9.IsOn;
			if (t9.IsOn)
			{
				Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager").SetValue("AutoChkTimeout", 60);
			}
			else
			{
				Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager").SetValue("AutoChkTimeout", 8);
			}
		}
	}

	private void LoadLang()
	{
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "sr");
		Dictionary<string, Dictionary<string, string>> dictionary2 = MainWindow.Localization.LoadLocalization(language, "base");
		Dictionary<string, Dictionary<string, string>> dictionary3 = MainWindow.Localization.LoadLocalization(language, "oth");
		Dictionary<string, Dictionary<string, string>> dictionary4 = MainWindow.Localization.LoadLocalization(language, "stask");
		label.Text = dictionary["main"]["label"];
		l3.Text = dictionary["main"]["sr3l"];
		l4.Text = dictionary["main"]["sr4l"];
		l6.Text = dictionary["main"]["sr6l"];
		l9.Text = dictionary3["main"]["o10"];
		sfc.Content = dictionary["main"]["b2"];
		dism.Content = dictionary["main"]["b2"];
		temp.Content = dictionary["main"]["b4"];
		report.Content = dictionary3["main"]["o10b"];
		sr1.Header = dictionary["main"]["sr1"];
		sr4.Header = dictionary["main"]["sr4"];
		sr5.Header = dictionary["main"]["sr5"];
		sr6.Header = dictionary["main"]["sr6"];
		t9.Header = dictionary3["main"]["o9"];
		t10.Header = dictionary["main"]["sr7"];
		t11.Header = dictionary["main"]["sr8"];
		t12.Header = dictionary["main"]["sr11"];
		t13.Header = dictionary["main"]["sr10"];
		t14.Header = dictionary3["main"]["o1"];
		t15.Header = dictionary3["main"]["o2"];
		t16.Header = dictionary3["main"]["o3"];
		t18.Header = dictionary["main"]["sr9"];
		st5.Header = dictionary4["main"]["st5"];
		sr1.OffContent = dictionary2["def"]["off"];
		sr4.OffContent = dictionary2["def"]["off"];
		sr5.OffContent = dictionary2["def"]["off"];
		sr6.OffContent = dictionary2["def"]["off"];
		t9.OffContent = dictionary2["def"]["off"];
		t10.OffContent = dictionary2["def"]["off"];
		t11.OffContent = dictionary2["def"]["off"];
		t12.OffContent = dictionary2["def"]["off"];
		t13.OffContent = dictionary2["def"]["off"];
		t14.OffContent = dictionary2["def"]["off"];
		t15.OffContent = dictionary2["def"]["off"];
		t16.OffContent = dictionary2["def"]["off"];
		t18.OffContent = dictionary2["def"]["off"];
		st5.OffContent = dictionary2["def"]["off"];
		sr1.OnContent = dictionary2["def"]["on"];
		sr4.OnContent = dictionary2["def"]["on"];
		sr5.OnContent = dictionary2["def"]["on"];
		sr6.OnContent = dictionary2["def"]["on"];
		t9.OnContent = dictionary2["def"]["on"];
		t10.OnContent = dictionary2["def"]["on"];
		t11.OnContent = dictionary2["def"]["on"];
		t12.OnContent = dictionary2["def"]["on"];
		t13.OnContent = dictionary2["def"]["on"];
		t14.OnContent = dictionary2["def"]["on"];
		t15.OnContent = dictionary2["def"]["on"];
		t16.OnContent = dictionary2["def"]["on"];
		t18.OnContent = dictionary2["def"]["on"];
		st5.OnContent = dictionary2["def"]["on"];
	}

	private void checkReg()
	{
		sr6.IsOn = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\BitLocker")?.GetValue("PreventDeviceEncryption")?.Equals(1) == true;
		t9.IsOn = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager")?.GetValue("AutoChkTimeout")?.Equals(60) == true;
		t10.IsOn = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios")?.GetValue("HypervisorEnforcedCodeIntegrity")?.Equals(0) == true;
		t11.IsOn = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Power")?.GetValue("HibernateEnabled")?.Equals(0) == true;
		t12.IsOn = !(Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Memory Management")?.GetValue("PagingFiles") is string[] source) || source.All((string s) => string.IsNullOrWhiteSpace(s));
		t14.IsOn = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", writable: true)?.GetValue("EnableSmartScreen")?.Equals(0) == true || Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer", writable: true)?.GetValue("SmartScreenEnabled")?.Equals("Off") == true;
		t15.IsOn = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", writable: true)?.GetValue("EnableLUA")?.Equals(0) == true;
		t16.IsOn = Registry.CurrentUser.OpenSubKey("Control Panel\\Accessibility\\StickyKeys", writable: true)?.GetValue("Flags")?.Equals("506") == true || Registry.CurrentUser.OpenSubKey("Control Panel\\Accessibility\\ToggleKeys", writable: true)?.GetValue("Flags")?.Equals("58") == true || Registry.CurrentUser.OpenSubKey("Control Panel\\Accessibility\\Keyboard Response", writable: true)?.GetValue("Flags")?.Equals("122") == true;
		t18.IsOn = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\DeviceGuard")?.GetValue("EnableVirtualizationBasedSecurity")?.Equals(0) == true;
		st5.IsOn = Registry.CurrentUser.OpenSubKey("Software\\Policies\\Microsoft\\Windows\\Explorer", writable: true)?.GetValue("DisableSearchBoxSuggestions")?.Equals(1) == true;
	}

	private void t10_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			if (t10.IsOn)
			{
				Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios").SetValue("HypervisorEnforcedCodeIntegrity", 0);
			}
			else
			{
				Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios").SetValue("HypervisorEnforcedCodeIntegrity", 1);
			}
			mw.RebootNotify(1);
		}
	}

	private void t11_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			if (t11.IsOn)
			{
				Process.Start("cmd.exe", "/C powercfg /h off");
			}
			else
			{
				Process.Start("cmd.exe", "/C powercfg /h on");
			}
			mw.RebootNotify(1);
		}
	}

	private void t12_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			if (t12.IsOn)
			{
				Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Memory Management").SetValue("PagingFiles", new string[0], RegistryValueKind.MultiString);
			}
			else
			{
				Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Memory Management").SetValue("PagingFiles", new string[1] { "?:\\pagefile.sys" }, RegistryValueKind.MultiString);
			}
			mw.RebootNotify(1);
		}
	}

	private void t13_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			if (t13.IsOn)
			{
				Process.Start("cmd.exe", "/C powercfg -change -monitor-timeout-ac 0");
				Process.Start("cmd.exe", "/C powercfg -change -monitor-timeout-dc 0");
				Process.Start("cmd.exe", "/C powercfg -change -standby-timeout-ac 0");
				Process.Start("cmd.exe", "/C powercfg -change -standby-timeout-dc 0");
				Settings.Default.powercfgsl = true;
			}
			else
			{
				Process.Start("cmd.exe", "/C powercfg -change -monitor-timeout-ac 10");
				Process.Start("cmd.exe", "/C powercfg -change -monitor-timeout-dc 5");
				Process.Start("cmd.exe", "/C powercfg -change -standby-timeout-ac 30");
				Process.Start("cmd.exe", "/C powercfg -change -standby-timeout-dc 15");
				Settings.Default.powercfgsl = false;
			}
			Settings.Default.Save();
		}
	}

	private void t14_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			if (t14.IsOn)
			{
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System").SetValue("EnableSmartScreen", 0);
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer").SetValue("SmartScreenEnabled", "Off", RegistryValueKind.String);
				Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Attachments").SetValue("SaveZoneInformation", 1, RegistryValueKind.DWord);
			}
			else
			{
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System").SetValue("EnableSmartScreen", 1);
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer").SetValue("SmartScreenEnabled", "Warn", RegistryValueKind.String);
				Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Attachments").SetValue("SaveZoneInformation", 0, RegistryValueKind.DWord);
			}
		}
	}

	private void t15_Toggled(object sender, RoutedEventArgs e)
	{
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "sr");
		if (!isLoaded)
		{
			return;
		}
		if (checkWinVer() >= 22621 && t15.IsOn)
		{
			DialogResult dialogResult = System.Windows.Forms.MessageBox.Show(dictionary["status"]["uacwarn"], "MakuTweaker", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
			if (dialogResult == DialogResult.No)
			{
				t15.IsOn = false;
				return;
			}
		}
		if (t15.IsOn)
		{
			Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System").SetValue("EnableLUA", 0);
			Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Attachments")?.SetValue("SaveZoneInformation", 1, RegistryValueKind.DWord);
			Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Associations")?.SetValue("LowRiskFileTypes", ".exe;.msi;.bat;", RegistryValueKind.String);
		}
		else
		{
			Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System").SetValue("EnableLUA", 1);
		}
	}

	private void t16_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			if (t16.IsOn)
			{
				Registry.CurrentUser.CreateSubKey("Control Panel\\Accessibility\\StickyKeys").SetValue("Flags", "506");
				Registry.CurrentUser.CreateSubKey("Control Panel\\Accessibility\\Keyboard Response").SetValue("Flags", "122");
				Registry.CurrentUser.CreateSubKey("Control Panel\\Accessibility\\ToggleKeys").SetValue("Flags", "58");
			}
			else
			{
				Registry.CurrentUser.CreateSubKey("Control Panel\\Accessibility\\StickyKeys").SetValue("Flags", "510");
				Registry.CurrentUser.CreateSubKey("Control Panel\\Accessibility\\Keyboard Response").SetValue("Flags", "126");
				Registry.CurrentUser.CreateSubKey("Control Panel\\Accessibility\\ToggleKeys").SetValue("Flags", "62");
			}
			mw.RebootNotify(1);
		}
	}

	private void report_Click(object sender, RoutedEventArgs e)
	{
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "oth");
		Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog();
		saveFileDialog.Filter = "HTML (*.html)|*.html";
		saveFileDialog.Title = "Microsoft Battery Report";
		saveFileDialog.FileName = "battery-report.html";
		if (saveFileDialog.ShowDialog() == true)
		{
			string fileName = saveFileDialog.FileName;
			try
			{
				Process.Start("cmd.exe", "/c powercfg /batteryreport /output \"" + fileName + "\"");
				mw.ChSt(dictionary["status"]["o1b"]);
			}
			catch
			{
			}
		}
	}

	private void t18_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			if (t18.IsOn)
			{
				Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\DeviceGuard").SetValue("EnableVirtualizationBasedSecurity", 0);
			}
			else
			{
				Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\DeviceGuard").SetValue("EnableVirtualizationBasedSecurity", 1);
			}
			mw.RebootNotify(1);
		}
	}

	private void st5_Toggled(object sender, RoutedEventArgs e)
	{
		if (!isLoaded)
		{
			return;
		}
		Settings.Default.st5 = st5.IsOn;
		if (st5.IsOn)
		{
			try
			{
				Registry.CurrentUser.CreateSubKey("Software\\Policies\\Microsoft\\Windows\\Explorer").SetValue("DisableSearchBoxSuggestions", 1);
				return;
			}
			catch
			{
				return;
			}
		}
		try
		{
			Registry.CurrentUser.CreateSubKey("Software\\Policies\\Microsoft\\Windows\\Explorer").SetValue("DisableSearchBoxSuggestions", 0);
		}
		catch
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.9.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MakuTweaker;V5.0.23;component/sysandrec.xaml", UriKind.Relative);
			System.Windows.Application.LoadComponent(this, resourceLocator);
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
			l3 = (TextBlock)target;
			break;
		case 3:
			sfc = (MicaWPF.Controls.Button)target;
			sfc.Click += sfc_Click;
			break;
		case 4:
			l4 = (TextBlock)target;
			break;
		case 5:
			dism = (MicaWPF.Controls.Button)target;
			dism.Click += dism_Click;
			break;
		case 6:
			l6 = (TextBlock)target;
			break;
		case 7:
			temp = (MicaWPF.Controls.Button)target;
			temp.Click += temp_Click;
			break;
		case 8:
			l9 = (TextBlock)target;
			break;
		case 9:
			report = (MicaWPF.Controls.Button)target;
			report.Click += report_Click;
			break;
		case 10:
			t16 = (ModernWpf.Controls.ToggleSwitch)target;
			t16.Toggled += t16_Toggled;
			break;
		case 11:
			t10 = (ModernWpf.Controls.ToggleSwitch)target;
			t10.Toggled += t10_Toggled;
			break;
		case 12:
			t15 = (ModernWpf.Controls.ToggleSwitch)target;
			t15.Toggled += t15_Toggled;
			break;
		case 13:
			t14 = (ModernWpf.Controls.ToggleSwitch)target;
			t14.Toggled += t14_Toggled;
			break;
		case 14:
			t11 = (ModernWpf.Controls.ToggleSwitch)target;
			t11.Toggled += t11_Toggled;
			break;
		case 15:
			t13 = (ModernWpf.Controls.ToggleSwitch)target;
			t13.Toggled += t13_Toggled;
			break;
		case 16:
			st5 = (ModernWpf.Controls.ToggleSwitch)target;
			st5.Toggled += st5_Toggled;
			break;
		case 17:
			t18 = (ModernWpf.Controls.ToggleSwitch)target;
			t18.Toggled += t18_Toggled;
			break;
		case 18:
			t12 = (ModernWpf.Controls.ToggleSwitch)target;
			t12.Toggled += t12_Toggled;
			break;
		case 19:
			sr1 = (ModernWpf.Controls.ToggleSwitch)target;
			sr1.Toggled += sr1_Toggled;
			break;
		case 20:
			sr4 = (ModernWpf.Controls.ToggleSwitch)target;
			sr4.Toggled += sr4_Toggled;
			break;
		case 21:
			t9 = (ModernWpf.Controls.ToggleSwitch)target;
			t9.Toggled += t9_Toggled;
			break;
		case 22:
			sr5 = (ModernWpf.Controls.ToggleSwitch)target;
			sr5.Toggled += sr5_Toggled;
			break;
		case 23:
			sr6 = (ModernWpf.Controls.ToggleSwitch)target;
			sr6.Toggled += sr6_Toggled;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}

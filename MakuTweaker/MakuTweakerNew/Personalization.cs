using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Markup;
using MakuTweakerNew.Properties;
using MicaWPF.Controls;
using Microsoft.Win32;
using ModernWpf.Controls;

namespace MakuTweakerNew;

public class Personalization : System.Windows.Controls.Page, IComponentConnector
{
	private bool isLoaded = false;

	private MainWindow mw = (MainWindow)System.Windows.Application.Current.MainWindow;

	internal TextBlock label;

	internal TextBlock l1;

	internal MicaWPF.Controls.TextBox newname;

	internal MicaWPF.Controls.Button apN;

	internal MicaWPF.Controls.Button stN;

	internal TextBlock l2;

	internal System.Windows.Controls.ComboBox color;

	internal ComboBoxItem c1;

	internal ComboBoxItem c2;

	internal ComboBoxItem c3;

	internal ComboBoxItem c4;

	internal ComboBoxItem c5;

	internal ComboBoxItem c6;

	internal ComboBoxItem c7;

	internal ComboBoxItem c8;

	internal MicaWPF.Controls.Button apC;

	internal ModernWpf.Controls.ToggleSwitch p7;

	internal ModernWpf.Controls.ToggleSwitch p1;

	internal ModernWpf.Controls.ToggleSwitch p2;

	internal ModernWpf.Controls.ToggleSwitch p3;

	internal ModernWpf.Controls.ToggleSwitch p4;

	internal ModernWpf.Controls.ToggleSwitch p5;

	internal ModernWpf.Controls.ToggleSwitch p6;

	internal ModernWpf.Controls.ToggleSwitch sr2;

	internal ModernWpf.Controls.ToggleSwitch sr3;

	private bool _contentLoaded;

	public Personalization()
	{
		InitializeComponent();
		color.SelectedIndex = Settings.Default.p3;
		checkReg();
		LoadLang();
		if (checkWinVer() < 22000)
		{
			p1.Visibility = Visibility.Collapsed;
		}
		sr2.IsOn = Settings.Default.sr2;
		sr3.IsOn = Settings.Default.sr3;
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

	private void apN_Click(object sender, RoutedEventArgs e)
	{
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "per");
		Settings.Default.p2 = newname.Text;
		string text = newname.Text;
		string text2 = "reg add HKCU\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\NamingTemplates /v RenameNameTemplate /t REG_SZ /d \"" + text + "\" /f";
		Process.Start("cmd.exe", "/c " + text2);
		mw.ChSt(dictionary["status"]["apN"]);
	}

	private void stN_Click(object sender, RoutedEventArgs e)
	{
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "per");
		Settings.Default.p2 = string.Empty;
		newname.Text = string.Empty;
		string text = "reg delete HKCU\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\NamingTemplates /v RenameNameTemplate /f";
		Process.Start("cmd.exe", "/c " + text);
		mw.ChSt(dictionary["status"]["stN"]);
	}

	private void p1_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			Settings.Default.p1 = p1.IsOn;
			if (p1.IsOn)
			{
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\PolicyManager\\current\\device\\Education").SetValue("EnableEduThemes", 1);
			}
			else
			{
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\PolicyManager\\current\\device\\Education").SetValue("EnableEduThemes", 0);
			}
			mw.RebootNotify(1);
		}
	}

	private void apC_Click(object sender, RoutedEventArgs e)
	{
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "per");
		Settings.Default.p3 = color.SelectedIndex;
		string name = "Control Panel\\Colors";
		string text = "";
		string text2 = "";
		switch (color.SelectedIndex)
		{
		case 0:
			text = "51 153 255";
			text2 = "0 102 204";
			break;
		case 1:
			text = "0 100 100";
			text2 = "0 100 100";
			break;
		case 2:
			text = "180 0 180";
			text2 = "110 0 110";
			break;
		case 3:
			text = "0 90 30";
			text2 = "0 90 30";
			break;
		case 4:
			text = "100 40 0";
			text2 = "100 40 0";
			break;
		case 5:
			text = "135 0 0";
			text2 = "135 0 0";
			break;
		case 6:
			text = "15, 0, 120";
			text2 = "15, 0, 120";
			break;
		case 7:
			text = "40 40 40";
			text2 = "40 40 40";
			break;
		default:
			text = "51 153 255";
			text2 = "0 102 204";
			return;
		}
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(name, writable: true);
		if (registryKey != null)
		{
			registryKey.SetValue("HightLight", text, RegistryValueKind.String);
			registryKey.SetValue("Hilight", text, RegistryValueKind.String);
			registryKey.SetValue("HotTrackingColor", text2, RegistryValueKind.String);
		}
		mw.ChSt(dictionary["status"]["apC"]);
		mw.RebootNotify(1);
	}

	private void p2_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			Settings.Default.p4 = p2.IsOn;
			if (p2.IsOn)
			{
				Process.Start("cmd.exe", "/c \"reg add \"HKEY_CURRENT_USER\\Control Panel\\Desktop\\WindowMetrics\" /v CaptionHeight /t REG_SZ /d -270 /f\"");
				Process.Start("cmd.exe", "/c \"reg add \"HKEY_CURRENT_USER\\Control Panel\\Desktop\\WindowMetrics\" /v CaptionWidth /t REG_SZ /d -270 /f\"");
			}
			else
			{
				Process.Start("cmd.exe", "/c \"reg add \"HKEY_CURRENT_USER\\Control Panel\\Desktop\\WindowMetrics\" /v CaptionHeight /t REG_SZ /d -330 /f\"");
				Process.Start("cmd.exe", "/c \"reg add \"HKEY_CURRENT_USER\\Control Panel\\Desktop\\WindowMetrics\" /v CaptionWidth /t REG_SZ /d -330 /f\"");
			}
			mw.RebootNotify(1);
		}
	}

	private void p3_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			Settings.Default.o6 = p3.IsOn;
			if (p3.IsOn)
			{
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\System").SetValue("DisableAcrylicBackgroundOnLogon", 1);
			}
			else
			{
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\System").SetValue("DisableAcrylicBackgroundOnLogon", 0);
			}
		}
	}

	private void LoadLang()
	{
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "per");
		Dictionary<string, Dictionary<string, string>> dictionary2 = MainWindow.Localization.LoadLocalization(language, "base");
		Dictionary<string, Dictionary<string, string>> dictionary3 = MainWindow.Localization.LoadLocalization(language, "sr");
		Dictionary<string, Dictionary<string, string>> dictionary4 = MainWindow.Localization.LoadLocalization(language, "oth");
		label.Text = dictionary["main"]["label"];
		l1.Text = dictionary["main"]["p1l"];
		newname.Watermark = dictionary["main"]["newname"];
		apN.Content = dictionary["main"]["b1"];
		apC.Content = dictionary["main"]["b1"];
		stN.Content = dictionary["main"]["b2"];
		l2.Text = dictionary["main"]["p2l"];
		c1.Content = dictionary["main"]["c1"];
		c2.Content = dictionary["main"]["c2"];
		c3.Content = dictionary["main"]["c3"];
		c4.Content = dictionary["main"]["c4"];
		c5.Content = dictionary["main"]["c5"];
		c6.Content = dictionary["main"]["c6"];
		c7.Content = dictionary["main"]["c7"];
		c8.Content = dictionary["main"]["c8"];
		p1.Header = dictionary["main"]["p3"];
		p2.Header = dictionary["main"]["p4"];
		p3.Header = dictionary["main"]["p5"];
		p4.Header = dictionary["main"]["p7"];
		p5.Header = dictionary["main"]["p8"];
		p6.Header = dictionary4["main"]["o5"];
		p7.Header = dictionary3["main"]["etask"];
		sr2.Header = dictionary3["main"]["sr2"];
		sr3.Header = dictionary3["main"]["sr3"];
		p1.OffContent = dictionary2["def"]["off"];
		p2.OffContent = dictionary2["def"]["off"];
		p3.OffContent = dictionary2["def"]["off"];
		p4.OffContent = dictionary2["def"]["off"];
		p5.OffContent = dictionary2["def"]["off"];
		sr2.OffContent = dictionary2["def"]["off"];
		sr3.OffContent = dictionary2["def"]["off"];
		p6.OffContent = dictionary2["def"]["off"];
		p7.OffContent = dictionary2["def"]["off"];
		p1.OnContent = dictionary2["def"]["on"];
		p2.OnContent = dictionary2["def"]["on"];
		p3.OnContent = dictionary2["def"]["on"];
		p4.OnContent = dictionary2["def"]["on"];
		p5.OnContent = dictionary2["def"]["on"];
		sr2.OnContent = dictionary2["def"]["on"];
		sr3.OnContent = dictionary2["def"]["on"];
		p6.OnContent = dictionary2["def"]["on"];
		p7.OnContent = dictionary2["def"]["on"];
	}

	private void checkReg()
	{
		newname.Text = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\NamingTemplates")?.GetValue("RenameNameTemplate")?.ToString();
		ModernWpf.Controls.ToggleSwitch toggleSwitch = p1;
		RegistryKey? registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\PolicyManager\\current\\device\\Education");
		toggleSwitch.IsOn = registryKey != null && registryKey.GetValue("EnableEduThemes")?.Equals(1) == true;
		ModernWpf.Controls.ToggleSwitch toggleSwitch2 = p2;
		RegistryKey? registryKey2 = Registry.CurrentUser.OpenSubKey("Control Panel\\Desktop\\WindowMetrics");
		int isOn;
		if (registryKey2 == null || registryKey2.GetValue("CaptionHeight")?.Equals(-270) != true)
		{
			RegistryKey? registryKey3 = Registry.CurrentUser.OpenSubKey("Control Panel\\Desktop\\WindowMetrics");
			isOn = ((registryKey3 != null && registryKey3.GetValue("CaptionWidth")?.Equals(-270) == true) ? 1 : 0);
		}
		else
		{
			isOn = 1;
		}
		toggleSwitch2.IsOn = (byte)isOn != 0;
		ModernWpf.Controls.ToggleSwitch toggleSwitch3 = p3;
		RegistryKey? registryKey4 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\System");
		toggleSwitch3.IsOn = registryKey4 != null && registryKey4.GetValue("DisableAcrylicBackgroundOnLogon")?.Equals(1) == true;
		ModernWpf.Controls.ToggleSwitch toggleSwitch4 = p4;
		RegistryKey? registryKey5 = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize");
		toggleSwitch4.IsOn = registryKey5 != null && registryKey5.GetValue("EnableTransparency")?.Equals(0) == true;
		ModernWpf.Controls.ToggleSwitch toggleSwitch5 = p5;
		object obj = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize")?.GetValue("AppsUseLightTheme");
		toggleSwitch5.IsOn = obj is int && (int)obj == 0 && Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize")?.GetValue("SystemUsesLightTheme") is int num && num == 0;
		p6.IsOn = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System")?.GetValue("verbosestatus")?.Equals(1) == true;
		p7.IsOn = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced\\TaskbarDeveloperSettings")?.GetValue("TaskbarEndTask") is int num2 && num2 == 1;
		Settings.Default.sr9 = p7.IsOn;
		Settings.Default.Save();
	}

	private void p4_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			if (p4.IsOn)
			{
				Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize").SetValue("EnableTransparency", 0);
			}
			else
			{
				Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize").SetValue("EnableTransparency", 1);
			}
		}
	}

	private void p5_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			if (p5.IsOn)
			{
				Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize").SetValue("AppsUseLightTheme", 0);
				Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize").SetValue("SystemUsesLightTheme", 0);
			}
			else
			{
				Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize").SetValue("AppsUseLightTheme", 1);
				Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize").SetValue("SystemUsesLightTheme", 1);
			}
			mw.RebootNotify(2);
			System.Windows.Forms.Application.Restart();
			System.Windows.Application.Current.Shutdown();
		}
	}

	private void p6_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			if (p6.IsOn)
			{
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System").SetValue("verbosestatus", 1);
			}
			else
			{
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System").SetValue("verbosestatus", 0);
			}
		}
	}

	private void sr2_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			Settings.Default.sr2 = sr2.IsOn;
			if (sr2.IsOn)
			{
				Process.Start("cmd.exe", "/c \"bcdedit /set \"{globalsettings}\" custom:16000067 true\"");
			}
			else
			{
				Process.Start("cmd.exe", "/c \"bcdedit /set \"{globalsettings}\" custom:16000067 false\"");
			}
		}
	}

	private void sr3_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			Settings.Default.sr3 = sr3.IsOn;
			if (sr3.IsOn)
			{
				Process.Start("cmd.exe", "/c \"bcdedit /set \"{globalsettings}\" custom:16000069 true\"");
			}
			else
			{
				Process.Start("cmd.exe", "/c \"bcdedit /set \"{globalsettings}\" custom:16000069 false\"");
			}
		}
	}

	private void p7_Toggled(object sender, RoutedEventArgs e)
	{
		if (isLoaded)
		{
			Settings.Default.sr9 = p7.IsOn;
			if (p7.IsOn)
			{
				Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced\\TaskbarDeveloperSettings").SetValue("TaskbarEndTask", 1);
			}
			else
			{
				Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced\\TaskbarDeveloperSettings").SetValue("TaskbarEndTask", 0);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.9.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MakuTweaker;V5.0.23;component/personalization.xaml", UriKind.Relative);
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
			l1 = (TextBlock)target;
			break;
		case 3:
			newname = (MicaWPF.Controls.TextBox)target;
			break;
		case 4:
			apN = (MicaWPF.Controls.Button)target;
			apN.Click += apN_Click;
			break;
		case 5:
			stN = (MicaWPF.Controls.Button)target;
			stN.Click += stN_Click;
			break;
		case 6:
			l2 = (TextBlock)target;
			break;
		case 7:
			color = (System.Windows.Controls.ComboBox)target;
			break;
		case 8:
			c1 = (ComboBoxItem)target;
			break;
		case 9:
			c2 = (ComboBoxItem)target;
			break;
		case 10:
			c3 = (ComboBoxItem)target;
			break;
		case 11:
			c4 = (ComboBoxItem)target;
			break;
		case 12:
			c5 = (ComboBoxItem)target;
			break;
		case 13:
			c6 = (ComboBoxItem)target;
			break;
		case 14:
			c7 = (ComboBoxItem)target;
			break;
		case 15:
			c8 = (ComboBoxItem)target;
			break;
		case 16:
			apC = (MicaWPF.Controls.Button)target;
			apC.Click += apC_Click;
			break;
		case 17:
			p7 = (ModernWpf.Controls.ToggleSwitch)target;
			p7.Toggled += p7_Toggled;
			break;
		case 18:
			p1 = (ModernWpf.Controls.ToggleSwitch)target;
			p1.Toggled += p1_Toggled;
			break;
		case 19:
			p2 = (ModernWpf.Controls.ToggleSwitch)target;
			p2.Toggled += p2_Toggled;
			break;
		case 20:
			p3 = (ModernWpf.Controls.ToggleSwitch)target;
			p3.Toggled += p3_Toggled;
			break;
		case 21:
			p4 = (ModernWpf.Controls.ToggleSwitch)target;
			p4.Toggled += p4_Toggled;
			break;
		case 22:
			p5 = (ModernWpf.Controls.ToggleSwitch)target;
			p5.Toggled += p5_Toggled;
			break;
		case 23:
			p6 = (ModernWpf.Controls.ToggleSwitch)target;
			p6.Toggled += p6_Toggled;
			break;
		case 24:
			sr2 = (ModernWpf.Controls.ToggleSwitch)target;
			sr2.Toggled += sr2_Toggled;
			break;
		case 25:
			sr3 = (ModernWpf.Controls.ToggleSwitch)target;
			sr3.Toggled += sr3_Toggled;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}

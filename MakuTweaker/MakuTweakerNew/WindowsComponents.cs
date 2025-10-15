using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using MakuTweakerNew.Properties;
using MicaWPF.Controls;
using Microsoft.Win32;

namespace MakuTweakerNew;

public class WindowsComponents : Page, IComponentConnector
{
	private bool isLoaded = false;

	private MainWindow mw = (MainWindow)Application.Current.MainWindow;

	internal TextBlock label;

	internal TextBlock l1;

	internal MicaWPF.Controls.Button dp;

	internal TextBlock l2;

	internal MicaWPF.Controls.Button dnet;

	internal TextBlock l8;

	internal MicaWPF.Controls.Button pv;

	internal TextBlock sr8L;

	internal MicaWPF.Controls.Button lgp;

	internal TextBlock l5;

	internal MicaWPF.Controls.Button sxs;

	internal TextBlock l10;

	internal MicaWPF.Controls.Button pwsh;

	internal TextBlock l11;

	internal MicaWPF.Controls.Button dvr;

	private bool _contentLoaded;

	public WindowsComponents()
	{
		InitializeComponent();
		if (checkWinEd() == "Core" || checkWinEd() == "CoreSingleLanguage" || checkWinEd() == "CoreCountrySpecific" || checkWinEd() == "CoreN")
		{
			sr8L.Visibility = Visibility.Visible;
			lgp.Visibility = Visibility.Visible;
		}
		dp.IsEnabled = !Settings.Default.b1;
		dnet.IsEnabled = !Settings.Default.b2;
		sxs.IsEnabled = !Settings.Default.b5;
		pv.IsEnabled = !Settings.Default.b10;
		lgp.IsEnabled = !Settings.Default.b8;
		pwsh.IsEnabled = !Settings.Default.pwsh;
		LoadLang(Settings.Default.lang);
		isLoaded = true;
	}

	private string checkWinEd()
	{
		string name = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion";
		string name2 = "EditionID";
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name);
		object value = registryKey.GetValue(name2);
		return value.ToString();
	}

	private void LoadLang(string lang)
	{
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "base");
		Dictionary<string, Dictionary<string, string>> dictionary2 = MainWindow.Localization.LoadLocalization(language, "stask");
		Dictionary<string, Dictionary<string, string>> dictionary3 = MainWindow.Localization.LoadLocalization(language, "sr");
		Dictionary<string, Dictionary<string, string>> dictionary4 = MainWindow.Localization.LoadLocalization(language, "oth");
		label.Text = dictionary2["main"]["label"];
		l1.Text = dictionary3["main"]["sr1l"];
		l2.Text = dictionary3["main"]["sr2l"];
		l5.Text = dictionary3["main"]["sr5l"];
		l8.Text = dictionary4["main"]["o11"];
		l10.Text = dictionary3["main"]["pwsh"];
		l11.Text = dictionary3["main"]["dvrq"];
		sr8L.Text = dictionary3["main"]["sr8l"];
		dp.Content = dictionary3["main"]["b1"];
		dnet.Content = dictionary3["main"]["b1"];
		sxs.Content = dictionary3["main"]["b3"];
		lgp.Content = dictionary3["main"]["b5"];
		dvr.Content = dictionary3["main"]["b6"];
		pv.Content = dictionary4["main"]["o11b"];
		pwsh.Content = dictionary4["main"]["o11b"];
	}

	private void pwsh_Click(object sender, RoutedEventArgs e)
	{
		Process.Start(new ProcessStartInfo("powershell", "-Command Set-ExecutionPolicy RemoteSigned -Force")
		{
			CreateNoWindow = true,
			UseShellExecute = false
		});
		pwsh.IsEnabled = false;
		Settings.Default.pwsh = !pwsh.IsEnabled;
	}

	private void dp_Click(object sender, RoutedEventArgs e)
	{
		Process.Start("cmd.exe", "/C dism /online /Enable-Feature /FeatureName:DirectPlay /All");
		dp.IsEnabled = false;
		Settings.Default.b1 = !dp.IsEnabled;
	}

	private void dnet_Click(object sender, RoutedEventArgs e)
	{
		Process.Start("powershell.exe", "/C Add-WindowsCapability -Online -Name NetFx3~~~~\"");
		dnet.IsEnabled = false;
		Settings.Default.b2 = !dnet.IsEnabled;
	}

	private void sxs_Click(object sender, RoutedEventArgs e)
	{
		Process.Start("cmd.exe", "/C dism /Online /Cleanup-Image /StartComponentCleanup /ResetBase");
		mw.RebootNotify(3);
		sxs.IsEnabled = false;
		Settings.Default.b5 = !sxs.IsEnabled;
	}

	private void lgp_Click(object sender, RoutedEventArgs e)
	{
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "sr");
		string contents = "\r\n            pushd \"%~dp0\"\r\n\r\n            dir /b %SystemRoot%\\servicing\\Packages\\Microsoft-Windows-GroupPolicy-ClientExtensions-Package~3*.mum >List.txt \r\n            dir /b %SystemRoot%\\servicing\\Packages\\Microsoft-Windows-GroupPolicy-ClientTools-Package~3*.mum >>List.txt \r\n\r\n            for /f %%i in ('findstr /i . List.txt 2^>nul') do dism /online /norestart /add-package:\"%SystemRoot%\\servicing\\Packages\\%%i\"";
		string text = Path.Combine(Path.GetTempPath(), "script.bat");
		File.WriteAllText(text, contents);
		Process process = new Process();
		process.StartInfo.FileName = "cmd.exe";
		process.StartInfo.Arguments = "/c \"" + text + "\"";
		process.StartInfo.UseShellExecute = true;
		process.StartInfo.CreateNoWindow = false;
		mw.ChSt(dictionary["status"]["sr8"]);
		try
		{
			process.Start();
		}
		catch
		{
		}
		lgp.IsEnabled = false;
		Settings.Default.b8 = !lgp.IsEnabled;
	}

	private void pv_Click(object sender, RoutedEventArgs e)
	{
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "oth");
		try
		{
			using (RegistryKey registryKey = Registry.ClassesRoot.CreateSubKey("Applications\\photoviewer.dll\\shell\\open"))
			{
				registryKey.SetValue("MuiVerb", "@photoviewer.dll,-3043");
			}
			using (RegistryKey registryKey2 = Registry.ClassesRoot.CreateSubKey("Applications\\photoviewer.dll\\shell\\open\\command"))
			{
				registryKey2.SetValue("", "%SystemRoot%\\System32\\rundll32.exe \"%ProgramFiles%\\Windows Photo Viewer\\PhotoViewer.dll\", ImageViewer_Fullscreen %1", RegistryValueKind.String);
			}
			using (RegistryKey registryKey3 = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows Photo Viewer\\Capabilities\\FileAssociations"))
			{
				registryKey3.SetValue(".bmp", "PhotoViewer.FileAssoc.Tiff");
				registryKey3.SetValue(".gif", "PhotoViewer.FileAssoc.Tiff");
				registryKey3.SetValue(".jpeg", "PhotoViewer.FileAssoc.Tiff");
				registryKey3.SetValue(".jpg", "PhotoViewer.FileAssoc.Tiff");
				registryKey3.SetValue(".png", "PhotoViewer.FileAssoc.Tiff");
			}
			pv.IsEnabled = false;
			Settings.Default.b10 = true;
			mw.ChSt(dictionary["status"]["o2b"]);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Ошибка: " + ex.Message);
		}
	}

	private void dvr_Click(object sender, RoutedEventArgs e)
	{
		Registry.CurrentUser.CreateSubKey("System\\GameConfigStore").SetValue("GameDVR_Enabled", 0, RegistryValueKind.DWord);
		Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\GameDVR").SetValue("AllowGameDVR", 0, RegistryValueKind.DWord);
		dvr.IsEnabled = false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.9.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MakuTweaker;V5.0.23;component/windowscomponents.xaml", UriKind.Relative);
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
			l1 = (TextBlock)target;
			break;
		case 3:
			dp = (MicaWPF.Controls.Button)target;
			dp.Click += dp_Click;
			break;
		case 4:
			l2 = (TextBlock)target;
			break;
		case 5:
			dnet = (MicaWPF.Controls.Button)target;
			dnet.Click += dnet_Click;
			break;
		case 6:
			l8 = (TextBlock)target;
			break;
		case 7:
			pv = (MicaWPF.Controls.Button)target;
			pv.Click += pv_Click;
			break;
		case 8:
			sr8L = (TextBlock)target;
			break;
		case 9:
			lgp = (MicaWPF.Controls.Button)target;
			lgp.Click += lgp_Click;
			break;
		case 10:
			l5 = (TextBlock)target;
			break;
		case 11:
			sxs = (MicaWPF.Controls.Button)target;
			sxs.Click += sxs_Click;
			break;
		case 12:
			l10 = (TextBlock)target;
			break;
		case 13:
			pwsh = (MicaWPF.Controls.Button)target;
			pwsh.Click += pwsh_Click;
			break;
		case 14:
			l11 = (TextBlock)target;
			break;
		case 15:
			dvr = (MicaWPF.Controls.Button)target;
			dvr.Click += dvr_Click;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}

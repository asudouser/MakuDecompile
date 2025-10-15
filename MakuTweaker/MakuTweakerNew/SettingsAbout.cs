using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using MakuTweakerNew.Properties;
using MicaWPF.Controls;
using MicaWPF.Core.Enums;
using MicaWPF.Core.Services;
using Microsoft.Win32;
using ModernWpf;

namespace MakuTweakerNew;

public class SettingsAbout : Page, IComponentConnector
{
	private MainWindow mw = (MainWindow)Application.Current.MainWindow;

	private bool isLoaded = false;

	private bool isDevBuild = true;

	internal TextBlock credL;

	internal TextBlock credN;

	internal MicaWPF.Controls.Button web;

	internal TextBlock label;

	internal TextBlock langL;

	internal ComboBox lang;

	internal TextBlock copyleft;

	internal TextBlock themeL;

	internal ComboBox theme;

	internal ComboBoxItem l;

	internal ComboBoxItem d;

	internal TextBlock styleL;

	internal ComboBox style;

	internal ComboBoxItem off;

	private bool _contentLoaded;

	public SettingsAbout()
	{
		InitializeComponent();
		credN.Text = "Mark Adderly\nNikitori\nNikitori, Massgrave";
		lang.SelectedIndex = Settings.Default.langSI;
		relang();
		if (checkWinVer() < 22000)
		{
			style.Visibility = Visibility.Collapsed;
			styleL.Visibility = Visibility.Collapsed;
		}
		WindowsTheme currentTheme = MicaWPFServiceUtility.ThemeService.CurrentTheme;
		theme.SelectedIndex = ((currentTheme == WindowsTheme.Dark) ? 1 : 0);
		switch (Settings.Default.style)
		{
		case "Mica":
			style.SelectedIndex = 0;
			break;
		case "Tabbed":
			style.SelectedIndex = 1;
			break;
		case "Acrylic":
			style.SelectedIndex = 2;
			break;
		case "None":
			style.SelectedIndex = 3;
			break;
		}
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

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		Process.Start(new ProcessStartInfo("https://adderly.top")
		{
			UseShellExecute = true
		});
	}

	private void Image_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		Process.Start(new ProcessStartInfo("https://boosty.to/adderly")
		{
			UseShellExecute = true
		});
	}

	private void Image_MouseLeftButtonUp_2(object sender, MouseButtonEventArgs e)
	{
		Process.Start(new ProcessStartInfo("https://t.me/adderly324")
		{
			UseShellExecute = true
		});
	}

	private void Image_MouseLeftButtonUp_3(object sender, MouseButtonEventArgs e)
	{
		Process.Start(new ProcessStartInfo("https://youtube.com/@MakuAdarii")
		{
			UseShellExecute = true
		});
	}

	private void theme_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (isLoaded)
		{
			switch (theme.SelectedIndex)
			{
			case 0:
				Settings.Default.theme = "Light";
				MicaWPFServiceUtility.ThemeService.ChangeTheme(WindowsTheme.Light);
				ThemeManager.Current.ApplicationTheme = ApplicationTheme.Light;
				mw.Foreground = Brushes.Black;
				mw.Separator.Stroke = Brushes.Black;
				break;
			case 1:
				Settings.Default.theme = "Dark";
				MicaWPFServiceUtility.ThemeService.ChangeTheme(WindowsTheme.Dark);
				ThemeManager.Current.ApplicationTheme = ApplicationTheme.Dark;
				mw.Foreground = Brushes.White;
				mw.Separator.Stroke = Brushes.White;
				break;
			}
			Settings.Default.Save();
		}
	}

	private void lang_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (isLoaded)
		{
			switch (lang.SelectedIndex)
			{
			case 0:
				Settings.Default.lang = "en";
				break;
			case 1:
				Settings.Default.lang = "ru";
				break;
			case 2:
				Settings.Default.lang = "ua";
				break;
			case 3:
				Settings.Default.lang = "es";
				break;
			case 4:
				Settings.Default.lang = "pt";
				break;
			case 5:
				Settings.Default.lang = "de";
				break;
			case 6:
				Settings.Default.lang = "kz";
				break;
			case 7:
				Settings.Default.lang = "jp";
				break;
			case 8:
				Settings.Default.lang = "cn";
				break;
			case 9:
				Settings.Default.lang = "hi";
				break;
			}
			Settings.Default.langSI = lang.SelectedIndex;
			mw.LoadLang(Settings.Default.lang);
			relang();
		}
	}

	private void relang()
	{
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "ab");
		Dictionary<string, Dictionary<string, string>> dictionary2 = MainWindow.Localization.LoadLocalization(language, "base");
		credL.Text = dictionary["main"]["credL"];
		label.Text = dictionary["main"]["label"];
		web.Content = dictionary["main"]["atop"];
		langL.Text = dictionary["main"]["lang"];
		styleL.Text = dictionary["main"]["st"];
		l.Content = " " + dictionary["main"]["l"];
		d.Content = " " + dictionary["main"]["d"];
		themeL.Text = dictionary["main"]["th"];
		off.Content = " " + dictionary2["def"]["off"];
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
	}

	private void Image_MouseLeftButtonUp_1(object sender, MouseButtonEventArgs e)
	{
	}

	private void Image_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
	}

	private void style_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (isLoaded)
		{
			switch (style.SelectedIndex)
			{
			case 0:
				MicaWPFServiceUtility.ThemeService.EnableBackdrop(mw);
				Settings.Default.style = "Mica";
				break;
			case 1:
				MicaWPFServiceUtility.ThemeService.EnableBackdrop(mw, BackdropType.Tabbed);
				Settings.Default.style = "Tabbed";
				break;
			case 2:
				MicaWPFServiceUtility.ThemeService.EnableBackdrop(mw, BackdropType.Acrylic);
				Settings.Default.style = "Acrylic";
				break;
			case 3:
				MicaWPFServiceUtility.ThemeService.EnableBackdrop(mw, BackdropType.None);
				Settings.Default.style = "None";
				break;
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
			Uri resourceLocator = new Uri("/MakuTweaker;V5.0.23;component/settingsabout.xaml", UriKind.Relative);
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
			credL = (TextBlock)target;
			break;
		case 2:
			credN = (TextBlock)target;
			break;
		case 3:
			web = (MicaWPF.Controls.Button)target;
			web.Click += Button_Click;
			break;
		case 4:
			((Image)target).MouseLeftButtonUp += Image_MouseLeftButtonUp;
			break;
		case 5:
			((Image)target).MouseLeftButtonUp += Image_MouseLeftButtonUp_2;
			break;
		case 6:
			((Image)target).MouseLeftButtonUp += Image_MouseLeftButtonUp_3;
			break;
		case 7:
			label = (TextBlock)target;
			break;
		case 8:
			langL = (TextBlock)target;
			break;
		case 9:
			lang = (ComboBox)target;
			lang.SelectionChanged += lang_SelectionChanged;
			break;
		case 10:
			copyleft = (TextBlock)target;
			break;
		case 11:
			themeL = (TextBlock)target;
			break;
		case 12:
			theme = (ComboBox)target;
			theme.SelectionChanged += theme_SelectionChanged;
			break;
		case 13:
			l = (ComboBoxItem)target;
			break;
		case 14:
			d = (ComboBoxItem)target;
			break;
		case 15:
			styleL = (TextBlock)target;
			break;
		case 16:
			style = (ComboBox)target;
			style.SelectionChanged += style_SelectionChanged;
			break;
		case 17:
			off = (ComboBoxItem)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}

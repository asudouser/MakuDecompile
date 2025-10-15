using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using Hardcodet.Wpf.TaskbarNotification;
using MakuTweakerNew.Properties;
using MicaWPF.Controls;
using MicaWPF.Core.Enums;
using MicaWPF.Core.Services;
using Microsoft.Win32;
using ModernWpf;
using ModernWpf.Controls;
using ModernWpf.Media.Animation;
using Newtonsoft.Json;

namespace MakuTweakerNew;

public class MainWindow : MicaWindow, IComponentConnector
{
	public static class Localization
	{
		public static Dictionary<string, Dictionary<string, string>> LoadLocalization(string language, string category)
		{
			string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "loc");
			string text = System.IO.Path.Combine(path, language + ".json");
			if (!File.Exists(text))
			{
				Settings.Default.lang = "en";
				throw new FileNotFoundException("Cannot find a " + text + " localization file.\nPlease reinstall MakuTweaker.\nLanguage has been changed to English.");
			}
			string value = File.ReadAllText(text);
			Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, string>>>> dictionary = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, string>>>>>(value);
			if (dictionary.ContainsKey("categories"))
			{
				Dictionary<string, Dictionary<string, Dictionary<string, string>>> dictionary2 = dictionary["categories"];
				if (dictionary2.ContainsKey(category))
				{
					return dictionary2[category];
				}
			}
			Settings.Default.lang = "en";
			throw new KeyNotFoundException($"Cannot find a \"{category}\" category in the {text} localization file.\nPlease reinstall MakuTweaker.\nLanguage has been changed to English.");
		}
	}

	private NavigationTransitionInfo _transitionInfo = null;

	private DispatcherTimer ExpRestart;

	private bool isAnimating = false;

	internal TextBlock status;

	internal ModernWpf.Controls.ListView Category;

	internal ModernWpf.Controls.ListViewItem c1;

	internal ModernWpf.Controls.ListViewItem c2;

	internal ModernWpf.Controls.ListViewItem c3;

	internal ModernWpf.Controls.ListViewItem c4;

	internal ModernWpf.Controls.ListViewItem c5;

	internal ModernWpf.Controls.ListViewItem c6;

	internal ModernWpf.Controls.ListViewItem c7;

	internal ModernWpf.Controls.ListViewItem c8;

	internal ModernWpf.Controls.ListViewItem c9;

	internal ModernWpf.Controls.ListViewItem c10;

	internal ModernWpf.Controls.ListViewItem c11;

	internal ModernWpf.Controls.ListViewItem c12;

	internal ModernWpf.Controls.ListViewItem c13;

	internal ModernWpf.Controls.Frame MainFrame;

	internal System.Windows.Shapes.Rectangle Separator;

	internal CommandBar ABCB;

	internal AppBarButton rexplorer;

	internal AppBarButton settingsButton;

	private bool _contentLoaded;

	public MainWindow()
	{
		InitializeComponent();
		if (checkWinVer() < 14393)
		{
			DialogResult dialogResult = System.Windows.Forms.MessageBox.Show("Your version of Windows is not supported. To use MakuTweaker, update your system to Windows 10 1607 or higher. Do you want to download MakuTweaker Legacy Windows Edition?\n\nВаша версия Windows неподдерживается. Для использования MakuTweaker, обновитесь до Windows 10 1607 или выше. Вы хотите скачать MakuTweaker для старых Windows?", "MakuTweaker", MessageBoxButtons.YesNo, MessageBoxIcon.Hand);
			if (dialogResult == System.Windows.Forms.DialogResult.Yes)
			{
				Process.Start(new ProcessStartInfo("https://adderly.top/mt")
				{
					UseShellExecute = true
				});
			}
			System.Windows.Application.Current.Shutdown();
		}
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		using (Stream stream = executingAssembly.GetManifestResourceStream("MakuTweakerNew.BuildLab.txt"))
		{
			using StreamReader streamReader = new StreamReader(stream);
			string text = streamReader.ReadToEnd();
		}
		ExpTimer();
		if (Settings.Default.firRun)
		{
			string name = CultureInfo.CurrentCulture.Name;
			string text2 = name;
			string text3 = text2;
			if (text3 == null)
			{
				goto IL_0183;
			}
			if (text3.StartsWith("uk-"))
			{
				Settings.Default.lang = "ua";
				Settings.Default.langSI = 2;
			}
			else
			{
				string text4 = text3;
				if (text4.StartsWith("ru-"))
				{
					Settings.Default.lang = "ru";
					Settings.Default.langSI = 1;
				}
				else
				{
					string text5 = text3;
					if (!text5.StartsWith("en-"))
					{
						goto IL_0183;
					}
					Settings.Default.lang = "en";
					Settings.Default.langSI = 0;
				}
			}
			goto IL_01a1;
		}
		string theme = Settings.Default.theme;
		WindowsTheme result;
		if (string.IsNullOrEmpty(theme) || theme == "Auto")
		{
			WindowsTheme currentTheme = MicaWPFServiceUtility.ThemeService.CurrentTheme;
			ApplyTheme(currentTheme);
			Settings.Default.theme = ((currentTheme == WindowsTheme.Dark) ? "Dark" : "Light");
			Settings.Default.Save();
		}
		else if (Enum.TryParse<WindowsTheme>(theme, out result))
		{
			ApplyTheme(result);
		}
		else
		{
			ApplyTheme(MicaWPFServiceUtility.ThemeService.CurrentTheme);
		}
		goto IL_02a5;
		IL_0183:
		Settings.Default.lang = "en";
		Settings.Default.langSI = 0;
		goto IL_01a1;
		IL_02a5:
		LoadLang(Settings.Default.lang);
		CheckForUpd();
		return;
		IL_01a1:
		Settings.Default.firRun = false;
		WindowsTheme currentTheme2 = MicaWPFServiceUtility.ThemeService.CurrentTheme;
		Settings.Default.theme = ((currentTheme2 == WindowsTheme.Dark) ? "Dark" : "Light");
		Settings.Default.firRun = false;
		Settings.Default.Save();
		ApplyTheme(currentTheme2);
		Settings.Default.Save();
		goto IL_02a5;
	}

	private void ApplyTheme(WindowsTheme theme)
	{
		MicaWPFServiceUtility.ThemeService.ChangeTheme(theme);
		if (theme == WindowsTheme.Dark)
		{
			ThemeManager.Current.ApplicationTheme = ApplicationTheme.Dark;
			base.Foreground = System.Windows.Media.Brushes.White;
			Separator.Stroke = System.Windows.Media.Brushes.White;
		}
		else
		{
			ThemeManager.Current.ApplicationTheme = ApplicationTheme.Light;
			base.Foreground = System.Windows.Media.Brushes.Black;
			Separator.Stroke = System.Windows.Media.Brushes.Black;
		}
	}

	private void ExpTimer()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		ExpRestart = new DispatcherTimer();
		ExpRestart.Interval = TimeSpan.FromMilliseconds(1000.0);
		ExpRestart.Tick += ExpRestart_Tick;
	}

	private void MicaWindow_Closing(object sender, CancelEventArgs e)
	{
		Settings.Default.b1 = false;
		Settings.Default.b2 = false;
		Settings.Default.b3 = false;
		Settings.Default.b4 = false;
		Settings.Default.b5 = false;
		Settings.Default.b6 = false;
		Settings.Default.b7 = false;
		Settings.Default.b8 = false;
		Settings.Default.b9 = false;
		Settings.Default.b10 = false;
		Settings.Default.b11 = false;
		Settings.Default.pwsh = false;
		Settings.Default.Save();
	}

	private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		_transitionInfo = new EntranceNavigationTransitionInfo();
		switch (Category.SelectedIndex)
		{
		case 0:
			MainFrame.Navigate(typeof(Explorer), null, _transitionInfo);
			break;
		case 1:
			MainFrame.Navigate(typeof(WindowsUpdate), null, _transitionInfo);
			break;
		case 2:
			MainFrame.Navigate(typeof(SysAndRec), null, _transitionInfo);
			break;
		case 3:
			MainFrame.Navigate(typeof(UWP), null, _transitionInfo);
			break;
		case 4:
			MainFrame.Navigate(typeof(Personalization), null, _transitionInfo);
			break;
		case 5:
			MainFrame.Navigate(typeof(ContextMenu), null, _transitionInfo);
			break;
		case 6:
			MainFrame.Navigate(typeof(Telemetry), null, _transitionInfo);
			break;
		case 7:
			MainFrame.Navigate(typeof(WindowsComponents), null, _transitionInfo);
			break;
		case 8:
			MainFrame.Navigate(typeof(Act), null, _transitionInfo);
			break;
		case 9:
			MainFrame.Navigate(typeof(AppInstall), null, _transitionInfo);
			break;
		case 10:
			MainFrame.Navigate(typeof(QuickSet), null, _transitionInfo);
			break;
		case 11:
			MainFrame.Navigate(typeof(SAT), null, _transitionInfo);
			break;
		case 12:
			MainFrame.Navigate(typeof(PCI), null, _transitionInfo);
			break;
		}
		Settings.Default.lastPage = Category.SelectedIndex;
		Settings.Default.Save();
	}

	private void MicaWindow_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
	}

	private void MicaWindow_PreviewKeyUp(object sender, System.Windows.Input.KeyEventArgs e)
	{
	}

	private void MicaWindow_Loaded(object sender, RoutedEventArgs e)
	{
		if (Settings.Default.satstart)
		{
			Category.SelectedIndex = 4;
		}
		else if (Settings.Default.lastPage == -1)
		{
			Category.SelectedIndex = 0;
		}
		else
		{
			Category.SelectedIndex = Settings.Default.lastPage;
		}
		Enum.TryParse<BackdropType>(Settings.Default.style, out var result);
		MicaWPFServiceUtility.ThemeService.EnableBackdrop(this, result);
	}

	public async void ChSt(string st)
	{
		if (isAnimating)
		{
			return;
		}
		try
		{
			isAnimating = true;
			AnimY(status, 300.0, 26.0, 0.0);
			status.Text = st;
			await Task.Delay(5000);
			AnimY(status, 300.0, 0.0, 33.0);
		}
		finally
		{
			isAnimating = false;
		}
	}

	public void LoadLang(string lang)
	{
		try
		{
			string language = Settings.Default.lang ?? "en";
			Dictionary<string, Dictionary<string, string>> dictionary = Localization.LoadLocalization(language, "base");
			c1.Content = dictionary["catname"]["expl"];
			c2.Content = dictionary["catname"]["wu"];
			c3.Content = dictionary["catname"]["sr"];
			c4.Content = dictionary["catname"]["uwp"];
			c5.Content = dictionary["catname"]["per"];
			c6.Content = dictionary["catname"]["cm"];
			c7.Content = dictionary["catname"]["tel"];
			c8.Content = dictionary["catname"]["stask"];
			c9.Content = dictionary["catname"]["act"];
			c10.Content = dictionary["catname"]["oth"];
			c11.Content = dictionary["catname"]["quick"];
			c12.Content = dictionary["catname"]["sat"];
			c13.Content = dictionary["catname"]["pci"];
			rexplorer.Label = dictionary["lowtabs"]["rexp"];
			settingsButton.Label = dictionary["lowtabs"]["set"];
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(ex.Message, "MakuTweaker Error", MessageBoxButton.OK, MessageBoxImage.Hand);
			System.Windows.Forms.Application.Restart();
			System.Windows.Application.Current.Shutdown();
		}
	}

	private void AnimY(UIElement element, double durationMilliseconds, double from, double to)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		double num = 16.0;
		if ((element.RenderTransform == null || !(element.RenderTransform is TranslateTransform { Y: var y })) && element.RenderTransform != null && element.RenderTransform is MatrixTransform { Matrix: var matrix })
		{
			num = ((Matrix)(ref matrix)).OffsetY;
		}
		DoubleAnimation animation = new DoubleAnimation
		{
			From = from,
			To = to,
			Duration = TimeSpan.FromMilliseconds(durationMilliseconds),
			EasingFunction = new QuinticEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
		if (element.RenderTransform == null || !(element.RenderTransform is TranslateTransform))
		{
			element.RenderTransform = new TranslateTransform();
		}
		TranslateTransform translateTransform2 = (TranslateTransform)element.RenderTransform;
		translateTransform2.BeginAnimation(TranslateTransform.YProperty, animation);
	}

	public void RebootNotify(int mode)
	{
		string message = string.Empty;
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = Localization.LoadLocalization(language, "base");
		Icon icon = new Icon(GetResourceStream("MakuTweakerNew.MakuT.ico"));
		TaskbarIcon _trayIcon = new TaskbarIcon
		{
			ToolTipText = "MakuTweaker",
			Icon = icon
		};
		switch (mode)
		{
		case 1:
			message = dictionary["def"]["rebnotify"];
			break;
		case 2:
			message = dictionary["def"]["rebnotifyexplorer"];
			break;
		case 3:
			message = dictionary["def"]["rebnotifysfc"];
			break;
		}
		_trayIcon.ShowBalloonTip("MakuTweaker", message, BalloonIcon.Warning);
		Task.Delay(8000).ContinueWith(delegate
		{
			((DispatcherObject)_trayIcon).Dispatcher.Invoke((Action)delegate
			{
				_trayIcon.Dispose();
			});
		});
	}

	private Stream GetResourceStream(string resourceName)
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		Stream manifestResourceStream = executingAssembly.GetManifestResourceStream(resourceName);
		if (manifestResourceStream == null)
		{
			throw new FileNotFoundException("Ресурс " + resourceName + " не найден.");
		}
		return manifestResourceStream;
	}

	private void settingsButton_Click(object sender, RoutedEventArgs e)
	{
		Category.SelectedIndex = -1;
		MainFrame.Navigate(typeof(SettingsAbout), null, _transitionInfo);
	}

	private void MainFrame_Navigated(object sender, NavigationEventArgs e)
	{
		if (Category.SelectedIndex == -1)
		{
			settingsButton.IsEnabled = false;
		}
		else
		{
			settingsButton.IsEnabled = true;
		}
	}

	public void expk()
	{
		Process process = new Process();
		ProcessStartInfo processStartInfo = new ProcessStartInfo();
		processStartInfo.FileName = "taskkill";
		processStartInfo.Arguments = "/F /IM explorer.exe";
		process.StartInfo = processStartInfo;
		process.Start();
	}

	private void ExpRestart_Tick(object sender, EventArgs e)
	{
		Process.Start("explorer.exe");
		ExpRestart.Stop();
	}

	private void rexplorer_Click(object sender, RoutedEventArgs e)
	{
		expk();
		ExpRestart.Start();
	}

	private async Task CheckForUpd()
	{
		int ThisBuild = int.Parse(new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("MakuTweakerNew.BuildNumber.txt")).ReadToEnd().Trim());
		string url = "https://raw.githubusercontent.com/AdderlyMark/MakuTweaker/refs/heads/main/ver.json";
		using HttpClient client = new HttpClient();
		try
		{
			HttpResponseMessage response = await client.GetAsync(url);
			response.EnsureSuccessStatusCode();
			string jsonString = await response.Content.ReadAsStringAsync();
			try
			{
				Dictionary<string, string> jsonData = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonString);
				if (!jsonData.ContainsKey("build"))
				{
					return;
				}
				string lb = jsonData["build"];
				if (int.Parse(lb) <= ThisBuild)
				{
					return;
				}
				Icon trayIcon = new Icon(GetResourceStream("MakuTweakerNew.MakuT.ico"));
				TaskbarIcon _trayIcon = new TaskbarIcon
				{
					ToolTipText = "MakuTweaker",
					Icon = trayIcon
				};
				if (Settings.Default.lang == "ru" || Settings.Default.lang == "ua" || Settings.Default.lang == "kz")
				{
					_trayIcon.ShowBalloonTip("MakuTweaker", "Доступно обновление MakuTweaker!\nНажмите на уведомление, чтобы перейти на страницу загрузки.", BalloonIcon.Info);
				}
				else
				{
					_trayIcon.ShowBalloonTip("MakuTweaker", "An update for MakuTweaker is available!\nClick the notification to go to the download page.", BalloonIcon.Info);
				}
				_trayIcon.TrayBalloonTipClicked += delegate
				{
					Process.Start(new ProcessStartInfo("https://adderly.top/makutweaker")
					{
						UseShellExecute = true
					});
				};
				Task.Delay(8000).ContinueWith(delegate
				{
					((DispatcherObject)_trayIcon).Dispatcher.Invoke((Action)delegate
					{
						_trayIcon.Dispose();
					});
				});
			}
			catch (JsonException)
			{
			}
		}
		catch (HttpRequestException)
		{
		}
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

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.9.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MakuTweaker;V5.0.23;component/mainwindow.xaml", UriKind.Relative);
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
			((MainWindow)target).Closing += MicaWindow_Closing;
			((MainWindow)target).PreviewKeyDown += MicaWindow_PreviewKeyDown;
			((MainWindow)target).PreviewKeyUp += MicaWindow_PreviewKeyUp;
			((MainWindow)target).Loaded += MicaWindow_Loaded;
			break;
		case 2:
			status = (TextBlock)target;
			break;
		case 3:
			Category = (ModernWpf.Controls.ListView)target;
			Category.SelectionChanged += ListView_SelectionChanged;
			break;
		case 4:
			c1 = (ModernWpf.Controls.ListViewItem)target;
			break;
		case 5:
			c2 = (ModernWpf.Controls.ListViewItem)target;
			break;
		case 6:
			c3 = (ModernWpf.Controls.ListViewItem)target;
			break;
		case 7:
			c4 = (ModernWpf.Controls.ListViewItem)target;
			break;
		case 8:
			c5 = (ModernWpf.Controls.ListViewItem)target;
			break;
		case 9:
			c6 = (ModernWpf.Controls.ListViewItem)target;
			break;
		case 10:
			c7 = (ModernWpf.Controls.ListViewItem)target;
			break;
		case 11:
			c8 = (ModernWpf.Controls.ListViewItem)target;
			break;
		case 12:
			c9 = (ModernWpf.Controls.ListViewItem)target;
			break;
		case 13:
			c10 = (ModernWpf.Controls.ListViewItem)target;
			break;
		case 14:
			c11 = (ModernWpf.Controls.ListViewItem)target;
			break;
		case 15:
			c12 = (ModernWpf.Controls.ListViewItem)target;
			break;
		case 16:
			c13 = (ModernWpf.Controls.ListViewItem)target;
			break;
		case 17:
			MainFrame = (ModernWpf.Controls.Frame)target;
			MainFrame.Navigated += MainFrame_Navigated;
			break;
		case 18:
			Separator = (System.Windows.Shapes.Rectangle)target;
			break;
		case 19:
			ABCB = (CommandBar)target;
			break;
		case 20:
			rexplorer = (AppBarButton)target;
			rexplorer.Click += rexplorer_Click;
			break;
		case 21:
			settingsButton = (AppBarButton)target;
			settingsButton.Click += settingsButton_Click;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}

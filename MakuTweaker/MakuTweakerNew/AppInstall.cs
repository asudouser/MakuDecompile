#define DEBUG
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Media;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using MakuTweakerNew.Properties;
using MicaWPF.Controls;
using ModernWpf.Controls;

namespace MakuTweakerNew;

public class AppInstall : System.Windows.Controls.Page, IComponentConnector
{
	private CancellationTokenSource cancl;

	private bool skipcur = false;

	private bool skipped = false;

	private bool isLoaded = false;

	private MainWindow mw = (MainWindow)Application.Current.MainWindow;

	internal TextBlock label;

	internal ModernWpf.Controls.ToggleSwitch a1;

	internal ModernWpf.Controls.ToggleSwitch a2;

	internal ModernWpf.Controls.ToggleSwitch a3;

	internal ModernWpf.Controls.ToggleSwitch a4;

	internal ModernWpf.Controls.ToggleSwitch a5;

	internal ModernWpf.Controls.ToggleSwitch a6;

	internal ModernWpf.Controls.ToggleSwitch a7;

	internal ModernWpf.Controls.ToggleSwitch a8;

	internal ModernWpf.Controls.ToggleSwitch a9;

	internal ModernWpf.Controls.ToggleSwitch a10;

	internal ModernWpf.Controls.ToggleSwitch a11;

	internal ModernWpf.Controls.ToggleSwitch a12;

	internal ModernWpf.Controls.ToggleSwitch a13;

	internal ModernWpf.Controls.ToggleSwitch a14;

	internal ModernWpf.Controls.ToggleSwitch a15;

	internal ModernWpf.Controls.ToggleSwitch a16;

	internal ModernWpf.Controls.ToggleSwitch a17;

	internal ModernWpf.Controls.ToggleSwitch a18;

	internal ModernWpf.Controls.ToggleSwitch a19;

	internal ModernWpf.Controls.ToggleSwitch a20;

	internal ModernWpf.Controls.ToggleSwitch a21;

	internal ModernWpf.Controls.ToggleSwitch a22;

	internal ModernWpf.Controls.ToggleSwitch a23;

	internal ModernWpf.Controls.ToggleSwitch a24;

	internal TextBlock t;

	internal ModernWpf.Controls.ProgressBar p;

	internal MicaWPF.Controls.Button start;

	internal MicaWPF.Controls.Button stop;

	internal MicaWPF.Controls.Button winget;

	internal MicaWPF.Controls.Button skip;

	private bool _contentLoaded;

	public AppInstall()
	{
		InitializeComponent();
		LoadLang();
		isLoaded = true;
	}

	private void LoadLang()
	{
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "app");
		Dictionary<string, Dictionary<string, string>> dictionary2 = MainWindow.Localization.LoadLocalization(language, "base");
		label.Text = dictionary["main"]["label"];
		start.Content = dictionary["main"]["start"];
		stop.Content = dictionary["main"]["stop"];
		skip.Content = dictionary["main"]["skip"];
		winget.Content = dictionary["main"]["winget"];
	}

	private async void start_Click(object sender, RoutedEventArgs e)
	{
		string languageCode = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> app = MainWindow.Localization.LoadLocalization(languageCode, "app");
		int count = 0;
		ModernWpf.Controls.ToggleSwitch[] array = new ModernWpf.Controls.ToggleSwitch[24]
		{
			a1, a2, a3, a4, a5, a6, a7, a8, a9, a10,
			a11, a12, a13, a14, a15, a16, a17, a18, a19, a20,
			a21, a22, a23, a24
		};
		foreach (ModernWpf.Controls.ToggleSwitch toggle in array)
		{
			if (toggle.IsOn)
			{
				count++;
			}
		}
		if (count > 0)
		{
			FadeOutAll();
			FadeIn(p, 300.0);
			FadeIn(t, 300.0);
			start.Visibility = Visibility.Collapsed;
			winget.Visibility = Visibility.Collapsed;
			skip.Visibility = Visibility.Visible;
			stop.Visibility = Visibility.Visible;
			cancl = new CancellationTokenSource();
			CancellationToken token = cancl.Token;
			t.Text = $"{app["status"]["inst"]} | 0/{count}";
			mw.Category.IsEnabled = false;
			mw.ABCB.IsEnabled = false;
			p.Maximum = count;
			p.Value = 0.0;
			await Task.Delay(300);
			(ModernWpf.Controls.ToggleSwitch toggle, string packageName)[] appPackages = new(ModernWpf.Controls.ToggleSwitch, string)[24]
			{
				(a1, "Google.Chrome"),
				(a2, "Telegram.TelegramDesktop"),
				(a3, "7zip.7zip"),
				(a4, "Valve.Steam"),
				(a5, "Discord.Discord"),
				(a6, "OBSProject.OBSStudio"),
				(a7, "VideoLAN.VLC"),
				(a8, "clsid2.mpc-hc"),
				(a9, "voidtools.Everything"),
				(a10, "Spotify.Spotify"),
				(a11, "dotPDN.PaintDotNet"),
				(a12, "qBittorrent.qBittorrent"),
				(a13, "Mozilla.Firefox"),
				(a14, "Vivaldi.Vivaldi"),
				(a15, "XP8LVTC3LTSFN3"),
				(a16, "HandBrake.HandBrake"),
				(a17, "ByteDance.CapCut"),
				(a18, "Audacity.Audacity"),
				(a19, "AnyDesk.AnyDesk"),
				(a20, "ShareX.ShareX"),
				(a21, "RamenSoftware.Windhawk"),
				(a22, "CrystalDewWorld.CrystalDiskInfo"),
				(a23, "PrismLauncher.PrismLauncher"),
				(a24, "Notepad++.Notepad++")
			};
			(ModernWpf.Controls.ToggleSwitch toggle, string packageName)[] array2 = appPackages;
			for (int j = 0; j < array2.Length; j++)
			{
				var (toggle2, packageName) = array2[j];
				if (token.IsCancellationRequested)
				{
					t.Text = app["status"]["instC"];
					break;
				}
				if (toggle2.IsOn)
				{
					t.Text = $"{app["status"]["inst"]} | {packageName} | {p.Value}/{count}";
					if (!(await InstallApp(packageName, token)))
					{
						t.Text = app["status"]["instC"];
						p.ShowError = true;
						break;
					}
					p.Value++;
				}
			}
			FadeInAll();
			FadeOut(p, 300.0);
			FadeOut(t, 300.0);
			start.Visibility = Visibility.Visible;
			winget.Visibility = Visibility.Visible;
			skip.Visibility = Visibility.Collapsed;
			stop.Visibility = Visibility.Collapsed;
			mw.Category.IsEnabled = true;
			mw.ABCB.IsEnabled = true;
			if (!token.IsCancellationRequested)
			{
				t.Text = app["status"]["instS"];
				SystemSounds.Asterisk.Play();
			}
		}
		else
		{
			mw.ChSt(app["status"]["havent"]);
			SystemSounds.Asterisk.Play();
		}
	}

	private async Task<bool> InstallApp(string packageName, CancellationToken token)
	{
		string languageCode = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> app = MainWindow.Localization.LoadLocalization(languageCode, "app");
		ProcessStartInfo startInfo = new ProcessStartInfo
		{
			FileName = "powershell.exe",
			Arguments = "-Command winget install " + packageName + " --accept-source-agreements",
			WindowStyle = ProcessWindowStyle.Hidden,
			CreateNoWindow = true,
			UseShellExecute = false,
			RedirectStandardError = true
		};
		try
		{
			Process process = new Process
			{
				StartInfo = startInfo
			};
			try
			{
				DateTime startTime = DateTime.Now;
				skipped = false;
				skipcur = false;
				process.Start();
				while (!process.HasExited)
				{
					await Task.Delay(100);
					if (!token.IsCancellationRequested && !skipcur)
					{
						continue;
					}
					try
					{
						if (!process.HasExited)
						{
							process.Kill(entireProcessTree: true);
							await process.WaitForExitAsync();
						}
					}
					catch (Exception ex)
					{
						Exception ex2 = ex;
						Debug.WriteLine("Ошибка при завершении процесса: " + ex2.Message);
					}
					skipped = skipcur;
					skipcur = false;
					return !token.IsCancellationRequested;
				}
				string errorOutput = await process.StandardError.ReadToEndAsync();
				await Task.Run(delegate
				{
					process.WaitForExit();
				});
				DateTime endTime = DateTime.Now;
				if ((endTime - startTime).TotalSeconds < 5.0)
				{
					MessageBox.Show(app["main"]["toofastD1"] + packageName + app["main"]["toofastD2"], "MakuTweaker", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
				if (!string.IsNullOrWhiteSpace(errorOutput))
				{
					if (errorOutput.Contains("CommandNotFoundException"))
					{
						MessageBox.Show(app["main"]["wgerr"], "MakuTweaker", MessageBoxButton.OK, MessageBoxImage.Hand);
						return false;
					}
					MessageBox.Show(app["main"]["apperr1"] + packageName + app["main"]["apperr2"], "MakuTweaker", MessageBoxButton.OK, MessageBoxImage.Hand);
				}
			}
			finally
			{
				if (process != null)
				{
					((IDisposable)process).Dispose();
				}
			}
		}
		catch (Exception ex3)
		{
			MessageBox.Show("Error:\n\n" + ex3.Message, "MakuTweaker", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		return true;
	}

	private void FadeIn(UIElement element, double durationSeconds)
	{
		DoubleAnimation animation = new DoubleAnimation
		{
			From = 0.0,
			To = 1.0,
			Duration = TimeSpan.FromMilliseconds(durationSeconds),
			EasingFunction = new QuadraticEase
			{
				EasingMode = EasingMode.EaseIn
			}
		};
		element.BeginAnimation(UIElement.OpacityProperty, animation);
	}

	private void FadeOut(UIElement element, double durationSeconds)
	{
		DoubleAnimation animation = new DoubleAnimation
		{
			From = 1.0,
			To = 0.0,
			Duration = TimeSpan.FromMilliseconds(durationSeconds),
			EasingFunction = new QuadraticEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
		element.BeginAnimation(UIElement.OpacityProperty, animation);
	}

	private void FadeOutAll()
	{
		ModernWpf.Controls.ToggleSwitch[] array = new ModernWpf.Controls.ToggleSwitch[24]
		{
			a1, a2, a3, a4, a5, a6, a7, a8, a9, a10,
			a11, a12, a13, a14, a15, a16, a17, a18, a19, a20,
			a21, a22, a23, a24
		};
		foreach (ModernWpf.Controls.ToggleSwitch toggleSwitch in array)
		{
			FadeOut(toggleSwitch, 300.0);
			toggleSwitch.IsEnabled = false;
		}
	}

	private void FadeInAll()
	{
		ModernWpf.Controls.ToggleSwitch[] array = new ModernWpf.Controls.ToggleSwitch[24]
		{
			a1, a2, a3, a4, a5, a6, a7, a8, a9, a10,
			a11, a12, a13, a14, a15, a16, a17, a18, a19, a20,
			a21, a22, a23, a24
		};
		foreach (ModernWpf.Controls.ToggleSwitch toggleSwitch in array)
		{
			FadeIn(toggleSwitch, 300.0);
			toggleSwitch.IsEnabled = true;
		}
	}

	private void stop_Click(object sender, RoutedEventArgs e)
	{
		cancl?.Cancel();
	}

	private async void skip_Click(object sender, RoutedEventArgs e)
	{
		skipcur = true;
	}

	private void winget_Click(object sender, RoutedEventArgs e)
	{
		ProcessStartInfo startInfo = new ProcessStartInfo
		{
			FileName = "ms-windows-store://pdp/?productId=9NBLGGH4NNS1",
			UseShellExecute = true
		};
		Process process = new Process
		{
			StartInfo = startInfo
		};
		process.Start();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.9.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MakuTweaker;V5.0.23;component/appinstall.xaml", UriKind.Relative);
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
			a1 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 3:
			a2 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 4:
			a3 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 5:
			a4 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 6:
			a5 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 7:
			a6 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 8:
			a7 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 9:
			a8 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 10:
			a9 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 11:
			a10 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 12:
			a11 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 13:
			a12 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 14:
			a13 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 15:
			a14 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 16:
			a15 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 17:
			a16 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 18:
			a17 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 19:
			a18 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 20:
			a19 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 21:
			a20 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 22:
			a21 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 23:
			a22 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 24:
			a23 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 25:
			a24 = (ModernWpf.Controls.ToggleSwitch)target;
			break;
		case 26:
			t = (TextBlock)target;
			break;
		case 27:
			p = (ModernWpf.Controls.ProgressBar)target;
			break;
		case 28:
			start = (MicaWPF.Controls.Button)target;
			start.Click += start_Click;
			break;
		case 29:
			stop = (MicaWPF.Controls.Button)target;
			stop.Click += stop_Click;
			break;
		case 30:
			winget = (MicaWPF.Controls.Button)target;
			winget.Click += winget_Click;
			break;
		case 31:
			skip = (MicaWPF.Controls.Button)target;
			skip.Click += skip_Click;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}

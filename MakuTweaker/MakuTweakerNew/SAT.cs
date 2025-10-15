using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using MakuTweakerNew.Properties;
using MicaWPF.Controls;

namespace MakuTweakerNew;

public class SAT : Page, IComponentConnector
{
	private bool isLoaded = false;

	internal TextBlock label;

	internal TextBlock sat;

	internal MicaWPF.Controls.TextBox mins;

	internal TextBlock hours;

	internal MicaWPF.Controls.Button cancel;

	internal MicaWPF.Controls.Button shut;

	internal Slider time;

	internal TextBlock os;

	internal TextBlock oned;

	internal MicaWPF.Controls.Button tenM;

	internal MicaWPF.Controls.Button threeM;

	internal MicaWPF.Controls.Button oneH;

	internal MicaWPF.Controls.Button twoH;

	internal MicaWPF.Controls.Button fourH;

	internal MicaWPF.Controls.Button sixH;

	private bool _contentLoaded;

	public SAT()
	{
		InitializeComponent();
		LoadLang();
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "sat");
		int.TryParse(mins.Text, out var result);
		hours.Text = dictionary["main"]["minho"] + Math.Round((double)result / 60.0, 2);
		isLoaded = true;
	}

	private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		e.Handled = !e.Text.All(char.IsDigit);
	}

	private void time_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		mins.Text = Math.Round(time.Value * 5.0).ToString();
	}

	private void mins_TextChanged(object sender, TextChangedEventArgs e)
	{
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "sat");
		int.TryParse(mins.Text, out var result);
		hours.Text = dictionary["main"]["minho"] + Math.Round((double)result / 60.0, 2);
	}

	private void mins_GotFocus(object sender, RoutedEventArgs e)
	{
		((DispatcherObject)mins).Dispatcher.InvokeAsync((Action)delegate
		{
			mins.SelectAll();
		}, (DispatcherPriority)5);
	}

	private void tenM_Click(object sender, RoutedEventArgs e)
	{
		Process.Start("C:\\Windows\\System32\\shutdown.exe", " -s -t 600");
	}

	private void threeM_Click(object sender, RoutedEventArgs e)
	{
		Process.Start("C:\\Windows\\System32\\shutdown.exe", " -s -t 1800");
	}

	private void oneH_Click(object sender, RoutedEventArgs e)
	{
		Process.Start("C:\\Windows\\System32\\shutdown.exe", " -s -t 3600");
	}

	private void twoH_Click(object sender, RoutedEventArgs e)
	{
		Process.Start("C:\\Windows\\System32\\shutdown.exe", " -s -t 7200");
	}

	private void fourH_Click(object sender, RoutedEventArgs e)
	{
		Process.Start("C:\\Windows\\System32\\shutdown.exe", " -s -t 14400");
	}

	private void sixH_Click(object sender, RoutedEventArgs e)
	{
		Process.Start("C:\\Windows\\System32\\shutdown.exe", " -s -t 21600");
	}

	private void shut_Click(object sender, RoutedEventArgs e)
	{
		double num = Convert.ToDouble(mins.Text);
		double num2 = Convert.ToDouble(60);
		Process.Start("C:\\Windows\\System32\\shutdown.exe", " -s -t " + Convert.ToString(num * num2));
	}

	private void cancel_Click(object sender, RoutedEventArgs e)
	{
		Process.Start("C:\\Windows\\System32\\shutdown.exe", " -a");
	}

	private void LoadLang()
	{
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "sat");
		label.Text = dictionary["main"]["label"];
		sat.Text = dictionary["main"]["info"];
		hours.Text = dictionary["main"]["minho"];
		os.Text = dictionary["main"]["os"];
		oned.Text = dictionary["main"]["oned"];
		tenM.Content = dictionary["main"]["tenM"];
		threeM.Content = dictionary["main"]["threeM"];
		oneH.Content = dictionary["main"]["oneH"];
		twoH.Content = dictionary["main"]["twoH"];
		fourH.Content = dictionary["main"]["fourH"];
		sixH.Content = dictionary["main"]["sixH"];
		shut.Content = dictionary["main"]["b1"];
		cancel.Content = dictionary["main"]["b2"];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.9.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MakuTweaker;V5.0.23;component/sat.xaml", UriKind.Relative);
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
			sat = (TextBlock)target;
			break;
		case 3:
			mins = (MicaWPF.Controls.TextBox)target;
			mins.PreviewTextInput += TextBox_PreviewTextInput;
			mins.TextChanged += mins_TextChanged;
			mins.GotFocus += mins_GotFocus;
			break;
		case 4:
			hours = (TextBlock)target;
			break;
		case 5:
			cancel = (MicaWPF.Controls.Button)target;
			cancel.Click += cancel_Click;
			break;
		case 6:
			shut = (MicaWPF.Controls.Button)target;
			shut.Click += shut_Click;
			break;
		case 7:
			time = (Slider)target;
			time.ValueChanged += time_ValueChanged;
			break;
		case 8:
			os = (TextBlock)target;
			break;
		case 9:
			oned = (TextBlock)target;
			break;
		case 10:
			tenM = (MicaWPF.Controls.Button)target;
			tenM.Click += tenM_Click;
			break;
		case 11:
			threeM = (MicaWPF.Controls.Button)target;
			threeM.Click += threeM_Click;
			break;
		case 12:
			oneH = (MicaWPF.Controls.Button)target;
			oneH.Click += oneH_Click;
			break;
		case 13:
			twoH = (MicaWPF.Controls.Button)target;
			twoH.Click += twoH_Click;
			break;
		case 14:
			fourH = (MicaWPF.Controls.Button)target;
			fourH.Click += fourH_Click;
			break;
		case 15:
			sixH = (MicaWPF.Controls.Button)target;
			sixH.Click += sixH_Click;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}

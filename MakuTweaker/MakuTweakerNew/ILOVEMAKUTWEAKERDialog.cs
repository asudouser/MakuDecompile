using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using MakuTweakerNew.Properties;
using ModernWpf.Controls;

namespace MakuTweakerNew;

public class ILOVEMAKUTWEAKERDialog : ContentDialog, IComponentConnector
{
	internal StackPanel stp;

	internal TextBlock textBlock;

	internal TextBox ILOVEMAKUTWEAKER;

	private bool _contentLoaded;

	public TaskCompletionSource<int> TaskCompletionSource { get; private set; }

	public ILOVEMAKUTWEAKERDialog(string app)
	{
		InitializeComponent();
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "uwp");
		Run item = new Run
		{
			Text = $"{dictionary["main"]["suredialogT1"]} {app} {dictionary["main"]["suredialogT2"]}\n",
			FontSize = 14.0,
			FontFamily = new FontFamily("Segoe UI")
		};
		Run item2 = new Run
		{
			Text = dictionary["main"]["suredialogT3"] + "\n",
			FontSize = 14.0,
			FontFamily = new FontFamily("Segoe UI")
		};
		Run item3 = new Run
		{
			Text = (dictionary["main"]["suredialogT4"] ?? ""),
			FontSize = 18.0,
			FontFamily = new FontFamily("Segoe UI Semibold")
		};
		base.CloseButtonText = dictionary["main"]["suredialogNS"];
		textBlock.Inlines.Add(item);
		textBlock.Inlines.Add(new LineBreak());
		textBlock.Inlines.Add(item2);
		textBlock.Inlines.Add(new LineBreak());
		textBlock.Inlines.Add(item3);
		textBlock.TextAlignment = TextAlignment.Left;
		TaskCompletionSource = new TaskCompletionSource<int>();
	}

	private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (ILOVEMAKUTWEAKER.Text == "ILOVEMAKUTWEAKER")
		{
			base.PrimaryButtonText = "OK";
		}
		else
		{
			base.PrimaryButtonText = string.Empty;
		}
	}

	private void CloseDialog(int result)
	{
		TaskCompletionSource.SetResult(result);
		Hide();
	}

	private void ContentDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
	{
		CloseDialog(1);
	}

	private void ContentDialog_CloseButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
	{
		CloseDialog(0);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.9.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MakuTweaker;V5.0.23;component/ilovemakutweakerdialog.xaml", UriKind.Relative);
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
			((ILOVEMAKUTWEAKERDialog)target).PrimaryButtonClick += ContentDialog_PrimaryButtonClick;
			((ILOVEMAKUTWEAKERDialog)target).CloseButtonClick += ContentDialog_CloseButtonClick;
			break;
		case 2:
			stp = (StackPanel)target;
			break;
		case 3:
			textBlock = (TextBlock)target;
			break;
		case 4:
			ILOVEMAKUTWEAKER = (TextBox)target;
			ILOVEMAKUTWEAKER.TextChanged += TextBox_TextChanged;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}

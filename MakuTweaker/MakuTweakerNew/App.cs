using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using MakuTweakerNew.Properties;

namespace MakuTweakerNew;

public class App : Application
{
	private readonly string logFolder = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

	private bool _contentLoaded;

	protected override void OnStartup(StartupEventArgs e)
	{
		Environment.SetEnvironmentVariable("LHM_NO_RING0", "1");
		base.OnStartup(e);
	}

	public App()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		base.DispatcherUnhandledException += new DispatcherUnhandledExceptionEventHandler(OnDispatcherUnhandledException);
		AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
		TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
	}

	private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
	{
		HandleCrash("Unhandled UI Exception", e.Exception, 2);
		e.Handled = true;
	}

	private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
		HandleCrash("Unhandled Critical Exception", e.ExceptionObject as Exception, 1);
	}

	private void OnUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
	{
		HandleCrash("Unhandled Task Exception", e.Exception, 3);
		e.SetObserved();
	}

	private void HandleCrash(string errorType, Exception? ex, int exitCode)
	{
		if (ex != null)
		{
			Exception ex2 = ex.InnerException ?? ex;
			string text = $"MakuTweaker {Settings.Default.ver} Crash [{DateTime.Now:yyyy-MM-dd HH:mm:ss}]\n{errorType}\n\n" + GetExceptionDetails(ex2);
			try
			{
				Directory.CreateDirectory(logFolder);
				string path = Path.Combine(logFolder, $"makutw-crash_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt");
				string text2 = "If MakuTweaker crashed through no fault of your own, please report this crash in the chat:\r\nhttps://t.me/adderlychat\n\nЕсли MakuTweaker крашнулся не по вашей вине, то, пожалуйста, сообщите об этом краше в чат:\r\nhttps://t.me/adderlychat";
				text = text + "\n\n" + text2;
				File.WriteAllText(path, text);
				MessageBox.Show("Unfortunately, MakuTweaker Has Crashed! :(\n\nError: " + ex2.Message + "\n\nCrash Log Saved To Desktop.", "MakuTweaker Crash", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			catch
			{
				MessageBox.Show("Unfortunately, MakuTweaker Has Crashed! :(\n\nError: " + ex2.Message + "\n\nCrash Log Failed to Save.", "MakuTweaker Crash", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			Application.Current.Shutdown(exitCode);
		}
	}

	private string GetExceptionDetails(Exception ex)
	{
		return $"[Message]\n{ex.Message}\n\n[StackTrace]\n{ex.StackTrace}\n\n[TargetSite]\n{ex.TargetSite}\n\n[Data]\n{((ex.Data.Count > 0) ? string.Join(", ", ex.Data.Keys) : "No Data")}\n\n";
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.9.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			base.StartupUri = new Uri("MainWindow.xaml", UriKind.Relative);
			Uri resourceLocator = new Uri("/MakuTweaker;V5.0.23;component/app.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[STAThread]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.9.0")]
	public static void Main()
	{
		App app = new App();
		app.InitializeComponent();
		app.Run();
	}
}

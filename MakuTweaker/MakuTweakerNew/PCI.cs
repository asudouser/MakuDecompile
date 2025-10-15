using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using MakuTweakerNew.Properties;
using Microsoft.Win32;

namespace MakuTweakerNew;

public class PCI : Page, IComponentConnector
{
	public struct RECT
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	public static class NvmlWrapper
	{
		[DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int nvmlInit_v2();

		[DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int nvmlShutdown();

		[DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int nvmlDeviceGetHandleByIndex_v2(int index, out nint device);

		[DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int nvmlDeviceGetPowerUsage(nint device, out uint powerMilliwatts);

		[DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int nvmlDeviceGetTemperature(nint device, int sensorType, out uint temp);

		public static double TryGetGpuPowerWatts(int index = 0)
		{
			try
			{
				if (nvmlInit_v2() != 0)
				{
					return -1.0;
				}
				if (nvmlDeviceGetHandleByIndex_v2(index, out var device) != 0)
				{
					return -1.0;
				}
				if (nvmlDeviceGetPowerUsage(device, out var powerMilliwatts) != 0)
				{
					return -1.0;
				}
				nvmlShutdown();
				return (double)powerMilliwatts / 1000.0;
			}
			catch
			{
				return -1.0;
			}
		}

		public static double TryGetGpuTemperature(int index = 0)
		{
			try
			{
				if (nvmlInit_v2() != 0)
				{
					return -1.0;
				}
				if (nvmlDeviceGetHandleByIndex_v2(index, out var device) != 0)
				{
					return -1.0;
				}
				if (nvmlDeviceGetTemperature(device, 0, out var temp) != 0)
				{
					return -1.0;
				}
				nvmlShutdown();
				return temp;
			}
			catch
			{
				return -1.0;
			}
		}
	}

	private bool isLoaded = false;

	private bool isNotify = true;

	private bool isbycheck = false;

	private MainWindow mw = (MainWindow)Application.Current.MainWindow;

	private List<GpuInfo> _gpus = new List<GpuInfo>();

	private List<StorageInfo> _storageDevices = new List<StorageInfo>();

	internal TextBlock label;

	internal TextBlock labelcpu;

	internal TextBlock cpul;

	internal TextBlock cpue;

	internal TextBlock cpucorel;

	internal TextBlock cpucore;

	internal TextBlock threadsl;

	internal TextBlock threads;

	internal TextBlock corespeedl;

	internal TextBlock corespeed;

	internal TextBlock l3cashl;

	internal TextBlock l3cash;

	internal TextBlock labelRAM;

	internal TextBlock raml;

	internal TextBlock rama;

	internal TextBlock ddrl;

	internal TextBlock ddre;

	internal TextBlock freql;

	internal TextBlock freq;

	internal TextBlock MOTHERBOARD;

	internal TextBlock mbnamel;

	internal TextBlock mbname;

	internal TextBlock biosverl;

	internal TextBlock biosver;

	internal TextBlock biosdatel;

	internal TextBlock biosdate;

	internal TextBlock video;

	internal TextBlock videol;

	internal TextBlock videon;

	internal TextBlock vraml;

	internal TextBlock vram;

	internal ComboBox videoComboBox;

	internal TextBlock ssdLabel;

	internal TextBlock ssdnLabel;

	internal TextBlock ssdnValue;

	internal TextBlock ssdcLabel;

	internal TextBlock ssdcValue;

	internal ComboBox ssdComboBox;

	internal TextBlock benchmarkLabel;

	internal Button startBenchmarkButton;

	internal Button lookresults;

	internal TextBlock benchmarkResultText;

	private bool _contentLoaded;

	public PCI()
	{
		Environment.SetEnvironmentVariable("LHM_NO_RING0", "1");
		InitializeComponent();
		base.PreviewKeyDown += PCI_PreviewKeyDown;
		LoadLang();
		ShowRamInfo();
		ShowCpuInfo();
		ShowCpuExtraInfo();
		ShowMotherboardInfo();
		LoadGpuList();
		LoadStorageList();
		isLoaded = true;
	}

	[DllImport("user32.dll")]
	private static extern bool PrintWindow(nint hwnd, nint hDC, uint nFlags);

	[DllImport("user32.dll")]
	private static extern nint GetWindowDC(nint hWnd);

	[DllImport("user32.dll")]
	private static extern int ReleaseDC(nint hWnd, nint hDC);

	[DllImport("user32.dll")]
	private static extern bool GetWindowRect(nint hWnd, out RECT lpRect);

	private void PCI_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		if ((int)e.Key == 94)
		{
			SaveDataToTxt();
		}
		if ((Keyboard.IsKeyDown((Key)118) || Keyboard.IsKeyDown((Key)119)) && (int)e.Key == 62)
		{
			SaveDataToTxt();
			e.Handled = true;
		}
		if ((int)e.Key == 91 || (int)e.Key == 3)
		{
			CaptureBenchmarkScreenshot();
		}
	}

	private void TakeWindowScreenshot()
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		Window mainWindow = Application.Current.MainWindow;
		nint handle = new WindowInteropHelper(mainWindow).Handle;
		int num = GetWindowLong(handle, -16);
		int dwNewLong = num & -12582913 & -262145 & -524289 & -131073 & -65537;
		SetWindowLong(handle, -16, dwNewLong);
		SetWindowPos(handle, IntPtr.Zero, 0, 0, 0, 0, 39u);
		Thread.Sleep(60);
		GetWindowRect(handle, out var lpRect);
		int width = lpRect.Right - lpRect.Left;
		int height = lpRect.Bottom - lpRect.Top;
		using (Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
		{
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				nint hdc = graphics.GetHdc();
				PrintWindow(handle, hdc, 0u);
				graphics.ReleaseHdc(hdc);
			}
			try
			{
				BitmapSource image = Imaging.CreateBitmapSourceFromHBitmap(bitmap.GetHbitmap(), IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
				Clipboard.SetImage(image);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message ?? "", "MakuTweaker", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "MakuTweaker Screenshots");
			Directory.CreateDirectory(text);
			string filename = Path.Combine(text, $"screenshot_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.jpg");
			bitmap.Save(filename, ImageFormat.Jpeg);
			MessageBox.Show("The screenshot has been saved on your desktop in the *MakuTweaker Screenshots* folder\nand also copied to the clipboard!\n\nСкриншот сохранён на рабочем столе в папке *MakuTweaker Screenshots*\nА также скопирован в буфер обмена!", "Сохранено", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		SetWindowLong(handle, -16, num);
		SetWindowPos(handle, IntPtr.Zero, 0, 0, 0, 0, 39u);
		[DllImport("user32.dll", EntryPoint = "GetWindowLong")]
		static extern int GetWindowLong(nint hWnd, int nIndex);
		[DllImport("user32.dll", EntryPoint = "GetWindowRect")]
		static extern bool GetWindowRect(nint hWnd, out RECT lpRect);
		[DllImport("user32.dll", EntryPoint = "PrintWindow")]
		static extern bool PrintWindow(nint hwnd, nint hdcBlt, uint nFlags);
		[DllImport("user32.dll", EntryPoint = "SetWindowLong")]
		static extern int SetWindowLong(nint hWnd, int nIndex, int dwNewLong);
		[DllImport("user32.dll", EntryPoint = "SetWindowPos")]
		static extern bool SetWindowPos(nint hWnd, nint hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
	}

	private void CaptureBenchmarkScreenshot()
	{
		if (benchmarkResultText == null)
		{
			TakeWindowScreenshot();
			return;
		}
		string text = benchmarkResultText.Text;
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "pci");
		string oldValue = dictionary["main"]["f2tip"];
		string text2 = text.Replace(oldValue, "").Trim();
		benchmarkResultText.Text = text2;
		((DispatcherObject)Application.Current).Dispatcher.Invoke((DispatcherPriority)7, (Delegate)(Action)delegate
		{
		});
		TakeWindowScreenshot();
		benchmarkResultText.Text = text;
	}

	private async void StartBenchmarkButton_Click(object sender, RoutedEventArgs e)
	{
		startBenchmarkButton.IsEnabled = false;
		Dictionary<string, Dictionary<string, string>> pci = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "pci");
		bool isMultithreaded = Keyboard.IsKeyDown((Key)118) || Keyboard.IsKeyDown((Key)119);
		benchmarkResultText.Text = (isMultithreaded ? (pci["main"]["running_multicore"] ?? "") : (pci["main"]["running"] ?? ""));
		(double score, long ElapsedMilliseconds) result = await Task.Run(delegate
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			long num = 0L;
			if (isMultithreaded)
			{
				int processorCount = Environment.ProcessorCount;
				long[] threadOps = new long[processorCount];
				Parallel.For(0, processorCount, new ParallelOptions
				{
					MaxDegreeOfParallelism = processorCount
				}, delegate(int i)
				{
					double num7 = 1.000001 + (double)i * 1E-05;
					double num8 = 1.000002 + (double)i * 2E-05;
					long num9 = 1234567 + i;
					long num10 = 0L;
					Random random2 = new Random(i * 37 + Environment.TickCount);
					while (stopwatch.ElapsedMilliseconds < 10000)
					{
						for (int j = 0; j < 200000; j++)
						{
							num7 = Math.Sin(num7) * Math.Cos(num8) + Math.Sqrt(Math.Abs(num7 + num8));
							num8 = num7 * 0.999999 + num8 * 1E-06 + random2.NextDouble();
							num9 = (num9 * 1664525 + 1013904223) & 0xFFFFFFFFu;
							num10 += 3;
						}
					}
					threadOps[i] = num10;
				});
				num = threadOps.Sum();
			}
			else
			{
				double num2 = 1.000001;
				double num3 = 1.000002;
				long num4 = 1234567L;
				long num5 = 0L;
				Random random = new Random(Environment.TickCount);
				while (stopwatch.ElapsedMilliseconds < 10000)
				{
					for (int num6 = 0; num6 < 200000; num6++)
					{
						num2 = Math.Sin(num2) * Math.Cos(num3) + Math.Sqrt(Math.Abs(num2 + num3));
						num3 = num2 * 0.999999 + num3 * 1E-06 + random.NextDouble();
						num4 = (num4 * 1664525 + 1013904223) & 0xFFFFFFFFu;
						num5 += 3;
					}
				}
				num = num5;
			}
			stopwatch.Stop();
			double totalSeconds = stopwatch.Elapsed.TotalSeconds;
			double item = (double)num / totalSeconds / 100000.0;
			return (score: item, ElapsedMilliseconds: stopwatch.ElapsedMilliseconds);
		});
		string scoreText = $"{result.score:N0}";
		benchmarkResultText.Text = (isMultithreaded ? $"{pci["main"]["test1multi"]} {pci["main"]["f2tip"]}\n{pci["main"]["test2"]} {scoreText} {pci["main"]["test3"]}" : $"{pci["main"]["test1"]} {pci["main"]["f2tip"]}\n{pci["main"]["test2"]} {scoreText} {pci["main"]["test3"]}");
		startBenchmarkButton.IsEnabled = true;
	}

	public double GetGpuPowerUsageFallback(string gpuName)
	{
		try
		{
			if (gpuName.Contains("NVIDIA", StringComparison.OrdinalIgnoreCase))
			{
				double num = NvmlWrapper.TryGetGpuPowerWatts();
				if (num > 0.0)
				{
					return num;
				}
			}
			return GetGpuEstimatedTdp(gpuName);
		}
		catch (Exception)
		{
			return 0.0;
		}
	}

	private double GetGpuEstimatedTdp(string name)
	{
		if (name.Contains("3050"))
		{
			return 115.0;
		}
		if (name.Contains("3060"))
		{
			return 170.0;
		}
		if (name.Contains("3070"))
		{
			return 220.0;
		}
		if (name.Contains("3080"))
		{
			return 320.0;
		}
		if (name.Contains("1030"))
		{
			return 30.0;
		}
		if (name.Contains("A770"))
		{
			return 225.0;
		}
		return 100.0;
	}

	private void PCI_Unloaded(object sender, RoutedEventArgs e)
	{
	}

	private void DeleteDriverFile(string fileName)
	{
		try
		{
			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception)
		{
		}
	}

	private void LoadLang()
	{
		string language = Settings.Default.lang ?? "en";
		Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(language, "pci");
		label.Text = dictionary["main"]["label"];
		labelcpu.Text = dictionary["main"]["processorlabel"];
		cpul.Text = dictionary["main"]["processorname"];
		cpucorel.Text = dictionary["main"]["processorcores"];
		threadsl.Text = dictionary["main"]["processorthr"];
		corespeedl.Text = dictionary["main"]["processorfreq"];
		l3cashl.Text = dictionary["main"]["processorcache"];
		labelRAM.Text = dictionary["main"]["ramlabel"];
		raml.Text = dictionary["main"]["ramtotal"];
		ddrl.Text = dictionary["main"]["ramddr"];
		freql.Text = dictionary["main"]["ramfreq"];
		MOTHERBOARD.Text = dictionary["main"]["mblabel"];
		mbnamel.Text = dictionary["main"]["mbname"];
		biosverl.Text = dictionary["main"]["mbver"];
		biosdatel.Text = dictionary["main"]["mbdate"];
		video.Text = dictionary["main"]["vlabel"];
		videol.Text = dictionary["main"]["vname"];
		vraml.Text = dictionary["main"]["vmem"];
		ssdLabel.Text = dictionary["main"]["ssdl"];
		ssdnLabel.Text = dictionary["main"]["sname"];
		ssdcLabel.Text = dictionary["main"]["smem"];
		benchmarkLabel.Text = dictionary["main"]["benchtitle"];
		startBenchmarkButton.Content = dictionary["main"]["benchbutton"];
		benchmarkResultText.Text = dictionary["main"]["benchtip"];
		lookresults.Content = dictionary["main"]["lookresulbutton"];
	}

	private void ShowCpuInfo()
	{
		try
		{
			string text = "Unknown";
			int num = 0;
			int num2 = 0;
			using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("select Name, NumberOfCores, NumberOfLogicalProcessors from Win32_Processor"))
			{
				foreach (ManagementBaseObject item in managementObjectSearcher.Get())
				{
					text = item["Name"]?.ToString()?.Trim() ?? text;
					num += Convert.ToInt32(item["NumberOfCores"]);
					num2 += Convert.ToInt32(item["NumberOfLogicalProcessors"]);
				}
			}
			cpue.Text = text ?? "";
			cpucore.Text = $"{num}";
			threads.Text = $"{num2}";
		}
		catch (Exception ex)
		{
			cpue.Text = ex.Message ?? "";
			cpucore.Text = "N/A";
			threads.Text = "N/A";
		}
	}

	private void ShowCpuExtraInfo()
	{
		try
		{
			int num = 0;
			int num2 = 0;
			using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("select MaxClockSpeed, L3CacheSize from Win32_Processor"))
			{
				foreach (ManagementBaseObject item in managementObjectSearcher.Get())
				{
					num = Convert.ToInt32(item["MaxClockSpeed"]);
					num2 += Convert.ToInt32(item["L3CacheSize"]);
				}
			}
			double value = Math.Round((double)num2 / 1024.0, 1);
			double value2 = Math.Round((double)num / 1000.0, 2);
			corespeed.Text = $"{value2} GHz";
			l3cash.Text = $"{value} MB";
		}
		catch (Exception ex)
		{
			corespeed.Text = ex.Message ?? "";
			l3cash.Text = "N/A";
		}
	}

	private void ShowRamInfo()
	{
		try
		{
			double num = 0.0;
			int num2 = 0;
			int num3 = 0;
			using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT Capacity, MemoryType, SMBIOSMemoryType, Speed FROM Win32_PhysicalMemory"))
			{
				foreach (ManagementBaseObject item in managementObjectSearcher.Get())
				{
					if (item["Capacity"] != null)
					{
						num += Convert.ToDouble(item["Capacity"]) / 1073741824.0;
					}
					if (item["SMBIOSMemoryType"] != null)
					{
						num2 = Convert.ToInt32(item["SMBIOSMemoryType"]);
					}
					if (item["Speed"] != null)
					{
						num3 = Convert.ToInt32(item["Speed"]);
					}
				}
			}
			if (1 == 0)
			{
			}
			string text = num2 switch
			{
				20 => "DDR", 
				21 => "DDR2", 
				22 => "DDR2 FB-DIMM", 
				24 => "DDR3", 
				26 => "DDR4", 
				27 => "LPDDR", 
				28 => "LPDDR2", 
				29 => "LPDDR3", 
				30 => "LPDDR4", 
				31 => "DDR5", 
				32 => "LPDDR5", 
				33 => "LPDDR5X", 
				34 => "LPDDR5", 
				35 => "LPDDR5X", 
				_ => "Unknown", 
			};
			if (1 == 0)
			{
			}
			string text2 = text;
			int num4 = num3;
			if (text2.StartsWith("LPDDR5") && num3 > 7000)
			{
				num4 = 6400;
			}
			else if (text2.Contains("DDR4") && num3 > 4000)
			{
				num4 /= 2;
			}
			else if (text2.Contains("DDR3") && num3 > 3000)
			{
				num4 /= 2;
			}
			if (text2 == "Unknown" && num3 > 7000)
			{
				num4 = (int)Math.Round((double)num3 * 0.75);
			}
			rama.Text = $"{Math.Round(num, 1)} GB";
			ddre.Text = text2;
			freq.Text = $"{num4} MHz";
		}
		catch (Exception ex)
		{
			rama.Text = "Unknown: " + ex.Message;
			ddre.Text = "N/A";
			freq.Text = "N/A";
		}
	}

	private void ShowMotherboardInfo()
	{
		try
		{
			using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT Product, Manufacturer FROM Win32_BaseBoard"))
			{
				foreach (ManagementBaseObject item in managementObjectSearcher.Get())
				{
					string text = item["Product"]?.ToString() ?? "Unknown";
					string text2 = item["Manufacturer"]?.ToString() ?? "Unknown";
					mbname.Text = text2 + " " + text;
				}
			}
			using ManagementObjectSearcher managementObjectSearcher2 = new ManagementObjectSearcher("SELECT SMBIOSBIOSVersion, ReleaseDate FROM Win32_BIOS");
			foreach (ManagementBaseObject item2 in managementObjectSearcher2.Get())
			{
				string text3 = item2["SMBIOSBIOSVersion"]?.ToString() ?? "Unknown";
				string text4 = item2["ReleaseDate"]?.ToString() ?? "";
				string text5 = "Unknown";
				if (!string.IsNullOrEmpty(text4) && text4.Length >= 8)
				{
					string value = text4.Substring(0, 4);
					string value2 = text4.Substring(4, 2);
					string value3 = text4.Substring(6, 2);
					text5 = $"{value3}.{value2}.{value}";
				}
				biosver.Text = text3;
				biosdate.Text = text5;
			}
		}
		catch (Exception ex)
		{
			mbname.Text = ex.Message ?? "";
			biosver.Text = "N/A";
			biosdate.Text = "N/A";
		}
	}

	private void LoadStorageList()
	{
		try
		{
			_storageDevices = StorageHelper.GetAllStorageDevices();
			ssdComboBox.Items.Clear();
			if (_storageDevices.Count == 0)
			{
				ssdnValue.Text = "N/A";
				ssdcValue.Text = "N/A";
				return;
			}
			for (int i = 0; i < _storageDevices.Count; i++)
			{
				string value = ((!string.IsNullOrWhiteSpace(_storageDevices[i].Name)) ? _storageDevices[i].Name : $"Drive #{i + 1}");
				ssdComboBox.Items.Add($"{i + 1}. {value}");
			}
			ssdComboBox.SelectedIndex = 0;
			UpdateStorageInfo(0);
		}
		catch (Exception)
		{
			ssdnValue.Text = "N/A";
			ssdcValue.Text = "N/A";
		}
	}

	private void SSDComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (ssdComboBox.SelectedIndex >= 0)
		{
			UpdateStorageInfo(ssdComboBox.SelectedIndex);
		}
	}

	private void UpdateStorageInfo(int index)
	{
		if (index >= 0 && index < _storageDevices.Count)
		{
			StorageInfo storageInfo = _storageDevices[index];
			ssdnValue.Text = storageInfo.Name;
			ssdcValue.Text = storageInfo.CapacityFormatted;
		}
	}

	private void LoadGpuList()
	{
		try
		{
			_gpus = GpuHelper.GetAllGpus();
			videoComboBox.Items.Clear();
			if (_gpus.Count == 0)
			{
				videon.Text = "N/A";
				vram.Text = "N/A";
				return;
			}
			for (int i = 0; i < _gpus.Count; i++)
			{
				string value = ((!string.IsNullOrWhiteSpace(_gpus[i].Name)) ? _gpus[i].Name : $"GPU #{i + 1}");
				videoComboBox.Items.Add($"{i + 1}. {value}");
			}
			videoComboBox.SelectedIndex = 0;
			UpdateGpuInfo(0);
		}
		catch (Exception)
		{
			videon.Text = "N/A";
			vram.Text = "N/A";
		}
	}

	private void VideoComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (videoComboBox.SelectedIndex >= 0)
		{
			UpdateGpuInfo(videoComboBox.SelectedIndex);
		}
	}

	private void UpdateGpuInfo(int index)
	{
		if (index >= 0 && index < _gpus.Count)
		{
			GpuInfo gpuInfo = _gpus[index];
			videon.Text = gpuInfo.Name;
			vram.Text = gpuInfo.VRamFormatted;
		}
	}

	private void LookResults_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = "https://adderly.top/makubench",
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message ?? "", "MakuTweaker", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void SaveDataToTxt()
	{
		try
		{
			Dictionary<string, Dictionary<string, string>> dictionary = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "pci");
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "TXT File| *.txt",
				Title = "MakuTweaker",
				FileName = "MakuTweaker System Info.txt"
			};
			if (saveFileDialog.ShowDialog() != true)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("MakuTweaker // MarkAdderly");
			stringBuilder.AppendLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
			handler.AppendLiteral("=== ");
			handler.AppendFormatted(dictionary["main"]["processorlabel"]);
			handler.AppendLiteral(" ===");
			stringBuilder3.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder2);
			handler.AppendFormatted(dictionary["main"]["processorname"]);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(cpue.Text);
			stringBuilder4.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder2);
			handler.AppendFormatted(dictionary["main"]["processorcores"]);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(cpucore.Text);
			stringBuilder5.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder2);
			handler.AppendFormatted(dictionary["main"]["processorthr"]);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(threads.Text);
			stringBuilder6.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder2);
			handler.AppendFormatted(dictionary["main"]["processorfreq"]);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(corespeed.Text);
			stringBuilder7.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder2);
			handler.AppendFormatted(dictionary["main"]["processorcache"]);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(l3cash.Text);
			stringBuilder8.AppendLine(ref handler);
			stringBuilder.AppendLine();
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
			handler.AppendLiteral("=== ");
			handler.AppendFormatted(dictionary["main"]["ramlabel"]);
			handler.AppendLiteral(" ===");
			stringBuilder9.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder10 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder2);
			handler.AppendFormatted(dictionary["main"]["ramtotal"]);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(rama.Text);
			stringBuilder10.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder11 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder2);
			handler.AppendFormatted(dictionary["main"]["ramddr"]);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(ddre.Text);
			stringBuilder11.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder12 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder2);
			handler.AppendFormatted(dictionary["main"]["ramfreq"]);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(freq.Text);
			stringBuilder12.AppendLine(ref handler);
			stringBuilder.AppendLine();
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder13 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
			handler.AppendLiteral("=== ");
			handler.AppendFormatted(dictionary["main"]["mblabel"]);
			handler.AppendLiteral(" ===");
			stringBuilder13.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder14 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder2);
			handler.AppendFormatted(dictionary["main"]["mbname"]);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(mbname.Text);
			stringBuilder14.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder15 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder2);
			handler.AppendFormatted(dictionary["main"]["mbver"]);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(biosver.Text);
			stringBuilder15.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder16 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder2);
			handler.AppendFormatted(dictionary["main"]["mbdate"]);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(biosdate.Text);
			stringBuilder16.AppendLine(ref handler);
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder17 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
			handler.AppendLiteral("=== ");
			handler.AppendFormatted(dictionary["main"]["vlabel"]);
			handler.AppendLiteral(" ===");
			stringBuilder17.AppendLine(ref handler);
			if (_gpus.Count == 0)
			{
				stringBuilder.AppendLine("No GPU found");
			}
			else
			{
				for (int i = 0; i < _gpus.Count; i++)
				{
					GpuInfo gpuInfo = _gpus[i];
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder18 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(3, 2, stringBuilder2);
					handler.AppendLiteral("[");
					handler.AppendFormatted(i + 1);
					handler.AppendLiteral("] ");
					handler.AppendFormatted(gpuInfo.Name);
					stringBuilder18.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder19 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder2);
					handler.AppendFormatted(dictionary["main"]["vmem"]);
					handler.AppendLiteral(" ");
					handler.AppendFormatted(gpuInfo.VRamFormatted);
					stringBuilder19.AppendLine(ref handler);
					stringBuilder.AppendLine();
				}
			}
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder20 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
			handler.AppendLiteral("=== ");
			handler.AppendFormatted(dictionary["main"]["ssdl"]);
			handler.AppendLiteral(" ===");
			stringBuilder20.AppendLine(ref handler);
			for (int j = 0; j < _storageDevices.Count; j++)
			{
				StorageInfo storageInfo = _storageDevices[j];
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder21 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(3, 2, stringBuilder2);
				handler.AppendLiteral("[");
				handler.AppendFormatted(j + 1);
				handler.AppendLiteral("] ");
				handler.AppendFormatted(storageInfo.Name);
				stringBuilder21.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder22 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder2);
				handler.AppendFormatted(dictionary["main"]["smem"]);
				handler.AppendLiteral(" ");
				handler.AppendFormatted(storageInfo.CapacityFormatted);
				stringBuilder22.AppendLine(ref handler);
				stringBuilder.AppendLine();
			}
			stringBuilder.AppendLine();
			File.WriteAllText(saveFileDialog.FileName, stringBuilder.ToString(), Encoding.UTF8);
			MessageBox.Show("System information saved successfully!\nСистемная информация была успешно сохранена!", "MakuTweaker", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message ?? "", "Error", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.9.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MakuTweaker;V5.0.23;component/pci.xaml", UriKind.Relative);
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
			labelcpu = (TextBlock)target;
			break;
		case 3:
			cpul = (TextBlock)target;
			break;
		case 4:
			cpue = (TextBlock)target;
			break;
		case 5:
			cpucorel = (TextBlock)target;
			break;
		case 6:
			cpucore = (TextBlock)target;
			break;
		case 7:
			threadsl = (TextBlock)target;
			break;
		case 8:
			threads = (TextBlock)target;
			break;
		case 9:
			corespeedl = (TextBlock)target;
			break;
		case 10:
			corespeed = (TextBlock)target;
			break;
		case 11:
			l3cashl = (TextBlock)target;
			break;
		case 12:
			l3cash = (TextBlock)target;
			break;
		case 13:
			labelRAM = (TextBlock)target;
			break;
		case 14:
			raml = (TextBlock)target;
			break;
		case 15:
			rama = (TextBlock)target;
			break;
		case 16:
			ddrl = (TextBlock)target;
			break;
		case 17:
			ddre = (TextBlock)target;
			break;
		case 18:
			freql = (TextBlock)target;
			break;
		case 19:
			freq = (TextBlock)target;
			break;
		case 20:
			MOTHERBOARD = (TextBlock)target;
			break;
		case 21:
			mbnamel = (TextBlock)target;
			break;
		case 22:
			mbname = (TextBlock)target;
			break;
		case 23:
			biosverl = (TextBlock)target;
			break;
		case 24:
			biosver = (TextBlock)target;
			break;
		case 25:
			biosdatel = (TextBlock)target;
			break;
		case 26:
			biosdate = (TextBlock)target;
			break;
		case 27:
			video = (TextBlock)target;
			break;
		case 28:
			videol = (TextBlock)target;
			break;
		case 29:
			videon = (TextBlock)target;
			break;
		case 30:
			vraml = (TextBlock)target;
			break;
		case 31:
			vram = (TextBlock)target;
			break;
		case 32:
			videoComboBox = (ComboBox)target;
			videoComboBox.SelectionChanged += VideoComboBox_SelectionChanged;
			break;
		case 33:
			ssdLabel = (TextBlock)target;
			break;
		case 34:
			ssdnLabel = (TextBlock)target;
			break;
		case 35:
			ssdnValue = (TextBlock)target;
			break;
		case 36:
			ssdcLabel = (TextBlock)target;
			break;
		case 37:
			ssdcValue = (TextBlock)target;
			break;
		case 38:
			ssdComboBox = (ComboBox)target;
			ssdComboBox.SelectionChanged += SSDComboBox_SelectionChanged;
			break;
		case 39:
			benchmarkLabel = (TextBlock)target;
			break;
		case 40:
			startBenchmarkButton = (Button)target;
			startBenchmarkButton.Click += StartBenchmarkButton_Click;
			break;
		case 41:
			lookresults = (Button)target;
			lookresults.Click += LookResults_Click;
			break;
		case 42:
			benchmarkResultText = (TextBlock)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}

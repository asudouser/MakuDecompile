using System;
using System.Collections.Generic;
using System.Management;
using SharpGen.Runtime;
using Vortice.DXGI;

namespace MakuTweakerNew;

public static class GpuHelper
{
	public static List<GpuInfo> GetAllGpus()
	{
		List<GpuInfo> list = new List<GpuInfo>();
		try
		{
			using IDXGIFactory1 iDXGIFactory = DXGI.CreateDXGIFactory1<IDXGIFactory1>();
			int num = 0;
			while (true)
			{
				try
				{
					iDXGIFactory.EnumAdapters1((uint)num, out var adapterOut);
					if (adapterOut == null)
					{
						break;
					}
					using (adapterOut)
					{
						AdapterDescription1 description = adapterOut.Description1;
						string text = description.Description?.Trim() ?? "";
						if (text.Contains("Microsoft Basic Render Driver", StringComparison.OrdinalIgnoreCase))
						{
							num++;
							continue;
						}
						if (string.IsNullOrWhiteSpace(text) || text.Equals("Null", StringComparison.OrdinalIgnoreCase))
						{
							num++;
							continue;
						}
						list.Add(new GpuInfo
						{
							Name = text,
							VRamBytes = description.DedicatedVideoMemory
						});
					}
					num++;
					continue;
				}
				catch (SharpGenException)
				{
				}
				break;
			}
		}
		catch (Exception)
		{
			return FallbackToWmi();
		}
		return (list.Count > 0) ? list : FallbackToWmi();
	}

	private static List<GpuInfo> FallbackToWmi()
	{
		List<GpuInfo> list = new List<GpuInfo>();
		try
		{
			using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT Name, AdapterRAM FROM Win32_VideoController");
			foreach (ManagementBaseObject item in managementObjectSearcher.Get())
			{
				string name = item["Name"]?.ToString() ?? "Unknown GPU";
				ulong vRamBytes = ((item["AdapterRAM"] != null) ? Convert.ToUInt64(item["AdapterRAM"]) : 0);
				list.Add(new GpuInfo
				{
					Name = name,
					VRamBytes = vRamBytes
				});
			}
		}
		catch
		{
		}
		return list;
	}
}

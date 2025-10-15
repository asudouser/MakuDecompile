using System;
using System.Collections.Generic;
using System.Management;
using System.Text.RegularExpressions;

namespace MakuTweakerNew;

public static class StorageHelper
{
	public static List<StorageInfo> GetAllStorageDevices()
	{
		List<StorageInfo> list = new List<StorageInfo>();
		Dictionary<string, ulong> dictionary = new Dictionary<string, ulong>();
		try
		{
			ManagementScope managementScope = new ManagementScope("\\\\.\\root\\microsoft\\windows\\storage");
			managementScope.Connect();
			using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(managementScope, new ObjectQuery("SELECT DeviceId, TotalBytesWritten FROM MSFT_PhysicalDisk"));
			foreach (ManagementBaseObject item in managementObjectSearcher.Get())
			{
				string text = item["DeviceId"]?.ToString() ?? string.Empty;
				ulong value = 0uL;
				if (item["TotalBytesWritten"] != null)
				{
					value = Convert.ToUInt64(item["TotalBytesWritten"]);
				}
				if (!string.IsNullOrEmpty(text))
				{
					dictionary[text] = value;
				}
			}
		}
		catch (Exception)
		{
		}
		try
		{
			using ManagementObjectSearcher managementObjectSearcher2 = new ManagementObjectSearcher("SELECT Caption, Size, DeviceID FROM Win32_DiskDrive");
			foreach (ManagementBaseObject item2 in managementObjectSearcher2.Get())
			{
				string text2 = item2["Caption"]?.ToString() ?? "Unknown Device";
				ulong num = ((item2["Size"] != null) ? Convert.ToUInt64(item2["Size"]) : 0);
				string text3 = item2["DeviceID"]?.ToString() ?? "";
				if (num != 0L && !text2.Contains("Virtual", StringComparison.OrdinalIgnoreCase) && !text2.Contains("iSCSI", StringComparison.OrdinalIgnoreCase))
				{
					string value2 = Regex.Match(text3, "\\d+$").Value;
					ulong totalBytesWritten = 0uL;
					if (!string.IsNullOrEmpty(value2) && dictionary.ContainsKey(value2))
					{
						totalBytesWritten = dictionary[value2];
					}
					string devicePath = text3.Replace("PHYSICALDRIVE", "PhysicalDrive", StringComparison.OrdinalIgnoreCase);
					list.Add(new StorageInfo
					{
						Name = text2,
						CapacityBytes = num,
						DevicePath = devicePath,
						TotalBytesWritten = totalBytesWritten
					});
				}
			}
		}
		catch (Exception)
		{
		}
		return list;
	}
}

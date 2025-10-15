namespace MakuTweakerNew;

public class StorageInfo
{
	public string Name { get; set; } = string.Empty;

	public ulong CapacityBytes { get; set; }

	public string CapacityFormatted => FormatBytes(CapacityBytes);

	public string DevicePath { get; set; } = string.Empty;

	public ulong TotalBytesWritten { get; set; }

	public string TotalBytesWrittenFormatted => FormatBytes(TotalBytesWritten);

	private static string FormatBytes(ulong bytes)
	{
		string[] array = new string[5] { "B", "KB", "MB", "GB", "TB" };
		double num = bytes;
		int num2 = 0;
		if (bytes == 0)
		{
			return "N/A";
		}
		while (num >= 1024.0 && num2 < array.Length - 1)
		{
			num2++;
			num /= 1024.0;
		}
		return $"{num:0.##} {array[num2]}";
	}
}

namespace MakuTweakerNew;

public class GpuInfo
{
	public string Name { get; set; } = string.Empty;

	public ulong VRamBytes { get; set; }

	public string VRamFormatted => FormatBytes(VRamBytes);

	public string LHMName { get; set; } = string.Empty;

	private static string FormatBytes(ulong bytes)
	{
		string[] array = new string[5] { "B", "KB", "MB", "GB", "TB" };
		double num = bytes;
		int num2 = 0;
		while (num >= 1024.0 && num2 < array.Length - 1)
		{
			num2++;
			num /= 1024.0;
		}
		return $"{num:0.##} {array[num2]}";
	}
}

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MakuTyper.Properties;

namespace MakuTyper;

public class Form1 : Form
{
	private string fname = "Text.txt";

	private readonly string header = "MakuTyper";

	private bool flg_change;

	private bool flg_newfile = true;

	public string[] args;

	private int count;

	private int start = 0;

	private int msgerror = 0;

	private IContainer components = null;

	private Timer timer2;

	private Timer timer6;

	private Timer timer4;

	private Timer timer1;

	private Timer timer5;

	private OpenFileDialog openFileDialog2;

	private FontDialog fontDialog1;

	private OpenFileDialog openFileDialog1;

	private SaveFileDialog saveFileDialog2;

	private SaveFileDialog saveFileDialog1;

	private MenuStrip menuStrip1;

	private ToolStripMenuItem файлToolStripMenuItem;

	private ToolStripMenuItem открытьФайлToolStripMenuItem;

	private ToolStripMenuItem открытьФайлВANSIToolStripMenuItem;

	private ToolStripMenuItem сохранитьToolStripMenuItem;

	private ToolStripMenuItem сохранитьКакToolStripMenuItem;

	private ToolStripMenuItem автосохранениеToolStripMenuItem;

	private ToolStripMenuItem правкаToolStripMenuItem;

	private ToolStripMenuItem копироватьToolStripMenuItem;

	private ToolStripMenuItem вставитьToolStripMenuItem;

	private ToolStripMenuItem вырезатьToolStripMenuItem;

	private ToolStripMenuItem выделитьВсёToolStripMenuItem;

	private ToolStripMenuItem видToolStripMenuItem;

	private ToolStripMenuItem другоеToolStripMenuItem;

	private ToolStripMenuItem отменитьToolStripMenuItem;

	private ToolStripMenuItem вернутьToolStripMenuItem;

	private ToolStripMenuItem настройкиШрифтаToolStripMenuItem;

	private ToolStripMenuItem параметрыToolStripMenuItem;

	private ToolStripMenuItem увеличитьПрозрачностьToolStripMenuItem;

	private ToolStripMenuItem уменьшитьПрозрачностьToolStripMenuItem;

	private ToolStripMenuItem поддержатьРазработчикаToolStripMenuItem;

	private StatusStrip statusStrip1;

	private Button button1;

	private Label label13;

	private Label label14;

	private Label label12;

	private Label label11;

	private Label label2;

	private Label label3;

	private Label label6;

	private Label label5;

	public RichTextBox richTextBox1;

	private Label label7;

	private Panel panel1;

	private CheckBox autosave;

	private Label label15;

	private CheckBox border;

	private ComboBox lang;

	private Label label16;

	private Label label17;

	private TrackBar trackBar1;

	private CheckBox dark3;

	private CheckBox dark4;

	private CheckBox dark2;

	private CheckBox dark1;

	private Label label18;

	private CheckBox biden;

	private CheckBox autohide;

	private CheckBox hideclose;

	private CheckBox autoselect;

	private CheckBox hideset;

	private CheckBox topmost;

	private Label label19;

	private ToolStripMenuItem сохранитьКакВANSIToolStripMenuItem;

	private ContextMenuStrip contextMenuStrip1;

	private ToolStripMenuItem сохранитьToolStripMenuItem2;

	private ToolStripMenuItem toolStripMenuItem1;

	private ToolStripMenuItem копироватьToolStripMenuItem2;

	private ToolStripMenuItem вставитьToolStripMenuItem1;

	private ToolStripMenuItem toolStripMenuItem2;

	private ToolStripMenuItem выделитьВсеToolStripMenuItem;

	private ToolStripMenuItem вырезатьВсёToolStripMenuItem;

	private ToolStripMenuItem копироватьВсёToolStripMenuItem;

	private Timer timer3;

	private ToolStripMenuItem оПрограммеToolStripMenuItem;

	private ToolStripMenuItem открытьЭтотЖеФайлВANSIToolStripMenuItem;

	private Timer autosel;

	private ToolStripMenuItem заменаТекстаToolStripMenuItem;

	private TextBox replace;

	private Label label4;

	private Label label8;

	private Button replacen;

	private Button button2;

	private ToolStripMenuItem найтиТекстToolStripMenuItem;

	private Timer context;

	private ToolStripMenuItem открытьПоследнийФайлToolStripMenuItem;

	private CheckBox last;

	private Label label1;

	private Label label9;

	private Button button3;

	private Button button4;

	private ToolStripMenuItem темыToolStripMenuItem;

	private ToolStripMenuItem toolStripMenuItem3;

	private ToolStripMenuItem youTubeToolStripMenuItem;

	private ToolStripMenuItem catppuccinToolStripMenuItem;

	private ToolStripMenuItem firefoxAlpenglowToolStripMenuItem;

	private ToolStripMenuItem gogoanimesToolStripMenuItem;

	private ToolStripMenuItem discordToolStripMenuItem;

	private ToolStripMenuItem spotifyToolStripMenuItem;

	private ToolStripMenuItem telegramToolStripMenuItem;

	private ToolStripMenuItem osuToolStripMenuItem;

	private ToolStripMenuItem fLStudioToolStripMenuItem;

	private ToolStripMenuItem chatGPTToolStripMenuItem;

	private ToolStripMenuItem microsoftWordToolStripMenuItem;

	private ToolStripMenuItem microsoftPowerpointToolStripMenuItem;

	private ToolStripMenuItem microsoftExcelToolStripMenuItem;

	private ToolStripMenuItem windows7BSODToolStripMenuItem;

	private ToolStripMenuItem windows8BSODToolStripMenuItem;

	private ToolStripMenuItem portalEndingToolStripMenuItem;

	private ToolStripMenuItem radminVPNToolStripMenuItem;

	private ToolStripMenuItem melodyne4ToolStripMenuItem;

	private ToolStripMenuItem открытьЭтотЖеФайлВUTF8ToolStripMenuItem;

	private Label label10;

	private Label label20;

	private RadioButton handwrite;

	private RadioButton voice1;

	private RadioButton around1;

	private RadioButton readno;

	private Label label21;

	private ToolStripMenuItem вставитьНумерациюToolStripMenuItem;

	private ToolStripMenuItem отОдногоДоДесяти110ToolStripMenuItem;

	private ToolStripMenuItem отОдногоДоДвадцати110ToolStripMenuItem;

	private ToolStripMenuItem отОдногоДоТридцати130ToolStripMenuItem;

	private ToolStripMenuItem отОдногоДоПятидесяти150ToolStripMenuItem;

	private Label label22;

	private CheckBox proce;

	private Label label23;

	private Label label24;

	private ToolStripMenuItem alternateToolStripMenuItem;

	private ToolStripMenuItem openFileToolStripMenuItem;

	private CheckBox alter;

	private CheckBox fulls;

	private CheckBox sizeb;

	private ToolStripMenuItem временныйТекстToolStripMenuItem;

	private ToolStripMenuItem открытьВременныйТекстToolStripMenuItem;

	private NotifyIcon notify;

	private RadioButton handwriteslo;

	private ToolStripMenuItem заменитьТекстНаПустуюСтрокуToolStripMenuItem;

	private TextBox find;

	public Form1()
	{
		flg_change = false;
		InitializeComponent();
		richTextBox1.KeyDown += richTextBox1_KeyDown;
		richTextBox1.KeyPress += richTextBox1_KeyPress;
		flg_change = false;
		args = Environment.GetCommandLineArgs();
		int lineFromCharIndex = richTextBox1.GetLineFromCharIndex(richTextBox1.SelectionStart);
		int firstCharIndexFromLine = richTextBox1.GetFirstCharIndexFromLine(lineFromCharIndex);
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		if (commandLineArgs.Length > 1)
		{
			fname = commandLineArgs[1];
			richTextBox1.Clear();
			using (StreamReader streamReader = new StreamReader(fname))
			{
				richTextBox1.Text = streamReader.ReadToEnd();
				flg_newfile = false;
				flg_change = false;
			}
			richTextBox1.SelectionStart = 0;
			richTextBox1.SelectionLength = 0;
		}
		if (Settings.Default.language == 0)
		{
			saveFileDialog1.Filter = "Текстовой документ (*.txt)|*.txt|AdderlyTyper файл (*.fwt)|*.fwt|Файл Сценария VBS (*.VBS)|*.vbs|Файл Сценария Windows (*.bat)|*.bat|Файл конфигурации (*.ini)|*.ini|Файл реестра Windows (*.reg)|*.reg|Файл темы Windows (*.theme)|*.theme|Все файлы (*.*)|*.*";
			openFileDialog1.Filter = "TXT и FWT |*.txt; *.fwt|Текстовой документ (*.txt)|*.txt|AdderlyTyper файл (*.fwt)|*.fwt|Файл Сценария VBS (*.VBS)|*.vbs|Файл Сценария Windows (*.bat)|*.bat|Файл конфигурации (*.ini)|*.ini|Файл реестра Windows (*.reg)|*.reg|Файл темы Windows (*.theme)|*.theme|Все файлы (*.*)|*.*";
		}
		else if (Settings.Default.language == 1)
		{
			saveFileDialog1.Filter = "Текстовий документ (*.txt)|*.txt|AdderlyTyper файл (*.fwt)|*.fwt|Файл Сценарія VBS (*.VBS)|*.vbs|Файл Сценарія Windows (*.bat)|*.bat|Файл конфігурації (*.ini)|*.ini|Файл реєстру Windows (*.reg)|*.reg|Файл теми Windows (*.theme)|*.theme|Всі файли (*.*)|*.*";
			openFileDialog1.Filter = "TXT і FWT |*.txt; *.fwt|Текстовий документ (*.txt)|*.txt|AdderlyTyper файл (*.fwt)|*.fwt|Файл Сценарія VBS (*.VBS)| *.vbs|Файл Сценарія Windows (*.bat)|*.bat|Файл конфігурації (*.ini)|*.ini|Файл реєстру Windows (*.reg)|*.reg|Файл теми Windows (*.theme) |*.theme|Всі файли (*.*)|*.*";
		}
		else if (Settings.Default.language == 2)
		{
			saveFileDialog1.Filter = "Text Document (*.txt)|*.txt|AdderlyTyper File (*.fwt)|*.fwt|VBS Script File (*.VBS)|*.vbs|Windows Script File (*.bat)|*.bat|Configuration file (*.ini)|*.ini|Windows registry file (*.reg)|*.reg|Windows theme file (*.theme)|*.theme|All files (*.*)|*.*";
			openFileDialog1.Filter = "TXT and FWT |*.txt; *.fwt|Text Document (*.txt)|*.txt|AdderlyTyper File (*.fwt)|*.fwt|VBS Script File (*.VBS)| *.vbs|Windows Script File (*.bat)|*.bat|Configuration File (*.ini)|*.ini|Windows Registry File (*.reg)|*.reg|Windows Theme File (*.theme) |*.theme|All files (*.*)|*.*";
		}
		else if (Settings.Default.language == 3)
		{
			saveFileDialog1.Filter = "Text Document (*.txt)|*.txt|AdderlyTyper File (*.fwt)|*.fwt|VBS Script File (*.VBS)|*.vbs|Windows Script File (*.bat)|*.bat|Configuration file (*.ini)|*.ini|Windows registry file (*.reg)|*.reg|Windows theme file (*.theme)|*.theme|All files (*.*)|*.*";
			openFileDialog1.Filter = "TXT and FWT |*.txt; *.fwt|Text Document (*.txt)|*.txt|AdderlyTyper File (*.fwt)|*.fwt|VBS Script File (*.VBS)| *.vbs|Windows Script File (*.bat)|*.bat|Configuration File (*.ini)|*.ini|Windows Registry File (*.reg)|*.reg|Windows Theme File (*.theme) |*.theme|All files (*.*)|*.*";
		}
		Text = header + " - " + Path.GetFileName(fname);
		timer1.Start();
		timer4.Start();
		timer1.Interval = 100;
		timer2.Start();
		timer2.Interval = 100;
		label2.Text = richTextBox1.TextLength.ToString();
		label5.Text = richTextBox1.Lines.Length.ToString();
		CalcTextPos();
		flg_change = false;
	}

	private void SaveFile()
	{
		try
		{
			if (flg_newfile)
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "TXT (*.txt)|*.txt|AdderlyTyper (*.fwt)|*.fwt|VBS (*.VBS)|*.vbs|BAT (*.bat)|*.bat|INI (*.ini)|*.ini|REG (*.reg)|*.reg",
					FilterIndex = 1,
					FileName = fname,
					InitialDirectory = Path.GetDirectoryName(fname),
					RestoreDirectory = true
				};
				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					using (StreamWriter streamWriter = new StreamWriter(saveFileDialog.FileName))
					{
						streamWriter.Write(richTextBox1.Text);
					}
					Text = header + " - " + Path.GetFileName(fname = saveFileDialog.FileName);
					flg_newfile = false;
					flg_change = false;
				}
			}
			else
			{
				using (StreamWriter streamWriter2 = new StreamWriter(fname))
				{
					streamWriter2.Write(richTextBox1.Text);
				}
				сохранитьToolStripMenuItem.Enabled = false;
				flg_change = false;
				Text = header + " - " + Path.GetFileName(fname);
			}
		}
		catch
		{
			MessageBox.Show("Ошибка авто-сохранения документа. Возможно он заблокирован, недоступен или недостаточно прав, либо он испорчен.");
		}
	}

	private void CalcTextPos()
	{
		int lineFromCharIndex = richTextBox1.GetLineFromCharIndex(richTextBox1.SelectionStart);
		int firstCharIndexFromLine = richTextBox1.GetFirstCharIndexFromLine(lineFromCharIndex);
		label12.Text = (lineFromCharIndex + 1).ToString();
		label13.Text = (richTextBox1.SelectionStart - firstCharIndexFromLine + 1).ToString();
	}

	private void HighlightSyntax()
	{
		string pattern = "\\b(abstract|as|base|bool|byte|case|char|checked|class|const|decimal|default|delegate|double|enum|event|explicit|extern|false|finally|fixed|float|for|goto|implicit|int|interface|internal|is|lock|long|namespace|new|null|object|operator|out|override|params|private|protected|public|readonly|ref|sbyte|sealed|short|sizeof|stackalloc|static|string|struct|switch|this|throw|true|typeof|uint|ulong|unchecked|unsafe|ushort|using|virtual|void|volatile)\\b";
		string pattern2 = "(//.*)|(/\\*(?s:.*?)\\*/)";
		string pattern3 = "\".*?\"";
		string pattern4 = "\\b(try|catch|in|foreach|if|else|else if|break|continue|do|while|return)\\b";
		richTextBox1.SelectAll();
		MatchCollection matchCollection = Regex.Matches(richTextBox1.Text, pattern);
		MatchCollection matchCollection2 = Regex.Matches(richTextBox1.Text, pattern2);
		MatchCollection matchCollection3 = Regex.Matches(richTextBox1.Text, pattern3);
		MatchCollection matchCollection4 = Regex.Matches(richTextBox1.Text, pattern4);
		foreach (Match item in matchCollection)
		{
			richTextBox1.Select(item.Index, item.Length);
			richTextBox1.SelectionColor = Color.FromArgb(86, 158, 218);
		}
		foreach (Match item2 in matchCollection2)
		{
			richTextBox1.Select(item2.Index, item2.Length);
			richTextBox1.SelectionColor = Color.Green;
		}
		foreach (Match item3 in matchCollection3)
		{
			richTextBox1.Select(item3.Index, item3.Length);
			richTextBox1.SelectionColor = Color.Orange;
		}
		foreach (Match item4 in matchCollection4)
		{
			richTextBox1.Select(item4.Index, item4.Length);
			richTextBox1.SelectionColor = Color.FromArgb(216, 160, 223);
		}
		richTextBox1.SelectionStart = 0;
		richTextBox1.SelectionLength = 0;
	}

	private void UpdateCharacterCount()
	{
		if (richTextBox1.SelectionLength > 0)
		{
			label2.Text = $"{richTextBox1.SelectionLength}";
		}
		else
		{
			label2.Text = $"{richTextBox1.TextLength}";
		}
		label2.Refresh();
		label5.Refresh();
	}

	private void aroundtext()
	{
		if (richTextBox1.TextLength <= 10)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Нет";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Нi";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "No";
			}
		}
		if (richTextBox1.TextLength >= 10)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 5 секунд";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 5 секунд";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 5 seconds";
			}
		}
		if (richTextBox1.TextLength >= 50)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 15 секунд";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 15 секунд";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 15 seconds";
			}
		}
		if (richTextBox1.TextLength >= 800)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 30 секунд";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 30 секунд";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 30 seconds";
			}
		}
		if (richTextBox1.TextLength >= 2000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 1 минуты";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 1 хвилина";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 1 minute";
			}
		}
		if (richTextBox1.TextLength >= 4000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 2 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 2 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 2 minutes";
			}
		}
		if (richTextBox1.TextLength >= 6000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 3 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 3 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 3 minutes";
			}
		}
		if (richTextBox1.TextLength >= 8000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 4 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 4 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 4 minutes";
			}
		}
		if (richTextBox1.TextLength >= 10000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 5 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 5 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 5 minutes";
			}
		}
		if (richTextBox1.TextLength >= 12000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 6 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 6 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 6 minutes";
			}
		}
		if (richTextBox1.TextLength >= 14000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 7 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 7 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 7 minutes";
			}
		}
		if (richTextBox1.TextLength >= 16000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 8 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 8 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 8 minutes";
			}
		}
		if (richTextBox1.TextLength >= 18000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 9 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 9 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 9 minutes";
			}
		}
		if (richTextBox1.TextLength >= 20000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Больше 10 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Бiльше 10 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 10 minutes";
			}
		}
		if (richTextBox1.TextLength >= 22000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 11 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 11 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 11 minutes";
			}
		}
		if (richTextBox1.TextLength >= 24000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 12 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 12 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 12 minutes";
			}
		}
		if (richTextBox1.TextLength >= 26000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 13 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 13 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 13 minutes";
			}
		}
		if (richTextBox1.TextLength >= 28000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 14 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 14 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 14 minutes";
			}
		}
		if (richTextBox1.TextLength >= 30000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 15 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 15 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 15 minutes";
			}
		}
		if (richTextBox1.TextLength >= 32000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 16 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 16 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 16 minutes";
			}
		}
		if (richTextBox1.TextLength >= 34000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 17 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 17 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 17 minutes";
			}
		}
		if (richTextBox1.TextLength >= 36000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 18 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 18 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 18 minutes";
			}
		}
		if (richTextBox1.TextLength >= 38000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 19 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 19 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 19 minutes";
			}
		}
		if (richTextBox1.TextLength >= 40000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Больше 20 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Бiльше 20 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 20 minutes";
			}
		}
		if (richTextBox1.TextLength >= 60000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Больше 30 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Бiльше 30 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 30 minutes";
			}
		}
		if (richTextBox1.TextLength >= 90000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Больше 45 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Бiльше 45 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 45 minutes";
			}
		}
		if (richTextBox1.TextLength >= 120000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Больше часа";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Бiльше години";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than an hour";
			}
		}
	}

	private void handwritetext()
	{
		if (richTextBox1.TextLength <= 50)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Нет";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Нi";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "No";
			}
		}
		if (richTextBox1.TextLength >= 50)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Больше 5 секунд";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Бiльше 5 секунд";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 5 seconds";
			}
		}
		if (richTextBox1.TextLength >= 250)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 2 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 2 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 2 minutes";
			}
		}
		if (richTextBox1.TextLength >= 500)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 4 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 4 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 4 minutes";
			}
		}
		if (richTextBox1.TextLength >= 750)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 6 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 6 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 6 minutes";
			}
		}
		if (richTextBox1.TextLength >= 1000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 8 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 8 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 8 minutes";
			}
		}
		if (richTextBox1.TextLength >= 1250)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 10 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 10 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 10 minutes";
			}
		}
		if (richTextBox1.TextLength >= 1500)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 12 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 12 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 12 minutes";
			}
		}
		if (richTextBox1.TextLength >= 1750)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 14 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 14 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 14 minutes";
			}
		}
		if (richTextBox1.TextLength >= 2000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 16 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 16 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 16 minutes";
			}
		}
		if (richTextBox1.TextLength >= 2250)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 18 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 18 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 18 minutes";
			}
		}
		if (richTextBox1.TextLength >= 2500)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 20 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 20 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 20 minutes";
			}
		}
		if (richTextBox1.TextLength >= 2750)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 22 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 22 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 22 minutes";
			}
		}
		if (richTextBox1.TextLength >= 3000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 24 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 24 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 24 minutes";
			}
		}
		if (richTextBox1.TextLength >= 3250)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 26 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 26 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 26 minutes";
			}
		}
		if (richTextBox1.TextLength >= 3500)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 28 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 28 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 28 minutes";
			}
		}
		if (richTextBox1.TextLength >= 3750)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 30 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 30 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 30 minutes";
			}
		}
		if (richTextBox1.TextLength >= 4000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 32 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 32 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 32 minutes";
			}
		}
		if (richTextBox1.TextLength >= 4250)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 34 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 34 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 34 minutes";
			}
		}
		if (richTextBox1.TextLength >= 4500)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 36 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 36 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 36 minutes";
			}
		}
		if (richTextBox1.TextLength >= 4750)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 38 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 38 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 38 minutes";
			}
		}
		if (richTextBox1.TextLength >= 5000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 40 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 40 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 40 minutes";
			}
		}
		if (richTextBox1.TextLength >= 5250)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 42 минуты";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 42 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 42 minutes";
			}
		}
		if (richTextBox1.TextLength >= 5500)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 44 минуты";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 44 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 44 minutes";
			}
		}
		if (richTextBox1.TextLength >= 5750)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 46 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 46 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 46 minutes";
			}
		}
		if (richTextBox1.TextLength >= 6000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 48 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 48 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 48 minutes";
			}
		}
		if (richTextBox1.TextLength >= 6250)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 50 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 50 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 50 minutes";
			}
		}
		if (richTextBox1.TextLength >= 6500)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 55 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 55 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 55 minutes";
			}
		}
		if (richTextBox1.TextLength >= 7500)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Больше часа";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Бiльше години";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than an hour";
			}
		}
	}

	private void handwriteslow()
	{
		if (richTextBox1.TextLength <= 75)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Нет";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Нi";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "No";
			}
		}
		if (richTextBox1.TextLength >= 75)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Меньше 1 минуты";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Менше 1 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "Less than 1 minute";
			}
		}
		if (richTextBox1.TextLength >= 125)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 1 минуты";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 1 хвилина";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 1 minute";
			}
		}
		if (richTextBox1.TextLength >= 250)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 2 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 2 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 2 minutes";
			}
		}
		if (richTextBox1.TextLength >= 500)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 5 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 5 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 5 minutes";
			}
		}
		if (richTextBox1.TextLength >= 750)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 8 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 8 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 8 minutes";
			}
		}
		if (richTextBox1.TextLength >= 1000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 10 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 10 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 10 minutes";
			}
		}
		if (richTextBox1.TextLength >= 1250)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 13 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 13 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 13 minutes";
			}
		}
		if (richTextBox1.TextLength >= 1500)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 16 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 16 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 16 minutes";
			}
		}
		if (richTextBox1.TextLength >= 1750)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 18 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 18 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 18 minutes";
			}
		}
		if (richTextBox1.TextLength >= 2000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 21 минуты";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 21 хвилина";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 21 minutes";
			}
		}
		if (richTextBox1.TextLength >= 2250)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 24 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 24 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 24 minutes";
			}
		}
		if (richTextBox1.TextLength >= 2500)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 27 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 27 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 27 minutes";
			}
		}
		if (richTextBox1.TextLength >= 2750)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 29 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 29 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 29 minutes";
			}
		}
		if (richTextBox1.TextLength >= 3000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 32 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 32 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 32 minutes";
			}
		}
		if (richTextBox1.TextLength >= 3250)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 34 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 34 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 34 minutes";
			}
		}
		if (richTextBox1.TextLength >= 3500)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 37 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 37 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 37 minutes";
			}
		}
		if (richTextBox1.TextLength >= 3750)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 40 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 40 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 40 minutes";
			}
		}
		if (richTextBox1.TextLength >= 4000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 42 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 42 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 42 minutes";
			}
		}
		if (richTextBox1.TextLength >= 4250)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 45 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 45 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 45 minutes";
			}
		}
		if (richTextBox1.TextLength >= 4500)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 47 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 47 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 47 minutes";
			}
		}
		if (richTextBox1.TextLength >= 4750)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 50 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 50 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 50 minutes";
			}
		}
		if (richTextBox1.TextLength >= 5000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 53 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 53 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 53 minutes";
			}
		}
		if (richTextBox1.TextLength >= 5250)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 55 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 55 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 55 minutes";
			}
		}
		if (richTextBox1.TextLength >= 5500)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 57 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 57 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 57 minutes";
			}
		}
		if (richTextBox1.TextLength >= 5750)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 60 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 60 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 60 minutes";
			}
		}
		if (richTextBox1.TextLength >= 6000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Больше часа";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Бiльше години";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than an hour";
			}
		}
	}

	private void aloud()
	{
		if (richTextBox1.TextLength <= 10)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Нет";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Нi";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "No";
			}
		}
		if (richTextBox1.TextLength >= 10)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 5 секунд";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 5 секунд";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 5 seconds";
			}
		}
		if (richTextBox1.TextLength >= 250)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 15 секунд";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 15 секунд";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 15 seconds";
			}
		}
		if (richTextBox1.TextLength >= 500)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 30 секунд";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 30 секунд";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 30 seconds";
			}
		}
		if (richTextBox1.TextLength >= 1000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 1 минуты";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 1 хвилина";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 1 minute";
			}
		}
		if (richTextBox1.TextLength >= 2000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 2 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 2 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 2 minutes";
			}
		}
		if (richTextBox1.TextLength >= 3000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 3 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 3 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 3 minutes";
			}
		}
		if (richTextBox1.TextLength >= 4000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 4 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 4 хвилини";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 4 minutes";
			}
		}
		if (richTextBox1.TextLength >= 5000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 5 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 5 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 5 minutes";
			}
		}
		if (richTextBox1.TextLength >= 6000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 6 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 6 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 6 minutes";
			}
		}
		if (richTextBox1.TextLength >= 7000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 7 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 7 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 7 minutes";
			}
		}
		if (richTextBox1.TextLength >= 8000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 8 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 8 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 8 minutes";
			}
		}
		if (richTextBox1.TextLength >= 9000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 9 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 9 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "About 9 minutes";
			}
		}
		if (richTextBox1.TextLength >= 10000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Больше 10 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Бiльше 10 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 10 minutes";
			}
		}
		if (richTextBox1.TextLength >= 11000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 11 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 11 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 11 minutes";
			}
		}
		if (richTextBox1.TextLength >= 12000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 12 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 12 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 12 minutes";
			}
		}
		if (richTextBox1.TextLength >= 13000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 13 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 13 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 13 minutes";
			}
		}
		if (richTextBox1.TextLength >= 14000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 14 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 14 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 14 minutes";
			}
		}
		if (richTextBox1.TextLength >= 15000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 15 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 15 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 15 minutes";
			}
		}
		if (richTextBox1.TextLength >= 16000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 16 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 16 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 16 minutes";
			}
		}
		if (richTextBox1.TextLength >= 17000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 17 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 17 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 17 minutes";
			}
		}
		if (richTextBox1.TextLength >= 18000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 18 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 18 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 18 minutes";
			}
		}
		if (richTextBox1.TextLength >= 19000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Около 19 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Приблизно 19 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 19 minutes";
			}
		}
		if (richTextBox1.TextLength >= 20000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Больше 20 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Бiльше 20 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 20 minutes";
			}
		}
		if (richTextBox1.TextLength >= 23000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Больше 23 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Бiльше 23 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 23 minutes";
			}
		}
		if (richTextBox1.TextLength >= 25000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Больше 25 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Бiльше 25 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 25 minutes";
			}
		}
		if (richTextBox1.TextLength >= 27000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Больше 27 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Бiльше 27 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 27 minutes";
			}
		}
		if (richTextBox1.TextLength >= 30000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Больше 30 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Бiльше 30 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 30 minutes";
			}
		}
		if (richTextBox1.TextLength >= 45000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Больше 45 минут";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Бiльше 45 хвилин";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than 45 minutes";
			}
		}
		if (richTextBox1.TextLength >= 60000)
		{
			if (Settings.Default.language == 0)
			{
				label9.Text = "Больше часа";
			}
			if (Settings.Default.language == 1)
			{
				label9.Text = "Бiльше години";
			}
			if (Settings.Default.language == 2)
			{
				label9.Text = "More than an hour";
			}
		}
	}

	private void UpdateWordCount()
	{
		if (richTextBox1.SelectionLength > 0)
		{
			string selectedText = richTextBox1.SelectedText;
			MatchCollection matchCollection = Regex.Matches(selectedText, "\\b\\w+\\b");
			label20.Text = matchCollection.Count.ToString();
			label20.Refresh();
		}
		else
		{
			MatchCollection matchCollection2 = Regex.Matches(richTextBox1.Text, "\\b\\w+\\b");
			label20.Text = matchCollection2.Count.ToString();
			label20.Refresh();
		}
	}

	private void Form1_Load(object sender, EventArgs e)
	{
		if (Settings.Default.windowsstate != FormWindowState.Minimized)
		{
			base.WindowState = Settings.Default.windowsstate;
		}
		_ = Settings.Default.windowslocation;
		if (true)
		{
			base.Location = Settings.Default.windowslocation;
		}
		_ = Settings.Default.windowssize;
		if (true)
		{
			base.Size = Settings.Default.windowssize;
		}
		richTextBox1.SelectionChanged += richTextBox1_SelectionChanged;
		if (!Settings.Default.customlang)
		{
			CultureInfo currentCulture = CultureInfo.CurrentCulture;
			if (currentCulture.Name.StartsWith("en"))
			{
				Settings.Default.language = 2;
				Settings.Default.Save();
			}
			else if (currentCulture.Name.StartsWith("ru"))
			{
				Settings.Default.language = 0;
				Settings.Default.Save();
			}
			else if (currentCulture.Name.StartsWith("uz"))
			{
				Settings.Default.language = 0;
				Settings.Default.Save();
			}
			else if (currentCulture.Name.StartsWith("kk"))
			{
				Settings.Default.language = 0;
				Settings.Default.Save();
			}
			else if (currentCulture.Name.StartsWith("be"))
			{
				Settings.Default.language = 0;
				Settings.Default.Save();
			}
			else if (currentCulture.Name.StartsWith("lv"))
			{
				Settings.Default.language = 0;
				Settings.Default.Save();
			}
			else if (currentCulture.Name.StartsWith("uk"))
			{
				Settings.Default.language = 1;
				Settings.Default.Save();
			}
			else if (currentCulture.Name.StartsWith("ja"))
			{
				Settings.Default.language = 3;
				Settings.Default.Save();
			}
			else
			{
				Settings.Default.language = 2;
				Settings.Default.Save();
			}
		}
		autosave.Checked = Settings.Default.autosave1;
		border.Checked = Settings.Default.border1;
		autohide.Checked = Settings.Default.autohide1;
		hideset.Checked = Settings.Default.hideset1;
		hideclose.Checked = Settings.Default.hideclose1;
		dark1.Checked = Settings.Default.dark11;
		dark2.Checked = Settings.Default.dark21;
		dark3.Checked = Settings.Default.dark31;
		dark4.Checked = Settings.Default.dark41;
		trackBar1.Value = Settings.Default.trackBar11;
		lang.SelectedIndex = Settings.Default.language;
		last.Checked = Settings.Default.last1;
		voice1.Checked = Settings.Default.voice11;
		handwriteslo.Checked = Settings.Default.handwr1;
		topmost.Checked = Settings.Default.topmost1;
		around1.Checked = Settings.Default.around11;
		readno.Checked = Settings.Default.readno11;
		fulls.Checked = Settings.Default.fulls1;
		proce.Checked = Settings.Default.proce;
		handwrite.Checked = Settings.Default.handwrite11;
		alter.Checked = Settings.Default.alter1;
		sizeb.Checked = Settings.Default.sizeb1;
		richTextBox1.Font = Settings.Default.font;
		CalcTextPos();
		opacityForm();
		richTextBox1.BackColor = Settings.Default.customcolor;
		richTextBox1.ForeColor = Settings.Default.customfcolor;
		label4.ForeColor = Settings.Default.customfcolor;
		label8.ForeColor = Settings.Default.customfcolor;
		label4.BackColor = Settings.Default.customcolor;
		label8.BackColor = Settings.Default.customcolor;
		Settings.Default.trackBar11 = trackBar1.Value;
		if (around1.Checked)
		{
			label1.Visible = true;
			label9.Visible = true;
		}
		if (voice1.Checked)
		{
			label1.Visible = true;
			label9.Visible = true;
		}
		if (handwrite.Checked)
		{
			label1.Visible = true;
			label9.Visible = true;
		}
		if (readno.Checked)
		{
			label1.Visible = false;
			label9.Visible = false;
		}
		if (Settings.Default.autoselect1)
		{
			autoselect.Checked = true;
		}
		else
		{
			autoselect.Checked = false;
		}
		if (Settings.Default.border1)
		{
			richTextBox1.WordWrap = true;
		}
		else
		{
			richTextBox1.WordWrap = false;
		}
	}

	private void button1_Click(object sender, EventArgs e)
	{
		switch (count)
		{
		case 0:
			count = 1;
			panel1.Visible = true;
			trackBar1.Enabled = false;
			timer3.Start();
			break;
		case 1:
			count = 0;
			panel1.Visible = false;
			trackBar1.Enabled = false;
			timer3.Stop();
			break;
		}
	}

	private void timer1_Tick(object sender, EventArgs e)
	{
		UpdateCharacterCount();
	}

	private void timer5_Tick(object sender, EventArgs e)
	{
		параметрыToolStripMenuItem.Enabled = true;
		автосохранениеToolStripMenuItem.Enabled = true;
		timer5.Stop();
	}

	private void timer2_Tick(object sender, EventArgs e)
	{
		if (richTextBox1.SelectionLength > 0)
		{
			int selectionStart = richTextBox1.SelectionStart;
			int index = selectionStart + richTextBox1.SelectionLength;
			int num = richTextBox1.GetLineFromCharIndex(index) - richTextBox1.GetLineFromCharIndex(selectionStart) + 1;
			label5.Text = num.ToString();
		}
		else
		{
			label5.Text = richTextBox1.Lines.Length.ToString();
		}
		label5.Refresh();
	}

	private void timer4_Tick(object sender, EventArgs e)
	{
		CalcTextPos();
	}

	private void richTextBox1_TextChanged(object sender, EventArgs e)
	{
		UpdateCharacterCount();
		UpdateWordCount();
		CalcTextPos();
		if (!autosave.Checked)
		{
			Text = header + " - " + Path.GetFileName(fname) + "*";
			flg_change = true;
			сохранитьToolStripMenuItem.Enabled = true;
		}
		if (autosave.Checked)
		{
			Text = header + " - " + Path.GetFileName(fname) + "*";
			flg_change = true;
			SaveFile();
		}
		if (around1.Checked)
		{
			aroundtext();
		}
		if (voice1.Checked)
		{
			aloud();
		}
		if (handwrite.Checked)
		{
			handwritetext();
		}
		if (handwriteslo.Checked)
		{
			handwriteslow();
		}
	}

	private void autosave_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void Form1_FormClosed(object sender, FormClosedEventArgs e)
	{
		Settings.Default.autosave1 = autosave.Checked;
		Settings.Default.border1 = border.Checked;
		Settings.Default.autohide1 = autohide.Checked;
		Settings.Default.hideset1 = hideset.Checked;
		Settings.Default.hideclose1 = hideclose.Checked;
		Settings.Default.dark11 = dark1.Checked;
		Settings.Default.dark21 = dark2.Checked;
		Settings.Default.dark31 = dark3.Checked;
		Settings.Default.dark41 = dark4.Checked;
		Settings.Default.trackBar11 = trackBar1.Value;
		Settings.Default.language = lang.SelectedIndex;
		Settings.Default.voice11 = voice1.Checked;
		Settings.Default.around11 = around1.Checked;
		Settings.Default.handwr1 = handwriteslo.Checked;
		Settings.Default.readno11 = readno.Checked;
		Settings.Default.handwrite11 = handwrite.Checked;
		Settings.Default.windowssize = base.Size;
		Settings.Default.windowslocation = base.Location;
		Settings.Default.windowsstate = base.WindowState;
		Settings.Default.Save();
		Application.Exit();
	}

	private void открытьФайлToolStripMenuItem_Click(object sender, EventArgs e)
	{
		autosave.Checked = false;
		label7.BackColor = Color.Red;
		if (richTextBox1.TextLength < 1)
		{
			if (openFileDialog1.ShowDialog() != DialogResult.Cancel)
			{
				string fileName = openFileDialog1.FileName;
				Settings.Default.lastfile = fileName;
				Settings.Default.Save();
				string text = File.ReadAllText(fileName);
				richTextBox1.Text = text;
				Text = header + " - " + Path.GetFileName(fileName);
			}
		}
		else if (lang.SelectedIndex == 0)
		{
			topmost.Checked = false;
			switch (MessageBox.Show("Хотите сохранить документ перед открытием нового?", "Предупреждение", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
			{
			case DialogResult.No:
				if (openFileDialog1.ShowDialog() != DialogResult.Cancel)
				{
					string fileName5 = openFileDialog1.FileName;
					Settings.Default.lastfile = fileName5;
					Settings.Default.Save();
					string text4 = File.ReadAllText(fileName5);
					richTextBox1.Text = text4;
					Text = header + " - " + Path.GetFileName(fileName5);
				}
				break;
			case DialogResult.Yes:
			{
				if (saveFileDialog1.ShowDialog() == DialogResult.Cancel)
				{
					break;
				}
				string fileName2 = saveFileDialog1.FileName;
				File.WriteAllText(fileName2, richTextBox1.Text);
				richTextBox1.Clear();
				if (openFileDialog1.ShowDialog() != DialogResult.Cancel)
				{
					string fileName3 = openFileDialog1.FileName;
					Settings.Default.lastfile = fileName3;
					Settings.Default.Save();
					string text2 = File.ReadAllText(fileName3);
					richTextBox1.Text = text2;
					flg_change = false;
					flg_newfile = false;
					Text = header + " - " + Path.GetFileName(fileName3);
					if (richTextBox1.TextLength != 0 || openFileDialog1.ShowDialog() != DialogResult.Cancel)
					{
						string fileName4 = openFileDialog1.FileName;
						Settings.Default.lastfile = fileName4;
						Settings.Default.Save();
						string text3 = File.ReadAllText(fileName4);
						richTextBox1.Text = text3;
						Text = header + " - " + Path.GetFileName(fileName4);
					}
				}
				break;
			}
			}
		}
		else if (lang.SelectedIndex == 1)
		{
			topmost.Checked = false;
			switch (MessageBox.Show("Бажаєте зберегти документ перед відкриттям нового?", "Попередження", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
			{
			case DialogResult.No:
				if (openFileDialog1.ShowDialog() != DialogResult.Cancel)
				{
					string fileName9 = openFileDialog1.FileName;
					Settings.Default.lastfile = fileName9;
					Settings.Default.Save();
					string text7 = File.ReadAllText(fileName9);
					richTextBox1.Text = text7;
					Text = header + " - " + Path.GetFileName(fileName9);
				}
				break;
			case DialogResult.Yes:
			{
				if (saveFileDialog1.ShowDialog() == DialogResult.Cancel)
				{
					break;
				}
				string fileName6 = saveFileDialog1.FileName;
				File.WriteAllText(fileName6, richTextBox1.Text);
				richTextBox1.Clear();
				if (openFileDialog1.ShowDialog() != DialogResult.Cancel)
				{
					string fileName7 = openFileDialog1.FileName;
					Settings.Default.lastfile = fileName7;
					Settings.Default.Save();
					string text5 = File.ReadAllText(fileName7);
					richTextBox1.Text = text5;
					flg_change = false;
					flg_newfile = false;
					Text = header + " - " + Path.GetFileName(fileName7);
					if (richTextBox1.TextLength != 0 || openFileDialog1.ShowDialog() != DialogResult.Cancel)
					{
						string fileName8 = openFileDialog1.FileName;
						Settings.Default.lastfile = fileName8;
						Settings.Default.Save();
						string text6 = File.ReadAllText(fileName8);
						richTextBox1.Text = text6;
						Text = header + " - " + Path.GetFileName(fileName8);
					}
				}
				break;
			}
			}
		}
		else if (lang.SelectedIndex == 2)
		{
			topmost.Checked = false;
			switch (MessageBox.Show("Would you like to save the document before opening a new one?", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
			{
			case DialogResult.No:
				if (openFileDialog1.ShowDialog() != DialogResult.Cancel)
				{
					string fileName13 = openFileDialog1.FileName;
					Settings.Default.lastfile = fileName13;
					Settings.Default.Save();
					string text10 = File.ReadAllText(fileName13);
					richTextBox1.Text = text10;
					Text = header + " - " + Path.GetFileName(fileName13);
				}
				break;
			case DialogResult.Yes:
			{
				if (saveFileDialog1.ShowDialog() == DialogResult.Cancel)
				{
					break;
				}
				string fileName10 = saveFileDialog1.FileName;
				File.WriteAllText(fileName10, richTextBox1.Text);
				richTextBox1.Clear();
				if (openFileDialog1.ShowDialog() != DialogResult.Cancel)
				{
					string fileName11 = openFileDialog1.FileName;
					Settings.Default.lastfile = fileName11;
					Settings.Default.Save();
					string text8 = File.ReadAllText(fileName11);
					richTextBox1.Text = text8;
					flg_change = false;
					flg_newfile = false;
					Text = header + " - " + Path.GetFileName(fileName11);
					if (richTextBox1.TextLength != 0 || openFileDialog1.ShowDialog() != DialogResult.Cancel)
					{
						string fileName12 = openFileDialog1.FileName;
						Settings.Default.lastfile = fileName12;
						Settings.Default.Save();
						string text9 = File.ReadAllText(fileName12);
						richTextBox1.Text = text9;
						Text = header + " - " + Path.GetFileName(fileName12);
					}
				}
				break;
			}
			}
		}
		else
		{
			if (lang.SelectedIndex != 3)
			{
				return;
			}
			topmost.Checked = false;
			switch (MessageBox.Show("新しいドキュメントを開く前にドキュメントを保存したいですか?", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
			{
			case DialogResult.No:
				if (openFileDialog1.ShowDialog() != DialogResult.Cancel)
				{
					string fileName17 = openFileDialog1.FileName;
					Settings.Default.lastfile = fileName17;
					Settings.Default.Save();
					string text13 = File.ReadAllText(fileName17);
					richTextBox1.Text = text13;
					Text = header + " - " + Path.GetFileName(fileName17);
				}
				break;
			case DialogResult.Yes:
			{
				if (saveFileDialog1.ShowDialog() == DialogResult.Cancel)
				{
					break;
				}
				string fileName14 = saveFileDialog1.FileName;
				File.WriteAllText(fileName14, richTextBox1.Text);
				richTextBox1.Clear();
				if (openFileDialog1.ShowDialog() != DialogResult.Cancel)
				{
					string fileName15 = openFileDialog1.FileName;
					Settings.Default.lastfile = fileName15;
					Settings.Default.Save();
					string text11 = File.ReadAllText(fileName15);
					richTextBox1.Text = text11;
					flg_change = false;
					flg_newfile = false;
					Text = header + " - " + Path.GetFileName(fileName15);
					if (richTextBox1.TextLength != 0 || openFileDialog1.ShowDialog() != DialogResult.Cancel)
					{
						string fileName16 = openFileDialog1.FileName;
						Settings.Default.lastfile = fileName16;
						Settings.Default.Save();
						string text12 = File.ReadAllText(fileName16);
						richTextBox1.Text = text12;
						Text = header + " - " + Path.GetFileName(fileName16);
					}
				}
				break;
			}
			}
		}
	}

	private void открытьФайлВANSIToolStripMenuItem_Click(object sender, EventArgs e)
	{
		topmost.Checked = false;
		autosave.Checked = false;
		label7.BackColor = Color.Red;
		if (openFileDialog1.ShowDialog() == DialogResult.OK)
		{
			string fileName = openFileDialog1.FileName;
			using StreamReader streamReader = new StreamReader(fileName, Encoding.Default);
			string fileName2 = openFileDialog1.FileName;
			string text = streamReader.ReadToEnd();
			richTextBox1.Text = text;
			Text = header + " - " + Path.GetFileName(fileName2);
		}
	}

	private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
	{
		autosave.Checked = false;
		SaveFile();
	}

	private void сохранитьКакToolStripMenuItem_Click(object sender, EventArgs e)
	{
		autosave.Checked = false;
		if (saveFileDialog1.ShowDialog() != DialogResult.Cancel)
		{
			string fileName = saveFileDialog1.FileName;
			File.WriteAllText(fileName, richTextBox1.Text);
		}
	}

	private void автосохранениеToolStripMenuItem_Click(object sender, EventArgs e)
	{
		автосохранениеToolStripMenuItem.Checked = !автосохранениеToolStripMenuItem.Checked;
		if (автосохранениеToolStripMenuItem.CheckState == CheckState.Checked)
		{
			timer5.Start();
			label7.BackColor = Color.LimeGreen;
			autosave.Checked = true;
			автосохранениеToolStripMenuItem.Checked = true;
		}
		if (автосохранениеToolStripMenuItem.CheckState == CheckState.Unchecked)
		{
			label7.BackColor = Color.Red;
			autosave.Checked = false;
			автосохранениеToolStripMenuItem.Checked = false;
		}
	}

	private void сохранитьКакВANSIToolStripMenuItem_Click(object sender, EventArgs e)
	{
		autosave.Checked = false;
		if (saveFileDialog1.ShowDialog() == DialogResult.OK)
		{
			string fileName = saveFileDialog1.FileName;
			string value = richTextBox1.Text;
			using (StreamWriter streamWriter = new StreamWriter(fileName, append: false, Encoding.Default))
			{
				streamWriter.Write(value);
			}
			string fileName2 = saveFileDialog1.FileName;
		}
	}

	private void копироватьToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.Copy();
	}

	private void вставитьToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.Paste();
	}

	private void вырезатьToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.Cut();
	}

	private void выделитьВсёToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (richTextBox1.TextLength > 0)
		{
			richTextBox1.SelectAll();
		}
	}

	private void отменитьToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.Undo();
	}

	private void вернутьToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.Redo();
	}

	private void очиститьВсёToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (lang.SelectedIndex == 0)
		{
			switch (MessageBox.Show("Вы точно хотите очистить все содержимое?", "Предупреждение", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation))
			{
			case DialogResult.Yes:
				richTextBox1.Clear();
				break;
			}
		}
		if (lang.SelectedIndex == 1)
		{
			switch (MessageBox.Show("Ви точно хочете очистити весь вміст?", "Попередження", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation))
			{
			case DialogResult.Yes:
				richTextBox1.Clear();
				break;
			}
		}
		if (lang.SelectedIndex == 2)
		{
			switch (MessageBox.Show("Are you sure you want to clear all content?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation))
			{
			case DialogResult.Yes:
				richTextBox1.Clear();
				break;
			}
		}
		if (lang.SelectedIndex == 3)
		{
			switch (MessageBox.Show("すべてのコンテンツをクリアしてもよろしいですか?", "警告", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation))
			{
			case DialogResult.Yes:
				richTextBox1.Clear();
				break;
			}
		}
	}

	private void настройкиШрифтаToolStripMenuItem_Click(object sender, EventArgs e)
	{
		fontDialog1.ShowDialog();
		richTextBox1.Font = fontDialog1.Font;
		Settings.Default.font = richTextBox1.Font;
		topmost.Checked = false;
	}

	private void параметрыToolStripMenuItem_Click(object sender, EventArgs e)
	{
		switch (count)
		{
		case 0:
			count = 1;
			panel1.Visible = true;
			break;
		case 1:
			count = 0;
			panel1.Visible = false;
			break;
		}
	}

	private void opacityForm()
	{
		if (trackBar1.Value == 1)
		{
			base.Opacity = (double)trackBar1.Value / 20.0;
		}
		if (trackBar1.Value == 2)
		{
			base.Opacity = (double)trackBar1.Value / 20.0;
		}
		if (trackBar1.Value == 3)
		{
			base.Opacity = (double)trackBar1.Value / 20.0;
		}
		if (trackBar1.Value == 4)
		{
			base.Opacity = (double)trackBar1.Value / 20.0;
		}
		if (trackBar1.Value == 5)
		{
			base.Opacity = (double)trackBar1.Value / 20.0;
		}
		if (trackBar1.Value == 6)
		{
			base.Opacity = (double)trackBar1.Value / 20.0;
		}
		if (trackBar1.Value == 7)
		{
			base.Opacity = (double)trackBar1.Value / 20.0;
		}
		if (trackBar1.Value == 8)
		{
			base.Opacity = (double)trackBar1.Value / 20.0;
		}
		if (trackBar1.Value == 9)
		{
			base.Opacity = (double)trackBar1.Value / 20.0;
		}
		if (trackBar1.Value == 10)
		{
			base.Opacity = (double)trackBar1.Value / 20.0;
		}
		if (trackBar1.Value == 11)
		{
			base.Opacity = (double)trackBar1.Value / 20.0;
		}
		if (trackBar1.Value == 12)
		{
			base.Opacity = (double)trackBar1.Value / 20.0;
		}
		if (trackBar1.Value == 13)
		{
			base.Opacity = (double)trackBar1.Value / 20.0;
		}
		if (trackBar1.Value == 14)
		{
			base.Opacity = (double)trackBar1.Value / 20.0;
		}
		if (trackBar1.Value == 15)
		{
			base.Opacity = (double)trackBar1.Value / 20.0;
		}
		if (trackBar1.Value == 16)
		{
			base.Opacity = (double)trackBar1.Value / 20.0;
		}
		if (trackBar1.Value == 17)
		{
			base.Opacity = (double)trackBar1.Value / 20.0;
		}
		if (trackBar1.Value == 18)
		{
			base.Opacity = (double)trackBar1.Value / 20.0;
		}
		if (trackBar1.Value == 19)
		{
			base.Opacity = (double)trackBar1.Value / 20.0;
		}
		if (trackBar1.Value == 20)
		{
			base.Opacity = (double)trackBar1.Value / 20.0;
		}
	}

	private void увеличитьПрозрачностьToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			trackBar1.Value++;
			opacityForm();
			Settings.Default.trackBar11 = trackBar1.Value;
		}
		catch
		{
		}
	}

	private void уменьшитьПрозрачностьToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			trackBar1.Value--;
			opacityForm();
			Settings.Default.trackBar11 = trackBar1.Value;
		}
		catch
		{
		}
	}

	private void trackBar1_Scroll(object sender, EventArgs e)
	{
		opacityForm();
		Settings.Default.trackBar11 = trackBar1.Value;
		Settings.Default.Save();
	}

	private void поддержатьРазработчикаToolStripMenuItem_Click(object sender, EventArgs e)
	{
		Process.Start("https://new.donatepay.ru/@madderly");
		Process.Start("https://donatello.to/adarii");
		Process.Start("https://youtube.com/@makuadarii");
	}

	private void label7_Click(object sender, EventArgs e)
	{
		if (autosave.Checked)
		{
			autosave.Checked = false;
			автосохранениеToolStripMenuItem.Checked = false;
			Settings.Default.autosave1 = false;
			label7.BackColor = Color.Red;
		}
		else
		{
			autosave.Checked = true;
			автосохранениеToolStripMenuItem.Checked = true;
			Settings.Default.autosave1 = true;
			label7.BackColor = Color.LimeGreen;
		}
	}

	private void lang_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (lang.SelectedIndex == 0)
		{
			вставитьНумерациюToolStripMenuItem.Text = "Вставить нумерацию";
			отОдногоДоДесяти110ToolStripMenuItem.Text = "От одного до десяти (1-10)";
			отОдногоДоДвадцати110ToolStripMenuItem.Text = "От одного до двадцати (1-20)";
			отОдногоДоТридцати130ToolStripMenuItem.Text = "От одного до тридцати (1-30)";
			отОдногоДоПятидесяти150ToolStripMenuItem.Text = "От одного до пятидесяти (1-50)";
			заменитьТекстНаПустуюСтрокуToolStripMenuItem.Text = "Заменить текст на пустую строку";
			handwriteslo.Text = "Примерное время письма не спеша";
			временныйТекстToolStripMenuItem.Text = "Сохранить временный текст";
			открытьВременныйТекстToolStripMenuItem.Text = "Открыть временный текст";
			fulls.Text = "Полноразмерные параметры";
			sizeb.Text = "Убрать ограничения на размер окна";
			alter.Text = "Альтернативные горячие клавиши";
			label24.Text = "Видимость элементов";
			proce.Text = "Показывать процентаж текста";
			label23.Left = 468;
			label22.Left = 477;
			label21.Text = "Подсчёт времени";
			темыToolStripMenuItem.Text = "Темы";
			button3.Text = "Цвет фона";
			button4.Text = "Цвет текста";
			around1.Text = "Примерное время чтения";
			voice1.Text = "Примерное время чтения вслух";
			handwrite.Text = "Примерное время письма рукой вспешке";
			readno.Text = "Нет";
			label1.Text = "Время:";
			label10.Text = "Количество слов:";
			label1.Left = 331;
			label9.Left = 373;
			last.Text = "Отображать путь последнего файла";
			label2.Left = 125;
			label6.Left = 203;
			label5.Left = 314;
			label11.Left = 371;
			label12.Left = 414;
			label14.Left = 479;
			label13.Left = 530;
			label7.Left = 217;
			label10.Left = 592;
			label20.Left = 685;
			открытьПоследнийФайлToolStripMenuItem.Text = "Открыть последний файл...";
			найтиТекстToolStripMenuItem.Text = "Найти текст";
			заменаТекстаToolStripMenuItem.Text = "Заменить текст";
			открытьЭтотЖеФайлВANSIToolStripMenuItem.Text = "Открыть этот файл в ANSI";
			открытьЭтотЖеФайлВUTF8ToolStripMenuItem.Text = "Открыть этот файл в UTF-8";
			сохранитьToolStripMenuItem2.Text = "Сохранить...";
			toolStripMenuItem1.Text = "Сохранить как...";
			копироватьToolStripMenuItem2.Text = "Копировать";
			вставитьToolStripMenuItem1.Text = "Вставить";
			toolStripMenuItem2.Text = "Вырезать";
			выделитьВсеToolStripMenuItem.Text = "Выделить всё";
			вырезатьВсёToolStripMenuItem.Text = "Вырезать всё";
			копироватьВсёToolStripMenuItem.Text = "Копировать всё";
			autosave.Text = "Авто-сохранение";
			border.Text = "Сделать границы строк";
			autohide.Text = "Скрыть индикатор авто-сохранения";
			hideset.Text = "Скрыть кнопку настроек";
			hideclose.Text = "Убрать диалоги закрытия окна";
			autoselect.Text = "Автоматический выбор слов";
			topmost.Text = "Поверх всех окон";
			biden.Text = "Запретить редактирование";
			dark1.Text = "Тёмное контекстное меню";
			dark2.Text = "Тёмное контекстное верхнее меню";
			dark3.Text = "Чёрный текст нижнего меню";
			dark4.Text = "Тёмная тема настроек";
			label17.Text = "Прозрачность окна";
			label16.Text = "Язык программы";
			label18.Text = "Тема блокнота";
			label19.Text = "Поведение блокнота";
			label3.Text = "Количество символов:";
			label6.Text = "Количество абзацев:";
			label11.Text = "Строка:";
			label14.Text = "Позиция:";
			button1.Text = "Параметры";
			label7.Text = "Авто-сохранение";
			файлToolStripMenuItem.Text = "Файл";
			правкаToolStripMenuItem.Text = "Правка";
			видToolStripMenuItem.Text = "Вид";
			другоеToolStripMenuItem.Text = "Другое";
			открытьФайлToolStripMenuItem.Text = "Открыть файл...";
			открытьФайлВANSIToolStripMenuItem.Text = "Открыть файл в ANSI...";
			сохранитьToolStripMenuItem.Text = "Сохранить...";
			сохранитьКакToolStripMenuItem.Text = "Сохранить как...";
			сохранитьКакВANSIToolStripMenuItem.Text = "Сохранить как в ANSI...";
			автосохранениеToolStripMenuItem.Text = "Авто-сохранение";
			копироватьToolStripMenuItem.Text = "Копировать";
			вставитьToolStripMenuItem.Text = "Вставить";
			вырезатьToolStripMenuItem.Text = "Вырезать";
			выделитьВсёToolStripMenuItem.Text = "Выделить всё";
			отменитьToolStripMenuItem.Text = "Отменить";
			вернутьToolStripMenuItem.Text = "Вернуть";
			настройкиШрифтаToolStripMenuItem.Text = "Настройки шрифта";
			параметрыToolStripMenuItem.Text = "Настройки";
			увеличитьПрозрачностьToolStripMenuItem.Text = "Увеличить прозрачность";
			уменьшитьПрозрачностьToolStripMenuItem.Text = "Уменьшить прозрачность";
			оПрограммеToolStripMenuItem.Text = "О программе";
			поддержатьРазработчикаToolStripMenuItem.Text = "Поддержать разработчика";
		}
		if (lang.SelectedIndex == 1)
		{
			вставитьНумерациюToolStripMenuItem.Text = "Вставити нумерацію";
			отОдногоДоДесяти110ToolStripMenuItem.Text = "Від одного до десяти (1-10)";
			отОдногоДоДвадцати110ToolStripMenuItem.Text = "Від одного до двадцяти (1-20)";
			отОдногоДоТридцати130ToolStripMenuItem.Text = "Від одного до тридцяти (1-30)";
			отОдногоДоПятидесяти150ToolStripMenuItem.Text = "Від одного до п'ятдесяти (1-50)";
			заменитьТекстНаПустуюСтрокуToolStripMenuItem.Text = "Замінити текст на порожній рядок";
			временныйТекстToolStripMenuItem.Text = "Зберегти тимчасовий текст";
			открытьВременныйТекстToolStripMenuItem.Text = "Відкрити тимчасовий текст";
			fulls.Text = "Повнорозмірні налаштування";
			sizeb.Text = "Прибрати обмеження на розмір вікна";
			alter.Text = "Альтернативні гарячі клавiши";
			label24.Text = "Видимість елементів";
			proce.Text = "Показувати відсоток тексту";
			label23.Left = 563;
			label22.Left = 572;
			label21.Text = "Підрахунок часу";
			label10.Left = 582;
			label20.Left = 659;
			темыToolStripMenuItem.Text = "Теми";
			button3.Text = "Колір фону";
			button4.Text = "Колір тексту";
			around1.Text = "Приблизний час читання";
			voice1.Text = "Приблизний час читання вголос";
			handwriteslo.Text = "Приблизний час написання не поспішаючи";
			handwrite.Text = "Приблизний час написання рукою в поспіху";
			readno.Text = "Ні";
			label10.Text = "Кiлькiсть слiв:";
			label1.Left = 376;
			label9.Left = 440;
			label1.Text = "Тривалiсть:";
			last.Text = "Відображати шлях останнього файлу";
			открытьПоследнийФайлToolStripMenuItem.Text = "Відкрити останній файл...";
			найтиТекстToolStripMenuItem.Text = "Знайти текст";
			заменаТекстаToolStripMenuItem.Text = "Замінити текст";
			label2.Left = 108;
			label6.Left = 193;
			label5.Left = 288;
			label11.Left = 361;
			label12.Left = 399;
			label14.Left = 469;
			label13.Left = 515;
			label7.Left = 262;
			открытьЭтотЖеФайлВANSIToolStripMenuItem.Text = "Відкрити цей файл в ANSI";
			открытьЭтотЖеФайлВUTF8ToolStripMenuItem.Text = "Відкрити цей файл в UTF-8";
			сохранитьToolStripMenuItem2.Text = "Зберегти...";
			toolStripMenuItem1.Text = "Зберегти як...";
			копироватьToolStripMenuItem2.Text = "Копіювати";
			вставитьToolStripMenuItem1.Text = "Вставити";
			toolStripMenuItem2.Text = "Вирізати";
			выделитьВсеToolStripMenuItem.Text = "Виділити все";
			вырезатьВсёToolStripMenuItem.Text = "Вирізати все";
			копироватьВсёToolStripMenuItem.Text = "Копіювати все";
			autosave.Text = "Авто-збереження";
			border.Text = "Зробити межі рядків";
			autohide.Text = "Приховати індикатор авто-збереження";
			hideset.Text = "Приховати кнопку налаштувань";
			hideclose.Text = "Прибрати діалоги закриття вікна";
			autoselect.Text = "Автоматичний вибір слів";
			topmost.Text = "Поверх усіх вікон";
			biden.Text = "Заборонити редагування";
			dark1.Text = "Темне контекстне меню";
			dark2.Text = "Темне контекстне верхнє меню";
			dark3.Text = "Чорний текст нижнього меню";
			dark4.Text = "Темна тема налаштувань";
			label17.Text = "Прозорість вікна";
			label16.Text = "Мова програми";
			label18.Text = "Тема блокноту";
			label19.Text = "Поведінка блокноту";
			label3.Text = "Кількість символів:";
			label6.Text = "Кількість абзаців:";
			label11.Text = "Рядок:";
			label14.Text = "Позиція:";
			button1.Text = "Налаштування";
			label7.Text = "Авто-збереження";
			файлToolStripMenuItem.Text = "Файл";
			правкаToolStripMenuItem.Text = "Редагування";
			видToolStripMenuItem.Text = "Вигляд";
			другоеToolStripMenuItem.Text = "Інше";
			открытьФайлToolStripMenuItem.Text = "Відкрити файл...";
			открытьФайлВANSIToolStripMenuItem.Text = "Відкрити файл у ANSI...";
			сохранитьToolStripMenuItem.Text = "Зберегти...";
			сохранитьКакToolStripMenuItem.Text = "Зберегти як...";
			сохранитьКакВANSIToolStripMenuItem.Text = "Зберегти як в ANSI...";
			автосохранениеToolStripMenuItem.Text = "Авто-збереження";
			копироватьToolStripMenuItem.Text = "Копіювати";
			вставитьToolStripMenuItem.Text = "Вставити";
			вырезатьToolStripMenuItem.Text = "Вирізати";
			выделитьВсёToolStripMenuItem.Text = "Виділити все";
			отменитьToolStripMenuItem.Text = "Скасувати";
			вернутьToolStripMenuItem.Text = "Повернути";
			настройкиШрифтаToolStripMenuItem.Text = "Налаштування шрифту";
			параметрыToolStripMenuItem.Text = "Налаштування";
			увеличитьПрозрачностьToolStripMenuItem.Text = "Збільшити прозорість";
			уменьшитьПрозрачностьToolStripMenuItem.Text = "Зменшити прозорість";
			оПрограммеToolStripMenuItem.Text = "Про програму";
			поддержатьРазработчикаToolStripMenuItem.Text = "Підтримати розробника";
		}
		if (lang.SelectedIndex == 2)
		{
			вставитьНумерациюToolStripMenuItem.Text = "Insert numbering";
			отОдногоДоДесяти110ToolStripMenuItem.Text = "One to Ten (1-10)";
			отОдногоДоДвадцати110ToolStripMenuItem.Text = "One to Twenty (1-20)";
			отОдногоДоТридцати130ToolStripMenuItem.Text = "One to Thirty (1-30)";
			отОдногоДоПятидесяти150ToolStripMenuItem.Text = "One to Fifty (1-50)";
			заменитьТекстНаПустуюСтрокуToolStripMenuItem.Text = "Replace text with empty string";
			временныйТекстToolStripMenuItem.Text = "Save temporary text";
			открытьВременныйТекстToolStripMenuItem.Text = "Open temporary text";
			fulls.Text = "Full-size options";
			sizeb.Text = "Remove window size restrictions";
			alter.Text = "Alternate hotkeys";
			label24.Text = "Elements Visibility";
			proce.Text = "Show text percentage";
			label23.Left = 403;
			label22.Left = 412;
			label21.Text = "Counting Time";
			label10.Left = 592;
			label20.Left = 655;
			темыToolStripMenuItem.Text = "Themes";
			button3.Text = "Background color";
			button4.Text = "Text color";
			around1.Text = "Approximate reading time";
			voice1.Text = "Approximate reading time aloud";
			handwriteslo.Text = "Approximate writing time by hand leisurely";
			handwrite.Text = "Approximate writing time by hand in a hurry";
			readno.Text = "No";
			label10.Text = "Word count:";
			label1.Left = 261;
			label9.Left = 292;
			label1.Text = "Time:";
			last.Text = "Display the path of the last file";
			открытьПоследнийФайлToolStripMenuItem.Text = "Open the latest file...";
			найтиТекстToolStripMenuItem.Text = "Find text";
			заменаТекстаToolStripMenuItem.Text = "Replace text";
			label2.Left = 113;
			label6.Left = 203;
			label5.Left = 316;
			label11.Left = 371;
			label12.Left = 404;
			label14.Left = 469;
			label13.Left = 512;
			label7.Left = 187;
			открытьЭтотЖеФайлВANSIToolStripMenuItem.Text = "Open this file in ANSI";
			открытьЭтотЖеФайлВUTF8ToolStripMenuItem.Text = "Open this file in UTF-8";
			сохранитьToolStripMenuItem2.Text = "Save...";
			toolStripMenuItem1.Text = "Save As...";
			копироватьToolStripMenuItem2.Text = "Copy";
			вставитьToolStripMenuItem1.Text = "Paste";
			toolStripMenuItem2.Text = "Cut";
			выделитьВсеToolStripMenuItem.Text = "Select All";
			вырезатьВсёToolStripMenuItem.Text = "Cut All";
			копироватьВсёToolStripMenuItem.Text = "Copy All";
			autosave.Text = "Auto Save";
			border.Text = "Make line borders";
			autohide.Text = "Hide autosave indicator";
			hideset.Text = "Hide settings button";
			hideclose.Text = "Hide window close dialogs";
			autoselect.Text = "Auto select words";
			topmost.Text = "On top of all windows";
			biden.Text = "Prohibit editing";
			dark1.Text = "Dark context menu";
			dark2.Text = "Dark context top menu";
			dark3.Text = "Black bottom menu text";
			dark4.Text = "Dark settings theme";
			label17.Text = "Window transparency";
			label16.Text = "Program Language";
			label18.Text = "Notepad Theme";
			label19.Text = "Notepad Behavior";
			label3.Text = "Number of characters:";
			label6.Text = "Number of paragraphs:";
			label11.Text = "String:";
			label14.Text = "Position:";
			button1.Text = "Settings";
			label7.Text = "Auto-save";
			файлToolStripMenuItem.Text = "File";
			правкаToolStripMenuItem.Text = "Edit";
			видToolStripMenuItem.Text = "View";
			другоеToolStripMenuItem.Text = "Other";
			открытьФайлToolStripMenuItem.Text = "Open file...";
			открытьФайлВANSIToolStripMenuItem.Text = "Open file in ANSI...";
			сохранитьToolStripMenuItem.Text = "Save...";
			сохранитьКакToolStripMenuItem.Text = "Save As...";
			сохранитьКакВANSIToolStripMenuItem.Text = "Save As ANSI...";
			автосохранениеToolStripMenuItem.Text = "Autosave";
			копироватьToolStripMenuItem.Text = "Copy";
			вставитьToolStripMenuItem.Text = "Insert";
			вырезатьToolStripMenuItem.Text = "Cut";
			выделитьВсёToolStripMenuItem.Text = "Select All";
			отменитьToolStripMenuItem.Text = "Undo";
			вернутьToolStripMenuItem.Text = "Redo";
			настройкиШрифтаToolStripMenuItem.Text = "Font Settings";
			параметрыToolStripMenuItem.Text = "Settings";
			увеличитьПрозрачностьToolStripMenuItem.Text = "Increase transparency";
			уменьшитьПрозрачностьToolStripMenuItem.Text = "Decrease transparency";
			оПрограммеToolStripMenuItem.Text = "About";
			поддержатьРазработчикаToolStripMenuItem.Text = "Support Developer";
		}
		if (lang.SelectedIndex == 3)
		{
			label10.Left = 572;
			label20.Left = 614;
			label10.Text = "単語数:";
			label18.Top -= 50;
			button3.Top -= 50;
			button4.Top -= 50;
			dark1.Top -= 50;
			dark2.Top -= 50;
			dark3.Top -= 50;
			dark4.Top -= 50;
			label17.Top -= 50;
			trackBar1.Top -= 50;
			label16.Top -= 50;
			lang.Top -= 50;
			label15.Top -= 50;
			around1.Checked = false;
			voice1.Checked = false;
			around1.Visible = false;
			voice1.Visible = false;
			темыToolStripMenuItem.Text = "テーマ";
			button3.Text = "背景色の選択";
			button4.Text = "テキストの色を選択";
			label1.Visible = false;
			label9.Visible = false;
			last.Text = "最後のファイルのパスを表示";
			открытьПоследнийФайлToolStripMenuItem.Text = "最新のファイルを開きます...";
			найтиТекстToolStripMenuItem.Text = "テキストの検索";
			заменаТекстаToolStripMenuItem.Text = "テキストを置換";
			label2.Left = 50;
			label6.Left = 153;
			label5.Left = 197;
			label11.Left = 300;
			label12.Left = 342;
			label14.Left = 439;
			label13.Left = 470;
			label7.Left = 213;
			открытьЭтотЖеФайлВANSIToolStripMenuItem.Text = "このファイルを ANSI で開きます";
			открытьЭтотЖеФайлВUTF8ToolStripMenuItem.Text = "このファイルを UTF-8 で開きます";
			сохранитьToolStripMenuItem2.Text = "保存...";
			toolStripMenuItem1.Text = "名前を付けて保存...";
			копироватьToolStripMenuItem2.Text = "コピー";
			вставитьToolStripMenuItem1.Text = "貼り付け";
			toolStripMenuItem2.Text = "カット";
			выделитьВсеToolStripMenuItem.Text = "すべて選択";
			вырезатьВсёToolStripMenuItem.Text = "すべてカット";
			копироватьВсёToolStripMenuItem.Text = "すべてコピー";
			autosave.Text = "自動保存";
			border.Text = "線の境界線を作成する";
			autohide.Text = "自動保存インジケーターを非表示";
			hideset.Text = "設定ボタンを非表示";
			hideclose.Text = "ウィンドウを閉じるダイアログを非表示にする";
			autoselect.Text = "単語を自動選択";
			topmost.Text = "すべてのウィンドウの一番上";
			biden.Text = "編集を禁止";
			dark1.Text = "ダークコンテキストメニュー";
			dark2.Text = "ダークコンテキストトップメニュー";
			dark3.Text = "ダークボトムメニューテーマ";
			dark4.Text = "ダーク設定テーマ";
			label17.Text = "ウィンドウの透明度";
			label16.Text = "ノートブック言語";
			label18.Text = "ノートブックのテーマ";
			label19.Text = "ノートブックの動作";
			label3.Text = "文字数:";
			label6.Text = "段落数:";
			label11.Text = "文字列:";
			label14.Text = "位置:";
			button1.Text = "設定";
			label7.Text = "自動保存";
			файлToolStripMenuItem.Text = "ファイル";
			правкаToolStripMenuItem.Text = "編集";
			видToolStripMenuItem.Text = "表示";
			другоеToolStripMenuItem.Text = "その他";
			открытьФайлToolStripMenuItem.Text = "ファイルを開く...";
			открытьФайлВANSIToolStripMenuItem.Text = "ANSI でファイルを開く...";
			сохранитьToolStripMenuItem.Text = "保存...";
			сохранитьКакToolStripMenuItem.Text = "名前を付けて保存...";
			сохранитьКакВANSIToolStripMenuItem.Text = "ANSI として保存...";
			автосохранениеToolStripMenuItem.Text = "自動保存";
			копироватьToolStripMenuItem.Text = "コピー";
			вставитьToolStripMenuItem.Text = "挿入";
			вырезатьToolStripMenuItem.Text = "カット";
			выделитьВсёToolStripMenuItem.Text = "すべて選択";
			отменитьToolStripMenuItem.Text = "元に戻す";
			вернутьToolStripMenuItem.Text = "戻る";
			настройкиШрифтаToolStripMenuItem.Text = "フォント設定";
			параметрыToolStripMenuItem.Text = "設定を開く";
			увеличитьПрозрачностьToolStripMenuItem.Text = "透明度を増やす";
			уменьшитьПрозрачностьToolStripMenuItem.Text = "透明度を下げる";
			оПрограммеToolStripMenuItem.Text = "概要";
			поддержатьРазработчикаToolStripMenuItem.Text = "開発者をサポート";
		}
		Settings.Default.language = lang.SelectedIndex;
		Settings.Default.customlang = true;
		Settings.Default.Save();
		if (!proce.Checked)
		{
			return;
		}
		if (readno.Checked)
		{
			label22.Visible = true;
			label23.Visible = false;
			if (lang.SelectedIndex == 0)
			{
				label22.Left = 327;
			}
			if (lang.SelectedIndex == 1)
			{
				label22.Left = 380;
			}
			if (lang.SelectedIndex == 2)
			{
				label22.Left = 259;
			}
		}
		else
		{
			label22.Visible = true;
			label23.Visible = true;
		}
	}

	private void autosave_CheckedChanged_1(object sender, EventArgs e)
	{
		if (autosave.CheckState == CheckState.Checked)
		{
			автосохранениеToolStripMenuItem.Checked = true;
			label7.BackColor = Color.LimeGreen;
		}
		if (autosave.CheckState == CheckState.Unchecked)
		{
			автосохранениеToolStripMenuItem.Checked = false;
			label7.BackColor = Color.Red;
		}
		Settings.Default.autosave1 = autosave.Checked;
	}

	private void richTextBox1_Click(object sender, EventArgs e)
	{
		count = 0;
		panel1.Hide();
	}

	private void border_CheckedChanged(object sender, EventArgs e)
	{
		if (border.CheckState == CheckState.Checked)
		{
			richTextBox1.WordWrap = true;
		}
		if (border.CheckState == CheckState.Unchecked)
		{
			richTextBox1.WordWrap = false;
		}
		Settings.Default.border1 = border.Checked;
	}

	private void autohide_CheckedChanged(object sender, EventArgs e)
	{
		if (autohide.CheckState == CheckState.Checked)
		{
			label7.Visible = false;
		}
		if (autohide.CheckState == CheckState.Unchecked)
		{
			label7.Visible = true;
		}
		Settings.Default.autohide1 = autohide.Checked;
	}

	private void hideset_CheckedChanged(object sender, EventArgs e)
	{
		if (hideset.CheckState == CheckState.Checked)
		{
			button1.Visible = false;
		}
		if (hideset.CheckState == CheckState.Unchecked)
		{
			button1.Visible = true;
		}
		Settings.Default.hideset1 = hideset.Checked;
	}

	private void hideclose_CheckedChanged(object sender, EventArgs e)
	{
		if (hideclose.CheckState == CheckState.Checked)
		{
		}
		if (hideclose.CheckState == CheckState.Unchecked)
		{
		}
		Settings.Default.hideclose1 = hideclose.Checked;
	}

	private void autoselect_CheckedChanged(object sender, EventArgs e)
	{
		if (autoselect.Checked)
		{
			richTextBox1.AutoWordSelection = true;
			Settings.Default.autoselect1 = true;
			Settings.Default.Save();
		}
		else
		{
			richTextBox1.AutoWordSelection = false;
			Settings.Default.autoselect1 = false;
			Settings.Default.Save();
		}
	}

	private void topmost_CheckedChanged(object sender, EventArgs e)
	{
		if (topmost.CheckState == CheckState.Checked)
		{
			base.TopMost = true;
		}
		if (topmost.CheckState == CheckState.Unchecked)
		{
			base.TopMost = false;
		}
		Settings.Default.topmost1 = topmost.Checked;
	}

	private void biden_CheckedChanged(object sender, EventArgs e)
	{
		if (biden.CheckState == CheckState.Checked)
		{
			richTextBox1.ReadOnly = true;
		}
		if (biden.CheckState == CheckState.Unchecked)
		{
			richTextBox1.ReadOnly = false;
		}
		Settings.Default.biden1 = biden.Checked;
	}

	private void Form1_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (autosave.Checked)
		{
		}
		if (hideclose.Checked)
		{
			Application.Exit();
		}
		if (hideclose.Checked)
		{
			return;
		}
		if (Settings.Default.language == 0 && flg_change)
		{
			switch (MessageBox.Show("Ваш документ не сохранён, хотите сохранить документ перед выходом?", "Предупреждение", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
			{
			case DialogResult.Yes:
				SaveFile();
				break;
			case DialogResult.Cancel:
				e.Cancel = true;
				break;
			}
		}
		if (Settings.Default.language == 1 && flg_change)
		{
			switch (MessageBox.Show("Ваш документ не збережено, бажаєте зберегти документ перед вихiдом?", "Попередження", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
			{
			case DialogResult.Yes:
				SaveFile();
				break;
			case DialogResult.Cancel:
				e.Cancel = true;
				break;
			}
		}
		if (Settings.Default.language == 2 && flg_change)
		{
			switch (MessageBox.Show("Your document has not been saved, do you want to save the document before exiting?", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
			{
			case DialogResult.Yes:
				SaveFile();
				break;
			case DialogResult.Cancel:
				e.Cancel = true;
				break;
			}
		}
		if (Settings.Default.language == 3 && flg_change)
		{
			switch (MessageBox.Show("ドキュメントは保存されていません。終了する前にドキュメントを保存しますか?", "警告", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
			{
			case DialogResult.Yes:
				SaveFile();
				break;
			case DialogResult.Cancel:
				e.Cancel = true;
				break;
			}
		}
	}

	private void dark3_CheckedChanged(object sender, EventArgs e)
	{
		if (dark3.CheckState == CheckState.Checked)
		{
			BackColor = Color.Black;
			label20.BackColor = Color.Black;
			label20.ForeColor = Color.White;
			label10.BackColor = Color.Black;
			label10.ForeColor = Color.White;
			label11.BackColor = Color.Black;
			label11.ForeColor = Color.White;
			label12.BackColor = Color.Black;
			label12.ForeColor = Color.White;
			label13.BackColor = Color.Black;
			label13.ForeColor = Color.White;
			label14.BackColor = Color.Black;
			label14.ForeColor = Color.White;
			statusStrip1.BackColor = Color.Black;
			button1.BackColor = Color.Black;
			button1.ForeColor = Color.White;
			label2.BackColor = Color.Black;
			label2.ForeColor = Color.White;
			label3.BackColor = Color.Black;
			label3.ForeColor = Color.White;
			label5.BackColor = Color.Black;
			label5.ForeColor = Color.White;
			label6.BackColor = Color.Black;
			label6.ForeColor = Color.White;
		}
		if (dark3.CheckState == CheckState.Unchecked)
		{
			BackColor = Color.White;
			label11.BackColor = Color.White;
			label11.ForeColor = Color.Black;
			label12.BackColor = Color.White;
			label12.ForeColor = Color.Black;
			label13.BackColor = Color.White;
			label13.ForeColor = Color.Black;
			label14.BackColor = Color.White;
			label14.ForeColor = Color.Black;
			statusStrip1.BackColor = Color.White;
			button1.BackColor = Color.White;
			button1.ForeColor = Color.Black;
			label2.BackColor = Color.White;
			label2.ForeColor = Color.Black;
			label3.BackColor = Color.White;
			label3.ForeColor = Color.Black;
			label5.BackColor = Color.White;
			label5.ForeColor = Color.Black;
			label6.BackColor = Color.White;
			label6.ForeColor = Color.Black;
			label10.BackColor = Color.White;
			label10.ForeColor = Color.Black;
			label20.BackColor = Color.White;
			label20.ForeColor = Color.Black;
		}
		Settings.Default.dark31 = dark3.Checked;
	}

	private void label3_Click(object sender, EventArgs e)
	{
	}

	private void label2_Click(object sender, EventArgs e)
	{
	}

	private void label6_Click(object sender, EventArgs e)
	{
	}

	private void label5_Click(object sender, EventArgs e)
	{
	}

	private void label11_Click(object sender, EventArgs e)
	{
	}

	private void label12_Click(object sender, EventArgs e)
	{
	}

	private void label14_Click(object sender, EventArgs e)
	{
	}

	private void label13_Click(object sender, EventArgs e)
	{
	}

	private void dark2_CheckedChanged(object sender, EventArgs e)
	{
		if (dark2.CheckState == CheckState.Checked)
		{
			заменитьТекстНаПустуюСтрокуToolStripMenuItem.BackColor = Color.Black;
			заменитьТекстНаПустуюСтрокуToolStripMenuItem.ForeColor = Color.White;
			временныйТекстToolStripMenuItem.BackColor = Color.Black;
			временныйТекстToolStripMenuItem.ForeColor = Color.White;
			открытьВременныйТекстToolStripMenuItem.BackColor = Color.Black;
			открытьВременныйТекстToolStripMenuItem.ForeColor = Color.White;
			вставитьНумерациюToolStripMenuItem.BackColor = Color.Black;
			вставитьНумерациюToolStripMenuItem.ForeColor = Color.White;
			отОдногоДоДесяти110ToolStripMenuItem.BackColor = Color.Black;
			отОдногоДоДесяти110ToolStripMenuItem.ForeColor = Color.White;
			отОдногоДоДвадцати110ToolStripMenuItem.BackColor = Color.Black;
			отОдногоДоДвадцати110ToolStripMenuItem.ForeColor = Color.White;
			отОдногоДоТридцати130ToolStripMenuItem.BackColor = Color.Black;
			отОдногоДоТридцати130ToolStripMenuItem.ForeColor = Color.White;
			отОдногоДоПятидесяти150ToolStripMenuItem.BackColor = Color.Black;
			отОдногоДоПятидесяти150ToolStripMenuItem.ForeColor = Color.White;
			открытьЭтотЖеФайлВUTF8ToolStripMenuItem.BackColor = Color.Black;
			открытьЭтотЖеФайлВUTF8ToolStripMenuItem.ForeColor = Color.White;
			темыToolStripMenuItem.BackColor = Color.Black;
			темыToolStripMenuItem.ForeColor = Color.White;
			открытьПоследнийФайлToolStripMenuItem.BackColor = Color.Black;
			открытьПоследнийФайлToolStripMenuItem.ForeColor = Color.White;
			найтиТекстToolStripMenuItem.BackColor = Color.Black;
			найтиТекстToolStripMenuItem.ForeColor = Color.White;
			заменаТекстаToolStripMenuItem.BackColor = Color.Black;
			заменаТекстаToolStripMenuItem.ForeColor = Color.White;
			сохранитьКакToolStripMenuItem.BackColor = Color.Black;
			сохранитьКакToolStripMenuItem.ForeColor = Color.White;
			сохранитьКакВANSIToolStripMenuItem.BackColor = Color.Black;
			сохранитьКакВANSIToolStripMenuItem.ForeColor = Color.White;
			открытьФайлВANSIToolStripMenuItem.BackColor = Color.Black;
			открытьФайлВANSIToolStripMenuItem.ForeColor = Color.White;
			вырезатьToolStripMenuItem.BackColor = Color.Black;
			вырезатьToolStripMenuItem.ForeColor = Color.White;
			увеличитьПрозрачностьToolStripMenuItem.BackColor = Color.Black;
			увеличитьПрозрачностьToolStripMenuItem.ForeColor = Color.White;
			уменьшитьПрозрачностьToolStripMenuItem.BackColor = Color.Black;
			уменьшитьПрозрачностьToolStripMenuItem.ForeColor = Color.White;
			открытьЭтотЖеФайлВANSIToolStripMenuItem.BackColor = Color.Black;
			открытьЭтотЖеФайлВANSIToolStripMenuItem.ForeColor = Color.White;
			поддержатьРазработчикаToolStripMenuItem.BackColor = Color.Black;
			поддержатьРазработчикаToolStripMenuItem.ForeColor = Color.White;
			открытьФайлToolStripMenuItem.BackColor = Color.Black;
			открытьФайлToolStripMenuItem.ForeColor = Color.White;
			сохранитьToolStripMenuItem.BackColor = Color.Black;
			сохранитьToolStripMenuItem.ForeColor = Color.White;
			сохранитьToolStripMenuItem.BackColor = Color.Black;
			сохранитьToolStripMenuItem.ForeColor = Color.White;
			автосохранениеToolStripMenuItem.BackColor = Color.Black;
			автосохранениеToolStripMenuItem.ForeColor = Color.White;
			копироватьToolStripMenuItem.BackColor = Color.Black;
			копироватьToolStripMenuItem.ForeColor = Color.White;
			вставитьToolStripMenuItem.BackColor = Color.Black;
			вставитьToolStripMenuItem.ForeColor = Color.White;
			копироватьToolStripMenuItem.BackColor = Color.Black;
			копироватьToolStripMenuItem.ForeColor = Color.White;
			выделитьВсёToolStripMenuItem.BackColor = Color.Black;
			выделитьВсёToolStripMenuItem.ForeColor = Color.White;
			отменитьToolStripMenuItem.BackColor = Color.Black;
			отменитьToolStripMenuItem.ForeColor = Color.White;
			вернутьToolStripMenuItem.BackColor = Color.Black;
			вернутьToolStripMenuItem.ForeColor = Color.White;
			настройкиШрифтаToolStripMenuItem.BackColor = Color.Black;
			настройкиШрифтаToolStripMenuItem.ForeColor = Color.White;
			параметрыToolStripMenuItem.BackColor = Color.Black;
			параметрыToolStripMenuItem.ForeColor = Color.White;
			оПрограммеToolStripMenuItem.BackColor = Color.Black;
			оПрограммеToolStripMenuItem.ForeColor = Color.White;
		}
		if (dark2.CheckState == CheckState.Unchecked)
		{
			заменитьТекстНаПустуюСтрокуToolStripMenuItem.BackColor = Color.White;
			заменитьТекстНаПустуюСтрокуToolStripMenuItem.ForeColor = Color.Black;
			временныйТекстToolStripMenuItem.BackColor = Color.White;
			временныйТекстToolStripMenuItem.ForeColor = Color.Black;
			открытьВременныйТекстToolStripMenuItem.BackColor = Color.White;
			открытьВременныйТекстToolStripMenuItem.ForeColor = Color.Black;
			вставитьНумерациюToolStripMenuItem.BackColor = Color.White;
			вставитьНумерациюToolStripMenuItem.ForeColor = Color.Black;
			отОдногоДоДесяти110ToolStripMenuItem.BackColor = Color.White;
			отОдногоДоДесяти110ToolStripMenuItem.ForeColor = Color.Black;
			отОдногоДоДвадцати110ToolStripMenuItem.BackColor = Color.White;
			отОдногоДоДвадцати110ToolStripMenuItem.ForeColor = Color.Black;
			отОдногоДоТридцати130ToolStripMenuItem.BackColor = Color.White;
			отОдногоДоТридцати130ToolStripMenuItem.ForeColor = Color.Black;
			отОдногоДоПятидесяти150ToolStripMenuItem.BackColor = Color.White;
			отОдногоДоПятидесяти150ToolStripMenuItem.ForeColor = Color.Black;
			открытьЭтотЖеФайлВUTF8ToolStripMenuItem.BackColor = Color.White;
			открытьЭтотЖеФайлВUTF8ToolStripMenuItem.ForeColor = Color.Black;
			темыToolStripMenuItem.BackColor = Color.White;
			темыToolStripMenuItem.ForeColor = Color.Black;
			открытьПоследнийФайлToolStripMenuItem.BackColor = Color.White;
			открытьПоследнийФайлToolStripMenuItem.ForeColor = Color.Black;
			найтиТекстToolStripMenuItem.BackColor = Color.White;
			найтиТекстToolStripMenuItem.ForeColor = Color.Black;
			заменаТекстаToolStripMenuItem.BackColor = Color.White;
			заменаТекстаToolStripMenuItem.ForeColor = Color.Black;
			открытьЭтотЖеФайлВANSIToolStripMenuItem.BackColor = Color.White;
			открытьЭтотЖеФайлВANSIToolStripMenuItem.ForeColor = Color.Black;
			сохранитьКакToolStripMenuItem.BackColor = Color.White;
			сохранитьКакToolStripMenuItem.ForeColor = Color.Black;
			сохранитьКакВANSIToolStripMenuItem.BackColor = Color.White;
			сохранитьКакВANSIToolStripMenuItem.ForeColor = Color.Black;
			открытьФайлВANSIToolStripMenuItem.BackColor = Color.White;
			открытьФайлВANSIToolStripMenuItem.ForeColor = Color.Black;
			вырезатьToolStripMenuItem.BackColor = Color.White;
			вырезатьToolStripMenuItem.ForeColor = Color.Black;
			увеличитьПрозрачностьToolStripMenuItem.BackColor = Color.White;
			увеличитьПрозрачностьToolStripMenuItem.ForeColor = Color.Black;
			уменьшитьПрозрачностьToolStripMenuItem.BackColor = Color.White;
			уменьшитьПрозрачностьToolStripMenuItem.ForeColor = Color.Black;
			поддержатьРазработчикаToolStripMenuItem.BackColor = Color.White;
			поддержатьРазработчикаToolStripMenuItem.ForeColor = Color.Black;
			открытьФайлToolStripMenuItem.BackColor = Color.White;
			открытьФайлToolStripMenuItem.ForeColor = Color.Black;
			сохранитьToolStripMenuItem.BackColor = Color.White;
			сохранитьToolStripMenuItem.ForeColor = Color.Black;
			сохранитьToolStripMenuItem.BackColor = Color.White;
			сохранитьToolStripMenuItem.ForeColor = Color.Black;
			автосохранениеToolStripMenuItem.BackColor = Color.White;
			автосохранениеToolStripMenuItem.ForeColor = Color.Black;
			копироватьToolStripMenuItem.BackColor = Color.White;
			копироватьToolStripMenuItem.ForeColor = Color.Black;
			вставитьToolStripMenuItem.BackColor = Color.White;
			вставитьToolStripMenuItem.ForeColor = Color.Black;
			копироватьToolStripMenuItem.BackColor = Color.White;
			копироватьToolStripMenuItem.ForeColor = Color.Black;
			выделитьВсёToolStripMenuItem.BackColor = Color.White;
			выделитьВсёToolStripMenuItem.ForeColor = Color.Black;
			отменитьToolStripMenuItem.BackColor = Color.White;
			отменитьToolStripMenuItem.ForeColor = Color.Black;
			вернутьToolStripMenuItem.BackColor = Color.White;
			вернутьToolStripMenuItem.ForeColor = Color.Black;
			настройкиШрифтаToolStripMenuItem.BackColor = Color.White;
			настройкиШрифтаToolStripMenuItem.ForeColor = Color.Black;
			параметрыToolStripMenuItem.BackColor = Color.White;
			параметрыToolStripMenuItem.ForeColor = Color.Black;
			оПрограммеToolStripMenuItem.BackColor = Color.White;
			оПрограммеToolStripMenuItem.ForeColor = Color.Black;
		}
		Settings.Default.dark21 = dark2.Checked;
	}

	private void dark4_CheckedChanged(object sender, EventArgs e)
	{
		if (dark4.CheckState == CheckState.Checked)
		{
			button3.BackColor = Color.White;
			button3.ForeColor = Color.Black;
			button4.BackColor = Color.White;
			button4.ForeColor = Color.Black;
			panel1.BackColor = Color.Black;
			panel1.ForeColor = Color.White;
		}
		if (dark4.CheckState == CheckState.Unchecked)
		{
			button4.BackColor = Color.White;
			button4.ForeColor = Color.Black;
			button3.BackColor = Color.White;
			button3.ForeColor = Color.Black;
			panel1.BackColor = Color.White;
			panel1.ForeColor = Color.Black;
		}
		Settings.Default.dark41 = dark4.Checked;
	}

	private void копироватьВсёToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.SelectAll();
		richTextBox1.Copy();
	}

	private void вырезатьВсёToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.SelectAll();
		richTextBox1.Cut();
	}

	private void выделитьВсеToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.SelectAll();
	}

	private void toolStripMenuItem2_Click(object sender, EventArgs e)
	{
		richTextBox1.Cut();
	}

	private void вставитьToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		richTextBox1.Paste();
	}

	private void копироватьToolStripMenuItem2_Click(object sender, EventArgs e)
	{
		richTextBox1.Copy();
	}

	private void toolStripMenuItem1_Click(object sender, EventArgs e)
	{
		autosave.Checked = false;
		if (saveFileDialog1.ShowDialog() != DialogResult.Cancel)
		{
			string fileName = saveFileDialog1.FileName;
			File.WriteAllText(fileName, richTextBox1.Text);
		}
	}

	private void сохранитьToolStripMenuItem2_Click(object sender, EventArgs e)
	{
		autosave.Checked = false;
		SaveFile();
	}

	private void dark1_CheckedChanged(object sender, EventArgs e)
	{
		if (dark1.CheckState == CheckState.Checked)
		{
			toolStripMenuItem1.ForeColor = Color.White;
			toolStripMenuItem1.BackColor = Color.Black;
			toolStripMenuItem2.ForeColor = Color.White;
			toolStripMenuItem2.BackColor = Color.Black;
			сохранитьToolStripMenuItem2.ForeColor = Color.White;
			сохранитьToolStripMenuItem2.BackColor = Color.Black;
			сохранитьКакToolStripMenuItem.ForeColor = Color.White;
			сохранитьКакToolStripMenuItem.BackColor = Color.Black;
			копироватьToolStripMenuItem2.ForeColor = Color.White;
			копироватьToolStripMenuItem2.BackColor = Color.Black;
			вставитьToolStripMenuItem1.ForeColor = Color.White;
			вставитьToolStripMenuItem1.BackColor = Color.Black;
			вырезатьToolStripMenuItem.ForeColor = Color.White;
			вырезатьToolStripMenuItem.BackColor = Color.Black;
			выделитьВсеToolStripMenuItem.ForeColor = Color.White;
			выделитьВсеToolStripMenuItem.BackColor = Color.Black;
			вырезатьВсёToolStripMenuItem.ForeColor = Color.White;
			вырезатьВсёToolStripMenuItem.BackColor = Color.Black;
			копироватьВсёToolStripMenuItem.ForeColor = Color.White;
			копироватьВсёToolStripMenuItem.BackColor = Color.Black;
		}
		if (dark1.CheckState == CheckState.Unchecked)
		{
			toolStripMenuItem1.ForeColor = Color.Black;
			toolStripMenuItem1.BackColor = Color.White;
			toolStripMenuItem2.ForeColor = Color.Black;
			toolStripMenuItem2.BackColor = Color.White;
			сохранитьToolStripMenuItem2.ForeColor = Color.Black;
			сохранитьToolStripMenuItem2.BackColor = Color.White;
			сохранитьКакToolStripMenuItem.ForeColor = Color.Black;
			сохранитьКакToolStripMenuItem.BackColor = Color.White;
			копироватьToolStripMenuItem2.ForeColor = Color.Black;
			копироватьToolStripMenuItem2.BackColor = Color.White;
			вставитьToolStripMenuItem1.ForeColor = Color.Black;
			вставитьToolStripMenuItem1.BackColor = Color.White;
			вырезатьToolStripMenuItem.ForeColor = Color.Black;
			вырезатьToolStripMenuItem.BackColor = Color.White;
			выделитьВсеToolStripMenuItem.ForeColor = Color.Black;
			выделитьВсеToolStripMenuItem.BackColor = Color.White;
			вырезатьВсёToolStripMenuItem.ForeColor = Color.Black;
			вырезатьВсёToolStripMenuItem.BackColor = Color.White;
			копироватьВсёToolStripMenuItem.ForeColor = Color.Black;
			копироватьВсёToolStripMenuItem.BackColor = Color.White;
		}
		Settings.Default.dark11 = dark1.Checked;
	}

	private void timer3_Tick(object sender, EventArgs e)
	{
		trackBar1.Enabled = true;
		timer3.Stop();
	}

	private void dark_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
	{
		Form2 form = new Form2();
		form.ShowDialog();
	}

	private void открытьЭтотЖеФайлВANSIToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			string fileName = openFileDialog1.FileName;
			using StreamReader streamReader = new StreamReader(fileName, Encoding.Default);
			string fileName2 = openFileDialog1.FileName;
			string text = streamReader.ReadToEnd();
			richTextBox1.Text = text;
			Text = header + " - " + Path.GetFileName(fileName2);
		}
		catch
		{
			try
			{
				args = Environment.GetCommandLineArgs();
				int lineFromCharIndex = richTextBox1.GetLineFromCharIndex(richTextBox1.SelectionStart);
				int firstCharIndexFromLine = richTextBox1.GetFirstCharIndexFromLine(lineFromCharIndex);
				string[] commandLineArgs = Environment.GetCommandLineArgs();
				fname = commandLineArgs[1];
				richTextBox1.Clear();
				using StreamReader streamReader2 = new StreamReader(fname, Encoding.Default);
				richTextBox1.Text = streamReader2.ReadToEnd();
				flg_newfile = false;
				flg_change = false;
			}
			catch
			{
			}
		}
	}

	private void autosel_Tick(object sender, EventArgs e)
	{
		if (Settings.Default.autoselect1)
		{
			autoselect.Checked = false;
			autoselect.Checked = true;
			autosel.Stop();
		}
		else
		{
			autoselect.Checked = true;
			autoselect.Checked = false;
			autosel.Stop();
		}
	}

	private void replacen_Click(object sender, EventArgs e)
	{
		if (заменаТекстаToolStripMenuItem.CheckState == CheckState.Checked)
		{
			string str = find.Text;
			int textLength = richTextBox1.TextLength;
			msgerror = 0;
			if (start < textLength)
			{
				if (msgerror == 0)
				{
					start = richTextBox1.Find(str, start, richTextBox1.Text.Length, RichTextBoxFinds.MatchCase) + 1;
					richTextBox1.ScrollToCaret();
					richTextBox1.SelectedText = replace.Text;
					richTextBox1.Refresh();
					msgerror = 0;
				}
				if (start == 0)
				{
					msgerror = 1;
					if (Settings.Default.language == 0)
					{
						MessageBox.Show("Не найдено текст по вашему запросу, учтите регистр или символы, и повторите попытку.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						richTextBox1.Undo();
					}
					if (Settings.Default.language == 1)
					{
						MessageBox.Show("Не знайдено текст на ваш запит, врахуйте регістр або символи, і повторіть спробу.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						richTextBox1.Undo();
					}
					if (Settings.Default.language == 2)
					{
						MessageBox.Show("Text for your request was not found, please be careful with case and characters and try again.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						richTextBox1.Undo();
					}
					if (Settings.Default.language == 3)
					{
						MessageBox.Show("リクエストのテキストが見つかりませんでした。大文字と小文字に注意して再試行してください。", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						richTextBox1.Undo();
					}
				}
				if (msgerror != 1)
				{
				}
			}
		}
		if (найтиТекстToolStripMenuItem.CheckState == CheckState.Checked)
		{
			string str2 = find.Text;
			int textLength2 = richTextBox1.TextLength;
			if (start < textLength2)
			{
				start = richTextBox1.Find(str2, start, richTextBox1.Text.Length, RichTextBoxFinds.MatchCase) + 1;
				richTextBox1.ScrollToCaret();
				RichTextBox richTextBox = richTextBox1;
				Color selectionColor = (richTextBox1.SelectionColor = Color.Red);
				richTextBox.SelectionColor = selectionColor;
			}
		}
	}

	private void find_TextChanged(object sender, EventArgs e)
	{
		replace.Enabled = true;
	}

	private void заменаТекстаToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (заменаТекстаToolStripMenuItem.CheckState == CheckState.Checked)
		{
			найтиТекстToolStripMenuItem.Enabled = false;
			if (Settings.Default.language == 0)
			{
				label4.Text = "Найти:";
				label8.Text = "Заменить:";
				replacen.Text = "Заменить далее...";
			}
			if (Settings.Default.language == 1)
			{
				label4.Text = "Знайти:";
				label8.Text = "Замінити:";
				replacen.Text = "Замінити далі...";
			}
			if (Settings.Default.language == 2)
			{
				label4.Text = "Find:";
				label8.Text = "Replace:";
				replacen.Text = "Replace next...";
			}
			if (Settings.Default.language == 3)
			{
				label4.Text = "検索:";
				label8.Text = "置換:";
				replacen.Text = "次を置換...";
			}
			find.Visible = true;
			replace.Visible = true;
			button2.Visible = true;
			replacen.Visible = true;
			label8.Visible = true;
			label4.Visible = true;
		}
		else
		{
			richTextBox1.BackColor = Settings.Default.customcolor;
			label4.BackColor = Settings.Default.customcolor;
			label8.BackColor = Settings.Default.customcolor;
			заменаТекстаToolStripMenuItem.Enabled = true;
			найтиТекстToolStripMenuItem.Enabled = true;
			find.Visible = false;
			replace.Visible = false;
			button2.Visible = false;
			replacen.Visible = false;
			label8.Visible = false;
			label4.Visible = false;
		}
	}

	private void button2_Click(object sender, EventArgs e)
	{
		if (найтиТекстToolStripMenuItem.CheckState == CheckState.Checked)
		{
			label4.Top -= 24;
			find.Top -= 24;
		}
		richTextBox1.BackColor = Settings.Default.customcolor;
		label4.BackColor = Settings.Default.customcolor;
		label8.BackColor = Settings.Default.customcolor;
		richTextBox1.ForeColor = Color.White;
		richTextBox1.ForeColor = Settings.Default.customfcolor;
		richTextBox1.SelectionColor = Color.White;
		richTextBox1.SelectionColor = Settings.Default.customfcolor;
		richTextBox1.Refresh();
		заменаТекстаToolStripMenuItem.CheckState = CheckState.Unchecked;
		найтиТекстToolStripMenuItem.CheckState = CheckState.Unchecked;
		заменаТекстаToolStripMenuItem.Enabled = true;
		найтиТекстToolStripMenuItem.Enabled = true;
		find.Visible = false;
		replace.Visible = false;
		button2.Visible = false;
		replacen.Visible = false;
		label8.Visible = false;
		label4.Visible = false;
	}

	private void найтиТекстToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (найтиТекстToolStripMenuItem.CheckState == CheckState.Checked)
		{
			label4.Top += 24;
			find.Top += 24;
			if (Settings.Default.language == 0)
			{
				label4.Text = "Найти:";
				replacen.Text = "Найти далее...";
			}
			if (Settings.Default.language == 1)
			{
				label4.Text = "Знайти:";
				replacen.Text = "Знайти далі...";
			}
			if (Settings.Default.language == 2)
			{
				label4.Text = "Find:";
				replacen.Text = "Find next...";
			}
			if (Settings.Default.language == 3)
			{
				label4.Text = "検索:";
				replacen.Text = "次を見つける...";
			}
			заменаТекстаToolStripMenuItem.Enabled = false;
			find.Visible = true;
			replace.Visible = false;
			button2.Visible = true;
			replacen.Visible = true;
			label8.Visible = false;
			label4.Visible = true;
		}
		else
		{
			label4.Top -= 24;
			find.Top -= 24;
			richTextBox1.BackColor = Settings.Default.customcolor;
			label4.BackColor = Settings.Default.customcolor;
			label8.BackColor = Settings.Default.customcolor;
			richTextBox1.SelectionColor = Color.White;
			richTextBox1.ForeColor = Color.White;
			richTextBox1.ForeColor = Settings.Default.customfcolor;
			richTextBox1.SelectionColor = Settings.Default.customfcolor;
			richTextBox1.Refresh();
			заменаТекстаToolStripMenuItem.Enabled = true;
			найтиТекстToolStripMenuItem.Enabled = true;
			find.Visible = false;
			replace.Visible = false;
			button2.Visible = false;
			replacen.Visible = false;
			label8.Visible = false;
			label4.Visible = false;
		}
	}

	private void context_Tick(object sender, EventArgs e)
	{
		if (Settings.Default.dark21)
		{
			dark2.Checked = false;
			dark2.Checked = true;
			context.Stop();
		}
		else
		{
			dark2.Checked = true;
			dark2.Checked = false;
			context.Stop();
		}
	}

	private void find_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode != Keys.Return)
		{
			return;
		}
		if (заменаТекстаToolStripMenuItem.CheckState == CheckState.Checked)
		{
			string str = find.Text;
			int textLength = richTextBox1.TextLength;
			msgerror = 0;
			if (start < textLength)
			{
				if (msgerror == 0)
				{
					start = richTextBox1.Find(str, start, richTextBox1.Text.Length, RichTextBoxFinds.MatchCase) + 1;
					richTextBox1.ScrollToCaret();
					richTextBox1.SelectedText = replace.Text;
					richTextBox1.Refresh();
					msgerror = 0;
				}
				if (start == 0)
				{
					msgerror = 1;
					if (Settings.Default.language == 0)
					{
						MessageBox.Show("Не найдено текст по вашему запросу, учтите регистр или символы, и повторите попытку.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						richTextBox1.Undo();
					}
					if (Settings.Default.language == 1)
					{
						MessageBox.Show("Не знайдено текст на ваш запит, врахуйте регістр або символи, і повторіть спробу.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						richTextBox1.Undo();
					}
					if (Settings.Default.language == 2)
					{
						MessageBox.Show("Text for your request was not found, please be careful with case and characters and try again.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						richTextBox1.Undo();
					}
					if (Settings.Default.language == 3)
					{
						MessageBox.Show("リクエストのテキストが見つかりませんでした。大文字と小文字に注意して再試行してください。", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						richTextBox1.Undo();
					}
				}
				if (msgerror != 1)
				{
				}
			}
		}
		if (найтиТекстToolStripMenuItem.CheckState == CheckState.Checked)
		{
			string str2 = find.Text;
			int textLength2 = richTextBox1.TextLength;
			if (start < textLength2)
			{
				start = richTextBox1.Find(str2, start, richTextBox1.Text.Length, RichTextBoxFinds.MatchCase) + 1;
				richTextBox1.ScrollToCaret();
				RichTextBox richTextBox = richTextBox1;
				Color selectionColor = (richTextBox1.SelectionColor = Color.Red);
				richTextBox.SelectionColor = selectionColor;
			}
		}
	}

	private void Form1_SizeChanged(object sender, EventArgs e)
	{
		if (base.Width <= 590)
		{
			richTextBox1.BackColor = Settings.Default.customcolor;
			label4.BackColor = Settings.Default.customcolor;
			label8.BackColor = Settings.Default.customcolor;
			if (найтиТекстToolStripMenuItem.CheckState == CheckState.Checked)
			{
				label4.Top -= 24;
				find.Top -= 24;
			}
			заменаТекстаToolStripMenuItem.CheckState = CheckState.Unchecked;
			найтиТекстToolStripMenuItem.CheckState = CheckState.Unchecked;
			заменаТекстаToolStripMenuItem.Enabled = false;
			найтиТекстToolStripMenuItem.Enabled = false;
			find.Visible = false;
			replace.Visible = false;
			button2.Visible = false;
			replacen.Visible = false;
			label8.Visible = false;
			label4.Visible = false;
		}
		else
		{
			заменаТекстаToolStripMenuItem.Enabled = true;
			найтиТекстToolStripMenuItem.Enabled = true;
		}
	}

	private void открытьПоследнийФайлToolStripMenuItem_Click(object sender, EventArgs e)
	{
		autosave.Checked = false;
		label7.BackColor = Color.Red;
		if (richTextBox1.TextLength < 1)
		{
			try
			{
				string lastfile = Settings.Default.lastfile;
				string text = File.ReadAllText(lastfile);
				richTextBox1.Text = text;
				Text = header + " - " + Path.GetFileName(lastfile);
				return;
			}
			catch
			{
				if (Settings.Default.language == 0)
				{
					MessageBox.Show("У вас еще нет недавнего файла, либо недавний файл был удален/перемещён.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
				if (Settings.Default.language == 1)
				{
					MessageBox.Show("У вас ще немає недавнього файлу, або нещодавній файл був видалений/переміщений.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
				if (Settings.Default.language == 2)
				{
					MessageBox.Show("You do not have a recent file yet, or a recent file has been deleted/moved.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
				if (Settings.Default.language == 3)
				{
					MessageBox.Show("最近使用したファイルがまだないか、最近使用したファイルが削除/移動されています。", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
				return;
			}
		}
		if (lang.SelectedIndex == 0)
		{
			topmost.Checked = false;
			switch (MessageBox.Show("Хотите сохранить документ перед открытием нового?", "Предупреждение", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
			{
			case DialogResult.No:
				try
				{
					string lastfile4 = Settings.Default.lastfile;
					string text4 = File.ReadAllText(lastfile4);
					richTextBox1.Text = text4;
					Text = header + " - " + Path.GetFileName(lastfile4);
					break;
				}
				catch
				{
					if (Settings.Default.language == 0)
					{
						MessageBox.Show("У вас еще нет недавнего файла, либо недавний файл был удален/перемещён.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 1)
					{
						MessageBox.Show("У вас ще немає недавнього файлу, або нещодавній файл був видалений/переміщений.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 2)
					{
						MessageBox.Show("You do not have a recent file yet, or a recent file has been deleted/moved.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 3)
					{
						MessageBox.Show("最近使用したファイルがまだないか、最近使用したファイルが削除/移動されています。", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					break;
				}
			case DialogResult.Yes:
			{
				if (saveFileDialog1.ShowDialog() == DialogResult.Cancel)
				{
					break;
				}
				string fileName = saveFileDialog1.FileName;
				File.WriteAllText(fileName, richTextBox1.Text);
				richTextBox1.Clear();
				try
				{
					string lastfile2 = Settings.Default.lastfile;
					string text2 = File.ReadAllText(lastfile2);
					richTextBox1.Text = text2;
					Text = header + " - " + Path.GetFileName(lastfile2);
				}
				catch
				{
					if (Settings.Default.language == 0)
					{
						MessageBox.Show("У вас еще нет недавнего файла, либо недавний файл был удален/перемещён.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 1)
					{
						MessageBox.Show("У вас ще немає недавнього файлу, або нещодавній файл був видалений/переміщений.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 2)
					{
						MessageBox.Show("You do not have a recent file yet, or a recent file has been deleted/moved.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 3)
					{
						MessageBox.Show("最近使用したファイルがまだないか、最近使用したファイルが削除/移動されています。", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
				}
				if (richTextBox1.TextLength != 0)
				{
					break;
				}
				try
				{
					string lastfile3 = Settings.Default.lastfile;
					string text3 = File.ReadAllText(lastfile3);
					richTextBox1.Text = text3;
					Text = header + " - " + Path.GetFileName(lastfile3);
					break;
				}
				catch
				{
					if (Settings.Default.language == 0)
					{
						MessageBox.Show("У вас еще нет недавнего файла, либо недавний файл был удален/перемещён.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 1)
					{
						MessageBox.Show("У вас ще немає недавнього файлу, або нещодавній файл був видалений/переміщений.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 2)
					{
						MessageBox.Show("You do not have a recent file yet, or a recent file has been deleted/moved.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 3)
					{
						MessageBox.Show("最近使用したファイルがまだないか、最近使用したファイルが削除/移動されています。", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					break;
				}
			}
			}
		}
		else if (lang.SelectedIndex == 1)
		{
			topmost.Checked = false;
			switch (MessageBox.Show("Бажаєте зберегти документ перед відкриттям нового?", "Попередження", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
			{
			case DialogResult.No:
				try
				{
					string lastfile7 = Settings.Default.lastfile;
					string text7 = File.ReadAllText(lastfile7);
					richTextBox1.Text = text7;
					Text = header + " - " + Path.GetFileName(lastfile7);
					break;
				}
				catch
				{
					if (Settings.Default.language == 0)
					{
						MessageBox.Show("У вас еще нет недавнего файла, либо недавний файл был удален/перемещён.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 1)
					{
						MessageBox.Show("У вас ще немає недавнього файлу, або нещодавній файл був видалений/переміщений.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 2)
					{
						MessageBox.Show("You do not have a recent file yet, or a recent file has been deleted/moved.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 3)
					{
						MessageBox.Show("最近使用したファイルがまだないか、最近使用したファイルが削除/移動されています。", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					break;
				}
			case DialogResult.Yes:
			{
				if (saveFileDialog1.ShowDialog() == DialogResult.Cancel)
				{
					break;
				}
				string fileName2 = saveFileDialog1.FileName;
				File.WriteAllText(fileName2, richTextBox1.Text);
				richTextBox1.Clear();
				try
				{
					string lastfile5 = Settings.Default.lastfile;
					string text5 = File.ReadAllText(lastfile5);
					richTextBox1.Text = text5;
					Text = header + " - " + Path.GetFileName(lastfile5);
				}
				catch
				{
					if (Settings.Default.language == 0)
					{
						MessageBox.Show("У вас еще нет недавнего файла, либо недавний файл был удален/перемещён.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 1)
					{
						MessageBox.Show("У вас ще немає недавнього файлу, або нещодавній файл був видалений/переміщений.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 2)
					{
						MessageBox.Show("You do not have a recent file yet, or a recent file has been deleted/moved.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 3)
					{
						MessageBox.Show("最近使用したファイルがまだないか、最近使用したファイルが削除/移動されています。", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
				}
				if (richTextBox1.TextLength != 0)
				{
					break;
				}
				try
				{
					string lastfile6 = Settings.Default.lastfile;
					string text6 = File.ReadAllText(lastfile6);
					richTextBox1.Text = text6;
					Text = header + " - " + Path.GetFileName(lastfile6);
					break;
				}
				catch
				{
					if (Settings.Default.language == 0)
					{
						MessageBox.Show("У вас еще нет недавнего файла, либо недавний файл был удален/перемещён.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 1)
					{
						MessageBox.Show("У вас ще немає недавнього файлу, або нещодавній файл був видалений/переміщений.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 2)
					{
						MessageBox.Show("You do not have a recent file yet, or a recent file has been deleted/moved.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 3)
					{
						MessageBox.Show("最近使用したファイルがまだないか、最近使用したファイルが削除/移動されています。", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					break;
				}
			}
			}
		}
		else if (lang.SelectedIndex == 2)
		{
			topmost.Checked = false;
			switch (MessageBox.Show("Would you like to save the document before opening a new one?", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
			{
			case DialogResult.No:
				try
				{
					string lastfile10 = Settings.Default.lastfile;
					string text10 = File.ReadAllText(lastfile10);
					richTextBox1.Text = text10;
					Text = header + " - " + Path.GetFileName(lastfile10);
					break;
				}
				catch
				{
					if (Settings.Default.language == 0)
					{
						MessageBox.Show("У вас еще нет недавнего файла, либо недавний файл был удален/перемещён.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 1)
					{
						MessageBox.Show("У вас ще немає недавнього файлу, або нещодавній файл був видалений/переміщений.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 2)
					{
						MessageBox.Show("You do not have a recent file yet, or a recent file has been deleted/moved.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 3)
					{
						MessageBox.Show("最近使用したファイルがまだないか、最近使用したファイルが削除/移動されています。", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					break;
				}
			case DialogResult.Yes:
			{
				if (saveFileDialog1.ShowDialog() == DialogResult.Cancel)
				{
					break;
				}
				string fileName3 = saveFileDialog1.FileName;
				File.WriteAllText(fileName3, richTextBox1.Text);
				richTextBox1.Clear();
				try
				{
					string lastfile8 = Settings.Default.lastfile;
					string text8 = File.ReadAllText(lastfile8);
					richTextBox1.Text = text8;
					Text = header + " - " + Path.GetFileName(lastfile8);
				}
				catch
				{
					if (Settings.Default.language == 0)
					{
						MessageBox.Show("У вас еще нет недавнего файла, либо недавний файл был удален/перемещён.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 1)
					{
						MessageBox.Show("У вас ще немає недавнього файлу, або нещодавній файл був видалений/переміщений.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 2)
					{
						MessageBox.Show("You do not have a recent file yet, or a recent file has been deleted/moved.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 3)
					{
						MessageBox.Show("最近使用したファイルがまだないか、最近使用したファイルが削除/移動されています。", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
				}
				if (richTextBox1.TextLength != 0)
				{
					break;
				}
				try
				{
					string lastfile9 = Settings.Default.lastfile;
					string text9 = File.ReadAllText(lastfile9);
					richTextBox1.Text = text9;
					Text = header + " - " + Path.GetFileName(lastfile9);
					break;
				}
				catch
				{
					if (Settings.Default.language == 0)
					{
						MessageBox.Show("У вас еще нет недавнего файла, либо недавний файл был удален/перемещён.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 1)
					{
						MessageBox.Show("У вас ще немає недавнього файлу, або нещодавній файл був видалений/переміщений.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 2)
					{
						MessageBox.Show("You do not have a recent file yet, or a recent file has been deleted/moved.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 3)
					{
						MessageBox.Show("最近使用したファイルがまだないか、最近使用したファイルが削除/移動されています。", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					break;
				}
			}
			}
		}
		else
		{
			if (lang.SelectedIndex != 3)
			{
				return;
			}
			topmost.Checked = false;
			switch (MessageBox.Show("新しいドキュメントを開く前にドキュメントを保存したいですか?", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
			{
			case DialogResult.No:
				try
				{
					string lastfile13 = Settings.Default.lastfile;
					string text13 = File.ReadAllText(lastfile13);
					richTextBox1.Text = text13;
					Text = header + " - " + Path.GetFileName(lastfile13);
					break;
				}
				catch
				{
					if (Settings.Default.language == 0)
					{
						MessageBox.Show("У вас еще нет недавнего файла, либо недавний файл был удален/перемещён.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 1)
					{
						MessageBox.Show("У вас ще немає недавнього файлу, або нещодавній файл був видалений/переміщений.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 2)
					{
						MessageBox.Show("You do not have a recent file yet, or a recent file has been deleted/moved.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 3)
					{
						MessageBox.Show("最近使用したファイルがまだないか、最近使用したファイルが削除/移動されています。", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					break;
				}
			case DialogResult.Yes:
			{
				if (saveFileDialog1.ShowDialog() == DialogResult.Cancel)
				{
					break;
				}
				string fileName4 = saveFileDialog1.FileName;
				File.WriteAllText(fileName4, richTextBox1.Text);
				richTextBox1.Clear();
				try
				{
					string lastfile11 = Settings.Default.lastfile;
					string text11 = File.ReadAllText(lastfile11);
					richTextBox1.Text = text11;
					Text = header + " - " + Path.GetFileName(lastfile11);
				}
				catch
				{
					if (Settings.Default.language == 0)
					{
						MessageBox.Show("У вас еще нет недавнего файла, либо недавний файл был удален/перемещён.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 1)
					{
						MessageBox.Show("У вас ще немає недавнього файлу, або нещодавній файл був видалений/переміщений.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 2)
					{
						MessageBox.Show("You do not have a recent file yet, or a recent file has been deleted/moved.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 3)
					{
						MessageBox.Show("最近使用したファイルがまだないか、最近使用したファイルが削除/移動されています。", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
				}
				if (richTextBox1.TextLength != 0)
				{
					break;
				}
				try
				{
					string lastfile12 = Settings.Default.lastfile;
					string text12 = File.ReadAllText(lastfile12);
					richTextBox1.Text = text12;
					Text = header + " - " + Path.GetFileName(lastfile12);
					break;
				}
				catch
				{
					if (Settings.Default.language == 0)
					{
						MessageBox.Show("У вас еще нет недавнего файла, либо недавний файл был удален/перемещён.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 1)
					{
						MessageBox.Show("У вас ще немає недавнього файлу, або нещодавній файл був видалений/переміщений.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 2)
					{
						MessageBox.Show("You do not have a recent file yet, or a recent file has been deleted/moved.", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					if (Settings.Default.language == 3)
					{
						MessageBox.Show("最近使用したファイルがまだないか、最近使用したファイルが削除/移動されています。", "MakuTyper", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					break;
				}
			}
			}
		}
	}

	private void last_CheckedChanged(object sender, EventArgs e)
	{
		if (last.Checked)
		{
			открытьПоследнийФайлToolStripMenuItem.Text = Settings.Default.lastfile;
			Settings.Default.last1 = true;
		}
		else
		{
			Settings.Default.last1 = false;
		}
	}

	private void around1_CheckedChanged(object sender, EventArgs e)
	{
		if (around1.Checked)
		{
			label1.Visible = true;
			label9.Visible = true;
		}
		if (!around1.Checked)
		{
			label1.Visible = false;
			label9.Visible = false;
		}
	}

	private void button3_Click(object sender, EventArgs e)
	{
		ColorDialog colorDialog = new ColorDialog();
		colorDialog.AllowFullOpen = true;
		colorDialog.FullOpen = true;
		colorDialog.AnyColor = true;
		if (colorDialog.ShowDialog() == DialogResult.OK)
		{
			richTextBox1.BackColor = colorDialog.Color;
			label4.BackColor = colorDialog.Color;
			label8.BackColor = colorDialog.Color;
			Settings.Default.customcolor = richTextBox1.BackColor;
			Settings.Default.customcolor = label4.BackColor;
			Settings.Default.customcolor = label8.BackColor;
			Settings.Default.customcolor = colorDialog.Color;
			Settings.Default.Save();
		}
	}

	private void button4_Click(object sender, EventArgs e)
	{
		ColorDialog colorDialog = new ColorDialog();
		colorDialog.AllowFullOpen = true;
		colorDialog.FullOpen = false;
		colorDialog.AnyColor = false;
		if (colorDialog.ShowDialog() == DialogResult.OK)
		{
			richTextBox1.ForeColor = colorDialog.Color;
			Settings.Default.customfcolor = richTextBox1.ForeColor;
			Settings.Default.customfcolor = label4.ForeColor;
			Settings.Default.customfcolor = label8.ForeColor;
			Settings.Default.customfcolor = colorDialog.Color;
			Settings.Default.Save();
		}
	}

	private void ссылкаНаGruvboxToolStripMenuItem_Click(object sender, EventArgs e)
	{
		Process.Start("https://github.com/morhetz/gruvbox");
	}

	private void toolStripMenuItem3_Click(object sender, EventArgs e)
	{
		richTextBox1.BackColor = Color.FromArgb(13, 17, 23);
		richTextBox1.ForeColor = Color.FromArgb(32, 117, 247);
		label4.ForeColor = Color.FromArgb(32, 117, 247);
		label8.ForeColor = Color.FromArgb(32, 117, 247);
		label4.BackColor = Color.FromArgb(13, 17, 23);
		label8.BackColor = Color.FromArgb(13, 17, 23);
		Settings.Default.customcolor = richTextBox1.BackColor;
		Settings.Default.customcolor = label4.BackColor;
		Settings.Default.customcolor = label8.BackColor;
		Settings.Default.customfcolor = richTextBox1.ForeColor;
		Settings.Default.customfcolor = label4.ForeColor;
		Settings.Default.customfcolor = label8.ForeColor;
		Settings.Default.Save();
	}

	private void youTubeToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.BackColor = Color.FromArgb(40, 40, 40);
		richTextBox1.ForeColor = Color.White;
		label4.ForeColor = Color.White;
		label8.ForeColor = Color.White;
		label4.BackColor = Color.FromArgb(40, 40, 40);
		label8.BackColor = Color.FromArgb(40, 40, 40);
		Settings.Default.customcolor = richTextBox1.BackColor;
		Settings.Default.customcolor = label4.BackColor;
		Settings.Default.customcolor = label8.BackColor;
		Settings.Default.customfcolor = richTextBox1.ForeColor;
		Settings.Default.customfcolor = label4.ForeColor;
		Settings.Default.customfcolor = label8.ForeColor;
		Settings.Default.Save();
	}

	private void catppuccinToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.BackColor = Color.FromArgb(48, 52, 70);
		richTextBox1.ForeColor = Color.FromArgb(198, 208, 245);
		label4.ForeColor = Color.FromArgb(198, 208, 245);
		label8.ForeColor = Color.FromArgb(198, 208, 245);
		label4.BackColor = Color.FromArgb(48, 52, 70);
		label8.BackColor = Color.FromArgb(48, 52, 70);
		Settings.Default.customcolor = richTextBox1.BackColor;
		Settings.Default.customcolor = label4.BackColor;
		Settings.Default.customcolor = label8.BackColor;
		Settings.Default.customfcolor = richTextBox1.ForeColor;
		Settings.Default.customfcolor = label4.ForeColor;
		Settings.Default.customfcolor = label8.ForeColor;
		Settings.Default.Save();
	}

	private void firefoxAlpenglowToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.BackColor = Color.FromArgb(47, 37, 84);
		richTextBox1.ForeColor = Color.White;
		label4.ForeColor = Color.White;
		label8.ForeColor = Color.White;
		label4.BackColor = Color.FromArgb(47, 37, 84);
		label8.BackColor = Color.FromArgb(47, 37, 84);
		Settings.Default.customcolor = richTextBox1.BackColor;
		Settings.Default.customcolor = label4.BackColor;
		Settings.Default.customcolor = label8.BackColor;
		Settings.Default.customfcolor = richTextBox1.ForeColor;
		Settings.Default.customfcolor = label4.ForeColor;
		Settings.Default.customfcolor = label8.ForeColor;
		Settings.Default.Save();
	}

	private void gogoanimesToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.BackColor = Color.FromArgb(19, 31, 36);
		richTextBox1.ForeColor = Color.FromArgb(88, 204, 2);
		label4.ForeColor = Color.FromArgb(88, 204, 2);
		label8.ForeColor = Color.FromArgb(88, 204, 2);
		label4.BackColor = Color.FromArgb(19, 31, 36);
		label8.BackColor = Color.FromArgb(19, 31, 36);
		Settings.Default.customcolor = richTextBox1.BackColor;
		Settings.Default.customcolor = label4.BackColor;
		Settings.Default.customcolor = label8.BackColor;
		Settings.Default.customfcolor = richTextBox1.ForeColor;
		Settings.Default.customfcolor = label4.ForeColor;
		Settings.Default.customfcolor = label8.ForeColor;
		Settings.Default.Save();
	}

	private void discordToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.BackColor = Color.FromArgb(49, 51, 56);
		richTextBox1.ForeColor = Color.FromArgb(219, 222, 225);
		label4.ForeColor = Color.FromArgb(219, 222, 225);
		label8.ForeColor = Color.FromArgb(219, 222, 225);
		label4.BackColor = Color.FromArgb(49, 51, 56);
		label8.BackColor = Color.FromArgb(49, 51, 56);
		Settings.Default.customcolor = richTextBox1.BackColor;
		Settings.Default.customcolor = label4.BackColor;
		Settings.Default.customcolor = label8.BackColor;
		Settings.Default.customfcolor = richTextBox1.ForeColor;
		Settings.Default.customfcolor = label4.ForeColor;
		Settings.Default.customfcolor = label8.ForeColor;
		Settings.Default.Save();
	}

	private void spotifyToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.BackColor = Color.FromArgb(18, 18, 18);
		richTextBox1.ForeColor = Color.White;
		label4.ForeColor = Color.White;
		label8.ForeColor = Color.White;
		label4.BackColor = Color.FromArgb(18, 18, 18);
		label8.BackColor = Color.FromArgb(18, 18, 18);
		Settings.Default.customcolor = richTextBox1.BackColor;
		Settings.Default.customcolor = label4.BackColor;
		Settings.Default.customcolor = label8.BackColor;
		Settings.Default.customfcolor = richTextBox1.ForeColor;
		Settings.Default.customfcolor = label4.ForeColor;
		Settings.Default.customfcolor = label8.ForeColor;
		Settings.Default.Save();
	}

	private void telegramToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.BackColor = Color.FromArgb(10, 7, 39);
		richTextBox1.ForeColor = Color.White;
		label4.ForeColor = Color.White;
		label8.ForeColor = Color.White;
		label4.BackColor = Color.FromArgb(10, 7, 39);
		label8.BackColor = Color.FromArgb(10, 7, 39);
		Settings.Default.customcolor = richTextBox1.BackColor;
		Settings.Default.customcolor = label4.BackColor;
		Settings.Default.customcolor = label8.BackColor;
		Settings.Default.customfcolor = richTextBox1.ForeColor;
		Settings.Default.customfcolor = label4.ForeColor;
		Settings.Default.customfcolor = label8.ForeColor;
		Settings.Default.Save();
	}

	private void osuToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.BackColor = Color.FromArgb(61, 57, 71);
		richTextBox1.ForeColor = Color.White;
		label4.ForeColor = Color.White;
		label8.ForeColor = Color.White;
		label4.BackColor = Color.FromArgb(61, 57, 71);
		label8.BackColor = Color.FromArgb(61, 57, 71);
		Settings.Default.customcolor = richTextBox1.BackColor;
		Settings.Default.customcolor = label4.BackColor;
		Settings.Default.customcolor = label8.BackColor;
		Settings.Default.customfcolor = richTextBox1.ForeColor;
		Settings.Default.customfcolor = label4.ForeColor;
		Settings.Default.customfcolor = label8.ForeColor;
		Settings.Default.Save();
	}

	private void fLStudioToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.BackColor = Color.FromArgb(46, 62, 72);
		richTextBox1.ForeColor = Color.White;
		label4.ForeColor = Color.White;
		label8.ForeColor = Color.White;
		label4.BackColor = Color.FromArgb(46, 62, 72);
		label8.BackColor = Color.FromArgb(46, 62, 72);
		Settings.Default.customcolor = richTextBox1.BackColor;
		Settings.Default.customcolor = label4.BackColor;
		Settings.Default.customcolor = label8.BackColor;
		Settings.Default.customfcolor = richTextBox1.ForeColor;
		Settings.Default.customfcolor = label4.ForeColor;
		Settings.Default.customfcolor = label8.ForeColor;
		Settings.Default.Save();
	}

	private void chatGPTToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.BackColor = Color.FromArgb(52, 53, 65);
		richTextBox1.ForeColor = Color.FromArgb(167, 170, 194);
		label4.ForeColor = Color.FromArgb(167, 170, 194);
		label8.ForeColor = Color.FromArgb(167, 170, 194);
		label4.BackColor = Color.FromArgb(52, 53, 65);
		label8.BackColor = Color.FromArgb(52, 53, 65);
		Settings.Default.customcolor = richTextBox1.BackColor;
		Settings.Default.customcolor = label4.BackColor;
		Settings.Default.customcolor = label8.BackColor;
		Settings.Default.customfcolor = richTextBox1.ForeColor;
		Settings.Default.customfcolor = label4.ForeColor;
		Settings.Default.customfcolor = label8.ForeColor;
		Settings.Default.Save();
	}

	private void microsoftWordToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.BackColor = Color.FromArgb(43, 87, 154);
		richTextBox1.ForeColor = Color.White;
		label4.ForeColor = Color.White;
		label8.ForeColor = Color.White;
		label4.BackColor = Color.FromArgb(43, 87, 154);
		label8.BackColor = Color.FromArgb(43, 87, 154);
		Settings.Default.customcolor = richTextBox1.BackColor;
		Settings.Default.customcolor = label4.BackColor;
		Settings.Default.customcolor = label8.BackColor;
		Settings.Default.customfcolor = richTextBox1.ForeColor;
		Settings.Default.customfcolor = label4.ForeColor;
		Settings.Default.customfcolor = label8.ForeColor;
		Settings.Default.Save();
	}

	private void microsoftPowerpointToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.BackColor = Color.FromArgb(183, 71, 42);
		richTextBox1.ForeColor = Color.White;
		label4.ForeColor = Color.White;
		label8.ForeColor = Color.White;
		label4.BackColor = Color.FromArgb(183, 71, 42);
		label8.BackColor = Color.FromArgb(183, 71, 42);
		Settings.Default.customcolor = richTextBox1.BackColor;
		Settings.Default.customcolor = label4.BackColor;
		Settings.Default.customcolor = label8.BackColor;
		Settings.Default.customfcolor = richTextBox1.ForeColor;
		Settings.Default.customfcolor = label4.ForeColor;
		Settings.Default.customfcolor = label8.ForeColor;
		Settings.Default.Save();
	}

	private void microsoftExcelToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.BackColor = Color.FromArgb(33, 115, 70);
		richTextBox1.ForeColor = Color.White;
		label4.ForeColor = Color.White;
		label8.ForeColor = Color.White;
		label4.BackColor = Color.FromArgb(33, 115, 70);
		label8.BackColor = Color.FromArgb(33, 115, 70);
		Settings.Default.customcolor = richTextBox1.BackColor;
		Settings.Default.customcolor = label4.BackColor;
		Settings.Default.customcolor = label8.BackColor;
		Settings.Default.customfcolor = richTextBox1.ForeColor;
		Settings.Default.customfcolor = label4.ForeColor;
		Settings.Default.customfcolor = label8.ForeColor;
		Settings.Default.Save();
	}

	private void windows7BSODToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.BackColor = Color.FromArgb(0, 0, 128);
		richTextBox1.ForeColor = Color.White;
		label4.ForeColor = Color.White;
		label8.ForeColor = Color.White;
		label4.BackColor = Color.FromArgb(0, 0, 128);
		label8.BackColor = Color.FromArgb(0, 0, 128);
		Settings.Default.customcolor = richTextBox1.BackColor;
		Settings.Default.customcolor = label4.BackColor;
		Settings.Default.customcolor = label8.BackColor;
		Settings.Default.customfcolor = richTextBox1.ForeColor;
		Settings.Default.customfcolor = label4.ForeColor;
		Settings.Default.customfcolor = label8.ForeColor;
		Settings.Default.Save();
	}

	private void windows8BSODToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.BackColor = Color.FromArgb(31, 103, 177);
		richTextBox1.ForeColor = Color.White;
		label4.ForeColor = Color.White;
		label8.ForeColor = Color.White;
		label4.BackColor = Color.FromArgb(31, 103, 177);
		label8.BackColor = Color.FromArgb(31, 103, 177);
		Settings.Default.customcolor = richTextBox1.BackColor;
		Settings.Default.customcolor = label4.BackColor;
		Settings.Default.customcolor = label8.BackColor;
		Settings.Default.customfcolor = richTextBox1.ForeColor;
		Settings.Default.customfcolor = label4.ForeColor;
		Settings.Default.customfcolor = label8.ForeColor;
		Settings.Default.Save();
	}

	private void portalEndingToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.BackColor = Color.Black;
		richTextBox1.ForeColor = Color.FromArgb(173, 135, 41);
		label4.ForeColor = Color.FromArgb(173, 135, 41);
		label8.ForeColor = Color.FromArgb(173, 135, 41);
		label4.BackColor = Color.Black;
		label8.BackColor = Color.Black;
		Settings.Default.customcolor = richTextBox1.BackColor;
		Settings.Default.customcolor = label4.BackColor;
		Settings.Default.customcolor = label8.BackColor;
		Settings.Default.customfcolor = richTextBox1.ForeColor;
		Settings.Default.customfcolor = label4.ForeColor;
		Settings.Default.customfcolor = label8.ForeColor;
		Settings.Default.Save();
	}

	private void radminVPNToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.BackColor = Color.FromArgb(14, 22, 33);
		richTextBox1.ForeColor = Color.FromArgb(64, 162, 181);
		label4.ForeColor = Color.FromArgb(64, 162, 181);
		label8.ForeColor = Color.FromArgb(64, 162, 181);
		label4.BackColor = Color.FromArgb(14, 22, 33);
		label8.BackColor = Color.FromArgb(14, 22, 33);
		Settings.Default.customcolor = richTextBox1.BackColor;
		Settings.Default.customcolor = label4.BackColor;
		Settings.Default.customcolor = label8.BackColor;
		Settings.Default.customfcolor = richTextBox1.ForeColor;
		Settings.Default.customfcolor = label4.ForeColor;
		Settings.Default.customfcolor = label8.ForeColor;
		Settings.Default.Save();
	}

	private void melodyne4ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBox1.BackColor = Color.FromArgb(236, 236, 236);
		richTextBox1.ForeColor = Color.FromArgb(232, 167, 106);
		label4.ForeColor = Color.FromArgb(232, 167, 106);
		label8.ForeColor = Color.FromArgb(232, 167, 106);
		label4.BackColor = Color.FromArgb(236, 236, 236);
		label8.BackColor = Color.FromArgb(236, 236, 236);
		Settings.Default.customcolor = richTextBox1.BackColor;
		Settings.Default.customcolor = label4.BackColor;
		Settings.Default.customcolor = label8.BackColor;
		Settings.Default.customfcolor = richTextBox1.ForeColor;
		Settings.Default.customfcolor = label4.ForeColor;
		Settings.Default.customfcolor = label8.ForeColor;
		Settings.Default.Save();
	}

	private void label15_Click(object sender, EventArgs e)
	{
	}

	private void label1_Click(object sender, EventArgs e)
	{
		around1.Checked = false;
	}

	private void label9_Click(object sender, EventArgs e)
	{
		around1.Checked = false;
	}

	private void label17_Click(object sender, EventArgs e)
	{
	}

	private void label16_Click(object sender, EventArgs e)
	{
	}

	private void label18_Click(object sender, EventArgs e)
	{
	}

	private void открытьЭтотЖеФайлВUTF8ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			string fileName = openFileDialog1.FileName;
			using StreamReader streamReader = new StreamReader(fileName);
			string fileName2 = openFileDialog1.FileName;
			string text = streamReader.ReadToEnd();
			richTextBox1.Text = text;
			Text = header + " - " + Path.GetFileName(fileName2);
		}
		catch
		{
			try
			{
				args = Environment.GetCommandLineArgs();
				int lineFromCharIndex = richTextBox1.GetLineFromCharIndex(richTextBox1.SelectionStart);
				int firstCharIndexFromLine = richTextBox1.GetFirstCharIndexFromLine(lineFromCharIndex);
				string[] commandLineArgs = Environment.GetCommandLineArgs();
				fname = commandLineArgs[1];
				richTextBox1.Clear();
				using StreamReader streamReader2 = new StreamReader(fname);
				richTextBox1.Text = streamReader2.ReadToEnd();
				flg_newfile = false;
				flg_change = false;
			}
			catch
			{
			}
		}
	}

	private void readno_CheckedChanged(object sender, EventArgs e)
	{
		if (proce.Checked)
		{
			label22.Visible = true;
			label23.Visible = false;
			if (lang.SelectedIndex == 0)
			{
				label22.Left = 327;
			}
			if (lang.SelectedIndex == 1)
			{
				label22.Left = 380;
			}
			if (lang.SelectedIndex == 2)
			{
				label22.Left = 259;
			}
		}
		label1.Visible = false;
		label9.Visible = false;
	}

	private void around1_CheckedChanged_1(object sender, EventArgs e)
	{
		label1.Visible = true;
		label9.Visible = true;
		if (proce.Checked)
		{
			label22.Visible = true;
			label23.Visible = true;
			if (lang.SelectedIndex == 0)
			{
				label23.Left = 468;
				label22.Left = 477;
			}
			if (lang.SelectedIndex == 1)
			{
				label23.Left = 563;
				label22.Left = 572;
			}
			if (lang.SelectedIndex == 2)
			{
				label23.Left = 403;
				label22.Left = 412;
			}
		}
	}

	private void voice1_CheckedChanged(object sender, EventArgs e)
	{
		label1.Visible = true;
		label9.Visible = true;
		if (proce.Checked)
		{
			label22.Visible = true;
			label23.Visible = true;
			if (lang.SelectedIndex == 0)
			{
				label23.Left = 468;
				label22.Left = 477;
			}
			if (lang.SelectedIndex == 1)
			{
				label23.Left = 563;
				label22.Left = 572;
			}
			if (lang.SelectedIndex == 2)
			{
				label23.Left = 403;
				label22.Left = 412;
			}
		}
	}

	private void handwrite_CheckedChanged(object sender, EventArgs e)
	{
		label1.Visible = true;
		label9.Visible = true;
		if (proce.Checked)
		{
			label22.Visible = true;
			label23.Visible = true;
			if (lang.SelectedIndex == 0)
			{
				label23.Left = 468;
				label22.Left = 477;
			}
			if (lang.SelectedIndex == 1)
			{
				label23.Left = 563;
				label22.Left = 572;
			}
			if (lang.SelectedIndex == 2)
			{
				label23.Left = 403;
				label22.Left = 412;
			}
		}
	}

	private void panel1_Paint(object sender, PaintEventArgs e)
	{
	}

	private void Form1_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void richTextBox1_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	private void richTextBox1_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void отОдногоДоДесяти110ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		int selectionStart = richTextBox1.SelectionStart;
		string text = "\n1. \n2. \n3. \n4. \n5. \n6. \n7. \n8. \n9. \n10. \n";
		richTextBox1.Text = richTextBox1.Text.Insert(selectionStart, text);
		richTextBox1.SelectionStart = selectionStart + text.Length;
		richTextBox1.SelectionLength = 0;
	}

	private void отОдногоДоДвадцати110ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		int selectionStart = richTextBox1.SelectionStart;
		string text = "\n1. \n2. \n3. \n4. \n5. \n6. \n7. \n8. \n9. \n10. \n11. \n12. \n13. \n14. \n15. \n16. \n17. \n18. \n19. \n20. \n";
		richTextBox1.Text = richTextBox1.Text.Insert(selectionStart, text);
		richTextBox1.SelectionStart = selectionStart + text.Length;
		richTextBox1.SelectionLength = 0;
	}

	private void отОдногоДоТридцати130ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		int selectionStart = richTextBox1.SelectionStart;
		string text = "\n1. \n2. \n3. \n4. \n5. \n6. \n7. \n8. \n9. \n10. \n11. \n12. \n13. \n14. \n15. \n16. \n17. \n18. \n19. \n20. \n21. \n22. \n23. \n24. \n25. \n26. \n27. \n28. \n29. \n30. \n";
		richTextBox1.Text = richTextBox1.Text.Insert(selectionStart, text);
		richTextBox1.SelectionStart = selectionStart + text.Length;
		richTextBox1.SelectionLength = 0;
	}

	private void richTextBox1_SelectionChanged(object sender, EventArgs e)
	{
		int textLength = richTextBox1.TextLength;
		int selectionStart = richTextBox1.SelectionStart;
		double num = ((textLength > 0) ? ((double)selectionStart / (double)textLength * 100.0) : 0.0);
		label22.Text = $"{num:F1}%";
		if (richTextBox1.SelectionLength > 0)
		{
			string selectedText = richTextBox1.SelectedText;
			string[] array = Regex.Split(selectedText, "\\W+");
			label20.Text = array.Length.ToString();
		}
		else
		{
			string[] array2 = Regex.Split(richTextBox1.Text, "\\W+");
			label20.Text = array2.Length.ToString();
		}
		label20.Refresh();
	}

	private void checkBox1_CheckedChanged(object sender, EventArgs e)
	{
		if (proce.Checked)
		{
			if (readno.Checked)
			{
				label22.Visible = true;
				label23.Visible = false;
				if (lang.SelectedIndex == 0)
				{
					label22.Left = 327;
				}
				if (lang.SelectedIndex == 1)
				{
					label22.Left = 380;
				}
				if (lang.SelectedIndex == 2)
				{
					label22.Left = 259;
				}
			}
			else
			{
				if (lang.SelectedIndex == 0)
				{
					label23.Left = 468;
					label22.Left = 477;
				}
				if (lang.SelectedIndex == 1)
				{
					label23.Left = 563;
					label22.Left = 572;
				}
				if (lang.SelectedIndex == 2)
				{
					label23.Left = 403;
					label22.Left = 412;
				}
				label22.Visible = true;
				label23.Visible = true;
			}
			Settings.Default.proce = true;
		}
		else
		{
			label22.Visible = false;
			label23.Visible = false;
			Settings.Default.proce = false;
		}
	}

	private void richTextBox1_MouseMove(object sender, MouseEventArgs e)
	{
	}

	private void отОдногоДоПятидесяти150ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		int selectionStart = richTextBox1.SelectionStart;
		string text = "\n1. \n2. \n3. \n4. \n5. \n6. \n7. \n8. \n9. \n10. \n11. \n12. \n13. \n14. \n15. \n16. \n17. \n18. \n19. \n20. \n21. \n22. \n23. \n24. \n25. \n26. \n27. \n28. \n29. \n30. \n31. \n32. \n33. \n34. \n35. \n36. \n37. \n38. \n39. \n40. \n41. \n42. \n43. \n44. \n45. \n46. \n47. \n48. \n49. \n50. \n";
		richTextBox1.Text = richTextBox1.Text.Insert(selectionStart, text);
		richTextBox1.SelectionStart = selectionStart + text.Length;
		richTextBox1.SelectionLength = 0;
	}

	private void trackBar1_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
	{
	}

	private void alter_CheckedChanged(object sender, EventArgs e)
	{
		if (alter.Checked)
		{
			открытьФайлToolStripMenuItem.ShortcutKeys = Keys.F1;
			открытьФайлВANSIToolStripMenuItem.ShortcutKeys = Keys.F1 | Keys.Shift;
			сохранитьКакToolStripMenuItem.ShortcutKeys = Keys.F2 | Keys.Shift;
			сохранитьКакВANSIToolStripMenuItem.ShortcutKeys = Keys.F2 | Keys.Control;
			открытьПоследнийФайлToolStripMenuItem.ShortcutKeys = Keys.F3;
			увеличитьПрозрачностьToolStripMenuItem.ShortcutKeys = Keys.F6;
			уменьшитьПрозрачностьToolStripMenuItem.ShortcutKeys = Keys.F5;
			открытьЭтотЖеФайлВANSIToolStripMenuItem.ShortcutKeys = Keys.F4;
			открытьЭтотЖеФайлВUTF8ToolStripMenuItem.ShortcutKeys = Keys.F4 | Keys.Shift;
			Settings.Default.alter1 = true;
		}
		else
		{
			открытьФайлToolStripMenuItem.ShortcutKeys = Keys.O | Keys.Control;
			открытьФайлВANSIToolStripMenuItem.ShortcutKeys = Keys.O | Keys.Control | Keys.Alt;
			сохранитьКакToolStripMenuItem.ShortcutKeys = Keys.S | Keys.Shift | Keys.Control;
			сохранитьКакВANSIToolStripMenuItem.ShortcutKeys = Keys.S | Keys.Control | Keys.Alt;
			открытьПоследнийФайлToolStripMenuItem.ShortcutKeys = Keys.Q | Keys.Control;
			увеличитьПрозрачностьToolStripMenuItem.ShortcutKeys = Keys.Right | Keys.Alt;
			уменьшитьПрозрачностьToolStripMenuItem.ShortcutKeys = Keys.Left | Keys.Alt;
			открытьЭтотЖеФайлВANSIToolStripMenuItem.ShortcutKeys = Keys.A | Keys.Shift | Keys.Control;
			открытьЭтотЖеФайлВUTF8ToolStripMenuItem.ShortcutKeys = Keys.A | Keys.Control | Keys.Alt;
			Settings.Default.alter1 = false;
		}
	}

	private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
	{
		if (fulls.Checked)
		{
			panel1.Size = new Size(290, 726);
			panel1.Top -= 450;
			label16.Visible = false;
			lang.Visible = false;
			label15.Visible = false;
			Settings.Default.fulls1 = true;
		}
		else
		{
			panel1.Size = new Size(290, 276);
			panel1.Top += 450;
			label16.Visible = true;
			lang.Visible = true;
			label15.Visible = true;
			Settings.Default.fulls1 = false;
		}
	}

	private void sizeb_CheckedChanged(object sender, EventArgs e)
	{
		if (sizeb.Checked)
		{
			MinimumSize = new Size(460, 130);
			Settings.Default.sizeb1 = true;
			return;
		}
		Settings.Default.sizeb1 = false;
		if (fulls.Checked)
		{
			MinimumSize = new Size(400, 840);
		}
		else
		{
			MinimumSize = new Size(400, 420);
		}
	}

	private void временныйТекстToolStripMenuItem_Click(object sender, EventArgs e)
	{
		Settings.Default.temptext1 = richTextBox1.Text;
		Settings.Default.Save();
		notify.Icon = SystemIcons.Exclamation;
		if (lang.SelectedIndex == 0)
		{
			notify.BalloonTipTitle = "Временный текст";
			notify.BalloonTipText = "Временный текст в в MakuTyper сохранён. Чтобы открыть его в следующий раз, нажмите F10";
		}
		if (lang.SelectedIndex == 1)
		{
			notify.BalloonTipTitle = "Тимчасовий текст";
			notify.BalloonTipText = "Тимчасовий текст у MakuTyper збережений. Щоб відкрити його наступного разу, натисніть F10";
		}
		if (lang.SelectedIndex == 2)
		{
			notify.BalloonTipTitle = "Temporary text";
			notify.BalloonTipText = "The temporary text in MakuTyper has been saved. To open it next time, press F10";
		}
		notify.BalloonTipIcon = ToolTipIcon.Info;
		notify.ShowBalloonTip(3);
	}

	private void открытьВременныйТекстToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (richTextBox1.TextLength < 1)
		{
			richTextBox1.Text = Settings.Default.temptext1;
		}
		else if (lang.SelectedIndex == 0)
		{
			topmost.Checked = false;
			switch (MessageBox.Show("Хотите сохранить документ перед открытием нового?", "Предупреждение", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
			{
			case DialogResult.No:
				richTextBox1.Text = Settings.Default.temptext1;
				break;
			case DialogResult.Yes:
				if (saveFileDialog1.ShowDialog() != DialogResult.Cancel)
				{
					string fileName = saveFileDialog1.FileName;
					File.WriteAllText(fileName, richTextBox1.Text);
					richTextBox1.Clear();
					richTextBox1.Text = Settings.Default.temptext1;
					if (richTextBox1.TextLength == 0)
					{
						richTextBox1.Text = Settings.Default.temptext1;
					}
				}
				break;
			}
		}
		else if (lang.SelectedIndex == 1)
		{
			topmost.Checked = false;
			switch (MessageBox.Show("Бажаєте зберегти документ перед відкриттям нового?", "Попередження", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
			{
			case DialogResult.No:
				richTextBox1.Text = Settings.Default.temptext1;
				break;
			case DialogResult.Yes:
				if (saveFileDialog1.ShowDialog() != DialogResult.Cancel)
				{
					string fileName2 = saveFileDialog1.FileName;
					File.WriteAllText(fileName2, richTextBox1.Text);
					richTextBox1.Clear();
					richTextBox1.Text = Settings.Default.temptext1;
					if (richTextBox1.TextLength == 0)
					{
						richTextBox1.Text = Settings.Default.temptext1;
					}
				}
				break;
			}
		}
		else
		{
			if (lang.SelectedIndex != 2)
			{
				return;
			}
			topmost.Checked = false;
			switch (MessageBox.Show("Would you like to save the document before opening a new one?", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
			{
			case DialogResult.No:
				richTextBox1.Text = Settings.Default.temptext1;
				break;
			case DialogResult.Yes:
				if (saveFileDialog1.ShowDialog() != DialogResult.Cancel)
				{
					string fileName3 = saveFileDialog1.FileName;
					File.WriteAllText(fileName3, richTextBox1.Text);
					richTextBox1.Clear();
					richTextBox1.Text = Settings.Default.temptext1;
					if (richTextBox1.TextLength == 0)
					{
						richTextBox1.Text = Settings.Default.temptext1;
					}
				}
				break;
			}
		}
	}

	private void timer7_Tick(object sender, EventArgs e)
	{
	}

	private void handwriteslo_CheckedChanged(object sender, EventArgs e)
	{
		label1.Visible = true;
		label9.Visible = true;
		if (proce.Checked)
		{
			label22.Visible = true;
			label23.Visible = true;
			if (lang.SelectedIndex == 0)
			{
				label23.Left = 468;
				label22.Left = 477;
			}
			if (lang.SelectedIndex == 1)
			{
				label23.Left = 563;
				label22.Left = 572;
			}
			if (lang.SelectedIndex == 2)
			{
				label23.Left = 403;
				label22.Left = 412;
			}
		}
	}

	private void selec_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void заменитьТекстНаПустуюСтрокуToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (richTextBox1.SelectionLength > 0)
		{
			int selectionStart = richTextBox1.SelectionStart;
			int selectionLength = richTextBox1.SelectionLength;
			int lineFromCharIndex = richTextBox1.GetLineFromCharIndex(selectionStart);
			int lineFromCharIndex2 = richTextBox1.GetLineFromCharIndex(selectionStart + selectionLength);
			string selectedText = new string('\n', lineFromCharIndex2 - lineFromCharIndex + 1);
			richTextBox1.SelectedText = selectedText;
		}
	}

	private void checkBox1_CheckedChanged_2(object sender, EventArgs e)
	{
	}

	private void richTextBox1_MouseClick(object sender, MouseEventArgs e)
	{
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MakuTyper.Form1));
		this.timer2 = new System.Windows.Forms.Timer(this.components);
		this.timer6 = new System.Windows.Forms.Timer(this.components);
		this.timer4 = new System.Windows.Forms.Timer(this.components);
		this.timer1 = new System.Windows.Forms.Timer(this.components);
		this.timer5 = new System.Windows.Forms.Timer(this.components);
		this.openFileDialog2 = new System.Windows.Forms.OpenFileDialog();
		this.fontDialog1 = new System.Windows.Forms.FontDialog();
		this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.saveFileDialog2 = new System.Windows.Forms.SaveFileDialog();
		this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
		this.menuStrip1 = new System.Windows.Forms.MenuStrip();
		this.файлToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.открытьФайлToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.открытьФайлВANSIToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.открытьЭтотЖеФайлВANSIToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.открытьЭтотЖеФайлВUTF8ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.сохранитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.сохранитьКакToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.сохранитьКакВANSIToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.автосохранениеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.открытьПоследнийФайлToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.временныйТекстToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.открытьВременныйТекстToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.правкаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.копироватьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.вставитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.вырезатьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.выделитьВсёToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.отменитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.вернутьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.найтиТекстToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.заменаТекстаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.заменитьТекстНаПустуюСтрокуToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.вставитьНумерациюToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.отОдногоДоДесяти110ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.отОдногоДоДвадцати110ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.отОдногоДоТридцати130ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.отОдногоДоПятидесяти150ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.видToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.настройкиШрифтаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.параметрыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.увеличитьПрозрачностьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.уменьшитьПрозрачностьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.темыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
		this.youTubeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.firefoxAlpenglowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.gogoanimesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.telegramToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.catppuccinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.microsoftExcelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.microsoftWordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.microsoftPowerpointToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.discordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.spotifyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.fLStudioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.osuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.chatGPTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.windows7BSODToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.windows8BSODToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.portalEndingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.radminVPNToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.melodyne4ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.другоеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.оПрограммеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.поддержатьРазработчикаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.alternateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.openFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.statusStrip1 = new System.Windows.Forms.StatusStrip();
		this.button1 = new System.Windows.Forms.Button();
		this.label13 = new System.Windows.Forms.Label();
		this.label14 = new System.Windows.Forms.Label();
		this.label12 = new System.Windows.Forms.Label();
		this.label11 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.label6 = new System.Windows.Forms.Label();
		this.label5 = new System.Windows.Forms.Label();
		this.richTextBox1 = new System.Windows.Forms.RichTextBox();
		this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.сохранитьToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.копироватьToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this.вставитьToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this.выделитьВсеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.вырезатьВсёToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.копироватьВсёToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.label7 = new System.Windows.Forms.Label();
		this.panel1 = new System.Windows.Forms.Panel();
		this.handwriteslo = new System.Windows.Forms.RadioButton();
		this.sizeb = new System.Windows.Forms.CheckBox();
		this.fulls = new System.Windows.Forms.CheckBox();
		this.alter = new System.Windows.Forms.CheckBox();
		this.label24 = new System.Windows.Forms.Label();
		this.proce = new System.Windows.Forms.CheckBox();
		this.handwrite = new System.Windows.Forms.RadioButton();
		this.voice1 = new System.Windows.Forms.RadioButton();
		this.around1 = new System.Windows.Forms.RadioButton();
		this.readno = new System.Windows.Forms.RadioButton();
		this.label21 = new System.Windows.Forms.Label();
		this.button4 = new System.Windows.Forms.Button();
		this.button3 = new System.Windows.Forms.Button();
		this.last = new System.Windows.Forms.CheckBox();
		this.autosave = new System.Windows.Forms.CheckBox();
		this.label15 = new System.Windows.Forms.Label();
		this.border = new System.Windows.Forms.CheckBox();
		this.lang = new System.Windows.Forms.ComboBox();
		this.label16 = new System.Windows.Forms.Label();
		this.label17 = new System.Windows.Forms.Label();
		this.trackBar1 = new System.Windows.Forms.TrackBar();
		this.dark3 = new System.Windows.Forms.CheckBox();
		this.dark4 = new System.Windows.Forms.CheckBox();
		this.dark2 = new System.Windows.Forms.CheckBox();
		this.dark1 = new System.Windows.Forms.CheckBox();
		this.label18 = new System.Windows.Forms.Label();
		this.biden = new System.Windows.Forms.CheckBox();
		this.autohide = new System.Windows.Forms.CheckBox();
		this.hideclose = new System.Windows.Forms.CheckBox();
		this.autoselect = new System.Windows.Forms.CheckBox();
		this.hideset = new System.Windows.Forms.CheckBox();
		this.topmost = new System.Windows.Forms.CheckBox();
		this.label19 = new System.Windows.Forms.Label();
		this.timer3 = new System.Windows.Forms.Timer(this.components);
		this.autosel = new System.Windows.Forms.Timer(this.components);
		this.replace = new System.Windows.Forms.TextBox();
		this.label4 = new System.Windows.Forms.Label();
		this.label8 = new System.Windows.Forms.Label();
		this.replacen = new System.Windows.Forms.Button();
		this.button2 = new System.Windows.Forms.Button();
		this.context = new System.Windows.Forms.Timer(this.components);
		this.label1 = new System.Windows.Forms.Label();
		this.label9 = new System.Windows.Forms.Label();
		this.label10 = new System.Windows.Forms.Label();
		this.label20 = new System.Windows.Forms.Label();
		this.label22 = new System.Windows.Forms.Label();
		this.label23 = new System.Windows.Forms.Label();
		this.notify = new System.Windows.Forms.NotifyIcon(this.components);
		this.find = new System.Windows.Forms.TextBox();
		this.menuStrip1.SuspendLayout();
		this.contextMenuStrip1.SuspendLayout();
		this.panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.trackBar1).BeginInit();
		base.SuspendLayout();
		this.timer2.Interval = 200;
		this.timer2.Tick += new System.EventHandler(timer2_Tick);
		this.timer6.Interval = 1500;
		this.timer4.Tick += new System.EventHandler(timer4_Tick);
		this.timer1.Enabled = true;
		this.timer1.Interval = 500;
		this.timer1.Tick += new System.EventHandler(timer1_Tick);
		this.timer5.Interval = 500;
		this.timer5.Tick += new System.EventHandler(timer5_Tick);
		this.fontDialog1.AllowScriptChange = false;
		this.fontDialog1.AllowVectorFonts = false;
		this.fontDialog1.AllowVerticalFonts = false;
		this.fontDialog1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.fontDialog1.MaxSize = 72;
		this.fontDialog1.MinSize = 8;
		this.openFileDialog1.RestoreDirectory = true;
		this.saveFileDialog1.RestoreDirectory = true;
		this.menuStrip1.BackColor = System.Drawing.Color.LightGray;
		this.menuStrip1.ImageScalingSize = new System.Drawing.Size(21, 21);
		this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.файлToolStripMenuItem, this.правкаToolStripMenuItem, this.видToolStripMenuItem, this.другоеToolStripMenuItem, this.alternateToolStripMenuItem });
		this.menuStrip1.Location = new System.Drawing.Point(0, 0);
		this.menuStrip1.Name = "menuStrip1";
		this.menuStrip1.Size = new System.Drawing.Size(944, 24);
		this.menuStrip1.TabIndex = 0;
		this.menuStrip1.Text = "menuStrip1";
		this.файлToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[11]
		{
			this.открытьФайлToolStripMenuItem, this.открытьФайлВANSIToolStripMenuItem, this.открытьЭтотЖеФайлВANSIToolStripMenuItem, this.открытьЭтотЖеФайлВUTF8ToolStripMenuItem, this.сохранитьToolStripMenuItem, this.сохранитьКакToolStripMenuItem, this.сохранитьКакВANSIToolStripMenuItem, this.автосохранениеToolStripMenuItem, this.открытьПоследнийФайлToolStripMenuItem, this.временныйТекстToolStripMenuItem,
			this.открытьВременныйТекстToolStripMenuItem
		});
		this.файлToolStripMenuItem.Name = "файлToolStripMenuItem";
		this.файлToolStripMenuItem.Size = new System.Drawing.Size(48, 20);
		this.файлToolStripMenuItem.Text = "Файл";
		this.открытьФайлToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("открытьФайлToolStripMenuItem.Image");
		this.открытьФайлToolStripMenuItem.Name = "открытьФайлToolStripMenuItem";
		this.открытьФайлToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.O | System.Windows.Forms.Keys.Control;
		this.открытьФайлToolStripMenuItem.Size = new System.Drawing.Size(314, 28);
		this.открытьФайлToolStripMenuItem.Text = "Открыть файл...";
		this.открытьФайлToolStripMenuItem.Click += new System.EventHandler(открытьФайлToolStripMenuItem_Click);
		this.открытьФайлВANSIToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("открытьФайлВANSIToolStripMenuItem.Image");
		this.открытьФайлВANSIToolStripMenuItem.Name = "открытьФайлВANSIToolStripMenuItem";
		this.открытьФайлВANSIToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.O | System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt;
		this.открытьФайлВANSIToolStripMenuItem.Size = new System.Drawing.Size(309, 22);
		this.открытьФайлВANSIToolStripMenuItem.Text = "Открыть файл в ANSI...";
		this.открытьФайлВANSIToolStripMenuItem.Click += new System.EventHandler(открытьФайлВANSIToolStripMenuItem_Click);
		this.открытьЭтотЖеФайлВANSIToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("открытьЭтотЖеФайлВANSIToolStripMenuItem.Image");
		this.открытьЭтотЖеФайлВANSIToolStripMenuItem.Name = "открытьЭтотЖеФайлВANSIToolStripMenuItem";
		this.открытьЭтотЖеФайлВANSIToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.A | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.Control;
		this.открытьЭтотЖеФайлВANSIToolStripMenuItem.Size = new System.Drawing.Size(309, 22);
		this.открытьЭтотЖеФайлВANSIToolStripMenuItem.Text = "Открыть этот же файл в ANSI";
		this.открытьЭтотЖеФайлВANSIToolStripMenuItem.Click += new System.EventHandler(открытьЭтотЖеФайлВANSIToolStripMenuItem_Click);
		this.открытьЭтотЖеФайлВUTF8ToolStripMenuItem.Image = MakuTyper.Properties.Resources.Открыть_файл;
		this.открытьЭтотЖеФайлВUTF8ToolStripMenuItem.Name = "открытьЭтотЖеФайлВUTF8ToolStripMenuItem";
		this.открытьЭтотЖеФайлВUTF8ToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.A | System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt;
		this.открытьЭтотЖеФайлВUTF8ToolStripMenuItem.Size = new System.Drawing.Size(309, 22);
		this.открытьЭтотЖеФайлВUTF8ToolStripMenuItem.Text = "Открыть этот же файл в UTF-8";
		this.открытьЭтотЖеФайлВUTF8ToolStripMenuItem.Click += new System.EventHandler(открытьЭтотЖеФайлВUTF8ToolStripMenuItem_Click);
		this.сохранитьToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("сохранитьToolStripMenuItem.Image");
		this.сохранитьToolStripMenuItem.Name = "сохранитьToolStripMenuItem";
		this.сохранитьToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.S | System.Windows.Forms.Keys.Control;
		this.сохранитьToolStripMenuItem.Size = new System.Drawing.Size(309, 22);
		this.сохранитьToolStripMenuItem.Text = "Сохранить...";
		this.сохранитьToolStripMenuItem.Click += new System.EventHandler(сохранитьToolStripMenuItem_Click);
		this.сохранитьКакToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("сохранитьКакToolStripMenuItem.Image");
		this.сохранитьКакToolStripMenuItem.Name = "сохранитьКакToolStripMenuItem";
		this.сохранитьКакToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.S | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.Control;
		this.сохранитьКакToolStripMenuItem.Size = new System.Drawing.Size(309, 22);
		this.сохранитьКакToolStripMenuItem.Text = "Сохранить как...";
		this.сохранитьКакToolStripMenuItem.Click += new System.EventHandler(сохранитьКакToolStripMenuItem_Click);
		this.сохранитьКакВANSIToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("сохранитьКакВANSIToolStripMenuItem.Image");
		this.сохранитьКакВANSIToolStripMenuItem.Name = "сохранитьКакВANSIToolStripMenuItem";
		this.сохранитьКакВANSIToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.S | System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt;
		this.сохранитьКакВANSIToolStripMenuItem.Size = new System.Drawing.Size(309, 22);
		this.сохранитьКакВANSIToolStripMenuItem.Text = "Сохранить как в ANSI...";
		this.сохранитьКакВANSIToolStripMenuItem.Click += new System.EventHandler(сохранитьКакВANSIToolStripMenuItem_Click);
		this.автосохранениеToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("автосохранениеToolStripMenuItem.Image");
		this.автосохранениеToolStripMenuItem.Name = "автосохранениеToolStripMenuItem";
		this.автосохранениеToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F8;
		this.автосохранениеToolStripMenuItem.Size = new System.Drawing.Size(309, 22);
		this.автосохранениеToolStripMenuItem.Text = "Авто-сохранение";
		this.автосохранениеToolStripMenuItem.Click += new System.EventHandler(автосохранениеToolStripMenuItem_Click);
		this.открытьПоследнийФайлToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("открытьПоследнийФайлToolStripMenuItem.Image");
		this.открытьПоследнийФайлToolStripMenuItem.Name = "открытьПоследнийФайлToolStripMenuItem";
		this.открытьПоследнийФайлToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Q | System.Windows.Forms.Keys.Control;
		this.открытьПоследнийФайлToolStripMenuItem.Size = new System.Drawing.Size(309, 22);
		this.открытьПоследнийФайлToolStripMenuItem.Text = "Открыть последний файл...";
		this.открытьПоследнийФайлToolStripMenuItem.Click += new System.EventHandler(открытьПоследнийФайлToolStripMenuItem_Click);
		this.временныйТекстToolStripMenuItem.Image = MakuTyper.Properties.Resources.Вставить_текущую_дату;
		this.временныйТекстToolStripMenuItem.Name = "временныйТекстToolStripMenuItem";
		this.временныйТекстToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F9;
		this.временныйТекстToolStripMenuItem.Size = new System.Drawing.Size(309, 22);
		this.временныйТекстToolStripMenuItem.Text = "Сохранить временный текст";
		this.временныйТекстToolStripMenuItem.Click += new System.EventHandler(временныйТекстToolStripMenuItem_Click);
		this.открытьВременныйТекстToolStripMenuItem.Image = MakuTyper.Properties.Resources.Вставить_текущую_дату;
		this.открытьВременныйТекстToolStripMenuItem.Name = "открытьВременныйТекстToolStripMenuItem";
		this.открытьВременныйТекстToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F10;
		this.открытьВременныйТекстToolStripMenuItem.Size = new System.Drawing.Size(309, 22);
		this.открытьВременныйТекстToolStripMenuItem.Text = "Открыть временный текст";
		this.открытьВременныйТекстToolStripMenuItem.Click += new System.EventHandler(открытьВременныйТекстToolStripMenuItem_Click);
		this.правкаToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.копироватьToolStripMenuItem, this.вставитьToolStripMenuItem, this.вырезатьToolStripMenuItem, this.выделитьВсёToolStripMenuItem, this.отменитьToolStripMenuItem, this.вернутьToolStripMenuItem, this.найтиТекстToolStripMenuItem, this.заменаТекстаToolStripMenuItem, this.заменитьТекстНаПустуюСтрокуToolStripMenuItem, this.вставитьНумерациюToolStripMenuItem });
		this.правкаToolStripMenuItem.Name = "правкаToolStripMenuItem";
		this.правкаToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
		this.правкаToolStripMenuItem.Text = "Правка";
		this.копироватьToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("копироватьToolStripMenuItem.Image");
		this.копироватьToolStripMenuItem.Name = "копироватьToolStripMenuItem";
		this.копироватьToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.C | System.Windows.Forms.Keys.Control;
		this.копироватьToolStripMenuItem.Size = new System.Drawing.Size(298, 22);
		this.копироватьToolStripMenuItem.Text = "Копировать";
		this.копироватьToolStripMenuItem.Click += new System.EventHandler(копироватьToolStripMenuItem_Click);
		this.вставитьToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("вставитьToolStripMenuItem.Image");
		this.вставитьToolStripMenuItem.Name = "вставитьToolStripMenuItem";
		this.вставитьToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.V | System.Windows.Forms.Keys.Control;
		this.вставитьToolStripMenuItem.Size = new System.Drawing.Size(298, 22);
		this.вставитьToolStripMenuItem.Text = "Вставить";
		this.вставитьToolStripMenuItem.Click += new System.EventHandler(вставитьToolStripMenuItem_Click);
		this.вырезатьToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("вырезатьToolStripMenuItem.Image");
		this.вырезатьToolStripMenuItem.Name = "вырезатьToolStripMenuItem";
		this.вырезатьToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.X | System.Windows.Forms.Keys.Control;
		this.вырезатьToolStripMenuItem.Size = new System.Drawing.Size(298, 22);
		this.вырезатьToolStripMenuItem.Text = "Вырезать";
		this.вырезатьToolStripMenuItem.Click += new System.EventHandler(вырезатьToolStripMenuItem_Click);
		this.выделитьВсёToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("выделитьВсёToolStripMenuItem.Image");
		this.выделитьВсёToolStripMenuItem.Name = "выделитьВсёToolStripMenuItem";
		this.выделитьВсёToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.A | System.Windows.Forms.Keys.Control;
		this.выделитьВсёToolStripMenuItem.Size = new System.Drawing.Size(298, 22);
		this.выделитьВсёToolStripMenuItem.Text = "Выделить всё";
		this.выделитьВсёToolStripMenuItem.Click += new System.EventHandler(выделитьВсёToolStripMenuItem_Click);
		this.отменитьToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("отменитьToolStripMenuItem.Image");
		this.отменитьToolStripMenuItem.Name = "отменитьToolStripMenuItem";
		this.отменитьToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Z | System.Windows.Forms.Keys.Control;
		this.отменитьToolStripMenuItem.Size = new System.Drawing.Size(298, 22);
		this.отменитьToolStripMenuItem.Text = "Отменить";
		this.отменитьToolStripMenuItem.Click += new System.EventHandler(отменитьToolStripMenuItem_Click);
		this.вернутьToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("вернутьToolStripMenuItem.Image");
		this.вернутьToolStripMenuItem.Name = "вернутьToolStripMenuItem";
		this.вернутьToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Y | System.Windows.Forms.Keys.Control;
		this.вернутьToolStripMenuItem.Size = new System.Drawing.Size(298, 22);
		this.вернутьToolStripMenuItem.Text = "Вернуть";
		this.вернутьToolStripMenuItem.Click += new System.EventHandler(вернутьToolStripMenuItem_Click);
		this.найтиТекстToolStripMenuItem.CheckOnClick = true;
		this.найтиТекстToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("найтиТекстToolStripMenuItem.Image");
		this.найтиТекстToolStripMenuItem.Name = "найтиТекстToolStripMenuItem";
		this.найтиТекстToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F | System.Windows.Forms.Keys.Control;
		this.найтиТекстToolStripMenuItem.Size = new System.Drawing.Size(298, 22);
		this.найтиТекстToolStripMenuItem.Text = "Найти текст";
		this.найтиТекстToolStripMenuItem.Click += new System.EventHandler(найтиТекстToolStripMenuItem_Click);
		this.заменаТекстаToolStripMenuItem.CheckOnClick = true;
		this.заменаТекстаToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("заменаТекстаToolStripMenuItem.Image");
		this.заменаТекстаToolStripMenuItem.Name = "заменаТекстаToolStripMenuItem";
		this.заменаТекстаToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.R | System.Windows.Forms.Keys.Control;
		this.заменаТекстаToolStripMenuItem.Size = new System.Drawing.Size(298, 22);
		this.заменаТекстаToolStripMenuItem.Text = "Заменить текст";
		this.заменаТекстаToolStripMenuItem.Click += new System.EventHandler(заменаТекстаToolStripMenuItem_Click);
		this.заменитьТекстНаПустуюСтрокуToolStripMenuItem.Image = MakuTyper.Properties.Resources.Вернуть;
		this.заменитьТекстНаПустуюСтрокуToolStripMenuItem.Name = "заменитьТекстНаПустуюСтрокуToolStripMenuItem";
		this.заменитьТекстНаПустуюСтрокуToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.W | System.Windows.Forms.Keys.Alt;
		this.заменитьТекстНаПустуюСтрокуToolStripMenuItem.Size = new System.Drawing.Size(298, 22);
		this.заменитьТекстНаПустуюСтрокуToolStripMenuItem.Text = "Заменить текст на пустую строку";
		this.заменитьТекстНаПустуюСтрокуToolStripMenuItem.Click += new System.EventHandler(заменитьТекстНаПустуюСтрокуToolStripMenuItem_Click);
		this.вставитьНумерациюToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.отОдногоДоДесяти110ToolStripMenuItem, this.отОдногоДоДвадцати110ToolStripMenuItem, this.отОдногоДоТридцати130ToolStripMenuItem, this.отОдногоДоПятидесяти150ToolStripMenuItem });
		this.вставитьНумерациюToolStripMenuItem.Image = MakuTyper.Properties.Resources.Скрыть_подсчёт_активной_строки_и_позиции;
		this.вставитьНумерациюToolStripMenuItem.Name = "вставитьНумерациюToolStripMenuItem";
		this.вставитьНумерациюToolStripMenuItem.Size = new System.Drawing.Size(303, 28);
		this.вставитьНумерациюToolStripMenuItem.Text = "Вставить нумерацию";
		this.отОдногоДоДесяти110ToolStripMenuItem.Image = MakuTyper.Properties.Resources.Скрыть_подсчёт_активной_строки_и_позиции;
		this.отОдногоДоДесяти110ToolStripMenuItem.Name = "отОдногоДоДесяти110ToolStripMenuItem";
		this.отОдногоДоДесяти110ToolStripMenuItem.Size = new System.Drawing.Size(249, 28);
		this.отОдногоДоДесяти110ToolStripMenuItem.Text = "От одного до десяти (1-10)";
		this.отОдногоДоДесяти110ToolStripMenuItem.Click += new System.EventHandler(отОдногоДоДесяти110ToolStripMenuItem_Click);
		this.отОдногоДоДвадцати110ToolStripMenuItem.Image = MakuTyper.Properties.Resources.Скрыть_подсчёт_активной_строки_и_позиции;
		this.отОдногоДоДвадцати110ToolStripMenuItem.Name = "отОдногоДоДвадцати110ToolStripMenuItem";
		this.отОдногоДоДвадцати110ToolStripMenuItem.Size = new System.Drawing.Size(249, 28);
		this.отОдногоДоДвадцати110ToolStripMenuItem.Text = "От одного до двадцати (1-20)";
		this.отОдногоДоДвадцати110ToolStripMenuItem.Click += new System.EventHandler(отОдногоДоДвадцати110ToolStripMenuItem_Click);
		this.отОдногоДоТридцати130ToolStripMenuItem.Image = MakuTyper.Properties.Resources.Скрыть_подсчёт_активной_строки_и_позиции;
		this.отОдногоДоТридцати130ToolStripMenuItem.Name = "отОдногоДоТридцати130ToolStripMenuItem";
		this.отОдногоДоТридцати130ToolStripMenuItem.Size = new System.Drawing.Size(249, 28);
		this.отОдногоДоТридцати130ToolStripMenuItem.Text = "От одного до тридцати (1-30)";
		this.отОдногоДоТридцати130ToolStripMenuItem.Click += new System.EventHandler(отОдногоДоТридцати130ToolStripMenuItem_Click);
		this.отОдногоДоПятидесяти150ToolStripMenuItem.Image = MakuTyper.Properties.Resources.Скрыть_подсчёт_активной_строки_и_позиции;
		this.отОдногоДоПятидесяти150ToolStripMenuItem.Name = "отОдногоДоПятидесяти150ToolStripMenuItem";
		this.отОдногоДоПятидесяти150ToolStripMenuItem.Size = new System.Drawing.Size(249, 28);
		this.отОдногоДоПятидесяти150ToolStripMenuItem.Text = "От одного до пятидесяти (1-50)";
		this.отОдногоДоПятидесяти150ToolStripMenuItem.Click += new System.EventHandler(отОдногоДоПятидесяти150ToolStripMenuItem_Click);
		this.видToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.настройкиШрифтаToolStripMenuItem, this.параметрыToolStripMenuItem, this.увеличитьПрозрачностьToolStripMenuItem, this.уменьшитьПрозрачностьToolStripMenuItem, this.темыToolStripMenuItem });
		this.видToolStripMenuItem.Name = "видToolStripMenuItem";
		this.видToolStripMenuItem.Size = new System.Drawing.Size(39, 20);
		this.видToolStripMenuItem.Text = "Вид";
		this.настройкиШрифтаToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("настройкиШрифтаToolStripMenuItem.Image");
		this.настройкиШрифтаToolStripMenuItem.Name = "настройкиШрифтаToolStripMenuItem";
		this.настройкиШрифтаToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F | System.Windows.Forms.Keys.Alt;
		this.настройкиШрифтаToolStripMenuItem.Size = new System.Drawing.Size(270, 22);
		this.настройкиШрифтаToolStripMenuItem.Text = "Настройки шрифта";
		this.настройкиШрифтаToolStripMenuItem.Click += new System.EventHandler(настройкиШрифтаToolStripMenuItem_Click);
		this.параметрыToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("параметрыToolStripMenuItem.Image");
		this.параметрыToolStripMenuItem.Name = "параметрыToolStripMenuItem";
		this.параметрыToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F1 | System.Windows.Forms.Keys.Shift;
		this.параметрыToolStripMenuItem.Size = new System.Drawing.Size(270, 22);
		this.параметрыToolStripMenuItem.Text = "Параметры";
		this.параметрыToolStripMenuItem.Click += new System.EventHandler(параметрыToolStripMenuItem_Click);
		this.увеличитьПрозрачностьToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("увеличитьПрозрачностьToolStripMenuItem.Image");
		this.увеличитьПрозрачностьToolStripMenuItem.Name = "увеличитьПрозрачностьToolStripMenuItem";
		this.увеличитьПрозрачностьToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Right | System.Windows.Forms.Keys.Alt;
		this.увеличитьПрозрачностьToolStripMenuItem.Size = new System.Drawing.Size(270, 22);
		this.увеличитьПрозрачностьToolStripMenuItem.Text = "Увеличить прозрачность";
		this.увеличитьПрозрачностьToolStripMenuItem.Click += new System.EventHandler(увеличитьПрозрачностьToolStripMenuItem_Click);
		this.уменьшитьПрозрачностьToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("уменьшитьПрозрачностьToolStripMenuItem.Image");
		this.уменьшитьПрозрачностьToolStripMenuItem.Name = "уменьшитьПрозрачностьToolStripMenuItem";
		this.уменьшитьПрозрачностьToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Left | System.Windows.Forms.Keys.Alt;
		this.уменьшитьПрозрачностьToolStripMenuItem.Size = new System.Drawing.Size(270, 22);
		this.уменьшитьПрозрачностьToolStripMenuItem.Text = "Уменьшить прозрачность";
		this.уменьшитьПрозрачностьToolStripMenuItem.Click += new System.EventHandler(уменьшитьПрозрачностьToolStripMenuItem_Click);
		this.темыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[19]
		{
			this.toolStripMenuItem3, this.youTubeToolStripMenuItem, this.firefoxAlpenglowToolStripMenuItem, this.gogoanimesToolStripMenuItem, this.telegramToolStripMenuItem, this.catppuccinToolStripMenuItem, this.microsoftExcelToolStripMenuItem, this.microsoftWordToolStripMenuItem, this.microsoftPowerpointToolStripMenuItem, this.discordToolStripMenuItem,
			this.spotifyToolStripMenuItem, this.fLStudioToolStripMenuItem, this.osuToolStripMenuItem, this.chatGPTToolStripMenuItem, this.windows7BSODToolStripMenuItem, this.windows8BSODToolStripMenuItem, this.portalEndingToolStripMenuItem, this.radminVPNToolStripMenuItem, this.melodyne4ToolStripMenuItem
		});
		this.темыToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("темыToolStripMenuItem.Image");
		this.темыToolStripMenuItem.Name = "темыToolStripMenuItem";
		this.темыToolStripMenuItem.Size = new System.Drawing.Size(270, 22);
		this.темыToolStripMenuItem.Text = "Темы";
		this.toolStripMenuItem3.Image = MakuTyper.Properties.Resources._25231;
		this.toolStripMenuItem3.Name = "toolStripMenuItem3";
		this.toolStripMenuItem3.Size = new System.Drawing.Size(189, 22);
		this.toolStripMenuItem3.Text = "GitHub";
		this.toolStripMenuItem3.Click += new System.EventHandler(toolStripMenuItem3_Click);
		this.youTubeToolStripMenuItem.Image = MakuTyper.Properties.Resources._13840601;
		this.youTubeToolStripMenuItem.Name = "youTubeToolStripMenuItem";
		this.youTubeToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
		this.youTubeToolStripMenuItem.Text = "YouTube";
		this.youTubeToolStripMenuItem.Click += new System.EventHandler(youTubeToolStripMenuItem_Click);
		this.firefoxAlpenglowToolStripMenuItem.Image = MakuTyper.Properties.Resources.firefox_icon_1981x2048_4izjijq3;
		this.firefoxAlpenglowToolStripMenuItem.Name = "firefoxAlpenglowToolStripMenuItem";
		this.firefoxAlpenglowToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
		this.firefoxAlpenglowToolStripMenuItem.Text = "Firefox Alpenglow";
		this.firefoxAlpenglowToolStripMenuItem.Click += new System.EventHandler(firefoxAlpenglowToolStripMenuItem_Click);
		this.gogoanimesToolStripMenuItem.Image = MakuTyper.Properties.Resources._8096776;
		this.gogoanimesToolStripMenuItem.Name = "gogoanimesToolStripMenuItem";
		this.gogoanimesToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
		this.gogoanimesToolStripMenuItem.Text = "Duolingo";
		this.gogoanimesToolStripMenuItem.Click += new System.EventHandler(gogoanimesToolStripMenuItem_Click);
		this.telegramToolStripMenuItem.Image = MakuTyper.Properties.Resources.telegram_icon_2048x2048_l6ni6sux;
		this.telegramToolStripMenuItem.Name = "telegramToolStripMenuItem";
		this.telegramToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
		this.telegramToolStripMenuItem.Text = "Telegram";
		this.telegramToolStripMenuItem.Click += new System.EventHandler(telegramToolStripMenuItem_Click);
		this.catppuccinToolStripMenuItem.Image = MakuTyper.Properties.Resources._25231;
		this.catppuccinToolStripMenuItem.Name = "catppuccinToolStripMenuItem";
		this.catppuccinToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
		this.catppuccinToolStripMenuItem.Text = "CatppuccinnFrappe";
		this.catppuccinToolStripMenuItem.Click += new System.EventHandler(catppuccinToolStripMenuItem_Click);
		this.microsoftExcelToolStripMenuItem.Image = MakuTyper.Properties.Resources.excel;
		this.microsoftExcelToolStripMenuItem.Name = "microsoftExcelToolStripMenuItem";
		this.microsoftExcelToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
		this.microsoftExcelToolStripMenuItem.Text = "Microsoft Excel";
		this.microsoftExcelToolStripMenuItem.Click += new System.EventHandler(microsoftExcelToolStripMenuItem_Click);
		this.microsoftWordToolStripMenuItem.Image = MakuTyper.Properties.Resources.word;
		this.microsoftWordToolStripMenuItem.Name = "microsoftWordToolStripMenuItem";
		this.microsoftWordToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
		this.microsoftWordToolStripMenuItem.Text = "Microsoft Word";
		this.microsoftWordToolStripMenuItem.Click += new System.EventHandler(microsoftWordToolStripMenuItem_Click);
		this.microsoftPowerpointToolStripMenuItem.Image = MakuTyper.Properties.Resources.powerpoint;
		this.microsoftPowerpointToolStripMenuItem.Name = "microsoftPowerpointToolStripMenuItem";
		this.microsoftPowerpointToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
		this.microsoftPowerpointToolStripMenuItem.Text = "Microsoft PowerPoint";
		this.microsoftPowerpointToolStripMenuItem.Click += new System.EventHandler(microsoftPowerpointToolStripMenuItem_Click);
		this.discordToolStripMenuItem.Image = MakuTyper.Properties.Resources.discord_icon_2048x2048_nnt62s2u;
		this.discordToolStripMenuItem.Name = "discordToolStripMenuItem";
		this.discordToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
		this.discordToolStripMenuItem.Text = "Discord";
		this.discordToolStripMenuItem.Click += new System.EventHandler(discordToolStripMenuItem_Click);
		this.spotifyToolStripMenuItem.Image = MakuTyper.Properties.Resources._174872;
		this.spotifyToolStripMenuItem.Name = "spotifyToolStripMenuItem";
		this.spotifyToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
		this.spotifyToolStripMenuItem.Text = "Spotify";
		this.spotifyToolStripMenuItem.Click += new System.EventHandler(spotifyToolStripMenuItem_Click);
		this.fLStudioToolStripMenuItem.Image = MakuTyper.Properties.Resources._819aa0107793711_5faf0495c2d8b;
		this.fLStudioToolStripMenuItem.Name = "fLStudioToolStripMenuItem";
		this.fLStudioToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
		this.fLStudioToolStripMenuItem.Text = "FL Studio";
		this.fLStudioToolStripMenuItem.Click += new System.EventHandler(fLStudioToolStripMenuItem_Click);
		this.osuToolStripMenuItem.Image = MakuTyper.Properties.Resources.Osu__Logo_2016_svg;
		this.osuToolStripMenuItem.Name = "osuToolStripMenuItem";
		this.osuToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
		this.osuToolStripMenuItem.Text = "osu!";
		this.osuToolStripMenuItem.Click += new System.EventHandler(osuToolStripMenuItem_Click);
		this.chatGPTToolStripMenuItem.Image = MakuTyper.Properties.Resources._12222560;
		this.chatGPTToolStripMenuItem.Name = "chatGPTToolStripMenuItem";
		this.chatGPTToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
		this.chatGPTToolStripMenuItem.Text = "ChatGPT";
		this.chatGPTToolStripMenuItem.Click += new System.EventHandler(chatGPTToolStripMenuItem_Click);
		this.windows7BSODToolStripMenuItem.Image = MakuTyper.Properties.Resources.windows_7_logo_400x400;
		this.windows7BSODToolStripMenuItem.Name = "windows7BSODToolStripMenuItem";
		this.windows7BSODToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
		this.windows7BSODToolStripMenuItem.Text = "Windows 7 BSOD";
		this.windows7BSODToolStripMenuItem.Click += new System.EventHandler(windows7BSODToolStripMenuItem_Click);
		this.windows8BSODToolStripMenuItem.Image = MakuTyper.Properties.Resources.windows_original_logo_icon_146292;
		this.windows8BSODToolStripMenuItem.Name = "windows8BSODToolStripMenuItem";
		this.windows8BSODToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
		this.windows8BSODToolStripMenuItem.Text = "Windows 8 BSOD";
		this.windows8BSODToolStripMenuItem.Click += new System.EventHandler(windows8BSODToolStripMenuItem_Click);
		this.portalEndingToolStripMenuItem.Image = MakuTyper.Properties.Resources.portal_icon_2048x2026_q2kndkjx;
		this.portalEndingToolStripMenuItem.Name = "portalEndingToolStripMenuItem";
		this.portalEndingToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
		this.portalEndingToolStripMenuItem.Text = "Portal Ending";
		this.portalEndingToolStripMenuItem.Click += new System.EventHandler(portalEndingToolStripMenuItem_Click);
		this.radminVPNToolStripMenuItem.Image = MakuTyper.Properties.Resources.Radmin_VPN_large_logo_svg;
		this.radminVPNToolStripMenuItem.Name = "radminVPNToolStripMenuItem";
		this.radminVPNToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
		this.radminVPNToolStripMenuItem.Text = "Radmin VPN";
		this.radminVPNToolStripMenuItem.Click += new System.EventHandler(radminVPNToolStripMenuItem_Click);
		this.melodyne4ToolStripMenuItem.Image = MakuTyper.Properties.Resources._1590660982_melodyne;
		this.melodyne4ToolStripMenuItem.Name = "melodyne4ToolStripMenuItem";
		this.melodyne4ToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
		this.melodyne4ToolStripMenuItem.Text = "Melodyne";
		this.melodyne4ToolStripMenuItem.Click += new System.EventHandler(melodyne4ToolStripMenuItem_Click);
		this.другоеToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.оПрограммеToolStripMenuItem, this.поддержатьРазработчикаToolStripMenuItem });
		this.другоеToolStripMenuItem.Name = "другоеToolStripMenuItem";
		this.другоеToolStripMenuItem.Size = new System.Drawing.Size(58, 20);
		this.другоеToolStripMenuItem.Text = "Другое";
		this.оПрограммеToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("оПрограммеToolStripMenuItem.Image");
		this.оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
		this.оПрограммеToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F11;
		this.оПрограммеToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
		this.оПрограммеToolStripMenuItem.Text = "О программе";
		this.оПрограммеToolStripMenuItem.Click += new System.EventHandler(оПрограммеToolStripMenuItem_Click);
		this.поддержатьРазработчикаToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("поддержатьРазработчикаToolStripMenuItem.Image");
		this.поддержатьРазработчикаToolStripMenuItem.Name = "поддержатьРазработчикаToolStripMenuItem";
		this.поддержатьРазработчикаToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
		this.поддержатьРазработчикаToolStripMenuItem.Text = "Поддержать разработчика";
		this.поддержатьРазработчикаToolStripMenuItem.Click += new System.EventHandler(поддержатьРазработчикаToolStripMenuItem_Click);
		this.alternateToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.openFileToolStripMenuItem });
		this.alternateToolStripMenuItem.Name = "alternateToolStripMenuItem";
		this.alternateToolStripMenuItem.Size = new System.Drawing.Size(67, 20);
		this.alternateToolStripMenuItem.Text = "Alternate";
		this.alternateToolStripMenuItem.Visible = false;
		this.openFileToolStripMenuItem.Name = "openFileToolStripMenuItem";
		this.openFileToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
		this.openFileToolStripMenuItem.Text = "Open File";
		this.statusStrip1.AutoSize = false;
		this.statusStrip1.BackColor = System.Drawing.Color.White;
		this.statusStrip1.Location = new System.Drawing.Point(0, 512);
		this.statusStrip1.Name = "statusStrip1";
		this.statusStrip1.Size = new System.Drawing.Size(944, 30);
		this.statusStrip1.SizingGrip = false;
		this.statusStrip1.TabIndex = 1;
		this.statusStrip1.Text = "statusStrip1";
		this.button1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
		this.button1.Location = new System.Drawing.Point(844, 512);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(100, 31);
		this.button1.TabIndex = 88;
		this.button1.Text = "Параметры";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new System.EventHandler(button1_Click);
		this.label13.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label13.AutoSize = true;
		this.label13.BackColor = System.Drawing.Color.White;
		this.label13.Location = new System.Drawing.Point(480, 520);
		this.label13.Name = "label13";
		this.label13.Size = new System.Drawing.Size(41, 13);
		this.label13.TabIndex = 87;
		this.label13.Text = "label13";
		this.label13.Click += new System.EventHandler(label13_Click);
		this.label14.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label14.AutoSize = true;
		this.label14.BackColor = System.Drawing.Color.White;
		this.label14.Location = new System.Drawing.Point(429, 520);
		this.label14.Name = "label14";
		this.label14.Size = new System.Drawing.Size(54, 13);
		this.label14.TabIndex = 86;
		this.label14.Text = "Позиция:";
		this.label14.Click += new System.EventHandler(label14_Click);
		this.label12.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label12.AutoSize = true;
		this.label12.BackColor = System.Drawing.Color.White;
		this.label12.Location = new System.Drawing.Point(374, 520);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(41, 13);
		this.label12.TabIndex = 85;
		this.label12.Text = "label12";
		this.label12.Click += new System.EventHandler(label12_Click);
		this.label11.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label11.AutoSize = true;
		this.label11.BackColor = System.Drawing.Color.White;
		this.label11.Location = new System.Drawing.Point(331, 520);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(46, 13);
		this.label11.TabIndex = 84;
		this.label11.Text = "Строка:";
		this.label11.Click += new System.EventHandler(label11_Click);
		this.label2.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label2.AutoSize = true;
		this.label2.BackColor = System.Drawing.Color.White;
		this.label2.Location = new System.Drawing.Point(125, 520);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(35, 13);
		this.label2.TabIndex = 80;
		this.label2.Text = "label2";
		this.label2.Click += new System.EventHandler(label2_Click);
		this.label3.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label3.AutoSize = true;
		this.label3.BackColor = System.Drawing.Color.White;
		this.label3.Location = new System.Drawing.Point(5, 520);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(122, 13);
		this.label3.TabIndex = 81;
		this.label3.Text = "Количество символов:";
		this.label3.Click += new System.EventHandler(label3_Click);
		this.label6.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label6.AutoSize = true;
		this.label6.BackColor = System.Drawing.Color.White;
		this.label6.Location = new System.Drawing.Point(183, 520);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(114, 13);
		this.label6.TabIndex = 83;
		this.label6.Text = "Количество абзацев:";
		this.label6.Click += new System.EventHandler(label6_Click);
		this.label5.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label5.AutoSize = true;
		this.label5.BackColor = System.Drawing.Color.White;
		this.label5.Location = new System.Drawing.Point(294, 520);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(35, 13);
		this.label5.TabIndex = 82;
		this.label5.Text = "label5";
		this.label5.Click += new System.EventHandler(label5_Click);
		this.richTextBox1.BackColor = System.Drawing.Color.White;
		this.richTextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.richTextBox1.ContextMenuStrip = this.contextMenuStrip1;
		this.richTextBox1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.richTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.richTextBox1.ForeColor = System.Drawing.Color.Black;
		this.richTextBox1.Location = new System.Drawing.Point(0, 24);
		this.richTextBox1.Name = "richTextBox1";
		this.richTextBox1.Size = new System.Drawing.Size(944, 488);
		this.richTextBox1.TabIndex = 89;
		this.richTextBox1.Text = "";
		this.richTextBox1.WordWrap = false;
		this.richTextBox1.SelectionChanged += new System.EventHandler(richTextBox1_SelectionChanged);
		this.richTextBox1.Click += new System.EventHandler(richTextBox1_Click);
		this.richTextBox1.MouseClick += new System.Windows.Forms.MouseEventHandler(richTextBox1_MouseClick);
		this.richTextBox1.TextChanged += new System.EventHandler(richTextBox1_TextChanged);
		this.richTextBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(richTextBox1_KeyDown);
		this.richTextBox1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(richTextBox1_KeyPress);
		this.richTextBox1.MouseMove += new System.Windows.Forms.MouseEventHandler(richTextBox1_MouseMove);
		this.contextMenuStrip1.BackColor = System.Drawing.Color.White;
		this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[8] { this.сохранитьToolStripMenuItem2, this.toolStripMenuItem1, this.копироватьToolStripMenuItem2, this.вставитьToolStripMenuItem1, this.toolStripMenuItem2, this.выделитьВсеToolStripMenuItem, this.вырезатьВсёToolStripMenuItem, this.копироватьВсёToolStripMenuItem });
		this.contextMenuStrip1.Name = "contextMenuStrip1";
		this.contextMenuStrip1.Size = new System.Drawing.Size(164, 180);
		this.сохранитьToolStripMenuItem2.BackColor = System.Drawing.Color.White;
		this.сохранитьToolStripMenuItem2.ForeColor = System.Drawing.SystemColors.ControlText;
		this.сохранитьToolStripMenuItem2.Image = (System.Drawing.Image)resources.GetObject("сохранитьToolStripMenuItem2.Image");
		this.сохранитьToolStripMenuItem2.Name = "сохранитьToolStripMenuItem2";
		this.сохранитьToolStripMenuItem2.Size = new System.Drawing.Size(163, 22);
		this.сохранитьToolStripMenuItem2.Text = "Сохранить...";
		this.сохранитьToolStripMenuItem2.Click += new System.EventHandler(сохранитьToolStripMenuItem2_Click);
		this.toolStripMenuItem1.Image = (System.Drawing.Image)resources.GetObject("toolStripMenuItem1.Image");
		this.toolStripMenuItem1.Name = "toolStripMenuItem1";
		this.toolStripMenuItem1.Size = new System.Drawing.Size(163, 22);
		this.toolStripMenuItem1.Text = "Сохранить как...";
		this.toolStripMenuItem1.Click += new System.EventHandler(toolStripMenuItem1_Click);
		this.копироватьToolStripMenuItem2.Image = (System.Drawing.Image)resources.GetObject("копироватьToolStripMenuItem2.Image");
		this.копироватьToolStripMenuItem2.Name = "копироватьToolStripMenuItem2";
		this.копироватьToolStripMenuItem2.Size = new System.Drawing.Size(163, 22);
		this.копироватьToolStripMenuItem2.Text = "Копировать";
		this.копироватьToolStripMenuItem2.Click += new System.EventHandler(копироватьToolStripMenuItem2_Click);
		this.вставитьToolStripMenuItem1.Image = (System.Drawing.Image)resources.GetObject("вставитьToolStripMenuItem1.Image");
		this.вставитьToolStripMenuItem1.Name = "вставитьToolStripMenuItem1";
		this.вставитьToolStripMenuItem1.Size = new System.Drawing.Size(163, 22);
		this.вставитьToolStripMenuItem1.Text = "Вставить";
		this.вставитьToolStripMenuItem1.Click += new System.EventHandler(вставитьToolStripMenuItem1_Click);
		this.toolStripMenuItem2.Image = (System.Drawing.Image)resources.GetObject("toolStripMenuItem2.Image");
		this.toolStripMenuItem2.Name = "toolStripMenuItem2";
		this.toolStripMenuItem2.Size = new System.Drawing.Size(163, 22);
		this.toolStripMenuItem2.Text = "Вырезать";
		this.toolStripMenuItem2.Click += new System.EventHandler(toolStripMenuItem2_Click);
		this.выделитьВсеToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("выделитьВсеToolStripMenuItem.Image");
		this.выделитьВсеToolStripMenuItem.Name = "выделитьВсеToolStripMenuItem";
		this.выделитьВсеToolStripMenuItem.Size = new System.Drawing.Size(163, 22);
		this.выделитьВсеToolStripMenuItem.Text = "Выделить всё";
		this.выделитьВсеToolStripMenuItem.Click += new System.EventHandler(выделитьВсеToolStripMenuItem_Click);
		this.вырезатьВсёToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("вырезатьВсёToolStripMenuItem.Image");
		this.вырезатьВсёToolStripMenuItem.Name = "вырезатьВсёToolStripMenuItem";
		this.вырезатьВсёToolStripMenuItem.Size = new System.Drawing.Size(163, 22);
		this.вырезатьВсёToolStripMenuItem.Text = "Вырезать всё";
		this.вырезатьВсёToolStripMenuItem.Click += new System.EventHandler(вырезатьВсёToolStripMenuItem_Click);
		this.копироватьВсёToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("копироватьВсёToolStripMenuItem.Image");
		this.копироватьВсёToolStripMenuItem.Name = "копироватьВсёToolStripMenuItem";
		this.копироватьВсёToolStripMenuItem.Size = new System.Drawing.Size(163, 22);
		this.копироватьВсёToolStripMenuItem.Text = "Копировать всё";
		this.копироватьВсёToolStripMenuItem.Click += new System.EventHandler(копироватьВсёToolStripMenuItem_Click);
		this.label7.AutoSize = true;
		this.label7.BackColor = System.Drawing.Color.Red;
		this.label7.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.label7.ForeColor = System.Drawing.Color.White;
		this.label7.Location = new System.Drawing.Point(218, 5);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(99, 13);
		this.label7.TabIndex = 91;
		this.label7.Text = "Авто-сохранение";
		this.label7.Click += new System.EventHandler(label7_Click);
		this.panel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.panel1.AutoScroll = true;
		this.panel1.AutoScrollMargin = new System.Drawing.Size(1, 1);
		this.panel1.AutoScrollMinSize = new System.Drawing.Size(1, 1);
		this.panel1.BackColor = System.Drawing.Color.White;
		this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.panel1.Controls.Add(this.handwriteslo);
		this.panel1.Controls.Add(this.sizeb);
		this.panel1.Controls.Add(this.fulls);
		this.panel1.Controls.Add(this.alter);
		this.panel1.Controls.Add(this.label24);
		this.panel1.Controls.Add(this.proce);
		this.panel1.Controls.Add(this.handwrite);
		this.panel1.Controls.Add(this.voice1);
		this.panel1.Controls.Add(this.around1);
		this.panel1.Controls.Add(this.readno);
		this.panel1.Controls.Add(this.label21);
		this.panel1.Controls.Add(this.button4);
		this.panel1.Controls.Add(this.button3);
		this.panel1.Controls.Add(this.last);
		this.panel1.Controls.Add(this.autosave);
		this.panel1.Controls.Add(this.label15);
		this.panel1.Controls.Add(this.border);
		this.panel1.Controls.Add(this.lang);
		this.panel1.Controls.Add(this.label16);
		this.panel1.Controls.Add(this.label17);
		this.panel1.Controls.Add(this.trackBar1);
		this.panel1.Controls.Add(this.dark3);
		this.panel1.Controls.Add(this.dark4);
		this.panel1.Controls.Add(this.dark2);
		this.panel1.Controls.Add(this.dark1);
		this.panel1.Controls.Add(this.label18);
		this.panel1.Controls.Add(this.biden);
		this.panel1.Controls.Add(this.autohide);
		this.panel1.Controls.Add(this.hideclose);
		this.panel1.Controls.Add(this.autoselect);
		this.panel1.Controls.Add(this.hideset);
		this.panel1.Controls.Add(this.topmost);
		this.panel1.Controls.Add(this.label19);
		this.panel1.Location = new System.Drawing.Point(630, 210);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(290, 276);
		this.panel1.TabIndex = 92;
		this.panel1.Visible = false;
		this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		this.handwriteslo.AutoSize = true;
		this.handwriteslo.Location = new System.Drawing.Point(17, 467);
		this.handwriteslo.Name = "handwriteslo";
		this.handwriteslo.Size = new System.Drawing.Size(209, 17);
		this.handwriteslo.TabIndex = 101;
		this.handwriteslo.TabStop = true;
		this.handwriteslo.Text = "Примерное время письма не спеша";
		this.handwriteslo.UseVisualStyleBackColor = true;
		this.handwriteslo.CheckedChanged += new System.EventHandler(handwriteslo_CheckedChanged);
		this.sizeb.AutoSize = true;
		this.sizeb.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.sizeb.Location = new System.Drawing.Point(17, 245);
		this.sizeb.Name = "sizeb";
		this.sizeb.Size = new System.Drawing.Size(213, 17);
		this.sizeb.TabIndex = 100;
		this.sizeb.Tag = "settings";
		this.sizeb.Text = "Убрать ограничения на размер окна";
		this.sizeb.UseVisualStyleBackColor = true;
		this.sizeb.CheckedChanged += new System.EventHandler(sizeb_CheckedChanged);
		this.fulls.AutoSize = true;
		this.fulls.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.fulls.Location = new System.Drawing.Point(17, 222);
		this.fulls.Name = "fulls";
		this.fulls.Size = new System.Drawing.Size(176, 17);
		this.fulls.TabIndex = 99;
		this.fulls.Tag = "settings";
		this.fulls.Text = "Полноразмерные параметры";
		this.fulls.UseVisualStyleBackColor = true;
		this.fulls.CheckedChanged += new System.EventHandler(checkBox1_CheckedChanged_1);
		this.alter.AutoSize = true;
		this.alter.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.alter.Location = new System.Drawing.Point(17, 199);
		this.alter.Name = "alter";
		this.alter.Size = new System.Drawing.Size(201, 17);
		this.alter.TabIndex = 98;
		this.alter.Tag = "settings";
		this.alter.Text = "Альтернативные горячие клавиши";
		this.alter.UseVisualStyleBackColor = true;
		this.alter.CheckedChanged += new System.EventHandler(alter_CheckedChanged);
		this.label24.AutoSize = true;
		this.label24.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.label24.Location = new System.Drawing.Point(12, 268);
		this.label24.Name = "label24";
		this.label24.Size = new System.Drawing.Size(208, 25);
		this.label24.TabIndex = 97;
		this.label24.Tag = "settings";
		this.label24.Text = "Видимость элементов";
		this.proce.AutoSize = true;
		this.proce.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.proce.Location = new System.Drawing.Point(17, 321);
		this.proce.Name = "proce";
		this.proce.Size = new System.Drawing.Size(184, 17);
		this.proce.TabIndex = 96;
		this.proce.Tag = "settings";
		this.proce.Text = "Показывать процентаж текста";
		this.proce.UseVisualStyleBackColor = true;
		this.proce.CheckedChanged += new System.EventHandler(checkBox1_CheckedChanged);
		this.handwrite.AutoSize = true;
		this.handwrite.Location = new System.Drawing.Point(17, 490);
		this.handwrite.Name = "handwrite";
		this.handwrite.Size = new System.Drawing.Size(206, 17);
		this.handwrite.TabIndex = 95;
		this.handwrite.TabStop = true;
		this.handwrite.Text = "Примерное время письма вспешке";
		this.handwrite.UseVisualStyleBackColor = true;
		this.handwrite.CheckedChanged += new System.EventHandler(handwrite_CheckedChanged);
		this.voice1.AutoSize = true;
		this.voice1.Location = new System.Drawing.Point(17, 444);
		this.voice1.Name = "voice1";
		this.voice1.Size = new System.Drawing.Size(186, 17);
		this.voice1.TabIndex = 94;
		this.voice1.TabStop = true;
		this.voice1.Text = "Примерное время чтения вслух";
		this.voice1.UseVisualStyleBackColor = true;
		this.voice1.CheckedChanged += new System.EventHandler(voice1_CheckedChanged);
		this.around1.AutoSize = true;
		this.around1.Location = new System.Drawing.Point(17, 421);
		this.around1.Name = "around1";
		this.around1.Size = new System.Drawing.Size(155, 17);
		this.around1.TabIndex = 93;
		this.around1.TabStop = true;
		this.around1.Text = "Примерное время чтения";
		this.around1.UseVisualStyleBackColor = true;
		this.around1.CheckedChanged += new System.EventHandler(around1_CheckedChanged_1);
		this.readno.AutoSize = true;
		this.readno.Location = new System.Drawing.Point(17, 398);
		this.readno.Name = "readno";
		this.readno.Size = new System.Drawing.Size(44, 17);
		this.readno.TabIndex = 92;
		this.readno.TabStop = true;
		this.readno.Text = "Нет";
		this.readno.UseVisualStyleBackColor = true;
		this.readno.CheckedChanged += new System.EventHandler(readno_CheckedChanged);
		this.label21.AutoSize = true;
		this.label21.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.label21.Location = new System.Drawing.Point(12, 367);
		this.label21.Name = "label21";
		this.label21.Size = new System.Drawing.Size(169, 25);
		this.label21.TabIndex = 91;
		this.label21.Tag = "";
		this.label21.Text = "Подсчёт времени";
		this.button4.Location = new System.Drawing.Point(142, 542);
		this.button4.Name = "button4";
		this.button4.Size = new System.Drawing.Size(116, 23);
		this.button4.TabIndex = 89;
		this.button4.Tag = "";
		this.button4.Text = "Цвет текста";
		this.button4.UseVisualStyleBackColor = true;
		this.button4.Click += new System.EventHandler(button4_Click);
		this.button3.Location = new System.Drawing.Point(17, 542);
		this.button3.Name = "button3";
		this.button3.Size = new System.Drawing.Size(120, 23);
		this.button3.TabIndex = 88;
		this.button3.Tag = "";
		this.button3.Text = "Цвет фона";
		this.button3.UseVisualStyleBackColor = true;
		this.button3.Click += new System.EventHandler(button3_Click);
		this.last.AutoSize = true;
		this.last.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.last.Location = new System.Drawing.Point(17, 177);
		this.last.Name = "last";
		this.last.Size = new System.Drawing.Size(210, 17);
		this.last.TabIndex = 85;
		this.last.Tag = "settings";
		this.last.Text = "Отображать путь последнего файла";
		this.last.UseVisualStyleBackColor = true;
		this.last.CheckedChanged += new System.EventHandler(last_CheckedChanged);
		this.autosave.AutoSize = true;
		this.autosave.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.autosave.Location = new System.Drawing.Point(17, 39);
		this.autosave.Name = "autosave";
		this.autosave.Size = new System.Drawing.Size(112, 17);
		this.autosave.TabIndex = 1;
		this.autosave.Tag = "settings";
		this.autosave.Text = "Авто-сохранение";
		this.autosave.UseVisualStyleBackColor = true;
		this.autosave.CheckedChanged += new System.EventHandler(autosave_CheckedChanged_1);
		this.label15.AutoSize = true;
		this.label15.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.label15.Location = new System.Drawing.Point(174, 754);
		this.label15.Name = "label15";
		this.label15.Size = new System.Drawing.Size(42, 25);
		this.label15.TabIndex = 83;
		this.label15.Tag = "";
		this.label15.Text = "      ";
		this.label15.Click += new System.EventHandler(label15_Click);
		this.border.AutoSize = true;
		this.border.Checked = true;
		this.border.CheckState = System.Windows.Forms.CheckState.Checked;
		this.border.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.border.Location = new System.Drawing.Point(17, 62);
		this.border.Name = "border";
		this.border.Size = new System.Drawing.Size(146, 17);
		this.border.TabIndex = 2;
		this.border.Tag = "settings";
		this.border.Text = "Сделать границы строк";
		this.border.UseVisualStyleBackColor = true;
		this.border.CheckedChanged += new System.EventHandler(border_CheckedChanged);
		this.lang.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.lang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.lang.FormattingEnabled = true;
		this.lang.Items.AddRange(new object[3] { "Русский", "Українська", "English" });
		this.lang.Location = new System.Drawing.Point(17, 744);
		this.lang.Name = "lang";
		this.lang.Size = new System.Drawing.Size(137, 21);
		this.lang.TabIndex = 82;
		this.lang.Tag = "";
		this.lang.SelectedIndexChanged += new System.EventHandler(lang_SelectedIndexChanged);
		this.label16.AutoSize = true;
		this.label16.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.label16.Location = new System.Drawing.Point(12, 716);
		this.label16.Name = "label16";
		this.label16.Size = new System.Drawing.Size(166, 25);
		this.label16.TabIndex = 81;
		this.label16.Tag = "";
		this.label16.Text = "Язык программы";
		this.label16.Click += new System.EventHandler(label16_Click);
		this.label17.AutoSize = true;
		this.label17.Location = new System.Drawing.Point(15, 673);
		this.label17.Name = "label17";
		this.label17.Size = new System.Drawing.Size(106, 13);
		this.label17.TabIndex = 80;
		this.label17.Tag = "";
		this.label17.Text = "Прозрачность окна";
		this.label17.Click += new System.EventHandler(label17_Click);
		this.trackBar1.AutoSize = false;
		this.trackBar1.Cursor = System.Windows.Forms.Cursors.Hand;
		this.trackBar1.Enabled = false;
		this.trackBar1.LargeChange = 1;
		this.trackBar1.Location = new System.Drawing.Point(14, 690);
		this.trackBar1.Maximum = 20;
		this.trackBar1.Minimum = 1;
		this.trackBar1.Name = "trackBar1";
		this.trackBar1.Size = new System.Drawing.Size(242, 17);
		this.trackBar1.TabIndex = 79;
		this.trackBar1.TabStop = false;
		this.trackBar1.Tag = "";
		this.trackBar1.Value = 20;
		this.trackBar1.Scroll += new System.EventHandler(trackBar1_Scroll);
		this.trackBar1.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(trackBar1_PreviewKeyDown);
		this.dark3.AutoSize = true;
		this.dark3.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.dark3.Location = new System.Drawing.Point(17, 621);
		this.dark3.Name = "dark3";
		this.dark3.Size = new System.Drawing.Size(170, 17);
		this.dark3.TabIndex = 15;
		this.dark3.Tag = "";
		this.dark3.Text = "Тёмная тема нижнего меню";
		this.dark3.UseVisualStyleBackColor = true;
		this.dark3.CheckedChanged += new System.EventHandler(dark3_CheckedChanged);
		this.dark4.AutoSize = true;
		this.dark4.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.dark4.Location = new System.Drawing.Point(17, 644);
		this.dark4.Name = "dark4";
		this.dark4.Size = new System.Drawing.Size(143, 17);
		this.dark4.TabIndex = 14;
		this.dark4.Tag = "";
		this.dark4.Text = "Тёмная тема настроек";
		this.dark4.UseVisualStyleBackColor = true;
		this.dark4.CheckedChanged += new System.EventHandler(dark4_CheckedChanged);
		this.dark2.AutoSize = true;
		this.dark2.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.dark2.Location = new System.Drawing.Point(17, 598);
		this.dark2.Name = "dark2";
		this.dark2.Size = new System.Drawing.Size(207, 17);
		this.dark2.TabIndex = 13;
		this.dark2.Tag = "";
		this.dark2.Text = "Тёмное контекстное верхнее меню";
		this.dark2.UseVisualStyleBackColor = true;
		this.dark2.CheckedChanged += new System.EventHandler(dark2_CheckedChanged);
		this.dark1.AutoSize = true;
		this.dark1.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.dark1.Location = new System.Drawing.Point(17, 575);
		this.dark1.Name = "dark1";
		this.dark1.Size = new System.Drawing.Size(163, 17);
		this.dark1.TabIndex = 12;
		this.dark1.Tag = "";
		this.dark1.Text = "Тёмное контекстное меню";
		this.dark1.UseVisualStyleBackColor = true;
		this.dark1.CheckedChanged += new System.EventHandler(dark1_CheckedChanged);
		this.label18.AutoSize = true;
		this.label18.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.label18.Location = new System.Drawing.Point(12, 515);
		this.label18.Name = "label18";
		this.label18.Size = new System.Drawing.Size(142, 25);
		this.label18.TabIndex = 11;
		this.label18.Tag = "";
		this.label18.Text = "Тема блокнота";
		this.label18.Click += new System.EventHandler(label18_Click);
		this.biden.AutoSize = true;
		this.biden.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.biden.Location = new System.Drawing.Point(17, 154);
		this.biden.Name = "biden";
		this.biden.Size = new System.Drawing.Size(165, 17);
		this.biden.TabIndex = 10;
		this.biden.Tag = "settings";
		this.biden.Text = "Запретить редактирование";
		this.biden.UseVisualStyleBackColor = true;
		this.biden.CheckedChanged += new System.EventHandler(biden_CheckedChanged);
		this.autohide.AutoSize = true;
		this.autohide.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.autohide.Location = new System.Drawing.Point(17, 298);
		this.autohide.Name = "autohide";
		this.autohide.Size = new System.Drawing.Size(208, 17);
		this.autohide.TabIndex = 9;
		this.autohide.Tag = "settings";
		this.autohide.Text = "Скрыть индикатор авто-сохранения";
		this.autohide.UseVisualStyleBackColor = true;
		this.autohide.CheckedChanged += new System.EventHandler(autohide_CheckedChanged);
		this.hideclose.AutoSize = true;
		this.hideclose.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.hideclose.Location = new System.Drawing.Point(17, 85);
		this.hideclose.Name = "hideclose";
		this.hideclose.Size = new System.Drawing.Size(186, 17);
		this.hideclose.TabIndex = 8;
		this.hideclose.Tag = "settings";
		this.hideclose.Text = "Убрать диалоги закрытия окна";
		this.hideclose.UseVisualStyleBackColor = true;
		this.hideclose.CheckedChanged += new System.EventHandler(hideclose_CheckedChanged);
		this.autoselect.AutoSize = true;
		this.autoselect.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.autoselect.Location = new System.Drawing.Point(17, 108);
		this.autoselect.Name = "autoselect";
		this.autoselect.Size = new System.Drawing.Size(172, 17);
		this.autoselect.TabIndex = 7;
		this.autoselect.Tag = "settings";
		this.autoselect.Text = "Автоматический выбор слов";
		this.autoselect.UseVisualStyleBackColor = true;
		this.autoselect.CheckedChanged += new System.EventHandler(autoselect_CheckedChanged);
		this.hideset.AutoSize = true;
		this.hideset.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.hideset.Location = new System.Drawing.Point(17, 344);
		this.hideset.Name = "hideset";
		this.hideset.Size = new System.Drawing.Size(152, 17);
		this.hideset.TabIndex = 6;
		this.hideset.Tag = "settings";
		this.hideset.Text = "Скрыть кнопку настроек";
		this.hideset.UseVisualStyleBackColor = true;
		this.hideset.CheckedChanged += new System.EventHandler(hideset_CheckedChanged);
		this.topmost.AutoSize = true;
		this.topmost.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.topmost.Location = new System.Drawing.Point(17, 131);
		this.topmost.Name = "topmost";
		this.topmost.Size = new System.Drawing.Size(116, 17);
		this.topmost.TabIndex = 5;
		this.topmost.Tag = "settings";
		this.topmost.Text = "Поверх всех окон";
		this.topmost.UseVisualStyleBackColor = true;
		this.topmost.CheckedChanged += new System.EventHandler(topmost_CheckedChanged);
		this.label19.AutoSize = true;
		this.label19.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.label19.Location = new System.Drawing.Point(12, 8);
		this.label19.Name = "label19";
		this.label19.Size = new System.Drawing.Size(199, 25);
		this.label19.TabIndex = 0;
		this.label19.Tag = "settings";
		this.label19.Text = "Поведение блокнота";
		this.timer3.Interval = 2000;
		this.timer3.Tick += new System.EventHandler(timer3_Tick);
		this.autosel.Enabled = true;
		this.autosel.Interval = 2000;
		this.autosel.Tick += new System.EventHandler(autosel_Tick);
		this.replace.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.replace.Enabled = false;
		this.replace.Location = new System.Drawing.Point(80, 437);
		this.replace.MaxLength = 1000;
		this.replace.Name = "replace";
		this.replace.Size = new System.Drawing.Size(173, 20);
		this.replace.TabIndex = 94;
		this.replace.Visible = false;
		this.label4.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label4.AutoSize = true;
		this.label4.BackColor = System.Drawing.Color.White;
		this.label4.ForeColor = System.Drawing.Color.Black;
		this.label4.Location = new System.Drawing.Point(19, 415);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(41, 13);
		this.label4.TabIndex = 95;
		this.label4.Text = "Найти:";
		this.label4.Visible = false;
		this.label8.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label8.AutoSize = true;
		this.label8.BackColor = System.Drawing.Color.White;
		this.label8.ForeColor = System.Drawing.Color.Black;
		this.label8.Location = new System.Drawing.Point(19, 440);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(60, 13);
		this.label8.TabIndex = 96;
		this.label8.Text = "Заменить:";
		this.label8.Visible = false;
		this.replacen.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.replacen.Location = new System.Drawing.Point(22, 463);
		this.replacen.Name = "replacen";
		this.replacen.Size = new System.Drawing.Size(195, 23);
		this.replacen.TabIndex = 97;
		this.replacen.Text = "Заменить далее...";
		this.replacen.UseVisualStyleBackColor = true;
		this.replacen.Visible = false;
		this.replacen.Click += new System.EventHandler(replacen_Click);
		this.button2.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.button2.Location = new System.Drawing.Point(223, 463);
		this.button2.Name = "button2";
		this.button2.Size = new System.Drawing.Size(30, 23);
		this.button2.TabIndex = 98;
		this.button2.Text = "X";
		this.button2.UseVisualStyleBackColor = true;
		this.button2.Visible = false;
		this.button2.Click += new System.EventHandler(button2_Click);
		this.context.Enabled = true;
		this.context.Interval = 1000;
		this.context.Tick += new System.EventHandler(context_Tick);
		this.label1.AutoSize = true;
		this.label1.BackColor = System.Drawing.Color.LightGray;
		this.label1.Location = new System.Drawing.Point(380, 5);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(43, 13);
		this.label1.TabIndex = 99;
		this.label1.Text = "Время:";
		this.label1.Click += new System.EventHandler(label1_Click);
		this.label9.AutoSize = true;
		this.label9.BackColor = System.Drawing.Color.LightGray;
		this.label9.Location = new System.Drawing.Point(459, 5);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(0, 13);
		this.label9.TabIndex = 100;
		this.label9.Click += new System.EventHandler(label9_Click);
		this.label10.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label10.AutoSize = true;
		this.label10.BackColor = System.Drawing.Color.White;
		this.label10.Location = new System.Drawing.Point(592, 520);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(96, 13);
		this.label10.TabIndex = 101;
		this.label10.Text = "Количество слов:";
		this.label20.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label20.AutoSize = true;
		this.label20.BackColor = System.Drawing.Color.White;
		this.label20.Location = new System.Drawing.Point(685, 520);
		this.label20.Name = "label20";
		this.label20.Size = new System.Drawing.Size(13, 13);
		this.label20.TabIndex = 102;
		this.label20.Text = "0";
		this.label22.AutoSize = true;
		this.label22.BackColor = System.Drawing.Color.LightGray;
		this.label22.Location = new System.Drawing.Point(477, 5);
		this.label22.Name = "label22";
		this.label22.Size = new System.Drawing.Size(21, 13);
		this.label22.TabIndex = 103;
		this.label22.Text = "0%";
		this.label22.Visible = false;
		this.label23.AutoSize = true;
		this.label23.BackColor = System.Drawing.Color.LightGray;
		this.label23.Location = new System.Drawing.Point(504, 5);
		this.label23.Name = "label23";
		this.label23.Size = new System.Drawing.Size(9, 13);
		this.label23.TabIndex = 104;
		this.label23.Text = "|";
		this.label23.Visible = false;
		this.notify.BalloonTipText = "MakuTyper";
		this.notify.BalloonTipTitle = "MakuTyper";
		this.notify.Icon = (System.Drawing.Icon)resources.GetObject("notify.Icon");
		this.notify.Text = "MakuTyper Tray";
		this.notify.Visible = true;
		this.find.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.find.Location = new System.Drawing.Point(80, 411);
		this.find.MaxLength = 1000;
		this.find.Name = "find";
		this.find.Size = new System.Drawing.Size(173, 20);
		this.find.TabIndex = 93;
		this.find.Visible = false;
		this.find.TextChanged += new System.EventHandler(find_TextChanged);
		this.find.KeyUp += new System.Windows.Forms.KeyEventHandler(find_KeyUp);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(944, 542);
		base.Controls.Add(this.label23);
		base.Controls.Add(this.label22);
		base.Controls.Add(this.button1);
		base.Controls.Add(this.label20);
		base.Controls.Add(this.label10);
		base.Controls.Add(this.label9);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.button2);
		base.Controls.Add(this.replacen);
		base.Controls.Add(this.label8);
		base.Controls.Add(this.label4);
		base.Controls.Add(this.replace);
		base.Controls.Add(this.find);
		base.Controls.Add(this.panel1);
		base.Controls.Add(this.label7);
		base.Controls.Add(this.richTextBox1);
		base.Controls.Add(this.label13);
		base.Controls.Add(this.label14);
		base.Controls.Add(this.label12);
		base.Controls.Add(this.label11);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.label3);
		base.Controls.Add(this.label6);
		base.Controls.Add(this.label5);
		base.Controls.Add(this.statusStrip1);
		base.Controls.Add(this.menuStrip1);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MainMenuStrip = this.menuStrip1;
		this.MinimumSize = new System.Drawing.Size(400, 420);
		base.Name = "Form1";
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "MakuTyper";
		base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(Form1_FormClosing);
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(Form1_FormClosed);
		base.Load += new System.EventHandler(Form1_Load);
		base.SizeChanged += new System.EventHandler(Form1_SizeChanged);
		base.KeyDown += new System.Windows.Forms.KeyEventHandler(Form1_KeyDown);
		this.menuStrip1.ResumeLayout(false);
		this.menuStrip1.PerformLayout();
		this.contextMenuStrip1.ResumeLayout(false);
		this.panel1.ResumeLayout(false);
		this.panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.trackBar1).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}

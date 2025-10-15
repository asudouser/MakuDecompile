using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace MakuYan;

public class Form1 : Form
{
	private IContainer components = null;

	private Button button1;

	private Label label1;

	private Label label2;

	private Button button2;

	private Button button3;

	private Label label3;

	private CheckBox checkBox2;

	private LinkLabel linkLabel1;

	public Form1()
	{
		InitializeComponent();
	}

	public static void BlockYandexByPublisher()
	{
		try
		{
			string subkey = "SOFTWARE\\Policies\\Microsoft\\Windows\\AppLocker\\PublisherRules";
			string[] array = new string[2] { "YANDEX LLC", "ООО ЯНДЕКС" };
			using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey(subkey);
			int num = 1;
			string[] array2 = array;
			foreach (string text in array2)
			{
				string subkey2 = Guid.NewGuid().ToString("B").ToUpper();
				using (RegistryKey registryKey2 = registryKey.CreateSubKey(subkey2))
				{
					registryKey2.SetValue("Description", "Ban " + text + " Browser Publisher", RegistryValueKind.String);
					registryKey2.SetValue("PublisherName", text, RegistryValueKind.String);
					registryKey2.SetValue("Action", 0, RegistryValueKind.DWord);
					registryKey2.SetValue("Version", 1, RegistryValueKind.DWord);
				}
				num++;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Ошибка при блокировке: " + ex.Message, "MakuYan", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private static string GetHostsPath()
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
		if (Environment.Is64BitOperatingSystem && !Environment.Is64BitProcess)
		{
			return Path.Combine(folderPath, "sysnative\\drivers\\etc\\hosts");
		}
		return Path.Combine(folderPath, "System32\\drivers\\etc\\hosts");
	}

	private void button1_Click(object sender, EventArgs e)
	{
		Process[] processesByName = Process.GetProcessesByName("browser");
		foreach (Process process in processesByName)
		{
			process.Kill();
		}
		Process[] processesByName2 = Process.GetProcessesByName("service_update");
		foreach (Process process2 in processesByName2)
		{
			process2.Kill();
		}
		Thread.Sleep(2000);
		try
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
			string path = Path.Combine(folderPath, "Yandex");
			if (Directory.Exists(path))
			{
				try
				{
					Thread.Sleep(2000);
					Directory.Delete(path, recursive: true);
				}
				catch
				{
					Thread.Sleep(2000);
					try
					{
						Directory.Delete(path, recursive: true);
					}
					catch
					{
					}
				}
			}
			Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer").SetValue("DisallowRun", 1);
			Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer\\DisallowRun").SetValue("1", "Yandex.exe");
			Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer\\DisallowRun").SetValue("2", "YandexWorking.exe");
			Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer\\DisallowRun").SetValue("3", "browser.exe");
			Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer\\DisallowRun").SetValue("4", "browser_proxy.exe");
			UpdateHosts(checkBox2.Checked);
			BlockYandexByPublisher();
			if (checkBox2.Checked)
			{
				MessageBox.Show("Яндекс Браузер и IP-адреса Яндекса были успешно запрещены и заблокированы!", "MakuYan", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				MessageBox.Show("Яндекс Браузер был успешно запрещён!", "MakuYan", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
		catch
		{
			MessageBox.Show("Произошла неизвестная ошибка.", "MakuYan", MessageBoxButtons.OK);
		}
	}

	private static void UpdateHosts(bool blockMain)
	{
		string hostsPath = GetHostsPath();
		string[] array = new string[50]
		{
			"yandex.com", "passport.yandex.ru", "avatars.yandex.net", "yandex.ru", "ya.ru", "yandex.net", "yastatic.net", "yandex.org", "yandex.com.ru", "yandex.net.ru",
			"yandex.by", "yandex.kz", "yandex.uz", "yandex.md", "yandex.fr", "yandex.az", "yandex.com.tr", "yandex.ro", "yandex.asia", "yandex.mobi",
			"direct.yandex.ru", "metrika.yandex.ru", "market.yandex.ru", "money.yandex.ru", "afisha.yandex.ru", "news.yandex.ru", "pogoda.yandex.ru", "tv.yandex.ru", "translate.yandex.ru", "browser.yandex.ru",
			"dzen.ru", "zen.yandex.ru", "kinopoisk.ru", "auto.ru", "rabota.ru", "cloud.yandex.ru", "storage.yandexcloud.net", "api.browser.yandex.ru", "update.browser.yandex.net", "station.yandex",
			"metrica.yandex", "docs.yandex", "rentaxi.yandex", "translate-image.yandex", "music.yandex.ru", "disk.yandex.ru", "taxi.yandex.ru", "eda.yandex.ru", "maps.yandex.ru", "mail.yandex.ru"
		};
		List<string> list = (File.Exists(hostsPath) ? File.ReadAllLines(hostsPath).ToList() : new List<string>());
		RemoveBlock(list, "# --- MakuYan Start ---", "# --- End of MakuYan ---");
		RemoveBlock(list, "# --- MakuYanExtra Start ---", "# --- End of MakuYanExtra ---");
		if (blockMain)
		{
			list.Add("# --- MakuYan Start ---");
			string[] array2 = array;
			foreach (string text in array2)
			{
				list.Add("127.0.0.1 " + text);
			}
			list.Add("# --- End of MakuYan ---");
		}
		FileAttributes fileAttributes = (File.Exists(hostsPath) ? File.GetAttributes(hostsPath) : FileAttributes.Normal);
		if ((fileAttributes & FileAttributes.ReadOnly) != 0)
		{
			File.SetAttributes(hostsPath, fileAttributes & ~FileAttributes.ReadOnly);
		}
		File.WriteAllLines(hostsPath, list);
	}

	private static void RemoveBlock(List<string> lines, string startMark, string endMark)
	{
		int num;
		while ((num = lines.FindIndex((string l) => l.Contains(startMark))) >= 0)
		{
			int num2 = lines.FindIndex(num, (string l) => l.Contains(endMark));
			if (num2 < 0)
			{
				lines.RemoveAt(num);
			}
			else
			{
				lines.RemoveRange(num, num2 - num + 1);
			}
		}
	}

	private void Form1_Load(object sender, EventArgs e)
	{
	}

	private void button2_Click(object sender, EventArgs e)
	{
		Process.Start("https://youtube.com/@MakuAdarii");
	}

	private void button3_Click(object sender, EventArgs e)
	{
		Process.Start("https://adderly.top");
	}

	private void checkBox2_CheckedChanged(object sender, EventArgs e)
	{
		if (!checkBox2.Checked)
		{
			button1.Text = "Разблокировать IP";
		}
		else
		{
			button1.Text = "Заблокировать и IP";
		}
	}

	private void checkBox1_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void checkBox3_CheckedChanged(object sender, EventArgs e)
	{
		checkBox2.Checked = true;
	}

	private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start("https://boosty.to/adderly");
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MakuYan.Form1));
		this.button1 = new System.Windows.Forms.Button();
		this.label1 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.button2 = new System.Windows.Forms.Button();
		this.button3 = new System.Windows.Forms.Button();
		this.label3 = new System.Windows.Forms.Label();
		this.checkBox2 = new System.Windows.Forms.CheckBox();
		this.linkLabel1 = new System.Windows.Forms.LinkLabel();
		base.SuspendLayout();
		this.button1.Font = new System.Drawing.Font("Segoe UI", 20.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.button1.Location = new System.Drawing.Point(137, 243);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(298, 75);
		this.button1.TabIndex = 0;
		this.button1.Text = "Заблокировать";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new System.EventHandler(button1_Click);
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Segoe UI", 24f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.Location = new System.Drawing.Point(8, 11);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(157, 45);
		this.label1.TabIndex = 1;
		this.label1.Text = "MakuYan";
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Segoe UI", 16f);
		this.label2.Location = new System.Drawing.Point(14, 57);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(752, 150);
		this.label2.TabIndex = 3;
		this.label2.Text = resources.GetString("label2.Text");
		this.button2.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.button2.Location = new System.Drawing.Point(441, 243);
		this.button2.Name = "button2";
		this.button2.Size = new System.Drawing.Size(260, 35);
		this.button2.TabIndex = 4;
		this.button2.Text = "Мой YouTube канал";
		this.button2.UseVisualStyleBackColor = true;
		this.button2.Click += new System.EventHandler(button2_Click);
		this.button3.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.button3.Location = new System.Drawing.Point(441, 284);
		this.button3.Name = "button3";
		this.button3.Size = new System.Drawing.Size(260, 35);
		this.button3.TabIndex = 5;
		this.button3.Text = "Мой сайт (Adderly.Top)";
		this.button3.UseVisualStyleBackColor = true;
		this.button3.Click += new System.EventHandler(button3_Click);
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label3.Location = new System.Drawing.Point(4, 424);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(118, 13);
		this.label3.TabIndex = 6;
		this.label3.Text = "Марк Аддерли - 2025";
		this.checkBox2.AutoSize = true;
		this.checkBox2.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.checkBox2.Location = new System.Drawing.Point(205, 337);
		this.checkBox2.Name = "checkBox2";
		this.checkBox2.Size = new System.Drawing.Size(429, 29);
		this.checkBox2.TabIndex = 7;
		this.checkBox2.Text = "Заблокировать какие либо IP-адреса Яндекса";
		this.checkBox2.UseVisualStyleBackColor = true;
		this.checkBox2.CheckedChanged += new System.EventHandler(checkBox2_CheckedChanged);
		this.linkLabel1.AutoSize = true;
		this.linkLabel1.Location = new System.Drawing.Point(121, 424);
		this.linkLabel1.Name = "linkLabel1";
		this.linkLabel1.Size = new System.Drawing.Size(70, 13);
		this.linkLabel1.TabIndex = 10;
		this.linkLabel1.TabStop = true;
		this.linkLabel1.Text = "Поддержать";
		this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(linkLabel1_LinkClicked);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		base.ClientSize = new System.Drawing.Size(838, 441);
		base.Controls.Add(this.linkLabel1);
		base.Controls.Add(this.checkBox2);
		base.Controls.Add(this.label3);
		base.Controls.Add(this.button3);
		base.Controls.Add(this.button2);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.button1);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.Name = "Form1";
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "MakuYan";
		base.Load += new System.EventHandler(Form1_Load);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}

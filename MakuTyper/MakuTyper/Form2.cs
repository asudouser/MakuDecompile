using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using MakuTyper.Properties;

namespace MakuTyper;

public class Form2 : Form
{
	private IContainer components = null;

	private Label label1;

	private PictureBox pictureBox1;

	private Label label2;

	private PictureBox pictureBox2;

	private PictureBox pictureBox4;

	private PictureBox pictureBox5;

	private PictureBox pictureBox6;

	private Button button1;

	public Form2()
	{
		InitializeComponent();
	}

	private void label2_Click(object sender, EventArgs e)
	{
	}

	private void button1_Click(object sender, EventArgs e)
	{
		Process.Start("https://adderly.fun");
	}

	private void pictureBox2_Click(object sender, EventArgs e)
	{
		Process.Start("https://youtube.com/@MakuAdarii");
	}

	private void pictureBox3_Click(object sender, EventArgs e)
	{
		if (Settings.Default.language == 0)
		{
			Process.Start("https://youtube.com/@omoshiroim");
		}
		if (Settings.Default.language == 1)
		{
			Process.Start("https://youtube.com/@omoshiroim");
		}
		if (Settings.Default.language == 2)
		{
			Process.Start("https://youtube.com/@MarkAdderlyLive");
		}
		if (Settings.Default.language == 3)
		{
			Process.Start("https://youtube.com/@MarkAdderlyLive");
		}
	}

	private void pictureBox4_Click(object sender, EventArgs e)
	{
		Process.Start("https://t.me/adderly324");
	}

	private void pictureBox5_Click(object sender, EventArgs e)
	{
		Process.Start("https://new.donatepay.ru/@madderly");
	}

	private void pictureBox6_Click(object sender, EventArgs e)
	{
		Process.Start("https://donatello.to/adarii");
	}

	private void Form2_Load(object sender, EventArgs e)
	{
		if (Settings.Default.language == 0)
		{
			label2.Text = "Марк Аддерли / 2022 - 2024";
			pictureBox2.Left = 48;
			pictureBox4.Left = 118;
			pictureBox5.Left = 188;
			pictureBox6.Left = 258;
			pictureBox2.Visible = true;
			pictureBox4.Visible = true;
			pictureBox5.Visible = true;
			pictureBox6.Visible = true;
			button1.Visible = true;
			button1.Text = "Сайт Adderly.Fun";
			label2.Top = 257;
			pictureBox2.Top = 186;
			pictureBox4.Top = 186;
			pictureBox5.Top = 186;
			pictureBox6.Top = 186;
		}
		if (Settings.Default.language == 1)
		{
			label2.Text = "Марк Аддерлі / 2022 - 2024";
			pictureBox2.Left = 83;
			pictureBox4.Left = 153;
			pictureBox5.Left = 223;
			pictureBox6.Left = 223;
			pictureBox2.Visible = true;
			pictureBox4.Visible = true;
			pictureBox5.Visible = false;
			pictureBox6.Visible = true;
			button1.Visible = true;
			button1.Text = "Сайт Adderly.Fun";
			label2.Top = 257;
			pictureBox2.Top = 186;
			pictureBox4.Top = 186;
			pictureBox5.Top = 186;
			pictureBox6.Top = 186;
		}
		if (Settings.Default.language == 2)
		{
			label2.Text = "Mark Adderly / 2022 - 2024";
			pictureBox2.Left = 118;
			pictureBox4.Left = 153;
			pictureBox5.Left = 222;
			pictureBox6.Left = 188;
			pictureBox2.Visible = true;
			pictureBox4.Visible = false;
			pictureBox5.Visible = false;
			pictureBox6.Visible = true;
			button1.Visible = false;
			label2.Top = 257;
			pictureBox2.Top = 186;
			pictureBox4.Top = 186;
			pictureBox5.Top = 186;
			pictureBox6.Top = 186;
		}
		if (Settings.Default.language == 3)
		{
			label2.Text = "Maku Adarii / 2022 - 2024";
			pictureBox2.Left = 84;
			pictureBox4.Left = 153;
			pictureBox5.Left = 222;
			pictureBox6.Left = 222;
			pictureBox2.Visible = true;
			pictureBox4.Visible = false;
			pictureBox5.Visible = false;
			pictureBox6.Visible = true;
			button1.Visible = false;
			label2.Top = 257;
			pictureBox2.Top = 186;
			pictureBox4.Top = 186;
			pictureBox5.Top = 186;
			pictureBox6.Top = 186;
		}
	}

	private void pictureBox2_MouseHover(object sender, EventArgs e)
	{
		if (Settings.Default.language == 0)
		{
			label2.Text = "YouTube канал";
		}
		if (Settings.Default.language == 1)
		{
			label2.Text = "YouTube канал";
		}
		if (Settings.Default.language == 2)
		{
			label2.Text = "YouTube Channel";
		}
		if (Settings.Default.language == 3)
		{
			label2.Text = "YouTube Channel";
		}
	}

	private void pictureBox3_MouseHover(object sender, EventArgs e)
	{
		if (Settings.Default.language == 0)
		{
			label2.Text = "Второй YouTube канал";
		}
		if (Settings.Default.language == 1)
		{
			label2.Text = "Другий YouTube канал";
		}
		if (Settings.Default.language == 2)
		{
			label2.Text = "Second YTPMV YouTube channel";
		}
		if (Settings.Default.language == 3)
		{
			label2.Text = "Second YTPMV YouTube channel";
		}
	}

	private void pictureBox4_MouseHover(object sender, EventArgs e)
	{
		label2.Text = "Telegram канал";
	}

	private void pictureBox5_MouseHover(object sender, EventArgs e)
	{
		label2.Text = "Поддержать автора в рублях";
	}

	private void pictureBox6_MouseHover(object sender, EventArgs e)
	{
		if (Settings.Default.language == 0)
		{
			label2.Text = "Поддержать в гривнах, евро, долларах";
		}
		if (Settings.Default.language == 1)
		{
			label2.Text = "Підтримати у гривнях, євро, доларах";
		}
		if (Settings.Default.language == 2)
		{
			label2.Text = "Support in dollars, euros, hryvnias";
		}
		if (Settings.Default.language == 3)
		{
			label2.Text = "Support in dollars, hryvnias, euros";
		}
	}

	private void Form2_MouseHover(object sender, EventArgs e)
	{
		if (Settings.Default.language == 0)
		{
			label2.Text = "Марк Аддерли / 2022 - 2024";
		}
		if (Settings.Default.language == 1)
		{
			label2.Text = "Марк Аддерлi / 2022 - 2024";
		}
		if (Settings.Default.language == 2)
		{
			label2.Text = "Mark Adderly / 2022 - 2024";
		}
		if (Settings.Default.language == 3)
		{
			label2.Text = "Maku Adarii / 2022 - 2024";
		}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MakuTyper.Form2));
		this.label1 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.pictureBox6 = new System.Windows.Forms.PictureBox();
		this.pictureBox5 = new System.Windows.Forms.PictureBox();
		this.pictureBox4 = new System.Windows.Forms.PictureBox();
		this.pictureBox2 = new System.Windows.Forms.PictureBox();
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.button1 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.pictureBox6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		base.SuspendLayout();
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Segoe UI", 24f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.label1.Location = new System.Drawing.Point(150, 66);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(176, 45);
		this.label1.TabIndex = 0;
		this.label1.Text = "MakuTyper";
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.label2.Location = new System.Drawing.Point(7, 261);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(228, 25);
		this.label2.TabIndex = 2;
		this.label2.Text = "Mark Adderly 2022 - 2024";
		this.pictureBox6.Image = MakuTyper.Properties.Resources._6do;
		this.pictureBox6.Location = new System.Drawing.Point(258, 192);
		this.pictureBox6.Name = "pictureBox6";
		this.pictureBox6.Size = new System.Drawing.Size(64, 64);
		this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.pictureBox6.TabIndex = 7;
		this.pictureBox6.TabStop = false;
		this.pictureBox6.Click += new System.EventHandler(pictureBox6_Click);
		this.pictureBox6.MouseHover += new System.EventHandler(pictureBox6_MouseHover);
		this.pictureBox5.Image = MakuTyper.Properties.Resources._38559;
		this.pictureBox5.Location = new System.Drawing.Point(188, 192);
		this.pictureBox5.Name = "pictureBox5";
		this.pictureBox5.Size = new System.Drawing.Size(64, 64);
		this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.pictureBox5.TabIndex = 6;
		this.pictureBox5.TabStop = false;
		this.pictureBox5.Click += new System.EventHandler(pictureBox5_Click);
		this.pictureBox5.MouseHover += new System.EventHandler(pictureBox5_MouseHover);
		this.pictureBox4.Image = MakuTyper.Properties.Resources.Telegram_2019_Logo_svg;
		this.pictureBox4.Location = new System.Drawing.Point(118, 192);
		this.pictureBox4.Name = "pictureBox4";
		this.pictureBox4.Size = new System.Drawing.Size(64, 64);
		this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.pictureBox4.TabIndex = 5;
		this.pictureBox4.TabStop = false;
		this.pictureBox4.Click += new System.EventHandler(pictureBox4_Click);
		this.pictureBox4.MouseHover += new System.EventHandler(pictureBox4_MouseHover);
		this.pictureBox2.Image = MakuTyper.Properties.Resources._1384060;
		this.pictureBox2.Location = new System.Drawing.Point(48, 192);
		this.pictureBox2.Name = "pictureBox2";
		this.pictureBox2.Size = new System.Drawing.Size(64, 64);
		this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.pictureBox2.TabIndex = 3;
		this.pictureBox2.TabStop = false;
		this.pictureBox2.Click += new System.EventHandler(pictureBox2_Click);
		this.pictureBox2.MouseHover += new System.EventHandler(pictureBox2_MouseHover);
		this.pictureBox1.Image = MakuTyper.Properties.Resources.TypePRO;
		this.pictureBox1.Location = new System.Drawing.Point(45, 44);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(96, 96);
		this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.pictureBox1.TabIndex = 1;
		this.pictureBox1.TabStop = false;
		this.button1.Location = new System.Drawing.Point(12, 291);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(134, 25);
		this.button1.TabIndex = 9;
		this.button1.Text = "Сайт Adderly.Fun";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new System.EventHandler(button1_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(371, 327);
		base.Controls.Add(this.button1);
		base.Controls.Add(this.pictureBox6);
		base.Controls.Add(this.pictureBox5);
		base.Controls.Add(this.pictureBox4);
		base.Controls.Add(this.pictureBox2);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.pictureBox1);
		base.Controls.Add(this.label1);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "Form2";
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "MakuTyper";
		base.Load += new System.EventHandler(Form2_Load);
		base.MouseHover += new System.EventHandler(Form2_MouseHover);
		((System.ComponentModel.ISupportInitialize)this.pictureBox6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}

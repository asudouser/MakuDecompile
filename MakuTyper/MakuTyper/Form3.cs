using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MakuTyper;

public class Form3 : Form
{
	private IContainer components = null;

	private CheckBox proce;

	private CheckBox hidewordc;

	private CheckBox last;

	private CheckBox autosave;

	private CheckBox border;

	private CheckBox biden;

	private CheckBox autohide;

	private CheckBox hideclose;

	private CheckBox autoselect;

	private CheckBox hideset;

	private CheckBox topmost;

	private Label label19;

	public Form3()
	{
		InitializeComponent();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MakuTyper.Form3));
		this.proce = new System.Windows.Forms.CheckBox();
		this.hidewordc = new System.Windows.Forms.CheckBox();
		this.last = new System.Windows.Forms.CheckBox();
		this.autosave = new System.Windows.Forms.CheckBox();
		this.border = new System.Windows.Forms.CheckBox();
		this.biden = new System.Windows.Forms.CheckBox();
		this.autohide = new System.Windows.Forms.CheckBox();
		this.hideclose = new System.Windows.Forms.CheckBox();
		this.autoselect = new System.Windows.Forms.CheckBox();
		this.hideset = new System.Windows.Forms.CheckBox();
		this.topmost = new System.Windows.Forms.CheckBox();
		this.label19 = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this.proce.AutoSize = true;
		this.proce.Checked = true;
		this.proce.CheckState = System.Windows.Forms.CheckState.Checked;
		this.proce.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.proce.Location = new System.Drawing.Point(17, 269);
		this.proce.Name = "proce";
		this.proce.Size = new System.Drawing.Size(184, 17);
		this.proce.TabIndex = 108;
		this.proce.Tag = "settings";
		this.proce.Text = "Показывать процентаж текста";
		this.proce.UseVisualStyleBackColor = true;
		this.hidewordc.AutoSize = true;
		this.hidewordc.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.hidewordc.Location = new System.Drawing.Point(17, 247);
		this.hidewordc.Name = "hidewordc";
		this.hidewordc.Size = new System.Drawing.Size(134, 17);
		this.hidewordc.TabIndex = 107;
		this.hidewordc.Tag = "settings";
		this.hidewordc.Text = "Скрыть подсчёт слов";
		this.hidewordc.UseVisualStyleBackColor = true;
		this.last.AutoSize = true;
		this.last.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.last.Location = new System.Drawing.Point(17, 224);
		this.last.Name = "last";
		this.last.Size = new System.Drawing.Size(210, 17);
		this.last.TabIndex = 106;
		this.last.Tag = "settings";
		this.last.Text = "Отображать путь последнего файла";
		this.last.UseVisualStyleBackColor = true;
		this.autosave.AutoSize = true;
		this.autosave.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.autosave.Location = new System.Drawing.Point(17, 40);
		this.autosave.Name = "autosave";
		this.autosave.Size = new System.Drawing.Size(112, 17);
		this.autosave.TabIndex = 98;
		this.autosave.Tag = "settings";
		this.autosave.Text = "Авто-сохранение";
		this.autosave.UseVisualStyleBackColor = true;
		this.border.AutoSize = true;
		this.border.Checked = true;
		this.border.CheckState = System.Windows.Forms.CheckState.Checked;
		this.border.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.border.Location = new System.Drawing.Point(17, 63);
		this.border.Name = "border";
		this.border.Size = new System.Drawing.Size(146, 17);
		this.border.TabIndex = 99;
		this.border.Tag = "settings";
		this.border.Text = "Сделать границы строк";
		this.border.UseVisualStyleBackColor = true;
		this.biden.AutoSize = true;
		this.biden.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.biden.Location = new System.Drawing.Point(17, 201);
		this.biden.Name = "biden";
		this.biden.Size = new System.Drawing.Size(165, 17);
		this.biden.TabIndex = 105;
		this.biden.Tag = "settings";
		this.biden.Text = "Запретить редактирование";
		this.biden.UseVisualStyleBackColor = true;
		this.autohide.AutoSize = true;
		this.autohide.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.autohide.Location = new System.Drawing.Point(17, 86);
		this.autohide.Name = "autohide";
		this.autohide.Size = new System.Drawing.Size(208, 17);
		this.autohide.TabIndex = 104;
		this.autohide.Tag = "settings";
		this.autohide.Text = "Скрыть индикатор авто-сохранения";
		this.autohide.UseVisualStyleBackColor = true;
		this.hideclose.AutoSize = true;
		this.hideclose.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.hideclose.Location = new System.Drawing.Point(17, 132);
		this.hideclose.Name = "hideclose";
		this.hideclose.Size = new System.Drawing.Size(186, 17);
		this.hideclose.TabIndex = 103;
		this.hideclose.Tag = "settings";
		this.hideclose.Text = "Убрать диалоги закрытия окна";
		this.hideclose.UseVisualStyleBackColor = true;
		this.autoselect.AutoSize = true;
		this.autoselect.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.autoselect.Location = new System.Drawing.Point(17, 155);
		this.autoselect.Name = "autoselect";
		this.autoselect.Size = new System.Drawing.Size(172, 17);
		this.autoselect.TabIndex = 102;
		this.autoselect.Tag = "settings";
		this.autoselect.Text = "Автоматический выбор слов";
		this.autoselect.UseVisualStyleBackColor = true;
		this.hideset.AutoSize = true;
		this.hideset.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.hideset.Location = new System.Drawing.Point(17, 109);
		this.hideset.Name = "hideset";
		this.hideset.Size = new System.Drawing.Size(152, 17);
		this.hideset.TabIndex = 101;
		this.hideset.Tag = "settings";
		this.hideset.Text = "Скрыть кнопку настроек";
		this.hideset.UseVisualStyleBackColor = true;
		this.topmost.AutoSize = true;
		this.topmost.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.topmost.Location = new System.Drawing.Point(17, 178);
		this.topmost.Name = "topmost";
		this.topmost.Size = new System.Drawing.Size(116, 17);
		this.topmost.TabIndex = 100;
		this.topmost.Tag = "settings";
		this.topmost.Text = "Поверх всех окон";
		this.topmost.UseVisualStyleBackColor = true;
		this.label19.AutoSize = true;
		this.label19.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.label19.Location = new System.Drawing.Point(12, 9);
		this.label19.Name = "label19";
		this.label19.Size = new System.Drawing.Size(199, 25);
		this.label19.TabIndex = 97;
		this.label19.Tag = "settings";
		this.label19.Text = "Поведение блокнота";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		base.ClientSize = new System.Drawing.Size(800, 450);
		base.Controls.Add(this.proce);
		base.Controls.Add(this.hidewordc);
		base.Controls.Add(this.last);
		base.Controls.Add(this.autosave);
		base.Controls.Add(this.border);
		base.Controls.Add(this.biden);
		base.Controls.Add(this.autohide);
		base.Controls.Add(this.hideclose);
		base.Controls.Add(this.autoselect);
		base.Controls.Add(this.hideset);
		base.Controls.Add(this.topmost);
		base.Controls.Add(this.label19);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "Form3";
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "MakuTyper";
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}

using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ASCOM.HUBOI;

public class DebugForm : Form
{
	private IContainer components;

	private Button button1;

	private CheckBox checkBox1;

	private TextBox textBox1;

	public DebugForm()
	{
		InitializeComponent();
	}

	public void AddDBGMsg(string str)
	{
		Invoke((MethodInvoker)(() =>
		{
			TextBox textBox = textBox1;
			textBox.Text = textBox.Text + str + "  /  ";
		}));
	}

	public void AddDbgUpdateMsg(string str)
	{
		Invoke((MethodInvoker)(() =>
		{
			if (checkBox1.Checked)
			{
				TextBox textBox = textBox1;
				textBox.Text = textBox.Text + str + "  /  ";
			}
		}));
	}

	private void button1_Click(object sender, EventArgs e)
	{
		Invoke((MethodInvoker)(() =>
		{
			textBox1.Text = "";
		}));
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
		this.button1 = new System.Windows.Forms.Button();
		this.checkBox1 = new System.Windows.Forms.CheckBox();
		this.textBox1 = new System.Windows.Forms.TextBox();
		base.SuspendLayout();
		this.button1.Location = new System.Drawing.Point(13, 525);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(75, 23);
		this.button1.TabIndex = 1;
		this.button1.Text = "clear";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new System.EventHandler(this.button1_Click);
		this.checkBox1.AutoSize = true;
		this.checkBox1.Location = new System.Drawing.Point(13, 555);
		this.checkBox1.Name = "checkBox1";
		this.checkBox1.Size = new System.Drawing.Size(62, 16);
		this.checkBox1.TabIndex = 2;
		this.checkBox1.Text = "update";
		this.checkBox1.UseVisualStyleBackColor = true;
		this.textBox1.Location = new System.Drawing.Point(12, 12);
		this.textBox1.Multiline = true;
		this.textBox1.Name = "textBox1";
		this.textBox1.Size = new System.Drawing.Size(674, 507);
		this.textBox1.TabIndex = 3;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(698, 583);
		base.Controls.Add(this.textBox1);
		base.Controls.Add(this.checkBox1);
		base.Controls.Add(this.button1);
		base.Name = "DebugForm";
		this.Text = "DebugForm";
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}

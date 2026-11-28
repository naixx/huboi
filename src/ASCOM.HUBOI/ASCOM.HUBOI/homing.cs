using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ASCOM.HUBOI;

public class homing : Form
{
	private IContainer components;

	private Button btn_cancel;

	private Label label1;

	private ProgressBar progressBar1;

	public Timer timer1;

	public homing()
	{
		InitializeComponent();
		timer1.Interval = 1000;
		timer1.Start();
	}

	private void timer1_Tick(object sender, EventArgs e)
	{
		if (progressBar1.Value < 60)
		{
			progressBar1.Value++;
		}
		else
		{
			progressBar1.Value = 0;
		}
	}

	private void btn_cancel_Click(object sender, EventArgs e)
	{
		timer1.Stop();
		DialogResult = DialogResult.Cancel;
		Close();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ASCOM.HUBOI.homing));
		this.btn_cancel = new System.Windows.Forms.Button();
		this.label1 = new System.Windows.Forms.Label();
		this.progressBar1 = new System.Windows.Forms.ProgressBar();
		this.timer1 = new System.Windows.Forms.Timer(this.components);
		base.SuspendLayout();
		this.btn_cancel.Location = new System.Drawing.Point(80, 62);
		this.btn_cancel.Name = "btn_cancel";
		this.btn_cancel.Size = new System.Drawing.Size(75, 23);
		this.btn_cancel.TabIndex = 0;
		this.btn_cancel.Text = "cancel";
		this.btn_cancel.UseVisualStyleBackColor = true;
		this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.Color.Coral;
		this.label1.Location = new System.Drawing.Point(34, 7);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(170, 18);
		this.label1.TabIndex = 1;
		this.label1.Text = "Please wait for homing.";
		this.progressBar1.Location = new System.Drawing.Point(34, 33);
		this.progressBar1.Maximum = 60;
		this.progressBar1.Name = "progressBar1";
		this.progressBar1.Size = new System.Drawing.Size(179, 23);
		this.progressBar1.TabIndex = 2;
		this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		this.BackColor = System.Drawing.Color.Black;
		base.ClientSize = new System.Drawing.Size(250, 91);
		base.ControlBox = false;
		base.Controls.Add(this.progressBar1);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.btn_cancel);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "homing";
		this.Text = "Homing";
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}

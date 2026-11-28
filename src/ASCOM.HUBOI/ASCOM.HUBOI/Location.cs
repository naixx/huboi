using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace ASCOM.HUBOI;

public class Location : Form
{
	private frmMain form1;

	private IFormatProvider providerRB;

	private IContainer components;

	private Label label1;

	private Label label2;

	private Label label6;

	private Label label5;

	private Label label4;

	private TextBox tb_lat_s;

	private TextBox tb_lat_m;

	private TextBox tb_lat_d;

	private Label label3;

	private Label label7;

	private Label label8;

	private TextBox tb_long_s;

	private TextBox tb_long_m;

	private TextBox tb_long_d;

	private Button button1;

	private Button button2;

	private ComboBox cb_lat;

	private ComboBox cb_long;

	public Location(frmMain form)
	{
		form1 = form;
		providerRB = CultureInfo.CreateSpecificCulture("en-US");
		InitializeComponent();
	}

	private void button1_Click(object sender, EventArgs e)
	{
		form1.SiteLatitudeGet();
		tb_lat_d.Text = form1.latstr[0].Substring(1, 2);
		tb_lat_m.Text = form1.latstr[1];
		tb_lat_s.Text = form1.latstr[2].Substring(0, 2);
		if (form1.latstr[0].Contains("-"))
		{
			cb_lat.SelectedIndex = 1;
		}
		else
		{
			cb_lat.SelectedIndex = 0;
		}
		form1.SiteLongitudeGet();
		tb_long_d.Text = form1.longstr[0].Substring(1, 3);
		tb_long_m.Text = form1.longstr[1];
		tb_long_s.Text = form1.longstr[2].Substring(0, 2);
		if (form1.longstr[0].Contains("-"))
		{
			cb_long.SelectedIndex = 0;
		}
		else
		{
			cb_long.SelectedIndex = 1;
		}
	}

	private void button2_Click(object sender, EventArgs e)
	{
		if (tb_lat_d.Text.Length == 0)
		{
			MessageBox.Show("Please input latitude degree. (90 => value >= 0)");
			return;
		}
		if (int.Parse(tb_lat_d.Text) > 90)
		{
			MessageBox.Show("Latitude degree is out of range. (90 => value >= 0)");
			return;
		}
		int num = int.Parse(tb_lat_d.Text);
		tb_lat_d.Text = num.ToString("00");
		if (tb_lat_m.Text.Length == 0)
		{
			MessageBox.Show("Please input latitude minute. (59 => value >= 0)");
			return;
		}
		if (int.Parse(tb_lat_m.Text) > 59)
		{
			MessageBox.Show("Latitude minute is out of range. (59 => value >= 0)");
			return;
		}
		int num2 = int.Parse(tb_lat_m.Text);
		tb_lat_m.Text = num2.ToString("00");
		if (tb_lat_s.Text.Length == 0)
		{
			MessageBox.Show("Please input latitude second. (59 => value >= 0)");
			return;
		}
		if (float.Parse(tb_lat_s.Text, providerRB) > 59f)
		{
			MessageBox.Show("Latitude second is out of range. (59 => value >= 0)");
			return;
		}
		float num3 = float.Parse(tb_lat_s.Text, providerRB);
		tb_lat_s.Text = num3.ToString("00");
		if (cb_lat.SelectedIndex == -1)
		{
			MessageBox.Show("Please select latitude S or N.");
			return;
		}
		string text = ((!cb_lat.SelectedItem.Equals("N")) ? "-" : "+");
		if (tb_long_d.Text.Length == 0)
		{
			MessageBox.Show("Please input longitude degree. (180 => value >= 0)");
			return;
		}
		if (int.Parse(tb_long_d.Text) > 180)
		{
			MessageBox.Show("Longitude degree is out of range. (180 => value >= 0)");
			return;
		}
		int num4 = int.Parse(tb_long_d.Text);
		tb_long_d.Text = num4.ToString("000");
		if (tb_long_m.Text.Length == 0)
		{
			MessageBox.Show("Please input longitude minute. (59 => value >= 0)");
			return;
		}
		if (int.Parse(tb_long_m.Text) > 59)
		{
			MessageBox.Show("Longitude minute is out of range. (59 => value >= 0)");
			return;
		}
		int num5 = int.Parse(tb_long_m.Text);
		tb_long_m.Text = num5.ToString("00");
		if (tb_long_s.Text.Length == 0)
		{
			MessageBox.Show("Please input azimuth second. (59 => value >= 0)");
			return;
		}
		if (float.Parse(tb_long_s.Text, providerRB) > 59f)
		{
			MessageBox.Show("Azimuth second is out of range. (59 => value >= 0)");
			return;
		}
		float num6 = float.Parse(tb_long_s.Text, providerRB);
		tb_long_s.Text = num6.ToString("00");
		if (cb_long.SelectedIndex == -1)
		{
			MessageBox.Show("Please select longitude E or W.");
			return;
		}
		string text2 = ((!cb_long.SelectedItem.Equals("W")) ? "-" : "+");
		string strTemp = ":St" + text + tb_lat_d.Text + "*" + tb_lat_m.Text + "*" + tb_lat_s.Text + "#";
		string strTemp2 = ":Sg" + text2 + tb_long_d.Text + "*" + tb_long_m.Text + "*" + tb_long_s.Text + "#";
		form1.RainbowWrite(strTemp);
		form1.RainbowWrite(strTemp2);
		MessageBox.Show("Location value is sent to the mount.");
	}

	private void tb_lat_d_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back))
		{
			e.Handled = true;
		}
	}

	private void tb_lat_m_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back))
		{
			e.Handled = true;
		}
	}

	private void tb_lat_s_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back))
		{
			e.Handled = true;
		}
	}

	private void tb_long_d_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back))
		{
			e.Handled = true;
		}
	}

	private void tb_long_m_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back))
		{
			e.Handled = true;
		}
	}

	private void tb_long_s_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back))
		{
			e.Handled = true;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ASCOM.HUBOI.Location));
		this.label1 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.label6 = new System.Windows.Forms.Label();
		this.label5 = new System.Windows.Forms.Label();
		this.label4 = new System.Windows.Forms.Label();
		this.tb_lat_s = new System.Windows.Forms.TextBox();
		this.tb_lat_m = new System.Windows.Forms.TextBox();
		this.tb_lat_d = new System.Windows.Forms.TextBox();
		this.label3 = new System.Windows.Forms.Label();
		this.label7 = new System.Windows.Forms.Label();
		this.label8 = new System.Windows.Forms.Label();
		this.tb_long_s = new System.Windows.Forms.TextBox();
		this.tb_long_m = new System.Windows.Forms.TextBox();
		this.tb_long_d = new System.Windows.Forms.TextBox();
		this.button1 = new System.Windows.Forms.Button();
		this.button2 = new System.Windows.Forms.Button();
		this.cb_lat = new System.Windows.Forms.ComboBox();
		this.cb_long = new System.Windows.Forms.ComboBox();
		base.SuspendLayout();
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(12, 19);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(51, 15);
		this.label1.TabIndex = 0;
		this.label1.Text = "Latitude";
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(12, 59);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(62, 15);
		this.label2.TabIndex = 1;
		this.label2.Text = "Longitude";
		this.label6.AutoSize = true;
		this.label6.ForeColor = System.Drawing.Color.Coral;
		this.label6.Location = new System.Drawing.Point(211, 20);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(11, 15);
		this.label6.TabIndex = 19;
		this.label6.Text = "\"";
		this.label5.AutoSize = true;
		this.label5.ForeColor = System.Drawing.Color.Coral;
		this.label5.Location = new System.Drawing.Point(164, 20);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(9, 15);
		this.label5.TabIndex = 18;
		this.label5.Text = "'";
		this.label4.AutoSize = true;
		this.label4.ForeColor = System.Drawing.Color.Coral;
		this.label4.Location = new System.Drawing.Point(117, 20);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(11, 15);
		this.label4.TabIndex = 17;
		this.label4.Text = "\u02da";
		this.tb_lat_s.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tb_lat_s.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tb_lat_s.Location = new System.Drawing.Point(182, 16);
		this.tb_lat_s.MaxLength = 2;
		this.tb_lat_s.Name = "tb_lat_s";
		this.tb_lat_s.Size = new System.Drawing.Size(29, 21);
		this.tb_lat_s.TabIndex = 2;
		this.tb_lat_s.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_lat_s_KeyPress);
		this.tb_lat_m.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tb_lat_m.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tb_lat_m.Location = new System.Drawing.Point(135, 16);
		this.tb_lat_m.MaxLength = 2;
		this.tb_lat_m.Name = "tb_lat_m";
		this.tb_lat_m.Size = new System.Drawing.Size(29, 21);
		this.tb_lat_m.TabIndex = 1;
		this.tb_lat_m.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_lat_m_KeyPress);
		this.tb_lat_d.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tb_lat_d.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tb_lat_d.Location = new System.Drawing.Point(88, 16);
		this.tb_lat_d.MaxLength = 2;
		this.tb_lat_d.Name = "tb_lat_d";
		this.tb_lat_d.Size = new System.Drawing.Size(29, 21);
		this.tb_lat_d.TabIndex = 0;
		this.tb_lat_d.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_lat_d_KeyPress);
		this.label3.AutoSize = true;
		this.label3.ForeColor = System.Drawing.Color.Coral;
		this.label3.Location = new System.Drawing.Point(211, 57);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(11, 15);
		this.label3.TabIndex = 25;
		this.label3.Text = "\"";
		this.label7.AutoSize = true;
		this.label7.ForeColor = System.Drawing.Color.Coral;
		this.label7.Location = new System.Drawing.Point(164, 57);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(9, 15);
		this.label7.TabIndex = 24;
		this.label7.Text = "'";
		this.label8.AutoSize = true;
		this.label8.ForeColor = System.Drawing.Color.Coral;
		this.label8.Location = new System.Drawing.Point(117, 57);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(11, 15);
		this.label8.TabIndex = 23;
		this.label8.Text = "\u02da";
		this.tb_long_s.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tb_long_s.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tb_long_s.Location = new System.Drawing.Point(182, 53);
		this.tb_long_s.MaxLength = 2;
		this.tb_long_s.Name = "tb_long_s";
		this.tb_long_s.Size = new System.Drawing.Size(29, 21);
		this.tb_long_s.TabIndex = 6;
		this.tb_long_s.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_long_s_KeyPress);
		this.tb_long_m.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tb_long_m.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tb_long_m.Location = new System.Drawing.Point(135, 53);
		this.tb_long_m.MaxLength = 2;
		this.tb_long_m.Name = "tb_long_m";
		this.tb_long_m.Size = new System.Drawing.Size(29, 21);
		this.tb_long_m.TabIndex = 5;
		this.tb_long_m.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_long_m_KeyPress);
		this.tb_long_d.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tb_long_d.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tb_long_d.Location = new System.Drawing.Point(88, 53);
		this.tb_long_d.MaxLength = 3;
		this.tb_long_d.Name = "tb_long_d";
		this.tb_long_d.Size = new System.Drawing.Size(29, 21);
		this.tb_long_d.TabIndex = 4;
		this.tb_long_d.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_long_d_KeyPress);
		this.button1.ForeColor = System.Drawing.Color.Black;
		this.button1.Location = new System.Drawing.Point(24, 94);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(110, 23);
		this.button1.TabIndex = 8;
		this.button1.Text = "Get From Mount";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new System.EventHandler(this.button1_Click);
		this.button2.ForeColor = System.Drawing.Color.Black;
		this.button2.Location = new System.Drawing.Point(158, 94);
		this.button2.Name = "button2";
		this.button2.Size = new System.Drawing.Size(110, 23);
		this.button2.TabIndex = 9;
		this.button2.Text = "Send To Mount";
		this.button2.UseVisualStyleBackColor = true;
		this.button2.Click += new System.EventHandler(this.button2_Click);
		this.cb_lat.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.cb_lat.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.cb_lat.FormattingEnabled = true;
		this.cb_lat.Items.AddRange(new object[2] { "N", "S" });
		this.cb_lat.Location = new System.Drawing.Point(229, 14);
		this.cb_lat.Name = "cb_lat";
		this.cb_lat.Size = new System.Drawing.Size(46, 23);
		this.cb_lat.TabIndex = 3;
		this.cb_long.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.cb_long.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.cb_long.FormattingEnabled = true;
		this.cb_long.Items.AddRange(new object[2] { "E", "W" });
		this.cb_long.Location = new System.Drawing.Point(229, 51);
		this.cb_long.Name = "cb_long";
		this.cb_long.Size = new System.Drawing.Size(46, 23);
		this.cb_long.TabIndex = 7;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		this.BackColor = System.Drawing.Color.Black;
		base.ClientSize = new System.Drawing.Size(292, 129);
		base.Controls.Add(this.cb_long);
		base.Controls.Add(this.cb_lat);
		base.Controls.Add(this.button2);
		base.Controls.Add(this.button1);
		base.Controls.Add(this.label3);
		base.Controls.Add(this.label7);
		base.Controls.Add(this.label8);
		base.Controls.Add(this.tb_long_s);
		base.Controls.Add(this.tb_long_m);
		base.Controls.Add(this.tb_long_d);
		base.Controls.Add(this.label6);
		base.Controls.Add(this.label5);
		base.Controls.Add(this.label4);
		base.Controls.Add(this.tb_lat_s);
		base.Controls.Add(this.tb_lat_m);
		base.Controls.Add(this.tb_lat_d);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.label1);
		this.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ForeColor = System.Drawing.Color.Coral;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "Location";
		this.Text = "Location";
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}

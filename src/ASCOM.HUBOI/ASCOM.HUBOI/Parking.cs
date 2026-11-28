using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using ASCOM.HUBOI.Properties;

namespace ASCOM.HUBOI;

public class Parking : Form
{
	private frmMain form1;

	private IFormatProvider providerRB;

	private IContainer components;

	private TextBox tb_name;

	private Label label1;

	private TextBox tb_alt_d;

	private TextBox tb_azi_d;

	private Label label2;

	private Label label3;

	private Button btn_set_cur;

	private Button btn_ok;

	private Button btn_cancel;

	private TextBox tb_alt_m;

	private TextBox tb_alt_s;

	private Label label4;

	private Label label5;

	private Label label6;

	private TextBox tb_azi_m;

	private TextBox tb_azi_s;

	private Label label7;

	private Label label8;

	private Label label9;

	public Parking()
	{
		providerRB = CultureInfo.CreateSpecificCulture("en-US");
		InitializeComponent();
	}

	public Parking(frmMain form)
	{
		form1 = form;
		InitializeComponent();
	}

	private void Parking_Load(object sender, EventArgs e)
	{
		if (form1.lb_parking.SelectedIndex == 0)
		{
			tb_name.Text = Settings.Default.Park1_name;
			tb_alt_d.Text = Settings.Default.Park1_Alt.Substring(1, 2);
			tb_alt_m.Text = Settings.Default.Park1_Alt.Substring(5, 2);
			tb_alt_s.Text = Settings.Default.Park1_Alt.Substring(9, 4);
			tb_azi_d.Text = Settings.Default.Park1_Azi.Substring(0, 3);
			tb_azi_m.Text = Settings.Default.Park1_Azi.Substring(5, 2);
			tb_azi_s.Text = Settings.Default.Park1_Azi.Substring(9, 4);
		}
		else if (form1.lb_parking.SelectedIndex == 1)
		{
			tb_name.Text = Settings.Default.Park2_name;
			tb_alt_d.Text = Settings.Default.Park2_Alt.Substring(1, 2);
			tb_alt_m.Text = Settings.Default.Park2_Alt.Substring(5, 2);
			tb_alt_s.Text = Settings.Default.Park2_Alt.Substring(9, 4);
			tb_azi_d.Text = Settings.Default.Park2_Alt.Substring(0, 3);
			tb_azi_m.Text = Settings.Default.Park2_Azi.Substring(5, 2);
			tb_azi_s.Text = Settings.Default.Park2_Azi.Substring(9, 4);
		}
		else if (form1.lb_parking.SelectedIndex == 2)
		{
			tb_name.Text = Settings.Default.Park3_name;
			tb_alt_d.Text = Settings.Default.Park3_Alt.Substring(1, 2);
			tb_alt_m.Text = Settings.Default.Park3_Alt.Substring(5, 2);
			tb_alt_s.Text = Settings.Default.Park3_Alt.Substring(9, 4);
			tb_azi_d.Text = Settings.Default.Park3_Azi.Substring(0, 3);
			tb_azi_m.Text = Settings.Default.Park3_Azi.Substring(5, 2);
			tb_azi_s.Text = Settings.Default.Park3_Azi.Substring(9, 4);
		}
	}

	private void btn_cancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btn_ok_Click(object sender, EventArgs e)
	{
		if (tb_alt_d.Text.Length == 0)
		{
			MessageBox.Show("Please input alitude degree. (90 => value >= 0)");
			return;
		}
		if (int.Parse(tb_alt_d.Text) > 90)
		{
			MessageBox.Show("Altitude degree is out of range. (90 => value >= 0)");
			return;
		}
		int num = int.Parse(tb_alt_d.Text);
		tb_alt_d.Text = num.ToString("00");
		if (tb_alt_m.Text.Length == 0)
		{
			MessageBox.Show("Please input alitude minute. (59 => value >= 0)");
			return;
		}
		if (int.Parse(tb_alt_m.Text) >= 59)
		{
			MessageBox.Show("Altitude minute is out of range. (59 => value >= 0)");
			return;
		}
		int num2 = int.Parse(tb_alt_m.Text);
		tb_alt_m.Text = num2.ToString("00");
		if (tb_alt_s.Text.Length == 0)
		{
			MessageBox.Show("Please input alitude second. (59.9 => value >= 0.0)");
			return;
		}
		if ((double)float.Parse(tb_alt_s.Text, providerRB) >= 59.9)
		{
			MessageBox.Show("Altitude second is out of range. (59.9 => value >= 0.0)");
			return;
		}
		float num3 = float.Parse(tb_alt_s.Text, providerRB);
		tb_alt_s.Text = num3.ToString("00.0");
		if (tb_azi_d.Text.Length == 0)
		{
			MessageBox.Show("Please input azimuth degree. (360 => value >= 0)");
			return;
		}
		if (int.Parse(tb_azi_d.Text) > 360)
		{
			MessageBox.Show("Azimuth degree is out of range. (360 => value >= 0)");
			return;
		}
		int num4 = int.Parse(tb_azi_d.Text);
		tb_azi_d.Text = num4.ToString("000");
		if (tb_azi_m.Text.Length == 0)
		{
			MessageBox.Show("Please input azimuth minute. (59 => value >= 0)");
			return;
		}
		if (int.Parse(tb_azi_m.Text) >= 59)
		{
			MessageBox.Show("Azimuth minute is out of range. (59 => value >= 0)");
			return;
		}
		int num5 = int.Parse(tb_azi_m.Text);
		tb_azi_m.Text = num5.ToString("00");
		if (tb_azi_s.Text.Length == 0)
		{
			MessageBox.Show("Please input azimuth second. (59.9 => value >= 0.0)");
			return;
		}
		if ((double)float.Parse(tb_azi_s.Text, providerRB) >= 59.9)
		{
			MessageBox.Show("Azimuth second is out of range. (59.9 => value >= 0.0)");
			return;
		}
		float num6 = float.Parse(tb_azi_s.Text, providerRB);
		tb_azi_s.Text = num6.ToString("00.0");
		if (form1.lb_parking.SelectedIndex == 0)
		{
			Settings.Default.Park1_name = tb_name.Text;
			Settings.Default.Park1_Alt = "+" + tb_alt_d.Text + "\u02da " + tb_alt_m.Text + "' " + tb_alt_s.Text + "\"";
			Settings.Default.Park1_Azi = tb_azi_d.Text + "\u02da " + tb_azi_m.Text + "' " + tb_azi_s.Text + "\"";
		}
		else if (form1.lb_parking.SelectedIndex == 1)
		{
			Settings.Default.Park2_name = tb_name.Text;
			Settings.Default.Park2_Alt = "+" + tb_alt_d.Text + "\u02da " + tb_alt_m.Text + "' " + tb_alt_s.Text + "\"";
			Settings.Default.Park2_Azi = tb_azi_d.Text + "\u02da " + tb_azi_m.Text + "' " + tb_azi_s.Text + "\"";
		}
		else if (form1.lb_parking.SelectedIndex == 2)
		{
			Settings.Default.Park3_name = tb_name.Text;
			Settings.Default.Park3_Alt = "+" + tb_alt_d.Text + "\u02da " + tb_alt_m.Text + "' " + tb_alt_s.Text + "\"";
			Settings.Default.Park3_Azi = tb_azi_d.Text + "\u02da " + tb_azi_m.Text + "' " + tb_azi_s.Text + "\"";
		}
		Settings.Default.Save();
		Close();
	}

	private void btn_set_cur_Click(object sender, EventArgs e)
	{
		tb_alt_d.Text = form1.tbALT.Text.Substring(1, 2);
		tb_alt_m.Text = form1.tbALT.Text.Substring(5, 2);
		tb_alt_s.Text = form1.tbALT.Text.Substring(9, 4);
		tb_azi_d.Text = form1.tbAZ.Text.Substring(0, 3);
		tb_azi_m.Text = form1.tbAZ.Text.Substring(5, 2);
		tb_azi_s.Text = form1.tbAZ.Text.Substring(9, 4);
	}

	private void tb_alt_d_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back))
		{
			e.Handled = true;
		}
	}

	private void tb_alt_m_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back))
		{
			e.Handled = true;
		}
	}

	private void tb_alt_s_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back) && e.KeyChar != '.')
		{
			e.Handled = true;
		}
	}

	private void tb_azi_d_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back))
		{
			e.Handled = true;
		}
	}

	private void tb_azi_m_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back))
		{
			e.Handled = true;
		}
	}

	private void tb_azi_s_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back) && e.KeyChar != '.')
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ASCOM.HUBOI.Parking));
		this.tb_name = new System.Windows.Forms.TextBox();
		this.label1 = new System.Windows.Forms.Label();
		this.tb_alt_d = new System.Windows.Forms.TextBox();
		this.tb_azi_d = new System.Windows.Forms.TextBox();
		this.label2 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.btn_set_cur = new System.Windows.Forms.Button();
		this.btn_ok = new System.Windows.Forms.Button();
		this.btn_cancel = new System.Windows.Forms.Button();
		this.tb_alt_m = new System.Windows.Forms.TextBox();
		this.tb_alt_s = new System.Windows.Forms.TextBox();
		this.label4 = new System.Windows.Forms.Label();
		this.label5 = new System.Windows.Forms.Label();
		this.label6 = new System.Windows.Forms.Label();
		this.tb_azi_m = new System.Windows.Forms.TextBox();
		this.tb_azi_s = new System.Windows.Forms.TextBox();
		this.label7 = new System.Windows.Forms.Label();
		this.label8 = new System.Windows.Forms.Label();
		this.label9 = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this.tb_name.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tb_name.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tb_name.Location = new System.Drawing.Point(75, 18);
		this.tb_name.Name = "tb_name";
		this.tb_name.Size = new System.Drawing.Size(136, 21);
		this.tb_name.TabIndex = 0;
		this.label1.AutoSize = true;
		this.label1.ForeColor = System.Drawing.Color.Coral;
		this.label1.Location = new System.Drawing.Point(13, 21);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(39, 12);
		this.label1.TabIndex = 1;
		this.label1.Text = "Name";
		this.tb_alt_d.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tb_alt_d.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tb_alt_d.Location = new System.Drawing.Point(75, 45);
		this.tb_alt_d.MaxLength = 2;
		this.tb_alt_d.Name = "tb_alt_d";
		this.tb_alt_d.Size = new System.Drawing.Size(29, 21);
		this.tb_alt_d.TabIndex = 1;
		this.tb_alt_d.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_alt_d_KeyPress);
		this.tb_azi_d.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tb_azi_d.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tb_azi_d.Location = new System.Drawing.Point(75, 72);
		this.tb_azi_d.MaxLength = 3;
		this.tb_azi_d.Name = "tb_azi_d";
		this.tb_azi_d.Size = new System.Drawing.Size(29, 21);
		this.tb_azi_d.TabIndex = 4;
		this.tb_azi_d.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_azi_d_KeyPress);
		this.label2.AutoSize = true;
		this.label2.ForeColor = System.Drawing.Color.Coral;
		this.label2.Location = new System.Drawing.Point(12, 48);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(49, 12);
		this.label2.TabIndex = 4;
		this.label2.Text = "Alititude";
		this.label3.AutoSize = true;
		this.label3.ForeColor = System.Drawing.Color.Coral;
		this.label3.Location = new System.Drawing.Point(12, 75);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(51, 12);
		this.label3.TabIndex = 5;
		this.label3.Text = "Azimuth";
		this.btn_set_cur.Location = new System.Drawing.Point(244, 16);
		this.btn_set_cur.Name = "btn_set_cur";
		this.btn_set_cur.Size = new System.Drawing.Size(91, 23);
		this.btn_set_cur.TabIndex = 7;
		this.btn_set_cur.Text = "Set Current";
		this.btn_set_cur.UseVisualStyleBackColor = true;
		this.btn_set_cur.Click += new System.EventHandler(this.btn_set_cur_Click);
		this.btn_ok.Location = new System.Drawing.Point(244, 43);
		this.btn_ok.Name = "btn_ok";
		this.btn_ok.Size = new System.Drawing.Size(91, 23);
		this.btn_ok.TabIndex = 8;
		this.btn_ok.Text = "OK";
		this.btn_ok.UseVisualStyleBackColor = true;
		this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
		this.btn_cancel.Location = new System.Drawing.Point(244, 70);
		this.btn_cancel.Name = "btn_cancel";
		this.btn_cancel.Size = new System.Drawing.Size(91, 23);
		this.btn_cancel.TabIndex = 9;
		this.btn_cancel.Text = "Cancel";
		this.btn_cancel.UseVisualStyleBackColor = true;
		this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
		this.tb_alt_m.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tb_alt_m.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tb_alt_m.Location = new System.Drawing.Point(122, 45);
		this.tb_alt_m.MaxLength = 2;
		this.tb_alt_m.Name = "tb_alt_m";
		this.tb_alt_m.Size = new System.Drawing.Size(29, 21);
		this.tb_alt_m.TabIndex = 2;
		this.tb_alt_m.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_alt_m_KeyPress);
		this.tb_alt_s.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tb_alt_s.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tb_alt_s.Location = new System.Drawing.Point(169, 45);
		this.tb_alt_s.MaxLength = 4;
		this.tb_alt_s.Name = "tb_alt_s";
		this.tb_alt_s.Size = new System.Drawing.Size(42, 21);
		this.tb_alt_s.TabIndex = 3;
		this.tb_alt_s.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_alt_s_KeyPress);
		this.label4.AutoSize = true;
		this.label4.ForeColor = System.Drawing.Color.Coral;
		this.label4.Location = new System.Drawing.Point(107, 49);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(9, 12);
		this.label4.TabIndex = 11;
		this.label4.Text = "\u02da";
		this.label5.AutoSize = true;
		this.label5.ForeColor = System.Drawing.Color.Coral;
		this.label5.Location = new System.Drawing.Point(154, 49);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(9, 12);
		this.label5.TabIndex = 12;
		this.label5.Text = "'";
		this.label6.AutoSize = true;
		this.label6.ForeColor = System.Drawing.Color.Coral;
		this.label6.Location = new System.Drawing.Point(215, 49);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(9, 12);
		this.label6.TabIndex = 13;
		this.label6.Text = "\"";
		this.tb_azi_m.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tb_azi_m.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tb_azi_m.Location = new System.Drawing.Point(122, 72);
		this.tb_azi_m.MaxLength = 2;
		this.tb_azi_m.Name = "tb_azi_m";
		this.tb_azi_m.Size = new System.Drawing.Size(29, 21);
		this.tb_azi_m.TabIndex = 5;
		this.tb_azi_m.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_azi_m_KeyPress);
		this.tb_azi_s.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tb_azi_s.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tb_azi_s.Location = new System.Drawing.Point(169, 72);
		this.tb_azi_s.MaxLength = 4;
		this.tb_azi_s.Name = "tb_azi_s";
		this.tb_azi_s.Size = new System.Drawing.Size(42, 21);
		this.tb_azi_s.TabIndex = 6;
		this.tb_azi_s.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_azi_s_KeyPress);
		this.label7.AutoSize = true;
		this.label7.ForeColor = System.Drawing.Color.Coral;
		this.label7.Location = new System.Drawing.Point(215, 76);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(9, 12);
		this.label7.TabIndex = 18;
		this.label7.Text = "\"";
		this.label8.AutoSize = true;
		this.label8.ForeColor = System.Drawing.Color.Coral;
		this.label8.Location = new System.Drawing.Point(154, 76);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(9, 12);
		this.label8.TabIndex = 17;
		this.label8.Text = "'";
		this.label9.AutoSize = true;
		this.label9.ForeColor = System.Drawing.Color.Coral;
		this.label9.Location = new System.Drawing.Point(107, 76);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(9, 12);
		this.label9.TabIndex = 16;
		this.label9.Text = "\u02da";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		this.BackColor = System.Drawing.Color.Black;
		base.ClientSize = new System.Drawing.Size(358, 110);
		base.Controls.Add(this.label7);
		base.Controls.Add(this.label8);
		base.Controls.Add(this.label9);
		base.Controls.Add(this.tb_azi_s);
		base.Controls.Add(this.tb_azi_m);
		base.Controls.Add(this.label6);
		base.Controls.Add(this.label5);
		base.Controls.Add(this.label4);
		base.Controls.Add(this.tb_alt_s);
		base.Controls.Add(this.tb_alt_m);
		base.Controls.Add(this.btn_cancel);
		base.Controls.Add(this.btn_ok);
		base.Controls.Add(this.btn_set_cur);
		base.Controls.Add(this.label3);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.tb_azi_d);
		base.Controls.Add(this.tb_alt_d);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.tb_name);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "Parking";
		this.Text = "Edit parking position";
		base.Load += new System.EventHandler(this.Parking_Load);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}

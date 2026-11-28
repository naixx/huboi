using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO.Ports;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ASCOM.HUBOI.Properties;

namespace ASCOM.HUBOI;

[ComVisible(false)]
public class SetupDialogForm : Form
{
	private IContainer components = null;

	private Button cmdOK;

	private Button cmdCancel;

	private PictureBox picASCOM;

	private CheckBox chkTrace;

	private ComboBox comboBoxComPort;

	private Label label2;

	private ComboBox cb_mount;

	private Label label1;

	private RadioButton rb_USB;

	private RadioButton rb_Wifi;

	private Label label3;

	private ComboBox cb_parking;

	private Label label4;

	private TextBox tb_SiteElevation;

	private Label label5;

	public SetupDialogForm()
	{
		InitializeComponent();
		InitUI();
	}

	private void cmdOK_Click(object sender, EventArgs e)
	{
		SharedResources.SetTrace(chkTrace.Checked);
		if (rb_USB.Checked)
		{
			SharedResources.SetWifi(0);
			Telescope.comPort = (string)comboBoxComPort.SelectedItem;
			SharedResources.SetComPort(Telescope.comPort);
		}
		else
		{
			SharedResources.SetWifi(1);
			Telescope.comPort = "Wifi";
			SharedResources.SetComPort("WiFi");
		}
		SharedResources.SetMountType(cb_mount.Text);
		SharedResources.SetDefaultParking(cb_parking.SelectedIndex);
		SharedResources.SetSiteElevation(double.Parse(tb_SiteElevation.Text));
	}

	private void cmdCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void BrowseToAscom(object sender, EventArgs e)
	{
		try
		{
			Process.Start("http://ascom-standards.org/");
		}
		catch (Win32Exception ex)
		{
			if (ex.ErrorCode == -2147467259)
			{
				MessageBox.Show(ex.Message);
			}
		}
		catch (Exception ex2)
		{
			MessageBox.Show(ex2.Message);
		}
	}

	private void InitUI()
	{
		chkTrace.Checked = SharedResources.GetTrace();
		comboBoxComPort.Items.Clear();
		ComboBox.ObjectCollection items = comboBoxComPort.Items;
		object[] portNames = SerialPort.GetPortNames();
		items.AddRange(portNames);
		if (comboBoxComPort.Items.Contains(Telescope.comPort))
		{
			comboBoxComPort.SelectedItem = Telescope.comPort;
		}
		cb_mount.Items.Add("RST-135");
		cb_mount.Items.Add("RST-135E");
		cb_mount.Items.Add("RST-150H");
		cb_mount.Items.Add("RST-300");
		cb_mount.Items.Add("RST-400");
		cb_mount.Items.Add("MC700GEII");
		cb_mount.Items.Add("RST-1500");
		cb_mount.Items.Add("RST-2000F");
		cb_mount.Items.Add("MC200GE");
		cb_mount.Items.Add("MC300GE");
		cb_mount.Items.Add("MC500GE");
		cb_mount.Items.Add("MC700GE");
		cb_mount.Items.Add("MC1300GE");
		int num = cb_mount.FindString(SharedResources.GetMountType());
		if (num > 0)
		{
			cb_mount.SelectedIndex = num;
		}
		else
		{
			cb_mount.SelectedIndex = 0;
		}
		if (SharedResources.GetWiFi() == 0)
		{
			rb_USB.Checked = true;
			comboBoxComPort.Enabled = true;
		}
		else
		{
			rb_Wifi.Checked = true;
			comboBoxComPort.Enabled = false;
		}
		cb_parking.SelectedIndex = SharedResources.GetDefaultParking();
		tb_SiteElevation.Text = SharedResources.GetSiteElevation().ToString();
		WindowState = FormWindowState.Normal;
		BringToFront();
		Focus();
	}

	private void rb_USB_CheckedChanged(object sender, EventArgs e)
	{
		if (rb_USB.Checked)
		{
			comboBoxComPort.Enabled = true;
		}
		else
		{
			comboBoxComPort.Enabled = false;
		}
	}

	private void SetupDialogForm_Load(object sender, EventArgs e)
	{
		TopMost = true;
		Activate();
		Focus();
	}

	private void tb_SiteElevation_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back) && e.KeyChar != '.')
		{
			e.Handled = true;
		}
	}

	private void SetupDialogForm_Shown(object sender, EventArgs e)
	{
		TopMost = true;
		Activate();
		Focus();
	}

	private void SetupDialogForm_Activated(object sender, EventArgs e)
	{
		TopMost = true;
		TopMost = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ASCOM.HUBOI.SetupDialogForm));
		this.cmdOK = new System.Windows.Forms.Button();
		this.cmdCancel = new System.Windows.Forms.Button();
		this.picASCOM = new System.Windows.Forms.PictureBox();
		this.chkTrace = new System.Windows.Forms.CheckBox();
		this.comboBoxComPort = new System.Windows.Forms.ComboBox();
		this.label2 = new System.Windows.Forms.Label();
		this.cb_mount = new System.Windows.Forms.ComboBox();
		this.label1 = new System.Windows.Forms.Label();
		this.rb_USB = new System.Windows.Forms.RadioButton();
		this.rb_Wifi = new System.Windows.Forms.RadioButton();
		this.label3 = new System.Windows.Forms.Label();
		this.cb_parking = new System.Windows.Forms.ComboBox();
		this.label4 = new System.Windows.Forms.Label();
		this.tb_SiteElevation = new System.Windows.Forms.TextBox();
		this.label5 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.picASCOM).BeginInit();
		base.SuspendLayout();
		this.cmdOK.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.cmdOK.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdOK.ForeColor = System.Drawing.Color.Black;
		this.cmdOK.Location = new System.Drawing.Point(112, 162);
		this.cmdOK.Name = "cmdOK";
		this.cmdOK.Size = new System.Drawing.Size(69, 22);
		this.cmdOK.TabIndex = 0;
		this.cmdOK.Text = "OK";
		this.cmdOK.UseVisualStyleBackColor = true;
		this.cmdOK.Click += new System.EventHandler(this.cmdOK_Click);
		this.cmdCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdCancel.ForeColor = System.Drawing.Color.Black;
		this.cmdCancel.Location = new System.Drawing.Point(187, 162);
		this.cmdCancel.Name = "cmdCancel";
		this.cmdCancel.Size = new System.Drawing.Size(69, 23);
		this.cmdCancel.TabIndex = 1;
		this.cmdCancel.Text = "Cancel";
		this.cmdCancel.UseVisualStyleBackColor = true;
		this.cmdCancel.Click += new System.EventHandler(this.cmdCancel_Click);
		this.picASCOM.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.picASCOM.Cursor = System.Windows.Forms.Cursors.Hand;
		this.picASCOM.Image = ASCOM.HUBOI.Properties.Resources.ASCOM;
		this.picASCOM.Location = new System.Drawing.Point(208, 45);
		this.picASCOM.Name = "picASCOM";
		this.picASCOM.Size = new System.Drawing.Size(48, 56);
		this.picASCOM.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.picASCOM.TabIndex = 3;
		this.picASCOM.TabStop = false;
		this.picASCOM.Click += new System.EventHandler(this.BrowseToAscom);
		this.picASCOM.DoubleClick += new System.EventHandler(this.BrowseToAscom);
		this.chkTrace.AutoSize = true;
		this.chkTrace.BackColor = System.Drawing.Color.Transparent;
		this.chkTrace.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.chkTrace.Font = new System.Drawing.Font("굴림", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 129);
		this.chkTrace.ForeColor = System.Drawing.Color.Coral;
		this.chkTrace.Location = new System.Drawing.Point(14, 162);
		this.chkTrace.Name = "chkTrace";
		this.chkTrace.Size = new System.Drawing.Size(73, 16);
		this.chkTrace.TabIndex = 6;
		this.chkTrace.Text = "Trace on";
		this.chkTrace.UseVisualStyleBackColor = false;
		this.comboBoxComPort.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.comboBoxComPort.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.comboBoxComPort.FormattingEnabled = true;
		this.comboBoxComPort.Location = new System.Drawing.Point(87, 42);
		this.comboBoxComPort.Name = "comboBoxComPort";
		this.comboBoxComPort.Size = new System.Drawing.Size(104, 20);
		this.comboBoxComPort.TabIndex = 7;
		this.label2.AutoSize = true;
		this.label2.ForeColor = System.Drawing.Color.Coral;
		this.label2.Location = new System.Drawing.Point(12, 45);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(69, 12);
		this.label2.TabIndex = 5;
		this.label2.Text = "Comm Port";
		this.cb_mount.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.cb_mount.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.cb_mount.FormattingEnabled = true;
		this.cb_mount.Location = new System.Drawing.Point(87, 72);
		this.cb_mount.Name = "cb_mount";
		this.cb_mount.Size = new System.Drawing.Size(104, 20);
		this.cb_mount.TabIndex = 10;
		this.label1.AutoSize = true;
		this.label1.ForeColor = System.Drawing.Color.Coral;
		this.label1.Location = new System.Drawing.Point(12, 76);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(40, 12);
		this.label1.TabIndex = 9;
		this.label1.Text = "Mount";
		this.rb_USB.AutoSize = true;
		this.rb_USB.ForeColor = System.Drawing.Color.FromArgb(237, 116, 11);
		this.rb_USB.Location = new System.Drawing.Point(21, 13);
		this.rb_USB.Name = "rb_USB";
		this.rb_USB.Size = new System.Drawing.Size(89, 16);
		this.rb_USB.TabIndex = 11;
		this.rb_USB.TabStop = true;
		this.rb_USB.Text = "USB(Serial)";
		this.rb_USB.UseVisualStyleBackColor = true;
		this.rb_USB.CheckedChanged += new System.EventHandler(this.rb_USB_CheckedChanged);
		this.rb_Wifi.AutoSize = true;
		this.rb_Wifi.ForeColor = System.Drawing.Color.Coral;
		this.rb_Wifi.Location = new System.Drawing.Point(142, 13);
		this.rb_Wifi.Name = "rb_Wifi";
		this.rb_Wifi.Size = new System.Drawing.Size(46, 16);
		this.rb_Wifi.TabIndex = 12;
		this.rb_Wifi.TabStop = true;
		this.rb_Wifi.Text = "WiFi";
		this.rb_Wifi.UseVisualStyleBackColor = true;
		this.label3.AutoSize = true;
		this.label3.ForeColor = System.Drawing.Color.Coral;
		this.label3.Location = new System.Drawing.Point(12, 105);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(89, 12);
		this.label3.TabIndex = 13;
		this.label3.Text = "Default Parking";
		this.cb_parking.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.cb_parking.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.cb_parking.FormattingEnabled = true;
		this.cb_parking.Items.AddRange(new object[3] { "1", "2", "3" });
		this.cb_parking.Location = new System.Drawing.Point(112, 102);
		this.cb_parking.Name = "cb_parking";
		this.cb_parking.Size = new System.Drawing.Size(79, 20);
		this.cb_parking.TabIndex = 14;
		this.label4.AutoSize = true;
		this.label4.ForeColor = System.Drawing.Color.Coral;
		this.label4.Location = new System.Drawing.Point(12, 136);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(81, 12);
		this.label4.TabIndex = 15;
		this.label4.Text = "Site Elevation";
		this.tb_SiteElevation.BackColor = System.Drawing.Color.FromArgb(123, 0, 11);
		this.tb_SiteElevation.ForeColor = System.Drawing.Color.FromArgb(237, 0, 11);
		this.tb_SiteElevation.Location = new System.Drawing.Point(99, 133);
		this.tb_SiteElevation.Name = "tb_SiteElevation";
		this.tb_SiteElevation.Size = new System.Drawing.Size(92, 21);
		this.tb_SiteElevation.TabIndex = 16;
		this.tb_SiteElevation.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_SiteElevation_KeyPress);
		this.label5.AutoSize = true;
		this.label5.ForeColor = System.Drawing.Color.Coral;
		this.label5.Location = new System.Drawing.Point(197, 136);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(37, 12);
		this.label5.TabIndex = 17;
		this.label5.Text = "meter";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		this.BackColor = System.Drawing.Color.Black;
		base.ClientSize = new System.Drawing.Size(268, 196);
		base.Controls.Add(this.label5);
		base.Controls.Add(this.tb_SiteElevation);
		base.Controls.Add(this.label4);
		base.Controls.Add(this.cb_parking);
		base.Controls.Add(this.label3);
		base.Controls.Add(this.rb_Wifi);
		base.Controls.Add(this.rb_USB);
		base.Controls.Add(this.cb_mount);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.comboBoxComPort);
		base.Controls.Add(this.chkTrace);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.picASCOM);
		base.Controls.Add(this.cmdCancel);
		base.Controls.Add(this.cmdOK);
		this.ForeColor = System.Drawing.Color.Coral;
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "SetupDialogForm";
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Hubo-i Setup";
		base.TopMost = true;
		base.Activated += new System.EventHandler(this.SetupDialogForm_Activated);
		base.Load += new System.EventHandler(this.SetupDialogForm_Load);
		base.Shown += new System.EventHandler(this.SetupDialogForm_Shown);
		((System.ComponentModel.ISupportInitialize)this.picASCOM).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}

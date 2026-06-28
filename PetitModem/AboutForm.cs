using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using PetitModem.My.Resources;

namespace PetitModem;

[DesignerGenerated]
public class AboutForm : Form
{
	private IContainer components;

	[AccessedThroughProperty("lblSoftwareName")]
	private Label _lblSoftwareName;

	[AccessedThroughProperty("lblCopy")]
	private Label _lblCopy;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("SupportLinkLabel")]
	private LinkLabel _SupportLinkLabel;

	internal virtual Label lblSoftwareName
	{
		get
		{
			return _lblSoftwareName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_lblSoftwareName = value;
		}
	}

	internal virtual Label lblCopy
	{
		get
		{
			return _lblCopy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_lblCopy = value;
		}
	}

	internal virtual PictureBox PictureBox1
	{
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = PictureBox1_Click;
			if (_PictureBox1 != null)
			{
				_PictureBox1.Click -= value2;
			}
			_PictureBox1 = value;
			if (_PictureBox1 != null)
			{
				_PictureBox1.Click += value2;
			}
		}
	}

	internal virtual LinkLabel SupportLinkLabel
	{
		get
		{
			return _SupportLinkLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = SupportLinkLabel_Click;
			if (_SupportLinkLabel != null)
			{
				_SupportLinkLabel.Click -= value2;
			}
			_SupportLinkLabel = value;
			if (_SupportLinkLabel != null)
			{
				_SupportLinkLabel.Click += value2;
			}
		}
	}

	public AboutForm()
	{
		base.Load += AboutForm_Load;
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.lblSoftwareName = new System.Windows.Forms.Label();
		this.lblCopy = new System.Windows.Forms.Label();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.SupportLinkLabel = new System.Windows.Forms.LinkLabel();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		this.SuspendLayout();
		this.lblSoftwareName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblSoftwareName.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.lblSoftwareName;
		System.Drawing.Point location = new System.Drawing.Point(8, 12);
		label.Location = location;
		this.lblSoftwareName.Name = "lblSoftwareName";
		System.Windows.Forms.Label label2 = this.lblSoftwareName;
		System.Drawing.Size size = new System.Drawing.Size(238, 16);
		label2.Size = size;
		this.lblSoftwareName.TabIndex = 0;
		this.lblSoftwareName.Text = "Software Name";
		this.lblCopy.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblCopy.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label3 = this.lblCopy;
		location = new System.Drawing.Point(8, 36);
		label3.Location = location;
		this.lblCopy.Name = "lblCopy";
		System.Windows.Forms.Label label4 = this.lblCopy;
		size = new System.Drawing.Size(238, 16);
		label4.Size = size;
		this.lblCopy.TabIndex = 1;
		this.lblCopy.Text = "Copyright";
		this.PictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
		this.PictureBox1.Image = PetitModem.My.Resources.Resources.logo_w;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(248, 0);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		size = new System.Drawing.Size(100, 82);
		pictureBox2.Size = size;
		this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.PictureBox1.TabIndex = 5;
		this.PictureBox1.TabStop = false;
		System.Windows.Forms.LinkLabel supportLinkLabel = this.SupportLinkLabel;
		location = new System.Drawing.Point(8, 60);
		supportLinkLabel.Location = location;
		this.SupportLinkLabel.Name = "SupportLinkLabel";
		System.Windows.Forms.LinkLabel supportLinkLabel2 = this.SupportLinkLabel;
		size = new System.Drawing.Size(216, 16);
		supportLinkLabel2.Size = size;
		this.SupportLinkLabel.TabIndex = 2;
		this.SupportLinkLabel.TabStop = true;
		this.SupportLinkLabel.Text = "Support URI";
		size = new System.Drawing.Size(5, 12);
		this.AutoScaleBaseSize = size;
		this.BackColor = System.Drawing.Color.White;
		size = new System.Drawing.Size(354, 82);
		this.ClientSize = size;
		this.Controls.Add(this.SupportLinkLabel);
		this.Controls.Add(this.PictureBox1);
		this.Controls.Add(this.lblCopy);
		this.Controls.Add(this.lblSoftwareName);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "AboutForm";
		this.ShowIcon = false;
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "About";
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void AboutForm_Load(object sender, EventArgs e)
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string text = executingAssembly.GetName().Version.ToString(3);
		string product = ((AssemblyProductAttribute)executingAssembly.GetCustomAttributes(typeof(AssemblyProductAttribute), inherit: false)[0]).Product;
		string copyright = ((AssemblyCopyrightAttribute)executingAssembly.GetCustomAttributes(typeof(AssemblyCopyrightAttribute), inherit: false)[0]).Copyright;
		string description = ((AssemblyDescriptionAttribute)executingAssembly.GetCustomAttributes(typeof(AssemblyDescriptionAttribute), inherit: false)[0]).Description;
		lblSoftwareName.Text = product + " " + text;
		lblCopy.Text = copyright;
		SupportLinkLabel.Text = "http://rei.to/";
		PictureBox pictureBox = PictureBox1;
		Point location = checked(new Point(ClientRectangle.Width - PictureBox1.Width, ClientRectangle.Height - PictureBox1.Height));
		pictureBox.Location = location;
	}

	private void SupportLinkLabel_Click(object sender, EventArgs e)
	{
		SupportLinkLabel.LinkVisited = true;
		try
		{
			Process.Start(SupportLinkLabel.Text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void PictureBox1_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start(SupportLinkLabel.Text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}

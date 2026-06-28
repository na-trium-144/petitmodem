using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using PetitModem.My.Resources;

namespace PetitModem;

[DesignerGenerated]
public class ConvertScreenshot : Form
{
	private class ScreenshotProps
	{
		public int code;

		public uint filesize;

		public uint fileCRC;

		public string filename;

		public byte totalimages;

		public byte imagecount;

		public byte xorpattern;

		public ushort streamsize;

		public byte[] stream;

		public string id => filename + " " + filesize + "  " + fileCRC;
	}

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("ButtonSetDirectory")]
	private Button _ButtonSetDirectory;

	[AccessedThroughProperty("FolderBrowserDialog1")]
	private FolderBrowserDialog _FolderBrowserDialog1;

	[AccessedThroughProperty("ButtonConvert")]
	private Button _ButtonConvert;

	[AccessedThroughProperty("ButtonOpenFile")]
	private Button _ButtonOpenFile;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("ListView1")]
	private ListView _ListView1;

	[AccessedThroughProperty("ColumnHeader1")]
	private ColumnHeader _ColumnHeader1;

	[AccessedThroughProperty("ColumnHeader2")]
	private ColumnHeader _ColumnHeader2;

	[AccessedThroughProperty("ColumnHeader3")]
	private ColumnHeader _ColumnHeader3;

	[AccessedThroughProperty("ColumnHeader4")]
	private ColumnHeader _ColumnHeader4;

	private int[] sampletable;

	private double[] sampleYCbCr;

	public ushort[] crctable;

	private List<List<ScreenshotProps>> fileinformation;

	internal virtual Label Label1
	{
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual TextBox TextBox1
	{
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_TextBox1 = value;
		}
	}

	internal virtual Label Label2
	{
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual Button ButtonSetDirectory
	{
		get
		{
			return _ButtonSetDirectory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_ButtonSetDirectory != null)
			{
				_ButtonSetDirectory.Click -= value2;
			}
			_ButtonSetDirectory = value;
			if (_ButtonSetDirectory != null)
			{
				_ButtonSetDirectory.Click += value2;
			}
		}
	}

	internal virtual FolderBrowserDialog FolderBrowserDialog1
	{
		get
		{
			return _FolderBrowserDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_FolderBrowserDialog1 = value;
		}
	}

	internal virtual Button ButtonConvert
	{
		get
		{
			return _ButtonConvert;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_ButtonConvert != null)
			{
				_ButtonConvert.Click -= value2;
			}
			_ButtonConvert = value;
			if (_ButtonConvert != null)
			{
				_ButtonConvert.Click += value2;
			}
		}
	}

	internal virtual Button ButtonOpenFile
	{
		get
		{
			return _ButtonOpenFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = Button3_Click;
			if (_ButtonOpenFile != null)
			{
				_ButtonOpenFile.Click -= value2;
			}
			_ButtonOpenFile = value;
			if (_ButtonOpenFile != null)
			{
				_ButtonOpenFile.Click += value2;
			}
		}
	}

	internal virtual OpenFileDialog OpenFileDialog1
	{
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_OpenFileDialog1 = value;
		}
	}

	internal virtual ListView ListView1
	{
		get
		{
			return _ListView1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_ListView1 = value;
		}
	}

	internal virtual ColumnHeader ColumnHeader1
	{
		get
		{
			return _ColumnHeader1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_ColumnHeader1 = value;
		}
	}

	internal virtual ColumnHeader ColumnHeader2
	{
		get
		{
			return _ColumnHeader2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_ColumnHeader2 = value;
		}
	}

	internal virtual ColumnHeader ColumnHeader3
	{
		get
		{
			return _ColumnHeader3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_ColumnHeader3 = value;
		}
	}

	internal virtual ColumnHeader ColumnHeader4
	{
		get
		{
			return _ColumnHeader4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_ColumnHeader4 = value;
		}
	}

	public ConvertScreenshot()
	{
		base.DragEnter += ConvertScreenshot_DragEnter;
		base.DragDrop += ConvertScreenshot_DragDrop;
		base.Load += ConvertScreenshot_Load;
		sampletable = new int[192]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 0, 82,
			82, 82, 0, 0, 0, 173, 173, 173, 0, 0,
			0, 255, 255, 255, 82, 82, 82, 0, 0, 0,
			82, 82, 82, 82, 82, 82, 82, 82, 82, 173,
			173, 173, 82, 82, 82, 255, 255, 255, 173, 173,
			173, 0, 0, 0, 173, 173, 173, 82, 82, 82,
			173, 173, 173, 173, 173, 173, 173, 173, 173, 255,
			255, 255, 255, 255, 255, 0, 0, 0, 255, 255,
			255, 82, 82, 82, 255, 255, 255, 173, 173, 173,
			255, 255, 255, 255, 255, 255, 74, 0, 173, 74,
			0, 173, 74, 0, 173, 165, 82, 255, 165, 82,
			255, 74, 0, 173, 165, 82, 255, 165, 82, 255,
			90, 173, 0, 90, 173, 0, 90, 173, 0, 181,
			255, 82, 181, 255, 82, 90, 173, 0, 181, 255,
			82, 181, 255, 82, 140, 0, 0, 140, 0, 0,
			140, 0, 0, 230, 82, 82, 230, 82, 82, 140,
			0, 0, 230, 82, 82, 230, 82, 82, 25, 173,
			173, 25, 173, 173, 25, 173, 173, 115, 255, 255,
			115, 255, 255, 25, 173, 173, 115, 255, 255, 115,
			255, 255
		};
		fileinformation = new List<List<ScreenshotProps>>();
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
		this.Label1 = new System.Windows.Forms.Label();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.ButtonSetDirectory = new System.Windows.Forms.Button();
		this.FolderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
		this.ButtonConvert = new System.Windows.Forms.Button();
		this.ButtonOpenFile = new System.Windows.Forms.Button();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.ListView1 = new System.Windows.Forms.ListView();
		this.ColumnHeader1 = new System.Windows.Forms.ColumnHeader();
		this.ColumnHeader2 = new System.Windows.Forms.ColumnHeader();
		this.ColumnHeader3 = new System.Windows.Forms.ColumnHeader();
		this.ColumnHeader4 = new System.Windows.Forms.ColumnHeader();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(8, 16);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(151, 12);
		label2.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "Drop/Open Screenshot Files";
		this.TextBox1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.TextBox textBox = this.TextBox1;
		location = new System.Drawing.Point(104, 184);
		textBox.Location = location;
		this.TextBox1.Name = "TextBox1";
		System.Windows.Forms.TextBox textBox2 = this.TextBox1;
		size = new System.Drawing.Size(112, 19);
		textBox2.Size = size;
		this.TextBox1.TabIndex = 2;
		this.Label2.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(8, 184);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(90, 12);
		label4.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "Output Directory";
		this.ButtonSetDirectory.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button buttonSetDirectory = this.ButtonSetDirectory;
		location = new System.Drawing.Point(224, 184);
		buttonSetDirectory.Location = location;
		this.ButtonSetDirectory.Name = "ButtonSetDirectory";
		System.Windows.Forms.Button buttonSetDirectory2 = this.ButtonSetDirectory;
		size = new System.Drawing.Size(48, 24);
		buttonSetDirectory2.Size = size;
		this.ButtonSetDirectory.TabIndex = 3;
		this.ButtonSetDirectory.Text = "...";
		this.ButtonSetDirectory.UseVisualStyleBackColor = true;
		this.ButtonConvert.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button buttonConvert = this.ButtonConvert;
		location = new System.Drawing.Point(200, 216);
		buttonConvert.Location = location;
		this.ButtonConvert.Name = "ButtonConvert";
		System.Windows.Forms.Button buttonConvert2 = this.ButtonConvert;
		size = new System.Drawing.Size(75, 23);
		buttonConvert2.Size = size;
		this.ButtonConvert.TabIndex = 4;
		this.ButtonConvert.Text = "Convert";
		this.ButtonConvert.UseVisualStyleBackColor = true;
		this.ButtonOpenFile.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button buttonOpenFile = this.ButtonOpenFile;
		location = new System.Drawing.Point(200, 8);
		buttonOpenFile.Location = location;
		this.ButtonOpenFile.Name = "ButtonOpenFile";
		System.Windows.Forms.Button buttonOpenFile2 = this.ButtonOpenFile;
		size = new System.Drawing.Size(75, 23);
		buttonOpenFile2.Size = size;
		this.ButtonOpenFile.TabIndex = 5;
		this.ButtonOpenFile.Text = "Open";
		this.ButtonOpenFile.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.ListView1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.ListView1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.ListView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[4] { this.ColumnHeader1, this.ColumnHeader2, this.ColumnHeader3, this.ColumnHeader4 });
		this.ListView1.FullRowSelect = true;
		this.ListView1.GridLines = true;
		this.ListView1.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
		System.Windows.Forms.ListView listView = this.ListView1;
		location = new System.Drawing.Point(8, 32);
		listView.Location = location;
		this.ListView1.Name = "ListView1";
		System.Windows.Forms.ListView listView2 = this.ListView1;
		size = new System.Drawing.Size(264, 144);
		listView2.Size = size;
		this.ListView1.TabIndex = 6;
		this.ListView1.UseCompatibleStateImageBehavior = false;
		this.ListView1.View = System.Windows.Forms.View.Details;
		this.ColumnHeader1.Text = "FileName";
		this.ColumnHeader2.Text = "Size";
		this.ColumnHeader3.Text = "CRC";
		this.ColumnHeader4.Text = "Images";
		this.AllowDrop = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 12f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(281, 249);
		this.ClientSize = size;
		this.Controls.Add(this.ListView1);
		this.Controls.Add(this.ButtonOpenFile);
		this.Controls.Add(this.ButtonConvert);
		this.Controls.Add(this.ButtonSetDirectory);
		this.Controls.Add(this.TextBox1);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.Name = "ConvertScreenshot";
		this.Text = "Convert SmileBasic Screenshot";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void ConvertScreenshot_Load(object sender, EventArgs e)
	{
		Icon = Resources.petitmodem;
		TextBox1.Text = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
		checked
		{
			sampleYCbCr = new double[sampletable.Length - 1 + 1];
			int num = sampletable.Length - 1;
			for (int i = 0; i <= num; i += 6)
			{
				Color c = Color.FromArgb(sampletable[i + 0], sampletable[i + 1], sampletable[i + 2]);
				Color c2 = Color.FromArgb(sampletable[i + 3], sampletable[i + 4], sampletable[i + 5]);
				sampleYCbCr[i + 0] = ColortoYi(c);
				sampleYCbCr[i + 1] = ColortoCb(c);
				sampleYCbCr[i + 2] = ColortoCr(c);
				sampleYCbCr[i + 3] = ColortoYi(c2);
				sampleYCbCr[i + 4] = ColortoCb(c2);
				sampleYCbCr[i + 5] = ColortoCr(c2);
			}
			CalcCRCTable();
		}
	}

	private void CalcCRCTable()
	{
		crctable = new ushort[256];
		ushort num = 0;
		do
		{
			ushort num2 = num;
			int num3 = 0;
			do
			{
				num2 = (ushort)(((num2 & 1) <= 0) ? ((ushort)((uint)num2 >> 1)) : (0xC7ED ^ (ushort)(num2 >>> 1)));
				num3 = checked(num3 + 1);
			}
			while (num3 <= 7);
			crctable[num] = num2;
			checked
			{
				num = (ushort)unchecked((uint)(num + 1));
			}
		}
		while ((uint)num <= 255u);
	}

	private static double ColortoYi(Color c)
	{
		return 0.299 * (double)(int)c.R + 0.587 * (double)(int)c.G + 0.114 * (double)(int)c.B;
	}

	private static double ColortoCb(Color c)
	{
		return 128.0 - 0.168735892 * (double)(int)c.R - 0.331264108 * (double)(int)c.G + 0.5 * (double)(int)c.B;
	}

	private static double ColortoCr(Color c)
	{
		return 128.0 + 0.5 * (double)(int)c.R - 0.418687589 * (double)(int)c.G - 0.081312411 * (double)(int)c.B;
	}

	private static Color YCbCrtoColor(double Y, double Cb, double Cr)
	{
		Cb -= 128.0;
		Cr -= 128.0;
		checked
		{
			int red = (int)Math.Round(Math.Min(Math.Max(Math.Floor(Y + 1.402 * Cr + 0.5), 0.0), 255.0));
			int green = (int)Math.Round(Math.Min(Math.Max(Math.Floor(Y - 0.344136286 * Cb - 0.714136286 * Cr + 0.5), 0.0), 255.0));
			int blue = (int)Math.Round(Math.Min(Math.Max(Math.Floor(Y + 1.772 * Cb + 0.5), 0.0), 255.0));
			return Color.FromArgb(red, green, blue);
		}
	}

	private static List<byte> LZ(List<byte> buf, int windowsize_bits, int maxmatchsize_bits, int mincompresssize)
	{
		if (maxmatchsize_bits < 1 || windowsize_bits < 1 || mincompresssize < 0)
		{
			throw new Exception();
		}
		if (maxmatchsize_bits > windowsize_bits)
		{
			throw new Exception();
		}
		int num = 1 << windowsize_bits;
		int num2 = 1 << maxmatchsize_bits;
		List<byte> list = new List<byte>();
		uint num3 = 0u;
		int num4 = 0;
		int num5 = 0;
		checked
		{
			while (num5 < buf.Count)
			{
				int num6 = -1;
				int num7 = -1;
				int num8 = num;
				for (int i = 1; i <= num8 && num5 >= i; i++)
				{
					int num9 = 0;
					while (num5 + num9 < buf.Count && buf[num5 - i + num9] == buf[num5 + num9])
					{
						num9++;
						if (num9 < num2)
						{
							continue;
						}
						goto IL_0063;
					}
					if (num9 > num6)
					{
						num6 = num9;
						num7 = i;
					}
					continue;
					IL_0063:
					num6 = num9;
					num7 = i;
					break;
				}
				if (num6 < mincompresssize)
				{
					num3 |= unchecked((byte)(0 << (num4 & 7)));
					num4++;
					num3 |= unchecked((uint)(buf[num5] << num4));
					num4 += 8;
					num5++;
				}
				else
				{
					num3 |= unchecked((uint)(1 << num4));
					num4++;
					num3 |= (uint)(num7 - 1) << num4;
					num4 += windowsize_bits;
					num3 |= (uint)(num6 - 1) << num4;
					num4 += maxmatchsize_bits;
					num5 += num6;
				}
				while (num4 >= 8)
				{
					list.Add((byte)(unchecked((long)num3) & 0xFFL));
					num3 >>= 8;
					num4 -= 8;
				}
			}
			while (num4 > 0)
			{
				list.Add((byte)(unchecked((long)num3) & 0xFFL));
				num3 >>= 8;
				num4 -= 8;
			}
			return list;
		}
	}

	private static List<byte> UnLZ(List<byte> buf, int windowsize_bits, int maxmatchsize_bits)
	{
		int num = 1 << windowsize_bits;
		int num2 = 1 << maxmatchsize_bits;
		List<byte> list = new List<byte>();
		uint num3 = buf[0];
		num3 |= (uint)(buf[1] << 8);
		num3 |= (uint)(buf[2] << 16);
		num3 |= (uint)(buf[3] << 24);
		int num4 = 3;
		int num5 = 0;
		checked
		{
			while (num4 < buf.Count + 2)
			{
				int num6 = (int)(unchecked((long)(num3 >> num5)) & 1L);
				num5++;
				if (num6 == 0)
				{
					byte item = (byte)(unchecked((long)(num3 >> num5)) & 0xFFL);
					num5 += 8;
					list.Add(item);
				}
				else
				{
					int num7 = (int)((num3 >> num5) & (num - 1)) + 1;
					num5 += windowsize_bits;
					int num8 = (int)((num3 >> num5) & (num2 - 1)) + 1;
					num5 += maxmatchsize_bits;
					int num9 = list.Count - num7;
					int num10 = num8 - 1;
					for (int i = 0; i <= num10; i++)
					{
						list.Add(list[num9 + i]);
					}
				}
				while (num5 >= 8)
				{
					num4++;
					num5 -= 8;
					num3 >>= 8;
					if (num4 < buf.Count)
					{
						num3 |= unchecked((uint)(buf[num4] << 24));
					}
				}
			}
			return list;
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		FolderBrowserDialog1.SelectedPath = TextBox1.Text;
		FolderBrowserDialog1.ShowNewFolderButton = true;
		if (FolderBrowserDialog1.ShowDialog(this) == DialogResult.OK)
		{
			TextBox1.Text = FolderBrowserDialog1.SelectedPath;
		}
	}

	private void ConvertScreenshot_DragEnter(object sender, DragEventArgs e)
	{
		if (e.Data.GetDataPresent(DataFormats.FileDrop))
		{
			e.Effect = DragDropEffects.Copy;
		}
		else
		{
			e.Effect = DragDropEffects.None;
		}
	}

	private void ConvertScreenshot_DragDrop(object sender, DragEventArgs e)
	{
		string[] filenames = (string[])e.Data.GetData(DataFormats.FileDrop, autoConvert: false);
		EnterFiles(filenames);
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		string text = "";
		OpenFileDialog1.Multiselect = true;
		OpenFileDialog1.Title = "Select ScreenShot Files";
		OpenFileDialog1.Filter = "Screenshot File(HNI_*.JPG)|HNI_*.JPG|All Files(*.*)|*.*";
		OpenFileDialog1.FileName = "";
		if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
		{
			EnterFiles(OpenFileDialog1.FileNames);
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		ConvertFiles();
	}

	private void EnterFiles(string[] filenames)
	{
		Cursor = Cursors.WaitCursor;
		checked
		{
			int num = filenames.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				try
				{
					ScreenshotProps[] embeddedInformation = GetEmbeddedInformation(filenames[i]);
					int num2 = embeddedInformation.Length - 1;
					for (int j = 0; j <= num2; j++)
					{
						int num3 = -1;
						int num4 = fileinformation.Count - 1;
						for (int k = 0; k <= num4; k++)
						{
							if (Operators.CompareString(fileinformation[k][0].id, embeddedInformation[j].id, TextCompare: false) == 0)
							{
								num3 = k;
								break;
							}
						}
						if (num3 >= 0)
						{
							int num5 = fileinformation[num3].Count - 1;
							for (int l = 0; l <= num5; l++)
							{
								if (fileinformation[num3][l].imagecount == embeddedInformation[j].imagecount)
								{
									throw new Exception("same file");
								}
							}
							fileinformation[num3].Add(embeddedInformation[j]);
						}
						else
						{
							List<ScreenshotProps> list = new List<ScreenshotProps>();
							list.Add(embeddedInformation[j]);
							fileinformation.Add(list);
						}
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					if (filenames.Count() == 1)
					{
						Cursor = Cursors.Default;
						MessageBox.Show(ex2.ToString());
					}
					ProjectData.ClearProjectError();
				}
			}
			ListView1.BeginUpdate();
			ListView1.Items.Clear();
			int num6 = fileinformation.Count - 1;
			for (int m = 0; m <= num6; m++)
			{
				List<ScreenshotProps> list2 = fileinformation[m];
				ListViewItem listViewItem = new ListViewItem();
				listViewItem.Name = list2[0].filename.ToString();
				listViewItem.Text = list2[0].filename.ToString();
				listViewItem.SubItems.Add(list2[0].filesize.ToString());
				listViewItem.SubItems.Add(list2[0].fileCRC.ToString("X4"));
				listViewItem.SubItems.Add(list2.Count + "/" + list2[0].totalimages);
				if (list2.Count == list2[0].totalimages)
				{
					listViewItem.ForeColor = Color.Blue;
				}
				else
				{
					listViewItem.ForeColor = Color.Brown;
				}
				ListView1.Items.Add(listViewItem);
			}
			ListView1.EndUpdate();
			bool enabled = false;
			int num7 = fileinformation.Count - 1;
			for (int n = 0; n <= num7; n++)
			{
				List<ScreenshotProps> list3 = fileinformation[n];
				if (list3.Count == list3[0].totalimages)
				{
					enabled = true;
					break;
				}
			}
			ButtonConvert.Enabled = enabled;
			Cursor = Cursors.Default;
		}
	}

	private ScreenshotProps[] GetEmbeddedInformation(string filename)
	{
		JpegManager jpg;
		try
		{
			jpg = new JpegManager(filename);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw new Exception("cannot read screenshot file" + ex2.ToString());
		}
		List<ScreenshotProps> list = new List<ScreenshotProps>();
		byte b = 0;
		int tmpbit = 0;
		List<byte> list2 = new List<byte>();
		checked
		{
			while (true)
			{
				int tmpbyte = b;
				byte[] array = DecodeMCU(jpg, ref tmpbyte, ref tmpbit);
				b = (byte)tmpbyte;
				byte[] array2 = array;
				if (array2 == null)
				{
					break;
				}
				list2.AddRange(array2);
			}
			int num = 0;
			byte[] array3 = list2.ToArray();
			while (num < array3.Length - 32)
			{
				uint num2 = BitConverter.ToUInt32(array3, num);
				if (unchecked((ulong)num2) != 1348096826)
				{
					num++;
					continue;
				}
				ScreenshotProps screenshotProps = new ScreenshotProps();
				screenshotProps.code = (int)num2;
				screenshotProps.filesize = BitConverter.ToUInt32(array3, num + 4);
				screenshotProps.fileCRC = BitConverter.ToUInt32(array3, num + 8);
				screenshotProps.filename = "noname";
				array3[num + 26] = 0;
				int num3 = 12;
				do
				{
					if (array3[num + num3] == 0)
					{
						screenshotProps.filename = Encoding.UTF8.GetString(array3, num + 12, num3 - 12);
						break;
					}
					num3++;
				}
				while (num3 <= 26);
				screenshotProps.totalimages = array3[num + 27];
				if (screenshotProps.totalimages == 0)
				{
					throw new Exception("invalid image count");
				}
				screenshotProps.imagecount = array3[num + 28];
				if (unchecked((uint)screenshotProps.imagecount >= (uint)screenshotProps.totalimages))
				{
					throw new Exception("invalid image count");
				}
				screenshotProps.xorpattern = array3[num + 29];
				screenshotProps.streamsize = BitConverter.ToUInt16(array3, num + 30);
				if (num + screenshotProps.streamsize > array3.Length)
				{
					throw new Exception("invalid stream size");
				}
				screenshotProps.stream = new byte[screenshotProps.streamsize - 1 + 1];
				Array.Copy(array3, num + 32, screenshotProps.stream, 0, screenshotProps.streamsize);
				num = num + 32 + screenshotProps.streamsize;
				list.Add(screenshotProps);
			}
			if (list.Count == 0)
			{
				throw new Exception("no embedded files.");
			}
			return list.ToArray();
		}
	}

	private byte[] DecodeMCU(JpegManager jpg, ref int tmpbyte, ref int tmpbit)
	{
		List<int> list = new List<int>();
		double[][] array = jpg.DecodeMCU();
		if (array == null)
		{
			return null;
		}
		int num = 0;
		checked
		{
			do
			{
				int num2 = unchecked(num % 8) * 2;
				int num3 = unchecked(num / 8);
				double num4;
				double num5;
				if (num2 < 8)
				{
					num4 = array[0][num2 + num3 * 8 + 0] + 128.0;
					num5 = array[0][num2 + num3 * 8 + 1] + 128.0;
				}
				else
				{
					num4 = array[1][num2 + num3 * 8 - 8] + 128.0;
					num5 = array[1][num2 + num3 * 8 - 7] + 128.0;
				}
				double num6 = array[2][num] + 128.0;
				double num7 = array[3][num] + 128.0;
				double num8 = double.MaxValue;
				int num9 = -1;
				int num10 = sampleYCbCr.Length - 1;
				for (int i = 0; i <= num10; i += 6)
				{
					double num11 = (num4 - sampleYCbCr[i + 0]) * (num4 - sampleYCbCr[i + 0]) / 7.8 / 7.8;
					num11 += (num6 - sampleYCbCr[i + 1]) * (num6 - sampleYCbCr[i + 1]) / 11.2 / 11.2;
					num11 += (num7 - sampleYCbCr[i + 2]) * (num7 - sampleYCbCr[i + 2]) / 11.2 / 11.2;
					num11 += (num5 - sampleYCbCr[i + 3]) * (num5 - sampleYCbCr[i + 3]) / 7.8 / 7.8;
					num11 += (num6 - sampleYCbCr[i + 4]) * (num6 - sampleYCbCr[i + 4]) / 11.2 / 11.2;
					num11 += (num7 - sampleYCbCr[i + 5]) * (num7 - sampleYCbCr[i + 5]) / 11.2 / 11.2;
					if (num8 > num11)
					{
						num8 = num11;
						num9 = i;
					}
				}
				list.Add(unchecked(num9 / 6));
				num++;
			}
			while (num <= 63);
			List<byte> list2 = new List<byte>();
			int num12 = unchecked(list.Count / 2) - 1;
			for (int j = 0; j <= num12; j++)
			{
				int num13 = list[j * 2] + list[j * 2 + 1] * 32;
				tmpbyte |= num13 << tmpbit;
				tmpbit += 10;
				while (tmpbit >= 8)
				{
					list2.Add((byte)(tmpbyte & 0xFF));
					tmpbyte >>= 8;
					tmpbit -= 8;
				}
			}
			return list2.ToArray();
		}
	}

	private void ConvertFiles()
	{
		Cursor = Cursors.WaitCursor;
		int num = 0;
		checked
		{
			try
			{
				int num2 = fileinformation.Count - 1;
				for (int i = 0; i <= num2; i++)
				{
					List<ScreenshotProps> list = fileinformation[i];
					if (list.Count != list[0].totalimages)
					{
						continue;
					}
					int num3 = 0;
					string path = Path.Combine(TextBox1.Text, list[0].filename);
					List<byte> list2 = new List<byte>();
					int num4 = list[0].totalimages - 1;
					for (int j = 0; j <= num4; j++)
					{
						int num5 = 0;
						int num6 = list.Count - 1;
						for (num5 = 0; num5 <= num6 && list[num5].imagecount != j; num5++)
						{
						}
						if (num5 >= list.Count)
						{
							throw new Exception();
						}
						int num7 = list[num5].stream.Length - 1;
						for (int k = 0; k <= num7; k++)
						{
							list2.Add(unchecked((byte)(list[num5].stream[k] ^ list[num5].xorpattern)));
						}
					}
					byte[] array = UnLZ(list2, 10, 5).ToArray();
					long num8 = list[0].filesize;
					if (num8 > array.Length)
					{
						throw new Exception("stream length strange. file:" + list[0].filename);
					}
					ushort num9 = ushort.MaxValue;
					int num10 = (int)(num8 - 1);
					for (int l = 0; l <= num10; l++)
					{
						num9 = unchecked((ushort)(crctable[(num9 ^ array[l]) & 0xFF] ^ (ushort)(num9 >>> 8)));
					}
					num9 = unchecked((ushort)(num9 ^ 0xFFFF));
					if (list[0].fileCRC != num9)
					{
						throw new Exception("CRC mismatch. file:" + list[0].filename);
					}
					FileStream fileStream;
					while (true)
					{
						try
						{
							fileStream = new FileStream(path, FileMode.CreateNew);
						}
						catch (IOException ex)
						{
							ProjectData.SetProjectError(ex);
							IOException ex2 = ex;
							num3++;
							path = Path.Combine(TextBox1.Text, Path.GetFileNameWithoutExtension(list[0].filename) + "(" + num3 + ")" + Path.GetExtension(list[0].filename));
							ProjectData.ClearProjectError();
							continue;
						}
						break;
					}
					using (fileStream)
					{
						fileStream.Write(array, 0, (int)num8);
					}
					num++;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				Cursor = Cursors.Default;
				MessageBox.Show(ex4.ToString());
				ProjectData.ClearProjectError();
			}
			Cursor = Cursors.Default;
			MessageBox.Show(num + " images converted");
		}
	}
}

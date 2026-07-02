using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using PetitModem.My.Resources;

namespace PetitModem;

[DesignerGenerated]
public class MainForm : Form
{
	private enum ITUTStandardType
	{
		V21_300bps,
		V23_600bps,
		V23_1200bps,
		V26_2400bps,
		Vxx_75bps
	}

	private enum ModulationType : byte
	{
		FSK75bps,
		FSK300bps_1080Hz,
		FSK300bps_1750Hz,
		FSK600bps,
		FSK1200bps,
		PSK2400bps
	}

	public struct WAVEINCAPS
	{
		public short wMid;

		public short wPid;

		public int vDriverVersion;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string szPname;

		public int dwFormats;

		public short wChannels;

		public short wReserved;
	}

	public struct WAVEOUTCAPS
	{
		public short wMid;

		public short wPid;

		public int vDriverVersion;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string szPname;

		public int dwFormats;

		public short wChannels;

		public short wReserved;

		public int dwSupport;
	}

	public delegate void waveInProc(IntPtr hwi, WIMMessages uMsg, UIntPtr dwInstance, UIntPtr dwParam1, UIntPtr dwParam2);

	public struct WAVEFORMATEX
	{
		public ushort wFormatTag;

		public ushort nChannels;

		public uint nSamplesPerSec;

		public uint nAvgBytesPerSec;

		public ushort nBlockAlign;

		public ushort wBitsPerSample;

		public ushort cbSize;

		public void SetAutoParams()
		{
			checked
			{
				nBlockAlign = (ushort)(nChannels * unchecked(wBitsPerSample / 8));
				nAvgBytesPerSec = nBlockAlign * nSamplesPerSec;
				cbSize = (ushort)Marshal.SizeOf((object)this);
			}
		}
	}

	[StructLayout(LayoutKind.Sequential)]
	public class WAVEHDR
	{
		public IntPtr lpData;

		public uint dwBufferLength;

		public uint dwBytesRecorded;

		public IntPtr dwUser;

		public WaveHdrFlags dwFlags;

		public uint dwLoops;

		public IntPtr lpNext;

		public UIntPtr reserved;
	}

	[StructLayout(LayoutKind.Explicit)]
	public struct MmTime
	{
		[FieldOffset(0)]
		public MMTIME_TYPE wType;

		[FieldOffset(4)]
		public uint ms;

		[FieldOffset(4)]
		public uint sample;

		[FieldOffset(4)]
		public uint cb;

		[FieldOffset(4)]
		public uint ticks;

		[FieldOffset(4)]
		public byte smtpeHour;

		[FieldOffset(5)]
		public byte smpteMin;

		[FieldOffset(6)]
		public byte smpteSec;

		[FieldOffset(7)]
		public byte smpteFrame;

		[FieldOffset(8)]
		public byte smpteFps;

		[FieldOffset(9)]
		public byte smpteDummy;

		[FieldOffset(10)]
		public byte smptePad0;

		[FieldOffset(11)]
		public byte smptePad1;

		[FieldOffset(4)]
		public uint midiSongPtrPos;
	}

	public enum WIMMessages : uint
	{
		WIM_DATA = 960u,
		WIM_OPEN = 958u,
		WIM_CLOSE = 959u
	}

	public enum MMRESULT
	{
		MMSYSERR_NOERROR = 0,
		MMSYSERR_ERROR = 1,
		MMSYSERR_BADDEVICEID = 2,
		MMSYSERR_NOTENABLED = 3,
		MMSYSERR_ALLOCATED = 4,
		MMSYSERR_INVALHANDLE = 5,
		MMSYSERR_NODRIVER = 6,
		MMSYSERR_NOMEM = 7,
		MMSYSERR_NOTSUPPORTED = 8,
		MMSYSERR_BADERRNUM = 9,
		MMSYSERR_INVALFLAG = 10,
		MMSYSERR_INVALPARAM = 11,
		MMSYSERR_HANDLEBUSY = 12,
		MMSYSERR_INVALIDALIAS = 13,
		MMSYSERR_BADDB = 14,
		MMSYSERR_KEYNOTFOUND = 15,
		MMSYSERR_READERROR = 16,
		MMSYSERR_WRITEERROR = 17,
		MMSYSERR_DELETEERROR = 18,
		MMSYSERR_VALNOTFOUND = 19,
		MMSYSERR_NODRIVERCB = 20,
		WAVERR_BADFORMAT = 32,
		WAVERR_STILLPLAYING = 33,
		WAVERR_UNPREPARED = 34
	}

	public enum WAVE_FORMAT : ushort
	{
		WAVE_FORMAT_UNKNOWN,
		WAVE_FORMAT_PCM
	}

	public enum MMTIME_TYPE : uint
	{
		TIME_MS = 1u,
		TIME_SAMPLES = 2u,
		TIME_BYTES = 4u
	}

	[Flags]
	public enum WaveInOutOpenFlags : uint
	{
		CALLBACK_NULL = 0u,
		CALLBACK_FUNCTION = 0x30000u,
		CALLBACK_EVENT = 0x50000u,
		CALLBACK_WINDOW = 0x10000u,
		CALLBACK_THREAD = 0x20000u,
		WAVE_FORMAT_QUERY = 1u,
		WAVE_MAPPED = 4u,
		WAVE_FORMAT_DIRECT = 8u
	}

	[Flags]
	public enum WaveHdrFlags : uint
	{
		WHDR_DONE = 1u,
		WHDR_PREPARED = 2u,
		WHDR_BEGINLOOP = 4u,
		WHDR_ENDLOOP = 8u,
		WHDR_INQUEUE = 0x10u
	}

	private enum RunModeType
	{
		Idle,
		SendSimplex,
		SendToWAV,
		SendWithRetry,
		ReceiveSimplex,
		ReceiveFromWAV,
		ReceiveWithRetry
	}

	private class StateHolder
	{
		public DateTime starttime;

		public string filename;

		public byte[] filenamebuf;

		public ushort crcdef;

		public long filesize;

		public List<byte> protocolbuf;

		public List<byte> filecontents;

		public int snd_framesize;

		public int snd_headersize;

		public int rcv_framesize;

		public int sendbytes;

		public int sendwavbytes;

		public int sendpacketnum;

		public Dictionary<int, bool> packets;

		public int receivebytes;

		public int totalerrors;

		public int currenterrors;

		public bool receivefin;

		public int maxpacketsnum;

		public int lastreqpacket;

		public long lastProgressBytes = -1;

		public DateTime lastProgressTime;

		public double lastCalculatedSpeed;

		public StateHolder()
		{
			protocolbuf = new List<byte>();
			filecontents = new List<byte>();
			packets = new Dictionary<int, bool>();
			receivefin = false;
		}
	}

	private IContainer components;

	[AccessedThroughProperty("MenuStrip1")]
	private MenuStrip _MenuStrip1;

	[AccessedThroughProperty("FileToolStripMenuItem")]
	private ToolStripMenuItem _FileToolStripMenuItem;

	[AccessedThroughProperty("ExitToolStripMenuItem")]
	private ToolStripMenuItem _ExitToolStripMenuItem;

	[AccessedThroughProperty("HelpToolStripMenuItem")]
	private ToolStripMenuItem _HelpToolStripMenuItem;

	[AccessedThroughProperty("AboutToolStripMenuItem")]
	private ToolStripMenuItem _AboutToolStripMenuItem;

	[AccessedThroughProperty("SendSimplexButton")]
	private Button _SendSimplexButton;

	[AccessedThroughProperty("SendGroupBox")]
	private GroupBox _SendGroupBox;

	[AccessedThroughProperty("SendToWAVFileButton")]
	private Button _SendToWAVFileButton;

	[AccessedThroughProperty("SendWithRetryButton")]
	private Button _SendWithRetryButton;

	[AccessedThroughProperty("ReceiveGroupBox")]
	private GroupBox _ReceiveGroupBox;

	[AccessedThroughProperty("ReceiveFromWAVFileButton")]
	private Button _ReceiveFromWAVFileButton;

	[AccessedThroughProperty("ReceiveWithRetryButton")]
	private Button _ReceiveWithRetryButton;

	[AccessedThroughProperty("ReceiveSimplexButton")]
	private Button _ReceiveSimplexButton;

	[AccessedThroughProperty("SendToolStripMenuItem")]
	private ToolStripMenuItem _SendToolStripMenuItem;

	[AccessedThroughProperty("SendSimplexToolStripMenuItem")]
	private ToolStripMenuItem _SendSimplexToolStripMenuItem;

	[AccessedThroughProperty("SendToWAVFileToolStripMenuItem")]
	private ToolStripMenuItem _SendToWAVFileToolStripMenuItem;

	[AccessedThroughProperty("SendWithRetryToolStripMenuItem")]
	private ToolStripMenuItem _SendWithRetryToolStripMenuItem;

	[AccessedThroughProperty("ReceiveToolStripMenuItem")]
	private ToolStripMenuItem _ReceiveToolStripMenuItem;

	[AccessedThroughProperty("ReceiveSimplexToolStripMenuItem")]
	private ToolStripMenuItem _ReceiveSimplexToolStripMenuItem;

	[AccessedThroughProperty("ReceiveFromWAVFileToolStripMenuItem")]
	private ToolStripMenuItem _ReceiveFromWAVFileToolStripMenuItem;

	[AccessedThroughProperty("ReceiveWithRetryToolStripMenuItem")]
	private ToolStripMenuItem _ReceiveWithRetryToolStripMenuItem;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("SaveFileDialog1")]
	private SaveFileDialog _SaveFileDialog1;

	[AccessedThroughProperty("FileNameTextBox")]
	private TextBox _FileNameTextBox;

	[AccessedThroughProperty("InfoTextBox")]
	private TextBox _InfoTextBox;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("StopButton")]
	private Button _StopButton;

	[AccessedThroughProperty("Timer1")]
	private System.Windows.Forms.Timer _Timer1;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("ComboBoxSpeed")]
	private ComboBox _ComboBoxSpeed;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("PictureBox2")]
	private PictureBox _PictureBox2;

	[AccessedThroughProperty("PictureBoxLevelMeter")]
	private PictureBox _PictureBoxLevelMeter;

	[AccessedThroughProperty("にゃんToolStripMenuItem")]
	private ToolStripMenuItem _にゃんToolStripMenuItem;

	[AccessedThroughProperty("SettingsToolStripMenuItem")]
	private ToolStripMenuItem _SettingsToolStripMenuItem;

	[AccessedThroughProperty("InputDeviceToolStripMenuItem")]
	private ToolStripMenuItem _InputDeviceToolStripMenuItem;

	[AccessedThroughProperty("OutputDeviceToolStripMenuItem")]
	private ToolStripMenuItem _OutputDeviceToolStripMenuItem;

	[AccessedThroughProperty("ConvertScreenShotToolStripMenuItem")]
	private ToolStripMenuItem _ConvertScreenShotToolStripMenuItem;

	[AccessedThroughProperty("ToolStripSeparator1")]
	private ToolStripSeparator _ToolStripSeparator1;

	private const double PI = Math.PI;

	private Bitmap eyediagram;

	private Bitmap blackbmp;

	private Bitmap levelmeter;

	private ImageAttributes fadeattr;

	private long diagramcount;

	private int InputDeviceID;

	private int OutputDeviceID;

	private const int def_samplerate = 11025;

	private double[] iir_lpf_11025_2205;

	private double[] rrc_11025_1200_08;

	private double[] rc_11025_1200_08;

	private double[] rc_11025_1200_1;

	private double[] rc_11025_600_1;

	private double[] rc_11025_300_1;

	private double[] rc_2205_75_1;

	private double[] fir_780_1380_bpf;

	private double[] fir_1450_2050_bpf;

	private double[] fir_900_2100_bpf;

	private double[] fir_345_495_bpf;

	private double[] fir_500_2900_bpf;

	private double[] fir_1200_1300_bpf;

	private double[] fir_1200_2100_bpf;

	private double[] sinc_11025_1200_1300;

	private double[] sinc_11025_1200_2100;

	private int WAVE_MAPPER;

	private const int MM_WIM_OPEN = 958;

	private const int MM_WIM_CLOSE = 959;

	private const int MM_WIM_DATA = 960;

	private const int MM_WOM_DATA = 957;

	private IntPtr wi_handle;

	private FileStream wi_filest;

	private uint wi_filedatasize;

	private bool wi_fileactive;

	private IntPtr[] wi_ptrs;

	private WAVEFORMATEX wi_fmt;

	private ModulationType wi_mode;

	private int wi_resample;

	private const int wi_bufferbytes = 4096;

	private double wi_symbolwidth;

	private List<double> wi_fir;

	private List<double> wi_iir;

	private int wi_resamplecount;

	private double wi_omega_m;

	private double wi_omega_s;

	private List<double> wi_dd;

	private double wi_level;

	private double wi_autogain;

	private double wi_dv;

	private double wi_gardner_dv1;

	private double wi_gardner_dv2;

	private double wi_dmk;

	private double wi_dsp;

	private List<double> wi_ds1;

	private List<double> wi_dc1;

	private List<double> wi_ds2;

	private List<double> wi_dc2;

	private double wi_timecount;

	private int wi_cbit;

	private double wi_bittime;

	private int wi_bittime2;

	private int wi_data;

	private double wi_r;

	private List<byte> wi_recordbuf;

	private double wi_d_omega;

	private double wi_r8_1;

	private double wi_r8_2;

	private double wi_gardner_c1;

	private double wi_gardner_s1;

	private double wi_gardner_c2;

	private double wi_gardner_s2;

	private double wi_vs;

	private double wi_vc;

	private double wi_ted;

	private List<double> wi_fir_1;

	private List<double> wi_fir_2;

	private double wi_s_1;

	private double wi_c_1;

	private double wi_mk_1;

	private double wi_sp_1;

	private List<double> wi_dd_1;

	private IntPtr wo_handle;

	private FileStream wo_filest;

	private IntPtr[] wo_ptrs;

	private WAVEFORMATEX wo_fmt;

	private double wo_phase;

	private double wo_bittime;

	private double wo_symbolwidth;

	private ModulationType wo_mode;

	private List<ushort[]> wo_playbuf;

	private const int wo_bufferbytes = 8192;

	private List<double> wo_buf;

	private double wo_phase1;

	private double wo_phase2;

	private List<double> wo_buf1;

	private List<double> wo_buf2;

	private List<double> wo_buf3;

	private List<double> wo_buf4;

	private List<double> wo_buf5;

	private List<double> wo_buf6;

	public ushort[] crctable;

	private RunModeType mode;

	private int submode;

	private DateTime timer;

	private Bitmap bmp;

	private bool stopflag;

	private StateHolder states;

	private string _autoSaveDirectory;

	private WAVEFORMATEX fmt;

	private List<int> packetnums;

	private ConvertScreenshot scfrm;

	internal virtual MenuStrip MenuStrip1
	{
		get
		{
			return _MenuStrip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_MenuStrip1 = value;
		}
	}

	internal virtual ToolStripMenuItem FileToolStripMenuItem
	{
		get
		{
			return _FileToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_FileToolStripMenuItem = value;
		}
	}

	internal virtual ToolStripMenuItem ExitToolStripMenuItem
	{
		get
		{
			return _ExitToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ExitToolStripMenuItem_Click;
			if (_ExitToolStripMenuItem != null)
			{
				_ExitToolStripMenuItem.Click -= value2;
			}
			_ExitToolStripMenuItem = value;
			if (_ExitToolStripMenuItem != null)
			{
				_ExitToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem HelpToolStripMenuItem
	{
		get
		{
			return _HelpToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_HelpToolStripMenuItem = value;
		}
	}

	internal virtual ToolStripMenuItem AboutToolStripMenuItem
	{
		get
		{
			return _AboutToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = AboutToolStripMenuItem_Click;
			if (_AboutToolStripMenuItem != null)
			{
				_AboutToolStripMenuItem.Click -= value2;
			}
			_AboutToolStripMenuItem = value;
			if (_AboutToolStripMenuItem != null)
			{
				_AboutToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual Button SendSimplexButton
	{
		get
		{
			return _SendSimplexButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			DragEventHandler value2 = SendButton_DragEnter;
			DragEventHandler value3 = SendSimplexButton_DragDrop;
			EventHandler value4 = SendSimplexButton_Click;
			if (_SendSimplexButton != null)
			{
				_SendSimplexButton.DragEnter -= value2;
				_SendSimplexButton.DragDrop -= value3;
				_SendSimplexButton.Click -= value4;
			}
			_SendSimplexButton = value;
			if (_SendSimplexButton != null)
			{
				_SendSimplexButton.DragEnter += value2;
				_SendSimplexButton.DragDrop += value3;
				_SendSimplexButton.Click += value4;
			}
		}
	}

	internal virtual GroupBox SendGroupBox
	{
		get
		{
			return _SendGroupBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_SendGroupBox = value;
		}
	}

	internal virtual Button SendToWAVFileButton
	{
		get
		{
			return _SendToWAVFileButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			DragEventHandler value2 = SendButton_DragEnter;
			EventHandler value3 = SendToWAVFileButton_Click;
			if (_SendToWAVFileButton != null)
			{
				_SendToWAVFileButton.DragEnter -= value2;
				_SendToWAVFileButton.Click -= value3;
			}
			_SendToWAVFileButton = value;
			if (_SendToWAVFileButton != null)
			{
				_SendToWAVFileButton.DragEnter += value2;
				_SendToWAVFileButton.Click += value3;
			}
		}
	}

	internal virtual Button SendWithRetryButton
	{
		get
		{
			return _SendWithRetryButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			DragEventHandler value2 = SendWithRetryButton_DragDrop;
			DragEventHandler value3 = SendButton_DragEnter;
			EventHandler value4 = SendWithRetryButton_Click;
			if (_SendWithRetryButton != null)
			{
				_SendWithRetryButton.DragDrop -= value2;
				_SendWithRetryButton.DragEnter -= value3;
				_SendWithRetryButton.Click -= value4;
			}
			_SendWithRetryButton = value;
			if (_SendWithRetryButton != null)
			{
				_SendWithRetryButton.DragDrop += value2;
				_SendWithRetryButton.DragEnter += value3;
				_SendWithRetryButton.Click += value4;
			}
		}
	}

	internal virtual GroupBox ReceiveGroupBox
	{
		get
		{
			return _ReceiveGroupBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_ReceiveGroupBox = value;
		}
	}

	internal virtual Button ReceiveFromWAVFileButton
	{
		get
		{
			return _ReceiveFromWAVFileButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			DragEventHandler value2 = ReceiveFromWAVFileButton_DragEnter;
			DragEventHandler value3 = ReceiveFromWAVFileButton_DragDrop;
			EventHandler value4 = ReceiveFromWAVFileButton_Click;
			if (_ReceiveFromWAVFileButton != null)
			{
				_ReceiveFromWAVFileButton.DragEnter -= value2;
				_ReceiveFromWAVFileButton.DragDrop -= value3;
				_ReceiveFromWAVFileButton.Click -= value4;
			}
			_ReceiveFromWAVFileButton = value;
			if (_ReceiveFromWAVFileButton != null)
			{
				_ReceiveFromWAVFileButton.DragEnter += value2;
				_ReceiveFromWAVFileButton.DragDrop += value3;
				_ReceiveFromWAVFileButton.Click += value4;
			}
		}
	}

	internal virtual Button ReceiveWithRetryButton
	{
		get
		{
			return _ReceiveWithRetryButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ReceiveWithRetryButton_Click;
			if (_ReceiveWithRetryButton != null)
			{
				_ReceiveWithRetryButton.Click -= value2;
			}
			_ReceiveWithRetryButton = value;
			if (_ReceiveWithRetryButton != null)
			{
				_ReceiveWithRetryButton.Click += value2;
			}
		}
	}

	internal virtual Button ReceiveSimplexButton
	{
		get
		{
			return _ReceiveSimplexButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ReceiveSimplexButton_Click;
			if (_ReceiveSimplexButton != null)
			{
				_ReceiveSimplexButton.Click -= value2;
			}
			_ReceiveSimplexButton = value;
			if (_ReceiveSimplexButton != null)
			{
				_ReceiveSimplexButton.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem SendToolStripMenuItem
	{
		get
		{
			return _SendToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_SendToolStripMenuItem = value;
		}
	}

	internal virtual ToolStripMenuItem SendSimplexToolStripMenuItem
	{
		get
		{
			return _SendSimplexToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = SendSimplexToolStripMenuItem_Click;
			if (_SendSimplexToolStripMenuItem != null)
			{
				_SendSimplexToolStripMenuItem.Click -= value2;
			}
			_SendSimplexToolStripMenuItem = value;
			if (_SendSimplexToolStripMenuItem != null)
			{
				_SendSimplexToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem SendToWAVFileToolStripMenuItem
	{
		get
		{
			return _SendToWAVFileToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = SendToWAVFileToolStripMenuItem_Click;
			if (_SendToWAVFileToolStripMenuItem != null)
			{
				_SendToWAVFileToolStripMenuItem.Click -= value2;
			}
			_SendToWAVFileToolStripMenuItem = value;
			if (_SendToWAVFileToolStripMenuItem != null)
			{
				_SendToWAVFileToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem SendWithRetryToolStripMenuItem
	{
		get
		{
			return _SendWithRetryToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = SendWithRetryToolStripMenuItem_Click;
			if (_SendWithRetryToolStripMenuItem != null)
			{
				_SendWithRetryToolStripMenuItem.Click -= value2;
			}
			_SendWithRetryToolStripMenuItem = value;
			if (_SendWithRetryToolStripMenuItem != null)
			{
				_SendWithRetryToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ReceiveToolStripMenuItem
	{
		get
		{
			return _ReceiveToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_ReceiveToolStripMenuItem = value;
		}
	}

	internal virtual ToolStripMenuItem ReceiveSimplexToolStripMenuItem
	{
		get
		{
			return _ReceiveSimplexToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ReceiveSimplexToolStripMenuItem_Click;
			if (_ReceiveSimplexToolStripMenuItem != null)
			{
				_ReceiveSimplexToolStripMenuItem.Click -= value2;
			}
			_ReceiveSimplexToolStripMenuItem = value;
			if (_ReceiveSimplexToolStripMenuItem != null)
			{
				_ReceiveSimplexToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ReceiveFromWAVFileToolStripMenuItem
	{
		get
		{
			return _ReceiveFromWAVFileToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ReceiveFromWAVFileToolStripMenuItem_Click;
			if (_ReceiveFromWAVFileToolStripMenuItem != null)
			{
				_ReceiveFromWAVFileToolStripMenuItem.Click -= value2;
			}
			_ReceiveFromWAVFileToolStripMenuItem = value;
			if (_ReceiveFromWAVFileToolStripMenuItem != null)
			{
				_ReceiveFromWAVFileToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ReceiveWithRetryToolStripMenuItem
	{
		get
		{
			return _ReceiveWithRetryToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ReceiveWithRetryToolStripMenuItem_Click;
			if (_ReceiveWithRetryToolStripMenuItem != null)
			{
				_ReceiveWithRetryToolStripMenuItem.Click -= value2;
			}
			_ReceiveWithRetryToolStripMenuItem = value;
			if (_ReceiveWithRetryToolStripMenuItem != null)
			{
				_ReceiveWithRetryToolStripMenuItem.Click += value2;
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

	internal virtual SaveFileDialog SaveFileDialog1
	{
		get
		{
			return _SaveFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_SaveFileDialog1 = value;
		}
	}

	internal virtual TextBox FileNameTextBox
	{
		get
		{
			return _FileNameTextBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_FileNameTextBox = value;
		}
	}

	internal virtual TextBox InfoTextBox
	{
		get
		{
			return _InfoTextBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_InfoTextBox = value;
		}
	}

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

	internal virtual Button StopButton
	{
		get
		{
			return _StopButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = StopButton_Click;
			if (_StopButton != null)
			{
				_StopButton.Click -= value2;
			}
			_StopButton = value;
			if (_StopButton != null)
			{
				_StopButton.Click += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer Timer1
	{
		get
		{
			return _Timer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = Timer1_Tick;
			if (_Timer1 != null)
			{
				_Timer1.Tick -= value2;
			}
			_Timer1 = value;
			if (_Timer1 != null)
			{
				_Timer1.Tick += value2;
			}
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
			EventHandler value2 = PictureBox1_SizeChanged;
			if (_PictureBox1 != null)
			{
				_PictureBox1.SizeChanged -= value2;
			}
			_PictureBox1 = value;
			if (_PictureBox1 != null)
			{
				_PictureBox1.SizeChanged += value2;
			}
		}
	}

	internal virtual ComboBox ComboBoxSpeed
	{
		get
		{
			return _ComboBoxSpeed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_ComboBoxSpeed = value;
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

	internal virtual PictureBox PictureBox2
	{
		get
		{
			return _PictureBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_PictureBox2 = value;
		}
	}

	internal virtual PictureBox PictureBoxLevelMeter
	{
		get
		{
			return _PictureBoxLevelMeter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_PictureBoxLevelMeter = value;
		}
	}

	internal virtual ToolStripMenuItem にゃんToolStripMenuItem
	{
		get
		{
			return _にゃんToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_にゃんToolStripMenuItem = value;
		}
	}

	internal virtual ToolStripMenuItem SettingsToolStripMenuItem
	{
		get
		{
			return _SettingsToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = SettingsToolStripMenuItem_DropDownOpening;
			if (_SettingsToolStripMenuItem != null)
			{
				_SettingsToolStripMenuItem.DropDownOpening -= value2;
			}
			_SettingsToolStripMenuItem = value;
			if (_SettingsToolStripMenuItem != null)
			{
				_SettingsToolStripMenuItem.DropDownOpening += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem InputDeviceToolStripMenuItem
	{
		get
		{
			return _InputDeviceToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = InputDeviceToolStripMenuItem_DropDownOpening;
			if (_InputDeviceToolStripMenuItem != null)
			{
				_InputDeviceToolStripMenuItem.DropDownOpening -= value2;
			}
			_InputDeviceToolStripMenuItem = value;
			if (_InputDeviceToolStripMenuItem != null)
			{
				_InputDeviceToolStripMenuItem.DropDownOpening += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem OutputDeviceToolStripMenuItem
	{
		get
		{
			return _OutputDeviceToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = OutputDeviceToolStripMenuItem_DropDownOpening;
			if (_OutputDeviceToolStripMenuItem != null)
			{
				_OutputDeviceToolStripMenuItem.DropDownOpening -= value2;
			}
			_OutputDeviceToolStripMenuItem = value;
			if (_OutputDeviceToolStripMenuItem != null)
			{
				_OutputDeviceToolStripMenuItem.DropDownOpening += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ConvertScreenShotToolStripMenuItem
	{
		get
		{
			return _ConvertScreenShotToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ConvertScreenShotToolStripMenuItem_Click;
			if (_ConvertScreenShotToolStripMenuItem != null)
			{
				_ConvertScreenShotToolStripMenuItem.Click -= value2;
			}
			_ConvertScreenShotToolStripMenuItem = value;
			if (_ConvertScreenShotToolStripMenuItem != null)
			{
				_ConvertScreenShotToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator1
	{
		get
		{
			return _ToolStripSeparator1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_ToolStripSeparator1 = value;
		}
	}

	public MainForm()
	{
		base.Load += MainForm_Load;
		iir_lpf_11025_2205 = new double[5] { -0.93155929079595, 0.32938260176944, 0.099455827743373, 0.19891165548675, 0.099455827743373 };
		rrc_11025_1200_08 = new double[27]
		{
			-0.00014026946066031, -0.00423517615871091, -0.00864780459968592, -0.0117400176911485, -0.0116123033522269, -0.00653288583174758, 0.00459790643303396, 0.0218633055108532, 0.0441325847529698, 0.0691194402406977,
			0.0937066458383086, 0.114482055256122, 0.128376067488837, 0.133260903146715, 0.128376067488837, 0.114482055256122, 0.0937066458383086, 0.0691194402406977, 0.0441325847529698, 0.0218633055108532,
			0.00459790643303396, -0.00653288583174758, -0.0116123033522269, -0.0117400176911485, -0.00864780459968592, -0.00423517615871091, -0.00014026946066031
		};
		rc_11025_1200_08 = new double[57]
		{
			2.28798667006917E-06, -7.66535684637638E-06, -3.43661745826039E-05, -7.36685107838791E-05, -0.000115530496994022, -0.000146403322695595, -0.000153635346293525, -0.000130841058710945, -8.25823353392832E-05, -2.65075979434017E-05,
			8.56316844632071E-06, -1.07690416257805E-05, -0.00011186180520927, -0.000303387448260892, -0.000563731621135127, -0.0008339171405603, -0.00101808603065796, -0.000993239130940293, -0.000627935038439988, 0.000192587755257051,
			0.00153934288638174, 0.00341618381654235, 0.00574558894429385, 0.00836783626244286, 0.0110553228643202, 0.0135407428076753, 0.0155548499533644, 0.0168672854531033, 0.0173229870031684, 0.0168672854531033,
			0.0155548499533644, 0.0135407428076753, 0.0110553228643202, 0.00836783626244286, 0.00574558894429385, 0.00341618381654235, 0.00153934288638174, 0.000192587755257051, -0.000627935038439988, -0.000993239130940293,
			-0.00101808603065796, -0.0008339171405603, -0.000563731621135127, -0.000303387448260892, -0.00011186180520927, -1.07690416257805E-05, 8.56316844632071E-06, -2.65075979434017E-05, -8.25823353392832E-05, -0.000130841058710945,
			-0.000153635346293525, -0.000146403322695595, -0.000115530496994022, -7.36685107838791E-05, -3.43661745826039E-05, -7.66535684637638E-06, 2.28798667006917E-06
		};
		rc_11025_1200_1 = new double[61]
		{
			-2.01792041979092E-05, -1.87090123633154E-05, -7.3758522184683E-06, 1.04949709982816E-05, 2.75160724126042E-05, 3.48230114610617E-05, 2.60183077622461E-05, 9.77846138364711E-07, -3.22859220816272E-05, -5.90996538884071E-05,
			-6.3221902163999E-05, -3.43107848605456E-05, 2.4868497973031E-05, 9.48067473298073E-05, 0.000142022288891406, 0.000129379878921606, 3.25366532980163E-05, -0.000141573160318745, -0.000340150006491877, -0.000459992912225654,
			-0.000357383828933196, 0.000126799354413876, 0.00113040920579913, 0.00272958222598235, 0.00490474625182459, 0.00752311265849263, 0.0103446063054709, 0.0130528280090722, 0.0153063385086534, 0.0168000082521702,
			0.0173229870033147, 0.0168000082521702, 0.0153063385086534, 0.0130528280090722, 0.0103446063054709, 0.00752311265849263, 0.00490474625182459, 0.00272958222598235, 0.00113040920579913, 0.000126799354413876,
			-0.000357383828933196, -0.000459992912225654, -0.000340150006491877, -0.000141573160318745, 3.25366532980163E-05, 0.000129379878921606, 0.000142022288891406, 9.48067473298073E-05, 2.4868497973031E-05, -3.43107848605456E-05,
			-6.3221902163999E-05, -5.90996538884071E-05, -3.22859220816272E-05, 9.77846138364711E-07, 2.60183077622461E-05, 3.48230114610617E-05, 2.75160724126042E-05, 1.04949709982816E-05, -7.3758522184683E-06, -1.87090123633154E-05,
			-2.01792041979092E-05
		};
		rc_11025_600_1 = new double[55]
		{
			-2.34845178389782E-05, -7.07865799596785E-05, -0.000121555431862708, -0.000170075003167072, -0.000209084962297132, -0.000229996456190196, -0.000223233751514603, -0.000178691914665463, -8.62912309760093E-05, 6.33996769758471E-05,
			0.000278507400443, 0.000565204602740013, 0.000927111509860725, 0.00136479111297478, 0.00187537783888104, 0.00245237312604643, 0.00308563234297098, 0.00376155632947074, 0.00446348823893074, 0.00517230315294941,
			0.00586716504465337, 0.00652641400464354, 0.00712853707149395, 0.00765316925427942, 0.00808206793740083, 0.00840000412590428, 0.00859551797177333, 0.00866149350142422, 0.00859551797177333, 0.00840000412590428,
			0.00808206793740083, 0.00765316925427942, 0.00712853707149395, 0.00652641400464354, 0.00586716504465337, 0.00517230315294941, 0.00446348823893074, 0.00376155632947074, 0.00308563234297098, 0.00245237312604643,
			0.00187537783888104, 0.00136479111297478, 0.000927111509860725, 0.000565204602740013, 0.000278507400443, 6.33996769758471E-05, -8.62912309760093E-05, -0.000178691914665463, -0.000223233751514603, -0.000229996456190196,
			-0.000209084962297132, -0.000170075003167072, -0.000121555431862708, -7.07865799596785E-05, -2.34845178389782E-05
		};
		rc_11025_300_1 = new double[111]
		{
			-1.23653169655356E-06, -1.1742256919189E-05, -2.32042736377135E-05, -3.53932882248851E-05, -4.80285309133499E-05, -6.07777146250205E-05, -7.32579275795663E-05, -8.50375008771333E-05, -9.5638876152047E-05, -0.000104542481123912,
			-0.000111191602722736, -0.000114998228755046, -0.00011534981014916, -0.000111616877025403, -0.00010316142354474, -8.93459590621026E-05, -6.95431069069176E-05, -4.31456174783266E-05, -9.57664960067289E-06, 3.16998364671919E-05,
			8.1168739074659E-05, 0.000139253698404421, 0.000206307375582298, 0.000282602299967051, 0.000368322453455099, 0.000463555754104034, 0.000568287591816793, 0.0006823955563334, 0.000805645482504077, 0.000937688919976703,
			0.00107806211428556, 0.00122618656418747, 0.00138137119630984, 0.00154281617314294, 0.00170961832454673, 0.00188077816669404, 0.00205520844619428, 0.0022317441214984, 0.00240915366903786, 0.00258615157834659,
			0.00276141187908396, 0.00293358252382062, 0.00310130043402956, 0.0032632070032647, 0.00341796384127693, 0.00356426853602966, 0.00370087020738485, 0.00382658462672945, 0.00394030868102456, 0.00404103396764472,
			0.00412785931782468, 0.00420000206137328, 0.00425680786331284, 0.00429775898396751, 0.00432248083740823, 0.00433074674867498, 0.00432248083740823, 0.00429775898396751, 0.00425680786331284, 0.00420000206137328,
			0.00412785931782468, 0.00404103396764472, 0.00394030868102456, 0.00382658462672945, 0.00370087020738485, 0.00356426853602966, 0.00341796384127693, 0.0032632070032647, 0.00310130043402956, 0.00293358252382062,
			0.00276141187908396, 0.00258615157834659, 0.00240915366903786, 0.0022317441214984, 0.00205520844619428, 0.00188077816669404, 0.00170961832454673, 0.00154281617314294, 0.00138137119630984, 0.00122618656418747,
			0.00107806211428556, 0.000937688919976703, 0.000805645482504077, 0.0006823955563334, 0.000568287591816793, 0.000463555754104034, 0.000368322453455099, 0.000282602299967051, 0.000206307375582298, 0.000139253698404421,
			8.1168739074659E-05, 3.16998364671919E-05, -9.57664960067289E-06, -4.31456174783266E-05, -6.95431069069176E-05, -8.93459590621026E-05, -0.00010316142354474, -0.000111616877025403, -0.00011534981014916, -0.000114998228755046,
			-0.000111191602722736, -0.000104542481123912, -9.5638876152047E-05, -8.50375008771333E-05, -7.32579275795663E-05, -6.07777146250205E-05, -4.80285309133499E-05, -3.53932882248851E-05, -2.32042736377135E-05, -1.1742256919189E-05,
			-1.23653169655356E-06
		};
		rc_2205_75_1 = new double[59]
		{
			2.57883101737079E-05, 0.000101460925162337, 0.000193955273319985, 0.000304107519552483, 0.000432502857534444, 0.000579444693190801, 0.000744928479808249, 0.00092862106785814, 0.00112984632413705, 0.00134757764227376,
			0.00158043781305543, 0.0018267065521248, 0.00208433579871754, 0.00235097270704156, 0.00262399005678505, 0.00290052361640724, 0.0031775158076841, 0.0034517648476982, 0.00371997839005043, 0.00397883055507289,
			0.00422502113321555, 0.00445533566984521, 0.00466670509592407, 0.00485626355903324, 0.00502140313365004, 0.00515982414818582, 0.00526957995779384, 0.00534911511417711, 0.00539729603350443, 0.00541343343722307,
			0.00539729603350443, 0.00534911511417711, 0.00526957995779384, 0.00515982414818582, 0.00502140313365004, 0.00485626355903324, 0.00466670509592407, 0.00445533566984521, 0.00422502113321555, 0.00397883055507289,
			0.00371997839005043, 0.0034517648476982, 0.0031775158076841, 0.00290052361640724, 0.00262399005678505, 0.00235097270704156, 0.00208433579871754, 0.0018267065521248, 0.00158043781305543, 0.00134757764227376,
			0.00112984632413705, 0.00092862106785814, 0.000744928479808249, 0.000579444693190801, 0.000432502857534444, 0.000304107519552483, 0.000193955273319985, 0.000101460925162337, 2.57883101737079E-05
		};
		fir_780_1380_bpf = new double[49]
		{
			0.001031996785481331, 3.172094111515904E-05, -0.0009030901101067852, -0.0014164223691141, -0.00119605998088653, -0.0004024976864749479, 4.049077073303688E-05, -0.001150538695938733, -0.004442198382261263, -0.008271409275260265,
			-0.008997050679531547, -0.002745073125441266, 0.01145864992064383, 0.0292239817253031, 0.04121143432688006, 0.03725580672931592, 0.01260295384687106, -0.02728550711128451, -0.0668744372826555, -0.08675299038806003,
			-0.0733936307312809, -0.02735356837825021, 0.03501782014560101, 0.08808945589325184, 0.108844, 0.08808945589325184, 0.03501782014560101, -0.02735356837825021, -0.0733936307312809, -0.08675299038806003,
			-0.0668744372826555, -0.02728550711128451, 0.01260295384687106, 0.03725580672931592, 0.04121143432688006, 0.0292239817253031, 0.01145864992064383, -0.002745073125441266, -0.008997050679531547, -0.008271409275260265,
			-0.004442198382261263, -0.001150538695938733, 4.049077073303688E-05, -0.0004024976864749479, -0.00119605998088653, -0.0014164223691141, -0.0009030901101067852, 3.172094111515904E-05, 0.001031996785481331
		};
		fir_1450_2050_bpf = new double[49]
		{
			-0.0006358302404050663, 0.0009641253530685957, 0.001606140096571357, 0.0007564117450052564, -0.0005641297847803612, -0.0006225526985876796, 0.0003033118879005494, -0.000722208119443486, -0.004721234693050459, -0.006177221500601673,
			0.002260969500978209, 0.01721780438460335, 0.02098553650345582, -0.0008248945574901589, -0.035456706847191, -0.04560960338056126, -0.007462158269474601, 0.05318144345368888, 0.07502099669886723, 0.02354418685273659,
			-0.0624361062995107, -0.09936520162807141, -0.04321057006627368, 0.05853445274198648, 0.1088440000000001, 0.05853445274198648, -0.04321057006627368, -0.09936520162807141, -0.0624361062995107, 0.02354418685273659,
			0.07502099669886723, 0.05318144345368888, -0.007462158269474601, -0.04560960338056126, -0.035456706847191, -0.0008248945574901589, 0.02098553650345582, 0.01721780438460335, 0.002260969500978209, -0.006177221500601673,
			-0.004721234693050459, -0.000722208119443486, 0.0003033118879005494, -0.0006225526985876796, -0.0005641297847803612, 0.0007564117450052564, 0.001606140096571357, 0.0009641253530685957, -0.0006358302404050663
		};
		fir_900_2100_bpf = new double[49]
		{
			-0.0001912553097524088, 0.001598214351021057, 0.002615610264651185, 0.001699623508430623, -0.0004295725977159309, -0.001070484016258437, 0.000921914108672212, 0.001698838323580179, -0.003969981686882032, -0.01366326056134115,
			-0.01577131581181467, -0.00265870990086776, 0.0157961932455606, 0.02016606365124226, 0.007364977626855204, 0.0005180255675575752, 0.02056222433670604, 0.04847311790044197, 0.03294847252519439, -0.04840927672750314,
			-0.140669418341393, -0.1467596369759017, -0.02741094097488108, 0.1395539596697218, 0.217686, 0.1395539596697218, -0.02741094097488108, -0.1467596369759017, -0.140669418341393, -0.04840927672750314,
			0.03294847252519439, 0.04847311790044197, 0.02056222433670604, 0.0005180255675575752, 0.007364977626855204, 0.02016606365124226, 0.0157961932455606, -0.00265870990086776, -0.01577131581181467, -0.01366326056134115,
			-0.003969981686882032, 0.001698838323580179, 0.000921914108672212, -0.001070484016258437, -0.0004295725977159309, 0.001699623508430623, 0.002615610264651185, 0.001598214351021057, -0.0001912553097524088
		};
		fir_345_495_bpf = new double[49]
		{
			0.001557805946857551, 0.001377358448017799, 0.001175639126458609, 0.0008424584324686192, 0.0002542853132197927, -0.000697201283559015, -0.002076309700722127, -0.003879243154659485, -0.006019186826006984, -0.008323829438798466,
			-0.01054680023236307, -0.01239242037663978, -0.01355108416489196, -0.01374081449828484, -0.0127493556207012, -0.01047076937786612, -0.006930973302997503, -0.002297956840007623, 0.003125629432429265, 0.00892746353966471,
			0.01462565390557945, 0.019719346313905, 0.02374367806858932, 0.02632218895695202, 0.02720999999999998, 0.02632218895695202, 0.02374367806858932, 0.019719346313905, 0.01462565390557945, 0.00892746353966471,
			0.003125629432429265, -0.002297956840007623, -0.006930973302997503, -0.01047076937786612, -0.0127493556207012, -0.01374081449828484, -0.01355108416489196, -0.01239242037663978, -0.01054680023236307, -0.008323829438798466,
			-0.006019186826006984, -0.003879243154659485, -0.002076309700722127, -0.000697201283559015, 0.0002542853132197927, 0.0008424584324686192, 0.001175639126458609, 0.001377358448017799, 0.001557805946857551
		};
		fir_500_2900_bpf = new double[49]
		{
			0.0004195195329308651, 4.769349520381244E-05, -0.001327505981503037, 0.0002540314740360301, 0.003492136257188899, 0.002198380530912925, -0.0003073883052808223, 0.005687629294761591, 0.01205502855796142, 0.004404435025159432,
			-0.001548245222314344, 0.01196316017065391, 0.01584891449935328, -0.0109014263301177, -0.02136889651723229, 0.004930775235521587, -0.004585246208565453, -0.06531297114802134, -0.06712856576666608, -0.004152900693008335,
			-0.04380900648121947, -0.1765597847682068, -0.1100799556511438, 0.2268663785507804, 0.435376, 0.2268663785507804, -0.1100799556511438, -0.1765597847682068, -0.04380900648121947, -0.004152900693008335,
			-0.06712856576666608, -0.06531297114802134, -0.004585246208565453, 0.004930775235521587, -0.02136889651723229, -0.0109014263301177, 0.01584891449935328, 0.01196316017065391, -0.001548245222314344, 0.004404435025159432,
			0.01205502855796142, 0.005687629294761591, -0.0003073883052808223, 0.002198380530912925, 0.003492136257188899, 0.0002540314740360301, -0.001327505981503037, 4.769349520381244E-05, 0.0004195195329308651
		};
		fir_1200_1300_bpf = new double[37]
		{
			1.23026926798573E-05, -2.15293400692174E-05, -0.000169316004540419, -7.11577679867899E-05, 0.000658149533680687, 0.00163236958119071, 0.00175239731394195, 0.000578759767008569, -0.000540867871486435, 0.000357025635201996,
			0.00288544379964489, 0.00311699892914831, -0.00303339653068838, -0.0141546190411541, -0.0217609214304011, -0.0164287091156339, 0.00276657860573409, 0.024892019301642, 0.0346459740064806, 0.024892019301642,
			0.00276657860573409, -0.0164287091156339, -0.0217609214304011, -0.0141546190411541, -0.00303339653068838, 0.00311699892914831, 0.00288544379964489, 0.000357025635201996, -0.000540867871486435, 0.000578759767008569,
			0.00175239731394195, 0.00163236958119071, 0.000658149533680687, -7.11577679867899E-05, -0.000169316004540419, -2.15293400692174E-05, 1.23026926798573E-05
		};
		fir_1200_2100_bpf = new double[37]
		{
			-1.54302961760854E-05, -1.60954299333474E-06, -0.000213784199104696, -0.000378317960708592, 0.000563731621623697, 0.00164920595078216, 0.00045309090879879, -0.00164130536421326, -0.00103764855289481, -8.57096143479116E-05,
			-0.00304429939589437, -0.00341618381603309, 0.00716463222406555, 0.0159921535499298, 0.00165233062447647, -0.0243995754351177, -0.0228050237483464, 0.0123246226913675, 0.0346459740063325, 0.0123246226913675,
			-0.0228050237483464, -0.0243995754351177, 0.00165233062447647, 0.0159921535499298, 0.00716463222406555, -0.00341618381603309, -0.00304429939589437, -8.57096143479116E-05, -0.00103764855289481, -0.00164130536421326,
			0.00045309090879879, 0.00164920595078216, 0.000563731621623697, -0.000378317960708592, -0.000213784199104696, -1.60954299333474E-06, -1.54302961760854E-05
		};
		sinc_11025_1200_1300 = new double[39]
		{
			-4.15265090085813E-06, 3.57285384797717E-05, 0.000189536519004122, 0.000214967445166984, 3.03453010666549E-05, -3.79861311016979E-05, 0.000277125518731104, 0.000585488789504542, 0.000268037557764883, -0.000307830299362584,
			0.000235064892578171, 0.00211891207780174, 0.00249052900338427, -0.00258947175122304, -0.0127257262633112, -0.0203619711350904, -0.0158367319687052, 0.00272237847216247, 0.0247927344823947, 0.0346459740063391,
			0.0247927344823947, 0.00272237847216247, -0.0158367319687052, -0.0203619711350904, -0.0127257262633112, -0.00258947175122304, 0.00249052900338427, 0.00211891207780174, 0.000235064892578171, -0.000307830299362584,
			0.000268037557764883, 0.000585488789504542, 0.000277125518731104, -3.79861311016979E-05, 3.03453010666549E-05, 0.000214967445166984, 0.000189536519004122, 3.57285384797717E-05, -4.15265090085813E-06
		};
		sinc_11025_1200_2100 = new double[39]
		{
			5.03031704037935E-05, -4.48114845827268E-05, 1.41698342048663E-05, 0.000271425274188995, 0.000161334070297792, -3.25366534972378E-05, 0.000279983809840018, 0.000151380994205377, -0.000760127960103557, -0.00059056875382654,
			-5.64310214543195E-05, -0.00223556693761954, -0.00272958222594508, 0.0061161185375932, 0.0143777637430038, 0.00154610679468258, -0.0235203833486722, -0.0224406801892177, 0.012275464448296, 0.0346459740062336,
			0.012275464448296, -0.0224406801892177, -0.0235203833486722, 0.00154610679468258, 0.0143777637430038, 0.0061161185375932, -0.00272958222594508, -0.00223556693761954, -5.64310214543195E-05, -0.00059056875382654,
			-0.000760127960103557, 0.000151380994205377, 0.000279983809840018, -3.25366534972378E-05, 0.000161334070297792, 0.000271425274188995, 1.41698342048663E-05, -4.48114845827268E-05, 5.03031704037935E-05
		};
		WAVE_MAPPER = -1;
		wi_ptrs = new IntPtr[2];
		wi_fir = new List<double>();
		wi_iir = new List<double>();
		wi_dd = new List<double>();
		wi_ds1 = new List<double>();
		wi_dc1 = new List<double>();
		wi_ds2 = new List<double>();
		wi_dc2 = new List<double>();
		wi_recordbuf = new List<byte>();
		wi_fir_1 = new List<double>();
		wi_fir_2 = new List<double>();
		wi_dd_1 = new List<double>();
		wo_ptrs = new IntPtr[2];
		wo_playbuf = new List<ushort[]>();
		wo_buf = new List<double>();
		wo_buf1 = new List<double>();
		wo_buf2 = new List<double>();
		wo_buf3 = new List<double>();
		wo_buf4 = new List<double>();
		wo_buf5 = new List<double>();
		wo_buf6 = new List<double>();
		stopflag = false;
		packetnums = new List<int>();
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
		this.components = new System.ComponentModel.Container();
		this.MenuStrip1 = new System.Windows.Forms.MenuStrip();
		this.FileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ConvertScreenShotToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
		this.ExitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.SendToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.SendSimplexToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.SendToWAVFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.SendWithRetryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ReceiveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ReceiveSimplexToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ReceiveFromWAVFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ReceiveWithRetryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.SettingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.InputDeviceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.OutputDeviceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.にゃんToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.AboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.SendSimplexButton = new System.Windows.Forms.Button();
		this.SendGroupBox = new System.Windows.Forms.GroupBox();
		this.SendToWAVFileButton = new System.Windows.Forms.Button();
		this.SendWithRetryButton = new System.Windows.Forms.Button();
		this.ReceiveGroupBox = new System.Windows.Forms.GroupBox();
		this.ReceiveFromWAVFileButton = new System.Windows.Forms.Button();
		this.ReceiveWithRetryButton = new System.Windows.Forms.Button();
		this.ReceiveSimplexButton = new System.Windows.Forms.Button();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.SaveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
		this.FileNameTextBox = new System.Windows.Forms.TextBox();
		this.InfoTextBox = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.StopButton = new System.Windows.Forms.Button();
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.ComboBoxSpeed = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.PictureBox2 = new System.Windows.Forms.PictureBox();
		this.PictureBoxLevelMeter = new System.Windows.Forms.PictureBox();
		this.MenuStrip1.SuspendLayout();
		this.SendGroupBox.SuspendLayout();
		this.ReceiveGroupBox.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBoxLevelMeter).BeginInit();
		this.SuspendLayout();
		this.MenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.FileToolStripMenuItem, this.SendToolStripMenuItem, this.ReceiveToolStripMenuItem, this.SettingsToolStripMenuItem, this.HelpToolStripMenuItem });
		System.Windows.Forms.MenuStrip menuStrip = this.MenuStrip1;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		menuStrip.Location = location;
		this.MenuStrip1.Name = "MenuStrip1";
		System.Windows.Forms.MenuStrip menuStrip2 = this.MenuStrip1;
		System.Drawing.Size size = new System.Drawing.Size(561, 24);
		menuStrip2.Size = size;
		this.MenuStrip1.TabIndex = 0;
		this.MenuStrip1.Text = "MenuStrip1";
		this.FileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.ConvertScreenShotToolStripMenuItem, this.ToolStripSeparator1, this.ExitToolStripMenuItem });
		this.FileToolStripMenuItem.Name = "FileToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem = this.FileToolStripMenuItem;
		size = new System.Drawing.Size(37, 20);
		fileToolStripMenuItem.Size = size;
		this.FileToolStripMenuItem.Text = "File";
		this.ConvertScreenShotToolStripMenuItem.Name = "ConvertScreenShotToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem convertScreenShotToolStripMenuItem = this.ConvertScreenShotToolStripMenuItem;
		size = new System.Drawing.Size(177, 22);
		convertScreenShotToolStripMenuItem.Size = size;
		this.ConvertScreenShotToolStripMenuItem.Text = "Convert ScreenShot";
		this.ToolStripSeparator1.Name = "ToolStripSeparator1";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator = this.ToolStripSeparator1;
		size = new System.Drawing.Size(174, 6);
		toolStripSeparator.Size = size;
		this.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem = this.ExitToolStripMenuItem;
		size = new System.Drawing.Size(177, 22);
		exitToolStripMenuItem.Size = size;
		this.ExitToolStripMenuItem.Text = "Exit";
		this.SendToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.SendSimplexToolStripMenuItem, this.SendToWAVFileToolStripMenuItem, this.SendWithRetryToolStripMenuItem });
		this.SendToolStripMenuItem.Name = "SendToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem sendToolStripMenuItem = this.SendToolStripMenuItem;
		size = new System.Drawing.Size(45, 20);
		sendToolStripMenuItem.Size = size;
		this.SendToolStripMenuItem.Text = "Send";
		this.SendSimplexToolStripMenuItem.Name = "SendSimplexToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem sendSimplexToolStripMenuItem = this.SendSimplexToolStripMenuItem;
		size = new System.Drawing.Size(136, 22);
		sendSimplexToolStripMenuItem.Size = size;
		this.SendSimplexToolStripMenuItem.Text = "Simplex";
		this.SendToWAVFileToolStripMenuItem.Name = "SendToWAVFileToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem sendToWAVFileToolStripMenuItem = this.SendToWAVFileToolStripMenuItem;
		size = new System.Drawing.Size(136, 22);
		sendToWAVFileToolStripMenuItem.Size = size;
		this.SendToWAVFileToolStripMenuItem.Text = "To WAV File";
		this.SendWithRetryToolStripMenuItem.Name = "SendWithRetryToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem sendWithRetryToolStripMenuItem = this.SendWithRetryToolStripMenuItem;
		size = new System.Drawing.Size(136, 22);
		sendWithRetryToolStripMenuItem.Size = size;
		this.SendWithRetryToolStripMenuItem.Text = "With Retry";
		this.ReceiveToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.ReceiveSimplexToolStripMenuItem, this.ReceiveFromWAVFileToolStripMenuItem, this.ReceiveWithRetryToolStripMenuItem });
		this.ReceiveToolStripMenuItem.Name = "ReceiveToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem receiveToolStripMenuItem = this.ReceiveToolStripMenuItem;
		size = new System.Drawing.Size(59, 20);
		receiveToolStripMenuItem.Size = size;
		this.ReceiveToolStripMenuItem.Text = "Receive";
		this.ReceiveSimplexToolStripMenuItem.Name = "ReceiveSimplexToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem receiveSimplexToolStripMenuItem = this.ReceiveSimplexToolStripMenuItem;
		size = new System.Drawing.Size(150, 22);
		receiveSimplexToolStripMenuItem.Size = size;
		this.ReceiveSimplexToolStripMenuItem.Text = "Simplex";
		this.ReceiveFromWAVFileToolStripMenuItem.Name = "ReceiveFromWAVFileToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem receiveFromWAVFileToolStripMenuItem = this.ReceiveFromWAVFileToolStripMenuItem;
		size = new System.Drawing.Size(150, 22);
		receiveFromWAVFileToolStripMenuItem.Size = size;
		this.ReceiveFromWAVFileToolStripMenuItem.Text = "From WAV File";
		this.ReceiveWithRetryToolStripMenuItem.Name = "ReceiveWithRetryToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem receiveWithRetryToolStripMenuItem = this.ReceiveWithRetryToolStripMenuItem;
		size = new System.Drawing.Size(150, 22);
		receiveWithRetryToolStripMenuItem.Size = size;
		this.ReceiveWithRetryToolStripMenuItem.Text = "With Retry";
		this.SettingsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.InputDeviceToolStripMenuItem, this.OutputDeviceToolStripMenuItem });
		this.SettingsToolStripMenuItem.Name = "SettingsToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem = this.SettingsToolStripMenuItem;
		size = new System.Drawing.Size(61, 20);
		settingsToolStripMenuItem.Size = size;
		this.SettingsToolStripMenuItem.Text = "Settings";
		this.InputDeviceToolStripMenuItem.Name = "InputDeviceToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem inputDeviceToolStripMenuItem = this.InputDeviceToolStripMenuItem;
		size = new System.Drawing.Size(150, 22);
		inputDeviceToolStripMenuItem.Size = size;
		this.InputDeviceToolStripMenuItem.Text = "Input Device";
		this.OutputDeviceToolStripMenuItem.Name = "OutputDeviceToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem outputDeviceToolStripMenuItem = this.OutputDeviceToolStripMenuItem;
		size = new System.Drawing.Size(150, 22);
		outputDeviceToolStripMenuItem.Size = size;
		this.OutputDeviceToolStripMenuItem.Text = "Output Device";
		this.HelpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.にゃんToolStripMenuItem, this.AboutToolStripMenuItem });
		this.HelpToolStripMenuItem.Name = "HelpToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem = this.HelpToolStripMenuItem;
		size = new System.Drawing.Size(44, 20);
		helpToolStripMenuItem.Size = size;
		this.HelpToolStripMenuItem.Text = "Help";
		this.にゃんToolStripMenuItem.Name = "にゃんToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.にゃんToolStripMenuItem;
		size = new System.Drawing.Size(113, 22);
		toolStripMenuItem.Size = size;
		this.にゃんToolStripMenuItem.Text = "にゃ～ん";
		this.AboutToolStripMenuItem.Name = "AboutToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem = this.AboutToolStripMenuItem;
		size = new System.Drawing.Size(113, 22);
		aboutToolStripMenuItem.Size = size;
		this.AboutToolStripMenuItem.Text = "About";
		this.SendSimplexButton.AllowDrop = true;
		System.Windows.Forms.Button sendSimplexButton = this.SendSimplexButton;
		location = new System.Drawing.Point(16, 24);
		sendSimplexButton.Location = location;
		this.SendSimplexButton.Name = "SendSimplexButton";
		System.Windows.Forms.Button sendSimplexButton2 = this.SendSimplexButton;
		size = new System.Drawing.Size(104, 32);
		sendSimplexButton2.Size = size;
		this.SendSimplexButton.TabIndex = 0;
		this.SendSimplexButton.Text = "Send Simplex";
		this.SendSimplexButton.UseVisualStyleBackColor = true;
		this.SendGroupBox.Controls.Add(this.SendToWAVFileButton);
		this.SendGroupBox.Controls.Add(this.SendWithRetryButton);
		this.SendGroupBox.Controls.Add(this.SendSimplexButton);
		System.Windows.Forms.GroupBox sendGroupBox = this.SendGroupBox;
		location = new System.Drawing.Point(8, 64);
		sendGroupBox.Location = location;
		this.SendGroupBox.Name = "SendGroupBox";
		System.Windows.Forms.GroupBox sendGroupBox2 = this.SendGroupBox;
		size = new System.Drawing.Size(136, 152);
		sendGroupBox2.Size = size;
		this.SendGroupBox.TabIndex = 0;
		this.SendGroupBox.TabStop = false;
		this.SendGroupBox.Text = "Send";
		this.SendToWAVFileButton.AllowDrop = true;
		System.Windows.Forms.Button sendToWAVFileButton = this.SendToWAVFileButton;
		location = new System.Drawing.Point(16, 64);
		sendToWAVFileButton.Location = location;
		this.SendToWAVFileButton.Name = "SendToWAVFileButton";
		System.Windows.Forms.Button sendToWAVFileButton2 = this.SendToWAVFileButton;
		size = new System.Drawing.Size(104, 32);
		sendToWAVFileButton2.Size = size;
		this.SendToWAVFileButton.TabIndex = 1;
		this.SendToWAVFileButton.Text = "To WAV File";
		this.SendToWAVFileButton.UseVisualStyleBackColor = true;
		this.SendWithRetryButton.AllowDrop = true;
		System.Windows.Forms.Button sendWithRetryButton = this.SendWithRetryButton;
		location = new System.Drawing.Point(16, 104);
		sendWithRetryButton.Location = location;
		this.SendWithRetryButton.Name = "SendWithRetryButton";
		System.Windows.Forms.Button sendWithRetryButton2 = this.SendWithRetryButton;
		size = new System.Drawing.Size(104, 32);
		sendWithRetryButton2.Size = size;
		this.SendWithRetryButton.TabIndex = 2;
		this.SendWithRetryButton.Text = "Send w/ ARQ";
		this.SendWithRetryButton.UseVisualStyleBackColor = true;
		this.ReceiveGroupBox.Controls.Add(this.ReceiveFromWAVFileButton);
		this.ReceiveGroupBox.Controls.Add(this.ReceiveWithRetryButton);
		this.ReceiveGroupBox.Controls.Add(this.ReceiveSimplexButton);
		System.Windows.Forms.GroupBox receiveGroupBox = this.ReceiveGroupBox;
		location = new System.Drawing.Point(152, 64);
		receiveGroupBox.Location = location;
		this.ReceiveGroupBox.Name = "ReceiveGroupBox";
		System.Windows.Forms.GroupBox receiveGroupBox2 = this.ReceiveGroupBox;
		size = new System.Drawing.Size(136, 152);
		receiveGroupBox2.Size = size;
		this.ReceiveGroupBox.TabIndex = 1;
		this.ReceiveGroupBox.TabStop = false;
		this.ReceiveGroupBox.Text = "Receive";
		this.ReceiveFromWAVFileButton.AllowDrop = true;
		System.Windows.Forms.Button receiveFromWAVFileButton = this.ReceiveFromWAVFileButton;
		location = new System.Drawing.Point(16, 64);
		receiveFromWAVFileButton.Location = location;
		this.ReceiveFromWAVFileButton.Name = "ReceiveFromWAVFileButton";
		System.Windows.Forms.Button receiveFromWAVFileButton2 = this.ReceiveFromWAVFileButton;
		size = new System.Drawing.Size(104, 32);
		receiveFromWAVFileButton2.Size = size;
		this.ReceiveFromWAVFileButton.TabIndex = 1;
		this.ReceiveFromWAVFileButton.Text = "From WAV File";
		this.ReceiveFromWAVFileButton.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button receiveWithRetryButton = this.ReceiveWithRetryButton;
		location = new System.Drawing.Point(16, 104);
		receiveWithRetryButton.Location = location;
		this.ReceiveWithRetryButton.Name = "ReceiveWithRetryButton";
		System.Windows.Forms.Button receiveWithRetryButton2 = this.ReceiveWithRetryButton;
		size = new System.Drawing.Size(104, 32);
		receiveWithRetryButton2.Size = size;
		this.ReceiveWithRetryButton.TabIndex = 2;
		this.ReceiveWithRetryButton.Text = "Receive w/ ARQ";
		this.ReceiveWithRetryButton.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button receiveSimplexButton = this.ReceiveSimplexButton;
		location = new System.Drawing.Point(16, 24);
		receiveSimplexButton.Location = location;
		this.ReceiveSimplexButton.Name = "ReceiveSimplexButton";
		System.Windows.Forms.Button receiveSimplexButton2 = this.ReceiveSimplexButton;
		size = new System.Drawing.Size(104, 32);
		receiveSimplexButton2.Size = size;
		this.ReceiveSimplexButton.TabIndex = 0;
		this.ReceiveSimplexButton.Text = "Receive Simplex";
		this.ReceiveSimplexButton.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		System.Windows.Forms.TextBox fileNameTextBox = this.FileNameTextBox;
		location = new System.Drawing.Point(40, 248);
		fileNameTextBox.Location = location;
		this.FileNameTextBox.Name = "FileNameTextBox";
		this.FileNameTextBox.ReadOnly = true;
		System.Windows.Forms.TextBox fileNameTextBox2 = this.FileNameTextBox;
		size = new System.Drawing.Size(248, 19);
		fileNameTextBox2.Size = size;
		this.FileNameTextBox.TabIndex = 3;
		System.Windows.Forms.TextBox infoTextBox = this.InfoTextBox;
		location = new System.Drawing.Point(40, 272);
		infoTextBox.Location = location;
		this.InfoTextBox.Name = "InfoTextBox";
		this.InfoTextBox.ReadOnly = true;
		System.Windows.Forms.TextBox infoTextBox2 = this.InfoTextBox;
		size = new System.Drawing.Size(248, 19);
		infoTextBox2.Size = size;
		this.InfoTextBox.TabIndex = 3;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(8, 248);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(24, 12);
		label2.Size = size;
		this.Label1.TabIndex = 4;
		this.Label1.Text = "File";
		this.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.StopButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button stopButton = this.StopButton;
		location = new System.Drawing.Point(480, 328);
		stopButton.Location = location;
		this.StopButton.Name = "StopButton";
		System.Windows.Forms.Button stopButton2 = this.StopButton;
		size = new System.Drawing.Size(72, 23);
		stopButton2.Size = size;
		this.StopButton.TabIndex = 2;
		this.StopButton.Text = "Stop";
		this.StopButton.UseVisualStyleBackColor = true;
		this.Timer1.Interval = 10;
		this.PictureBox1.BackColor = System.Drawing.Color.Black;
		this.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(8, 296);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		size = new System.Drawing.Size(280, 24);
		pictureBox2.Size = size;
		this.PictureBox1.TabIndex = 5;
		this.PictureBox1.TabStop = false;
		this.ComboBoxSpeed.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBoxSpeed.FormattingEnabled = true;
		this.ComboBoxSpeed.Items.AddRange(new object[5] { "300bps(V.21)", "600bps(V.23)", "1200bps(V.23)", "2400bps(V.26)", "75bps(test)" });
		System.Windows.Forms.ComboBox comboBoxSpeed = this.ComboBoxSpeed;
		location = new System.Drawing.Point(64, 32);
		comboBoxSpeed.Location = location;
		this.ComboBoxSpeed.Name = "ComboBoxSpeed";
		System.Windows.Forms.ComboBox comboBoxSpeed2 = this.ComboBoxSpeed;
		size = new System.Drawing.Size(121, 20);
		comboBoxSpeed2.Size = size;
		this.ComboBoxSpeed.TabIndex = 6;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(8, 32);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(36, 12);
		label4.Size = size;
		this.Label2.TabIndex = 4;
		this.Label2.Text = "Speed";
		this.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.PictureBox2.BackColor = System.Drawing.Color.Black;
		System.Windows.Forms.PictureBox pictureBox3 = this.PictureBox2;
		location = new System.Drawing.Point(296, 64);
		pictureBox3.Location = location;
		this.PictureBox2.Name = "PictureBox2";
		System.Windows.Forms.PictureBox pictureBox4 = this.PictureBox2;
		size = new System.Drawing.Size(256, 256);
		pictureBox4.Size = size;
		this.PictureBox2.TabIndex = 7;
		this.PictureBox2.TabStop = false;
		this.PictureBoxLevelMeter.BackColor = System.Drawing.Color.Black;
		this.PictureBoxLevelMeter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.PictureBox pictureBoxLevelMeter = this.PictureBoxLevelMeter;
		location = new System.Drawing.Point(296, 32);
		pictureBoxLevelMeter.Location = location;
		this.PictureBoxLevelMeter.Name = "PictureBoxLevelMeter";
		System.Windows.Forms.PictureBox pictureBoxLevelMeter2 = this.PictureBoxLevelMeter;
		size = new System.Drawing.Size(256, 24);
		pictureBoxLevelMeter2.Size = size;
		this.PictureBoxLevelMeter.TabIndex = 8;
		this.PictureBoxLevelMeter.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 12f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(561, 361);
		this.ClientSize = size;
		this.Controls.Add(this.PictureBoxLevelMeter);
		this.Controls.Add(this.PictureBox2);
		this.Controls.Add(this.ComboBoxSpeed);
		this.Controls.Add(this.PictureBox1);
		this.Controls.Add(this.StopButton);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.InfoTextBox);
		this.Controls.Add(this.FileNameTextBox);
		this.Controls.Add(this.ReceiveGroupBox);
		this.Controls.Add(this.SendGroupBox);
		this.Controls.Add(this.MenuStrip1);
		this.MainMenuStrip = this.MenuStrip1;
		this.MaximizeBox = false;
		size = new System.Drawing.Size(313, 327);
		this.MinimumSize = size;
		this.Name = "MainForm";
		this.Text = "PetitModem";
		this.MenuStrip1.ResumeLayout(false);
		this.MenuStrip1.PerformLayout();
		this.SendGroupBox.ResumeLayout(false);
		this.ReceiveGroupBox.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBoxLevelMeter).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	[DllImport("winmm.dll")]
	public static extern MMRESULT waveInOpen(ref IntPtr phwi, int uDeviceID, ref WAVEFORMATEX pwfx, IntPtr dwCallback, IntPtr dwCallbackInstance, WaveInOutOpenFlags fdwOpen);

	[DllImport("winmm.dll")]
	public static extern MMRESULT waveInClose(IntPtr hwi);

	[DllImport("winmm.dll")]
	public static extern MMRESULT waveInPrepareHeader(IntPtr hwi, IntPtr pwh, uint cbwh);

	[DllImport("winmm.dll")]
	public static extern MMRESULT waveInAddBuffer(IntPtr hwi, IntPtr pwh, uint cbwh);

	[DllImport("winmm.dll")]
	public static extern MMRESULT waveInUnprepareHeader(IntPtr hwi, IntPtr pwh, uint cbwh);

	[DllImport("winmm.dll")]
	public static extern MMRESULT waveInStart(IntPtr hwi);

	[DllImport("winmm.dll")]
	public static extern MMRESULT waveInStop(IntPtr hwi);

	[DllImport("winmm.dll")]
	public static extern MMRESULT waveInReset(IntPtr hwi);

	[DllImport("winmm.dll")]
	public static extern MMRESULT waveInGetPosition(IntPtr hwi, ref MmTime pmmt, uint cbmmt);

	[DllImport("winmm.dll")]
	public static extern int waveInGetNumDevs();

	[DllImport("winmm.dll")]
	public static extern int waveInGetDevCaps(int uDeviceID, ref WAVEINCAPS pwoc, int cbwoc);

	[DllImport("winmm.dll")]
	public static extern MMRESULT waveOutOpen(ref IntPtr phwo, int uDeviceID, ref WAVEFORMATEX pwfx, IntPtr dwCallback, IntPtr dwCallbackInstance, WaveInOutOpenFlags fdwOpen);

	[DllImport("winmm.dll")]
	public static extern MMRESULT waveOutClose(IntPtr hwo);

	[DllImport("winmm.dll")]
	public static extern MMRESULT waveOutPrepareHeader(IntPtr hwo, IntPtr pwh, uint cbwh);

	[DllImport("winmm.dll")]
	public static extern MMRESULT waveOutWrite(IntPtr hwo, IntPtr pwh, uint cbwh);

	[DllImport("winmm.dll")]
	public static extern MMRESULT waveOutUnprepareHeader(IntPtr hwo, IntPtr pwh, uint cbwh);

	[DllImport("winmm.dll")]
	public static extern MMRESULT waveOutReset(IntPtr hwo);

	[DllImport("winmm.dll")]
	public static extern int waveOutGetNumDevs();

	[DllImport("winmm.dll")]
	public static extern int waveOutGetDevCaps(int uDeviceID, ref WAVEOUTCAPS pwoc, int cbwoc);

	private void MainForm_Load(object sender, EventArgs e)
	{
		Icon = Resources.petitmodem;
		StopButton.Enabled = false;
		CalcCRCTable();
		Text = Application.ProductName;
		ComboBoxSpeed.SelectedIndex = 3;
		eyediagram = new Bitmap(256, 256);
		blackbmp = new Bitmap(256, 256);
		levelmeter = new Bitmap(256, 24);
		using (Graphics graphics = Graphics.FromImage(blackbmp))
		{
			graphics.Clear(Color.Black);
		}
		fadeattr = new ImageAttributes();
		ColorMatrix colorMatrix = new ColorMatrix(new float[5][]
		{
			new float[5] { 1f, 0f, 0f, 0f, 0f },
			new float[5] { 0f, 1f, 0f, 0f, 0f },
			new float[5] { 0f, 0f, 1f, 0f, 0f },
			new float[5] { 0f, 0f, 0f, 0.1f, 0f },
			new float[5] { 0f, 0f, 0f, 0f, 1f }
		});
		fadeattr.SetColorMatrix(colorMatrix);
		PictureBox2.Image = eyediagram;
		PictureBoxLevelMeter.Image = levelmeter;
		InputDeviceID = WAVE_MAPPER;
		OutputDeviceID = WAVE_MAPPER;
		Application.Idle += Application_Idle;
	}

	private void Application_Idle(object sender, EventArgs e)
	{
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 960)
		{
			OnRecord(m.WParam, m.LParam);
			m.Result = IntPtr.Zero;
		}
		else if (m.Msg == 957)
		{
			OnPlay(m.WParam, m.LParam);
			m.Result = IntPtr.Zero;
		}
		else
		{
			base.WndProc(ref m);
		}
	}

	public void OnRecord(IntPtr hwi, IntPtr whptr)
	{
		if (wi_filest == null && wi_handle == IntPtr.Zero)
		{
			return;
		}
		if (wi_handle != IntPtr.Zero)
		{
			if (hwi != wi_handle || wi_ptrs == null || Array.IndexOf(wi_ptrs, whptr) < 0)
			{
				return;
			}
		}
		byte[] array = new byte[0];
		checked
		{
			if (wi_filest != null)
			{
				array = new byte[4096];
				int num = wi_filest.Read(array, 0, array.Length);
				if (num > 0)
				{
					array = (byte[])Utils.CopyArray(array, new byte[num - 1 + 1]);
				}
				else
				{
					array = new byte[0];
					wi_fileactive = false;
				}
			}
			else if (wi_handle != IntPtr.Zero)
			{
				array = new byte[Marshal.ReadInt32(whptr, 8) - 1 + 1];
				Marshal.Copy(Marshal.ReadIntPtr(whptr, 0), array, 0, array.Length);
				Marshal.WriteInt32(whptr, 8, 0);
				MMRESULT mMRESULT = waveInAddBuffer(hwi, whptr, (uint)Marshal.SizeOf(typeof(WAVEHDR)));
			}
			int num2 = unchecked(array.Count() / wi_fmt.nBlockAlign);
			switch (wi_mode)
			{
			case ModulationType.FSK75bps:
			case ModulationType.FSK300bps_1080Hz:
			case ModulationType.FSK300bps_1750Hz:
			case ModulationType.FSK600bps:
			case ModulationType.FSK1200bps:
			{
				int num18 = num2 - 1;
				for (int k = 0; k <= num18; k++)
				{
					double num19 = 0.0;
					double num20 = 0.0;
					double num21 = 0.0;
					double num22 = 0.0;
					double num23 = 0.0;
					if (wi_fmt.wBitsPerSample == 8)
					{
						num19 = (double)(array[k * wi_fmt.nBlockAlign] - 128) / 128.0;
					}
					else if (wi_fmt.wBitsPerSample == 16)
					{
						num19 = (double)BitConverter.ToInt16(array, k * wi_fmt.nBlockAlign) / 32768.0;
					}
					wi_level = (wi_level * 2047.0 + num19 * num19 * 2.0) / 2048.0;
					if (wi_level > 1.0)
					{
						wi_level = 1.0;
					}
					if (wi_level < 1.0 / 256.0)
					{
						wi_level = 1.0 / 256.0;
					}
					wi_autogain = 1.0 / Math.Sqrt(wi_level);
					if (wi_resample > 1)
					{
						double num24 = (0.0 - wi_iir[0]) * wi_dd[0] - wi_iir[1] * wi_dd[1] + wi_iir[2] * num19 + wi_iir[3] * wi_dd[2] + wi_iir[4] * wi_dd[3];
						wi_dd[3] = wi_dd[2];
						wi_dd[2] = num19;
						wi_dd[1] = wi_dd[0];
						wi_dd[0] = num24;
						num19 = num24;
						wi_resamplecount++;
						if (wi_resamplecount < wi_resample)
						{
							continue;
						}
						wi_resamplecount = 0;
					}
					while (wi_dd_1.Count < wi_fir.Count)
					{
						wi_dd_1.Add(0.0);
					}
					wi_dd_1.Add(num19);
					while (wi_dd_1.Count > wi_fir.Count)
					{
						wi_dd_1.RemoveAt(0);
					}
					num21 = 0.0;
					num20 = 0.0;
					num23 = 0.0;
					num22 = 0.0;
					int num25 = wi_fir.Count - 1;
					for (int l = 0; l <= num25; l++)
					{
						double num26 = wi_fir[l] * wi_dd_1[l];
						num20 += num26 * Math.Sin((wi_timecount - (double)l) * wi_omega_m);
						num21 += num26 * Math.Cos((wi_timecount - (double)l) * wi_omega_m);
						num22 += num26 * Math.Sin((wi_timecount - (double)l) * wi_omega_s);
						num23 += num26 * Math.Cos((wi_timecount - (double)l) * wi_omega_s);
					}
					double num27 = num20 * num20 + num21 * num21;
					double num28 = num22 * num22 + num23 * num23;
					if (wi_dmk < num27)
					{
						wi_dmk = num27;
					}
					else
					{
						wi_dmk *= 0.999;
					}
					if (wi_dsp < num28)
					{
						wi_dsp = num28;
					}
					else
					{
						wi_dsp *= 0.999;
					}
					double num29 = (num27 - num28 - wi_dmk / 2.0 + wi_dsp / 2.0) / (wi_dmk + wi_dsp + 0.0001) * 2.0;
					Color red2 = Color.Red;
					wi_timecount += 1.0;
					if (wi_timecount >= (double)wi_fmt.nSamplesPerSec / (double)wi_resample)
					{
						wi_timecount -= (double)wi_fmt.nSamplesPerSec / (double)wi_resample;
					}
					wi_bittime += 1.0;
					if (wi_bittime - 1.0 < wi_symbolwidth / 2.0 && wi_bittime >= wi_symbolwidth / 2.0)
					{
						wi_gardner_dv1 = num29 + (wi_dv - num29) * (wi_bittime - wi_symbolwidth / 2.0);
						WriteDiagram(-0.5, wi_gardner_dv1 / 2.0, Color.Orange);
					}
					else if (wi_bittime >= wi_symbolwidth)
					{
						double num30 = num29 + (wi_dv - num29) * (wi_bittime - wi_symbolwidth);
						wi_bittime += wi_gardner_dv1 * (num30 - wi_gardner_dv2) / 8.0 * wi_symbolwidth;
						wi_gardner_dv2 = num30;
						bool flag2 = false;
						int num31 = ((!(num29 < 0.0)) ? 1 : 0);
						if (wi_cbit == 0)
						{
							if (num31 == 0)
							{
								wi_data = 0;
								wi_cbit = 1;
								flag2 = true;
							}
						}
						else if (wi_cbit <= 8)
						{
							wi_data += num31 << wi_cbit - 1;
							wi_cbit++;
							flag2 = true;
						}
						else if (num31 == 1)
						{
							wi_recordbuf.Add((byte)wi_data);
							wi_cbit = 0;
							wi_data = 0;
							flag2 = true;
						}
						if (flag2)
						{
							WriteDiagram(0.0, num30 / 2.0, Color.Yellow);
						}
						wi_bittime -= wi_symbolwidth;
					}
					float num32 = (float)(wi_bittime / wi_symbolwidth);
					if ((double)num32 > 0.5)
					{
						num32 -= 1f;
					}
					WriteDiagram(num32, num29 / 2.0, red2);
					FadeDiagram(128);
					wi_dv = num29;
				}
				break;
			}
			case ModulationType.PSK2400bps:
			{
				int num3 = num2 - 1;
				for (int i = 0; i <= num3; i++)
				{
					double num4 = 0.0;
					if (wi_fmt.wBitsPerSample == 8)
					{
						num4 = (double)(array[i * wi_fmt.nBlockAlign] - 128) / 128.0;
					}
					else if (wi_fmt.wBitsPerSample == 16)
					{
						num4 = (double)BitConverter.ToInt16(array, i * wi_fmt.nBlockAlign) / 32768.0;
					}
					wi_level = (wi_level * 2047.0 + num4 * num4 * 2.0) / 2048.0;
					if (wi_level > 1.0)
					{
						wi_level = 1.0;
					}
					if (wi_level < 1.0 / 256.0)
					{
						wi_level = 1.0 / 256.0;
					}
					wi_autogain = 1.0 / Math.Sqrt(wi_level);
					num4 *= wi_autogain;
					double item = num4 * Math.Sin(wi_timecount * wi_omega_m);
					double item2 = num4 * Math.Cos(wi_timecount * wi_omega_m);
					wi_dc1.Add(item2);
					wi_ds1.Add(item);
					while (wi_dc1.Count > wi_fir.Count)
					{
						wi_dc1.RemoveAt(0);
					}
					while (wi_ds1.Count > wi_fir.Count)
					{
						wi_ds1.RemoveAt(0);
					}
					double num5 = 0.0;
					double num6 = 0.0;
					int num7 = wi_fir.Count - 1;
					for (int j = 0; j <= num7; j++)
					{
						num6 += wi_fir[j] * wi_dc1[wi_dc1.Count - wi_fir.Count + j];
						num5 += wi_fir[j] * wi_ds1[wi_ds1.Count - wi_fir.Count + j];
					}
					Color red = Color.Red;
					Color c = Color.Blue;
					wi_timecount += 1.0 - Math.PI * 2.0 * wi_d_omega / (double)wi_fmt.nSamplesPerSec / wi_omega_m;
					wi_bittime += 1.0;
					if (wi_bittime - 1.0 < wi_symbolwidth / 2.0 && wi_bittime > wi_symbolwidth / 2.0)
					{
						double num8 = num6 + (wi_vc - num6) * (wi_bittime - wi_symbolwidth / 2.0);
						double num9 = num5 + (wi_vs - num5) * (wi_bittime - wi_symbolwidth / 2.0);
						wi_gardner_s1 = num9 * Math.Cos(Math.PI / 8.0) + num8 * Math.Sin(Math.PI / 8.0);
						wi_gardner_c1 = num8 * Math.Cos(Math.PI / 8.0) - num9 * Math.Sin(Math.PI / 8.0);
						c = Color.Aqua;
					}
					else if (wi_bittime >= wi_symbolwidth)
					{
						double num10 = num6 + (wi_vc - num6) * (wi_bittime - wi_symbolwidth);
						double num11 = num5 + (wi_vs - num5) * (wi_bittime - wi_symbolwidth);
						wi_bittime += (wi_gardner_s1 * (num11 - wi_gardner_s2) + wi_gardner_c1 * (num10 - wi_gardner_c2)) / 8.0 * wi_symbolwidth;
						wi_gardner_s2 = (num10 + num11) / Math.Sqrt(2.0);
						wi_gardner_c2 = (num10 - num11) / Math.Sqrt(2.0);
						double num12 = Math.Atan2(num11, num10);
						double num13;
						for (num13 = (num12 / Math.PI / 2.0 + 1.0) * 8.0; num13 > 0.5; num13 -= 1.0)
						{
						}
						double num14 = (num12 - wi_r) / Math.PI / 2.0;
						wi_r = num12;
						while (num14 > 1.0)
						{
							num14 -= 1.0;
						}
						for (; num14 < 0.0; num14 += 1.0)
						{
						}
						int num15;
						double num16;
						if (num14 < 0.25)
						{
							num15 = 0;
							num16 = num14 - 0.125;
						}
						else if (num14 < 0.5)
						{
							num15 = 2;
							num16 = num14 - 0.375;
						}
						else if (num14 < 0.75)
						{
							num15 = 3;
							num16 = num14 - 0.625;
						}
						else
						{
							num15 = 1;
							num16 = num14 - 0.875;
						}
						bool flag = false;
						if (wi_cbit == 0)
						{
							if (num15 == 0 || num15 == 2)
							{
								wi_data = (num15 & 2) >> 1;
								wi_cbit = 1;
								flag = true;
							}
						}
						else if (wi_cbit < 7)
						{
							wi_data += num15 << wi_cbit;
							wi_cbit += 2;
							flag = true;
						}
						else if (num15 == 2 || num15 == 3)
						{
							wi_data += (num15 & 1) << 7;
							wi_recordbuf.Add((byte)wi_data);
							wi_cbit = 0;
							wi_data = 0;
							flag = true;
						}
						if (flag)
						{
							wi_d_omega += num16 * 10.0 + num13 / 2000.0;
							if (wi_d_omega > 7.0)
							{
								wi_d_omega = 7.0;
							}
							if (wi_d_omega < -7.0)
							{
								wi_d_omega = -7.0;
							}
							WriteDiagram(num10 * 1.5, num11 * 1.5, Color.White);
						}
						else
						{
							c = Color.Aqua;
						}
						wi_bittime -= wi_symbolwidth;
						unchecked
						{
							wi_bittime2 = checked(wi_bittime2 + 1) % 2;
							if (wi_bittime < 0.0 - wi_symbolwidth)
							{
								wi_bittime = 0.0 - wi_symbolwidth;
							}
						}
					}
					float num17 = (float)(wi_bittime / wi_symbolwidth + (double)wi_bittime2);
					WriteDiagram(num17 - 1f, num5 / 2.0 + 0.5, Color.Orange);
					WriteDiagram(num17 - 1f, num6 / 2.0 - 0.5, Color.Red);
					WriteDiagram(num6 * 1.5, num5 * 1.5, c);
					FadeDiagram(1024);
					if (wi_bittime < 0.0 - wi_symbolwidth)
					{
						wi_bittime = 0.0 - wi_symbolwidth;
					}
					wi_vs = num5;
					wi_vc = num6;
				}
				break;
			}
			default:
				throw new Exception();
			}
		}
	}

	private void WriteDiagram(double x, double y, Color c)
	{
		x = x * 128.0 + 128.0;
		if (x < 0.0)
		{
			x = 0.0;
		}
		if (x > 255.0)
		{
			x = 255.0;
		}
		y = y * 128.0 + 128.0;
		if (y < 0.0)
		{
			y = 0.0;
		}
		if (y > 255.0)
		{
			y = 255.0;
		}
		checked
		{
			eyediagram.SetPixel((int)Math.Round(x), (int)Math.Round(y), c);
			PictureBox2.Invalidate();
		}
	}

	private void FadeDiagram(int count)
	{
		checked
		{
			diagramcount++;
			if (diagramcount > count)
			{
				diagramcount = 0L;
				using (Graphics graphics = Graphics.FromImage(eyediagram))
				{
					Bitmap image = blackbmp;
					Rectangle destRect = new Rectangle(0, 0, 256, 256);
					graphics.DrawImage(image, destRect, 0, 0, 256, 256, GraphicsUnit.Pixel, fadeattr);
				}
				PictureBox2.Invalidate();
			}
		}
	}

	private void InitRecord(IntPtr windowhandle, ModulationType mode, string filename = null)
	{
		checked
		{
			if (filename != null)
			{
				if (windowhandle != IntPtr.Zero)
				{
					throw new Exception();
				}
				if (wi_filest != null)
				{
					wi_filest.Dispose();
				}
				wi_filest = new FileStream(filename, FileMode.Open, FileAccess.Read);
				byte[] array = new byte[44];
				int num;
				for (int i = 0; i < 44; i += num)
				{
					num = wi_filest.Read(array, i, 44 - i);
					if (num == 0)
					{
						throw new Exception();
					}
				}
				if (Operators.CompareString(Encoding.ASCII.GetString(array, 0, 4), "RIFF", TextCompare: false) != 0)
				{
					throw new Exception();
				}
				uint num2 = BitConverter.ToUInt32(array, 4);
				if (Operators.CompareString(Encoding.ASCII.GetString(array, 8, 4), "WAVE", TextCompare: false) != 0)
				{
					throw new Exception();
				}
				if (Operators.CompareString(Encoding.ASCII.GetString(array, 12, 4), "fmt ", TextCompare: false) != 0)
				{
					throw new Exception();
				}
				if (unchecked((ulong)BitConverter.ToUInt32(array, 16)) != 16)
				{
					throw new Exception();
				}
				wi_fmt.wFormatTag = BitConverter.ToUInt16(array, 20);
				wi_fmt.nChannels = BitConverter.ToUInt16(array, 22);
				wi_fmt.nSamplesPerSec = BitConverter.ToUInt32(array, 24);
				wi_fmt.nAvgBytesPerSec = BitConverter.ToUInt32(array, 28);
				wi_fmt.nBlockAlign = BitConverter.ToUInt16(array, 32);
				wi_fmt.wBitsPerSample = BitConverter.ToUInt16(array, 34);
				if (Operators.CompareString(Encoding.ASCII.GetString(array, 36, 4), "data", TextCompare: false) != 0)
				{
					throw new Exception();
				}
				wi_filedatasize = BitConverter.ToUInt32(array, 40);
				wi_fileactive = true;
			}
			else
			{
				wi_fmt = default(WAVEFORMATEX);
				wi_fmt.wFormatTag = 1;
				wi_fmt.nChannels = 1;
				wi_fmt.nSamplesPerSec = 11025u;
				wi_fmt.wBitsPerSample = 16;
				wi_fmt.SetAutoParams();
				IntPtr dwCallbackInstance = default(IntPtr);
				MMRESULT mMRESULT = waveInOpen(ref wi_handle, InputDeviceID, ref wi_fmt, windowhandle, dwCallbackInstance, WaveInOutOpenFlags.CALLBACK_WINDOW);
				if (mMRESULT != MMRESULT.MMSYSERR_NOERROR)
				{
					throw new Exception(mMRESULT.ToString());
				}
				int num3 = wi_ptrs.Length - 1;
				for (int j = 0; j <= num3; j++)
				{
					WAVEHDR wAVEHDR = new WAVEHDR();
					wAVEHDR = new WAVEHDR();
					wAVEHDR.dwBufferLength = 4096u;
					wAVEHDR.dwBytesRecorded = 0u;
					wAVEHDR.dwFlags = (WaveHdrFlags)0u;
					ref IntPtr dwUser = ref wAVEHDR.dwUser;
					dwUser = new IntPtr(j);
					wAVEHDR.lpData = Marshal.AllocHGlobal((int)wAVEHDR.dwBufferLength);
					ref IntPtr reference = ref wi_ptrs[j];
					reference = Marshal.AllocHGlobal(Marshal.SizeOf((object)wAVEHDR));
					Marshal.StructureToPtr((object)wAVEHDR, wi_ptrs[j], false);
					mMRESULT = waveInPrepareHeader(wi_handle, wi_ptrs[j], (uint)Marshal.SizeOf((object)wAVEHDR));
					if (mMRESULT != MMRESULT.MMSYSERR_NOERROR)
					{
						throw new Exception(mMRESULT.ToString());
					}
				}
				mMRESULT = waveInReset(wi_handle);
				if (mMRESULT != MMRESULT.MMSYSERR_NOERROR)
				{
					throw new Exception(mMRESULT.ToString());
				}
				Thread.Sleep(500);
				int num4 = wi_ptrs.Count() - 1;
				for (int k = 0; k <= num4; k++)
				{
					Marshal.WriteInt32(wi_ptrs[k], 8, 0);
					mMRESULT = waveInAddBuffer(wi_handle, wi_ptrs[k], (uint)Marshal.SizeOf(typeof(WAVEHDR)));
					if (mMRESULT != MMRESULT.MMSYSERR_NOERROR)
					{
						throw new Exception(mMRESULT.ToString());
					}
				}
				mMRESULT = waveInStart(wi_handle);
				if (mMRESULT != MMRESULT.MMSYSERR_NOERROR)
				{
					throw new Exception(mMRESULT.ToString());
				}
			}
			wi_mode = mode;
			wi_recordbuf.Clear();
			wi_cbit = 0;
			wi_timecount = 0.0;
			wi_d_omega = 0.0;
			wi_data = 0;
			wi_bittime = 0.0;
			wi_ted = 0.0;
			wi_dmk = 0.0;
			wi_dsp = 0.0;
			wi_dv = 0.0;
			wi_vs = 0.0;
			wi_vc = 0.0;
			wi_gardner_c1 = 0.0;
			wi_gardner_c2 = 0.0;
			wi_gardner_s1 = 0.0;
			wi_gardner_s2 = 0.0;
			wi_gardner_dv1 = 0.0;
			wi_gardner_dv2 = 0.0;
			wi_bittime2 = 0;
			wi_r = 0.0;
			wi_resamplecount = 0;
			wi_fir.Clear();
			wi_level = 0.0;
			diagramcount = 0L;
			using (Graphics graphics = Graphics.FromImage(eyediagram))
			{
				graphics.FillRectangle(Brushes.Black, 0, 0, 256, 256);
			}
			switch (wi_mode)
			{
			case ModulationType.FSK75bps:
				states.rcv_framesize = 10;
				wi_resample = 5;
				wi_iir.AddRange(iir_lpf_11025_2205);
				wi_symbolwidth = (double)wi_fmt.nSamplesPerSec / 75.0 / 5.0;
				wi_omega_m = Math.PI * 780.0 / (double)wi_fmt.nSamplesPerSec * 5.0;
				wi_omega_s = Math.PI * 900.0 / (double)wi_fmt.nSamplesPerSec * 5.0;
				wi_fir.Clear();
				wi_fir.AddRange(CreateRaisedCosineFirTable(2205u, 75, 1.0));
				break;
			case ModulationType.FSK300bps_1080Hz:
				states.rcv_framesize = 53;
				wi_resample = 1;
				wi_symbolwidth = (double)wi_fmt.nSamplesPerSec / 300.0;
				wi_omega_m = Math.PI * 1960.0 / (double)wi_fmt.nSamplesPerSec;
				wi_omega_s = Math.PI * 2360.0 / (double)wi_fmt.nSamplesPerSec;
				wi_fir.Clear();
				wi_fir.AddRange(CreateRaisedCosineFirTable(wi_fmt.nSamplesPerSec, 300, 1.0));
				break;
			case ModulationType.FSK300bps_1750Hz:
				states.rcv_framesize = 53;
				wi_resample = 1;
				wi_symbolwidth = (double)wi_fmt.nSamplesPerSec / 300.0;
				wi_omega_m = Math.PI * 3300.0 / (double)wi_fmt.nSamplesPerSec;
				wi_omega_s = Math.PI * 3700.0 / (double)wi_fmt.nSamplesPerSec;
				wi_fir.Clear();
				wi_fir.AddRange(CreateRaisedCosineFirTable(wi_fmt.nSamplesPerSec, 300, 1.0));
				break;
			case ModulationType.FSK600bps:
				states.rcv_framesize = 112;
				wi_resample = 1;
				wi_symbolwidth = (double)wi_fmt.nSamplesPerSec / 600.0;
				wi_omega_m = Math.PI * 2600.0 / (double)wi_fmt.nSamplesPerSec;
				wi_omega_s = Math.PI * 3400.0 / (double)wi_fmt.nSamplesPerSec;
				wi_fir.Clear();
				wi_fir.AddRange(CreateRaisedCosineFirTable(wi_fmt.nSamplesPerSec, 600, 1.0));
				break;
			case ModulationType.FSK1200bps:
				states.rcv_framesize = 229;
				wi_resample = 1;
				wi_symbolwidth = (double)wi_fmt.nSamplesPerSec / 1200.0;
				wi_omega_m = Math.PI * 2600.0 / (double)wi_fmt.nSamplesPerSec;
				wi_omega_s = Math.PI * 4200.0 / (double)wi_fmt.nSamplesPerSec;
				wi_fir.Clear();
				wi_fir.AddRange(CreateRaisedCosineFirTable(wi_fmt.nSamplesPerSec, 1200, 0.8));
				break;
			case ModulationType.PSK2400bps:
				states.rcv_framesize = 460;
				wi_resample = 1;
				wi_symbolwidth = (double)wi_fmt.nSamplesPerSec / 1200.0;
				wi_omega_m = Math.PI * 3600.0 / (double)wi_fmt.nSamplesPerSec;
				wi_fir.Clear();
				wi_fir.AddRange(rrc_11025_1200_08);
				break;
			default:
				throw new Exception();
			}
			while (wi_ds1.Count < wi_fir.Count)
			{
				wi_ds1.Add(0.0);
				wi_dc1.Add(0.0);
				wi_ds2.Add(0.0);
				wi_dc2.Add(0.0);
			}
			while (wi_dd.Count < wi_iir.Count)
			{
				wi_dd.Add(0.0);
			}
		}
	}

	private double[] CreateRaisedCosineFirTable(uint samplerate, int symbolrate, double rolloff)
	{
		List<double> list = new List<double>();
		list.Add(1.0);
		int num = 1;
		while (true)
		{
			double num2 = Math.Sin(Math.PI * (double)num * (double)symbolrate / (double)samplerate) / (Math.PI * (double)num * (double)symbolrate / (double)samplerate);
			double num3 = Math.Cos(Math.PI * (double)num * (double)symbolrate / (double)samplerate * rolloff);
			double num4 = 2.0 * rolloff * (double)num * (double)symbolrate / (double)samplerate;
			double item = ((num3 != 0.0) ? (num2 * num3 / (1.0 - num4 * num4)) : (Math.PI * num2 / 4.0));
			list.Insert(0, item);
			list.Add(item);
			if ((double)num > (double)samplerate / (double)symbolrate && 1.0 / (Math.PI * (double)num * (double)symbolrate / (double)samplerate) / (num4 * num4 - 1.0) < 0.01)
			{
				break;
			}
			num = checked(num + 1);
		}
		return list.ToArray();
	}

	private void StopRecord()
	{
		checked
		{
			if (wi_filest != null)
			{
				wi_filest.Close();
				wi_filest = null;
			}
			else
			{
				if (!(wi_handle != IntPtr.Zero))
				{
					return;
				}
				MMRESULT mMRESULT = waveInReset(wi_handle);
				if (mMRESULT != MMRESULT.MMSYSERR_NOERROR)
				{
					throw new Exception(mMRESULT.ToString());
				}
				int num = wi_ptrs.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					do
					{
						Thread.Sleep(10);
						mMRESULT = waveInUnprepareHeader(wi_handle, wi_ptrs[i], (uint)Marshal.SizeOf(typeof(WAVEHDR)));
					}
					while (mMRESULT == MMRESULT.WAVERR_STILLPLAYING);
					Marshal.FreeHGlobal(Marshal.ReadIntPtr(wi_ptrs[i], 0));
					Marshal.FreeHGlobal(wi_ptrs[i]);
					ref IntPtr reference = ref wi_ptrs[i];
					reference = IntPtr.Zero;
				}
				mMRESULT = waveInClose(wi_handle);
				if (mMRESULT != MMRESULT.MMSYSERR_NOERROR)
				{
					throw new Exception(mMRESULT.ToString());
				}
				wi_handle = IntPtr.Zero;
			}
		}
	}

	private byte[] GetRecordBytes()
	{
		byte[] result = wi_recordbuf.ToArray();
		wi_recordbuf.Clear();
		return result;
	}

	private bool IsRecordBufferEmpty()
	{
		if (wi_filest != null)
		{
			IntPtr intPtr = default(IntPtr);
			OnRecord(intPtr, intPtr);
			if (!wi_fileactive)
			{
				return false;
			}
		}
		return wi_recordbuf.Count == 0;
	}

	private void OnPlay(IntPtr hwo, IntPtr whptr)
	{
		if (wo_handle == IntPtr.Zero && wo_filest == null)
		{
			return;
		}
		if (wo_handle != IntPtr.Zero)
		{
			if (hwo != wo_handle || wo_ptrs == null || Array.IndexOf(wo_ptrs, whptr) < 0)
			{
				return;
			}
		}
		checked
		{
			short[] array4;
			if (wo_playbuf.Count > 0)
			{
				ushort[] array = wo_playbuf[0];
				wo_playbuf.RemoveAt(0);
				List<short> list = new List<short>();
				switch (wo_mode)
				{
				case ModulationType.FSK75bps:
				case ModulationType.FSK300bps_1080Hz:
				case ModulationType.FSK300bps_1750Hz:
				case ModulationType.FSK600bps:
				case ModulationType.FSK1200bps:
				{
					double[] array3 = wo_mode switch
					{
						ModulationType.FSK75bps => new double[2] { 0.2564565431501872, 0.22226233739682888 }, 
						ModulationType.FSK300bps_1080Hz => new double[2]
						{
							0.6724860464827132,
							Math.PI * 8.0 / 45.0
						}, 
						ModulationType.FSK300bps_1750Hz => new double[2]
						{
							Math.PI * 148.0 / 441.0,
							0.9403406582173531
						}, 
						ModulationType.FSK600bps => new double[2] { 0.9688358296784849, 0.7408744579894296 }, 
						ModulationType.FSK1200bps => new double[2]
						{
							Math.PI * 8.0 / 21.0,
							0.7408744579894296
						}, 
						_ => throw new Exception(), 
					};
					int num8 = 0;
					int num9 = 0;
					ushort num10 = array[num8];
					wo_phase += array3[num10 & 1] * wo_bittime;
					while (true)
					{
						list.Add((short)Math.Round(Math.Sin(wo_phase) * 32767.0));
						wo_bittime += 1.0;
						if (wo_bittime < wo_symbolwidth)
						{
							wo_phase += array3[num10 & 1];
							continue;
						}
						wo_bittime -= wo_symbolwidth;
						wo_phase += array3[num10 & 1] * (1.0 - wo_bittime);
						num10 = unchecked((ushort)((uint)num10 >> 1));
						num9++;
						if (num9 >= 10)
						{
							num9 = 0;
							num8++;
							if (num8 >= array.Length)
							{
								break;
							}
							num10 = array[num8];
						}
						wo_phase += array3[num10 & 1] * wo_bittime;
					}
					break;
				}
				case ModulationType.PSK2400bps:
				{
					double num = 1.0258261726007487;
					double[] array2 = new double[4]
					{
						Math.PI / 4.0,
						5.497787143782138,
						Math.PI * 3.0 / 4.0,
						3.9269908169872414
					};
					int num2 = 0;
					int num3 = 0;
					ushort num4 = array[num2];
					wo_phase1 += array2[num4 & 3];
					if (wo_phase1 > 7.0)
					{
						wo_phase1 -= Math.PI * 2.0;
					}
					double item = Math.Cos(wo_phase1);
					double item2 = Math.Sin(wo_phase1);
					while (true)
					{
						wo_buf1.Add(item);
						wo_buf2.Add(item2);
						while (wo_buf1.Count > rrc_11025_1200_08.Length)
						{
							wo_buf1.RemoveAt(0);
						}
						while (wo_buf2.Count > rrc_11025_1200_08.Length)
						{
							wo_buf2.RemoveAt(0);
						}
						double num5 = 0.0;
						double num6 = 0.0;
						int num7 = wo_buf1.Count - 1;
						for (int i = 0; i <= num7; i++)
						{
							num5 += wo_buf1[i] * rrc_11025_1200_08[i];
							num6 += wo_buf2[i] * rrc_11025_1200_08[i];
						}
						num5 = num5;
						num6 = num6;
						double a = (Math.Cos(wo_phase) * num5 + Math.Sin(wo_phase) * num6) * 30000.0 * wo_symbolwidth * 0.71;
						list.Add((short)Math.Round(a));
						wo_phase += num;
						if (wo_phase > 7.0)
						{
							wo_phase -= Math.PI * 2.0;
						}
						wo_bittime += 1.0;
						if (wo_bittime >= wo_symbolwidth)
						{
							wo_bittime -= wo_symbolwidth;
							num4 = unchecked((ushort)((uint)num4 >> 2));
							num3 += 2;
							if (num3 >= 10)
							{
								num3 = 0;
								num2++;
								if (num2 >= array.Length)
								{
									break;
								}
								num4 = array[num2];
							}
							wo_phase1 += array2[num4 & 3];
							if (wo_phase1 > 7.0)
							{
								wo_phase1 -= Math.PI * 2.0;
							}
							item = Math.Cos(wo_phase1);
							item2 = Math.Sin(wo_phase1);
						}
						else
						{
							item = 0.0;
							item2 = 0.0;
						}
					}
					break;
				}
				default:
					throw new Exception();
				}
				array4 = list.ToArray();
			}
			else
			{
				array4 = new short[4096];
			}
			if (wo_filest != null)
			{
				int num11 = array4.Length - 1;
				for (int j = 0; j <= num11; j++)
				{
					wo_filest.Write(BitConverter.GetBytes(array4[j]), 0, 2);
				}
			}
			if (wo_handle != IntPtr.Zero)
			{
				Marshal.Copy(array4, 0, Marshal.ReadIntPtr(whptr, 0), array4.Length);
				Marshal.WriteInt32(whptr, 4, array4.Length * 2);
				MMRESULT mMRESULT = waveOutWrite(hwo, whptr, (uint)Marshal.SizeOf(typeof(WAVEHDR)));
			}
		}
	}

	private void InitPlay(IntPtr windowhandle, ModulationType mode, string filename = null)
	{
		wo_fmt = default(WAVEFORMATEX);
		wo_fmt.wFormatTag = 1;
		wo_fmt.nChannels = 1;
		wo_fmt.nSamplesPerSec = 11025u;
		wo_fmt.wBitsPerSample = 16;
		wo_fmt.SetAutoParams();
		wo_mode = mode;
		wo_phase = 0.0;
		wo_bittime = 0.0;
		wo_playbuf.Clear();
		if (filename != null)
		{
			wo_filest = new FileStream(filename, FileMode.Create);
			wo_filest.Write(Encoding.ASCII.GetBytes("RIFF"), 0, 4);
			wo_filest.Write(BitConverter.GetBytes(36), 0, 4);
			wo_filest.Write(Encoding.ASCII.GetBytes("WAVEfmt "), 0, 8);
			wo_filest.Write(BitConverter.GetBytes(16), 0, 4);
			wo_filest.Write(BitConverter.GetBytes(wo_fmt.wFormatTag), 0, 2);
			wo_filest.Write(BitConverter.GetBytes(wo_fmt.nChannels), 0, 2);
			wo_filest.Write(BitConverter.GetBytes(wo_fmt.nSamplesPerSec), 0, 4);
			wo_filest.Write(BitConverter.GetBytes(wo_fmt.nAvgBytesPerSec), 0, 4);
			wo_filest.Write(BitConverter.GetBytes(wo_fmt.nBlockAlign), 0, 2);
			wo_filest.Write(BitConverter.GetBytes(wo_fmt.wBitsPerSample), 0, 2);
			wo_filest.Write(Encoding.ASCII.GetBytes("data"), 0, 4);
			wo_filest.Write(BitConverter.GetBytes(0), 0, 4);
			wo_filest.Flush();
		}
		checked
		{
			if (windowhandle != IntPtr.Zero)
			{
				IntPtr dwCallbackInstance = default(IntPtr);
				MMRESULT mMRESULT = waveOutOpen(ref wo_handle, OutputDeviceID, ref wo_fmt, windowhandle, dwCallbackInstance, WaveInOutOpenFlags.CALLBACK_WINDOW);
				if (mMRESULT != MMRESULT.MMSYSERR_NOERROR)
				{
					throw new Exception(mMRESULT.ToString());
				}
				int num = wo_ptrs.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					WAVEHDR wAVEHDR = new WAVEHDR();
					wAVEHDR = new WAVEHDR();
					wAVEHDR.dwBufferLength = 8192u;
					wAVEHDR.dwBytesRecorded = 0u;
					wAVEHDR.dwFlags = (WaveHdrFlags)0u;
					ref IntPtr dwUser = ref wAVEHDR.dwUser;
					dwUser = new IntPtr(i);
					wAVEHDR.lpData = Marshal.AllocHGlobal((int)wAVEHDR.dwBufferLength);
					ref IntPtr reference = ref wo_ptrs[i];
					reference = Marshal.AllocHGlobal(Marshal.SizeOf((object)wAVEHDR));
					Marshal.StructureToPtr((object)wAVEHDR, wo_ptrs[i], false);
					mMRESULT = waveOutPrepareHeader(wo_handle, wo_ptrs[i], (uint)Marshal.SizeOf((object)wAVEHDR));
					if (mMRESULT != MMRESULT.MMSYSERR_NOERROR)
					{
						throw new Exception(mMRESULT.ToString());
					}
				}
				mMRESULT = waveOutReset(wo_handle);
				if (mMRESULT != MMRESULT.MMSYSERR_NOERROR)
				{
					throw new Exception(mMRESULT.ToString());
				}
				Thread.Sleep(500);
				int num2 = wo_ptrs.Count() - 1;
				for (int j = 0; j <= num2; j++)
				{
					byte[] array = new byte[8192];
					Marshal.Copy(array, 0, Marshal.ReadIntPtr(wo_ptrs[j], 0), array.Length);
					Marshal.WriteInt32(wo_ptrs[j], 4, 10);
					mMRESULT = waveOutWrite(wo_handle, wo_ptrs[j], (uint)Marshal.SizeOf(typeof(WAVEHDR)));
					if (mMRESULT != MMRESULT.MMSYSERR_NOERROR)
					{
						throw new Exception(mMRESULT.ToString());
					}
				}
			}
			switch (wo_mode)
			{
			case ModulationType.FSK75bps:
				states.snd_framesize = 10;
				states.snd_headersize = 2;
				wo_symbolwidth = (double)wo_fmt.nSamplesPerSec / 75.0;
				break;
			case ModulationType.FSK300bps_1080Hz:
				states.snd_framesize = 53;
				states.snd_headersize = 2;
				wo_symbolwidth = (double)wo_fmt.nSamplesPerSec / 300.0;
				break;
			case ModulationType.FSK300bps_1750Hz:
				states.snd_framesize = 53;
				states.snd_headersize = 2;
				wo_symbolwidth = (double)wo_fmt.nSamplesPerSec / 300.0;
				break;
			case ModulationType.FSK600bps:
				states.snd_framesize = 112;
				states.snd_headersize = 2;
				wo_symbolwidth = (double)wo_fmt.nSamplesPerSec / 600.0;
				break;
			case ModulationType.FSK1200bps:
				states.snd_framesize = 229;
				states.snd_headersize = 4;
				wo_symbolwidth = (double)wo_fmt.nSamplesPerSec / 1200.0;
				break;
			case ModulationType.PSK2400bps:
				states.snd_framesize = 460;
				states.snd_headersize = 8;
				wo_symbolwidth = (double)wo_fmt.nSamplesPerSec / 1200.0;
				break;
			default:
				throw new Exception();
			}
		}
	}

	private void StopPlay()
	{
		checked
		{
			if (wo_filest != null)
			{
				long position = wo_filest.Position;
				wo_filest.Seek(4L, SeekOrigin.Begin);
				wo_filest.Write(BitConverter.GetBytes(position - 8), 0, 4);
				wo_filest.Seek(40L, SeekOrigin.Begin);
				wo_filest.Write(BitConverter.GetBytes(position - 44), 0, 4);
				wo_filest.Close();
				wo_filest = null;
			}
			if (wo_handle != IntPtr.Zero)
			{
				MMRESULT mMRESULT = waveOutReset(wo_handle);
				if (mMRESULT != MMRESULT.MMSYSERR_NOERROR)
				{
					throw new Exception(mMRESULT.ToString());
				}
				int num = wo_ptrs.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					do
					{
						Thread.Sleep(10);
						mMRESULT = waveOutUnprepareHeader(wo_handle, wo_ptrs[i], (uint)Marshal.SizeOf(typeof(WAVEHDR)));
					}
					while (mMRESULT == MMRESULT.WAVERR_STILLPLAYING);
					Marshal.FreeHGlobal(Marshal.ReadIntPtr(wo_ptrs[i], 0));
					Marshal.FreeHGlobal(wo_ptrs[i]);
					ref IntPtr reference = ref wo_ptrs[i];
					reference = IntPtr.Zero;
				}
				mMRESULT = waveOutClose(wo_handle);
				if (mMRESULT != MMRESULT.MMSYSERR_NOERROR)
				{
					throw new Exception(mMRESULT.ToString());
				}
				wo_handle = IntPtr.Zero;
			}
			wo_playbuf.Clear();
		}
	}

	private void SetPlayBytes(byte[] buf)
	{
		if (buf == null || buf.Length == 0)
		{
			return;
		}
		checked
		{
			int num;
			switch (wo_mode)
			{
			case ModulationType.FSK75bps:
				num = (int)Math.Round(Math.Floor(2.7863945578231295));
				break;
			case ModulationType.FSK300bps_1080Hz:
			case ModulationType.FSK300bps_1750Hz:
				num = (int)Math.Round(Math.Floor(11.145578231292518));
				break;
			case ModulationType.FSK600bps:
				num = (int)Math.Round(Math.Floor(22.291156462585036));
				break;
			case ModulationType.FSK1200bps:
				num = (int)Math.Round(Math.Floor(44.58231292517007));
				break;
			case ModulationType.PSK2400bps:
				num = (int)Math.Round(Math.Floor(89.16462585034014));
				break;
			default:
				throw new Exception();
			}
			ushort[] array;
			for (int i = 0; buf.Length - i > 0; i += array.Length)
			{
				int num2 = buf.Length - i;
				if (num2 >= num)
				{
					num2 = num;
				}
				array = new ushort[num2 - 1 + 1];
				int num3 = array.Length - 1;
				for (int j = 0; j <= num3; j++)
				{
					array[j] = (ushort)unchecked((uint)(512 + (ushort)(buf[checked(i + j)] << 1)));
				}
				wo_playbuf.Add(array);
			}
			if (wo_filest != null && wo_handle == IntPtr.Zero)
			{
				while (wo_playbuf.Count > 0)
				{
					OnPlay(IntPtr.Zero, IntPtr.Zero);
				}
			}
		}
	}

	private void SetPlayTone(int count)
	{
		if (count == 0)
		{
			return;
		}
		checked
		{
			int num;
			switch (wo_mode)
			{
			case ModulationType.FSK75bps:
				num = (int)Math.Round(Math.Floor(2.7863945578231295));
				break;
			case ModulationType.FSK300bps_1080Hz:
			case ModulationType.FSK300bps_1750Hz:
				num = (int)Math.Round(Math.Floor(11.145578231292518));
				break;
			case ModulationType.FSK600bps:
				num = (int)Math.Round(Math.Floor(22.291156462585036));
				break;
			case ModulationType.FSK1200bps:
				num = (int)Math.Round(Math.Floor(44.58231292517007));
				break;
			case ModulationType.PSK2400bps:
				num = (int)Math.Round(Math.Floor(89.16462585034014));
				break;
			default:
				throw new Exception();
			}
			ushort[] array;
			for (int i = 0; count - i > 0; i += array.Length)
			{
				int num2 = count - i;
				if (num2 >= num)
				{
					num2 = num;
				}
				array = new ushort[num2 - 1 + 1];
				int num3 = array.Length - 1;
				for (int j = 0; j <= num3; j++)
				{
					array[j] = 682;
				}
				wo_playbuf.Add(array);
			}
			if (wo_filest != null && wo_handle == IntPtr.Zero)
			{
				while (wo_playbuf.Count > 0)
				{
					OnPlay(IntPtr.Zero, IntPtr.Zero);
				}
			}
		}
	}

	private bool IsPlayBufferEmpty()
	{
		return wo_playbuf.Count == 0;
	}

	private byte[] CreateInitialPacket(StateHolder st, int framesize, int headersize)
	{
		checked
		{
			byte[] array = new byte[framesize + 1 + 2 + 2 - 1 + 1];
			array[0] = byte.MaxValue;
			array[1] = 0;
			array[2] = 0;
			Array.Copy(BitConverter.GetBytes((int)st.filesize), 0, array, 3, 4);
			st.filenamebuf = Encoding.ASCII.GetBytes(st.filename);
			if (wo_mode == ModulationType.FSK75bps)
			{
				array[7] = 116;
				array[8] = 101;
				array[9] = 115;
				array[10] = 116;
				array[11] = 0;
			}
			else if (st.filenamebuf.Length >= 14)
			{
				Array.Copy(st.filenamebuf, 0, array, 7, 14);
				array[21] = 0;
			}
			else
			{
				Array.Copy(st.filenamebuf, 0, array, 7, st.filenamebuf.Length);
				array[st.filenamebuf.Length + 7] = 0;
			}
			ushort num = ushort.MaxValue;
			int num2 = framesize + 2;
			for (int i = 1; i <= num2; i++)
			{
				num = unchecked((ushort)(crctable[(num ^ array[i]) & 0xFF] ^ (ushort)(num >>> 8)));
			}
			num = unchecked((ushort)(num ^ 0xFFFF));
			array[framesize + 3] = (byte)unchecked(num % 256);
			array[framesize + 4] = (byte)unchecked(num / 256);
			st.crcdef = num;
			List<byte> list = new List<byte>();
			int num3 = headersize - 1;
			for (int j = 0; j <= num3; j++)
			{
				list.Add(byte.MaxValue);
			}
			list.AddRange(array);
			return list.ToArray();
		}
	}

	private byte[] CreateDataPacket(int packetnum, byte[] data, int framesize, int headersize, StateHolder st)
	{
		if (data.Length != framesize)
		{
			throw new Exception();
		}
		checked
		{
			byte[] array = new byte[framesize + 1 + 2 + 2 - 1 + 1];
			array[0] = byte.MaxValue;
			array[1] = (byte)unchecked(packetnum % 255);
			array[2] = (byte)unchecked(packetnum / 255);
			Array.Copy(data, 0, array, 3, data.Length);
			ushort num = st.crcdef;
			int num2 = framesize + 2;
			for (int i = 1; i <= num2; i++)
			{
				num = unchecked((ushort)(crctable[(num ^ array[i]) & 0xFF] ^ (ushort)(num >>> 8)));
			}
			num = unchecked((ushort)(num ^ 0xFFFF));
			array[framesize + 3] = (byte)unchecked(num % 256);
			array[framesize + 4] = (byte)unchecked(num / 256);
			string text = "";
			int num3 = array.Count() - 1;
			for (int j = 0; j <= num3; j++)
			{
				text = text + array[j].ToString("X2") + " ";
			}
			List<byte> list = new List<byte>();
			int num4 = headersize - 1;
			for (int k = 0; k <= num4; k++)
			{
				list.Add(byte.MaxValue);
			}
			list.AddRange(array);
			return list.ToArray();
		}
	}

	private byte[] CreateRequestPacket(int[] packetnums, int headersize)
	{
		checked
		{
			byte[] array = new byte[1 + packetnums.Count() * 2 + 2 + 1];
			array[0] = byte.MaxValue;
			int num = 1;
			ushort num2 = ushort.MaxValue;
			int num3 = packetnums.Count() - 1;
			for (int i = 0; i <= num3; i++)
			{
				array[num] = (byte)unchecked(packetnums[i] % 255);
				array[num + 1] = (byte)unchecked(packetnums[i] / 255);
				unchecked
				{
					num2 = (ushort)(crctable[(num2 ^ array[num]) & 0xFF] ^ (ushort)(num2 >>> 8));
					num2 = (ushort)(crctable[(num2 ^ array[checked(num + 1)]) & 0xFF] ^ (ushort)(num2 >>> 8));
				}
				num += 2;
			}
			num2 = unchecked((ushort)(num2 ^ 0xFFFF));
			array[num] = (byte)unchecked(num2 % 256);
			array[num + 1] = (byte)unchecked(num2 / 256);
			string text = "";
			int num4 = array.Count() - 1;
			for (int j = 0; j <= num4; j++)
			{
				text = text + array[j].ToString("X2") + " ";
			}
			List<byte> list = new List<byte>();
			int num5 = headersize - 1;
			for (int k = 0; k <= num5; k++)
			{
				list.Add(byte.MaxValue);
			}
			list.AddRange(array);
			return list.ToArray();
		}
	}

	private int[] AnalyzeRequestPacket(byte[] data, StateHolder st, int packetcount)
	{
		st.protocolbuf.AddRange(data);
		checked
		{
			while (true)
			{
				if (st.protocolbuf.Count > 0 && st.protocolbuf[0] != byte.MaxValue)
				{
					st.protocolbuf.RemoveAt(0);
					continue;
				}
				while (st.protocolbuf.Count > 1 && st.protocolbuf[1] == byte.MaxValue)
				{
					st.protocolbuf.RemoveAt(0);
				}
				if (st.protocolbuf.Count < 1 + 2 * packetcount + 2)
				{
					break;
				}
				byte[] array = new byte[1 + 2 * packetcount + 2 - 1 + 1];
				st.protocolbuf.CopyTo(0, array, 0, array.Length);
				st.protocolbuf.RemoveAt(0);
				string text = "";
				int num = array.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					text = text + array[i].ToString("X2") + " ";
				}
				ushort num2 = ushort.MaxValue;
				int num3 = array.Length - 1 - 2;
				for (int j = 1; j <= num3; j++)
				{
					num2 = unchecked((ushort)(crctable[(num2 ^ array[j]) & 0xFF] ^ (ushort)(num2 >>> 8)));
				}
				num2 = unchecked((ushort)(num2 ^ 0xFFFF));
				List<int> list = new List<int>();
				int num4 = packetcount - 1;
				for (int k = 0; k <= num4; k++)
				{
					int num5 = array[1 + k * 2] + array[2 + k * 2] * 255;
					if (num5 != 65279)
					{
						list.Add(array[1 + k * 2] + array[2 + k * 2] * 255);
					}
				}
				if (num2 != BitConverter.ToUInt16(array, 11))
				{
					st.totalerrors++;
					continue;
				}
				st.protocolbuf.RemoveRange(0, array.Length - 1);
				return list.ToArray();
			}
			return new int[0];
		}
	}

	private int AnalyzeDataPacket(byte[] data, int framesize, StateHolder st)
	{
		st.protocolbuf.AddRange(data);
		checked
		{
			while (true)
			{
				if (st.protocolbuf.Count > 0 && st.protocolbuf[0] != byte.MaxValue)
				{
					st.protocolbuf.RemoveAt(0);
					continue;
				}
				while (st.protocolbuf.Count > 1 && st.protocolbuf[1] == byte.MaxValue)
				{
					st.protocolbuf.RemoveAt(0);
				}
				if (st.protocolbuf.Count < framesize + 1 + 2 + 2)
				{
					break;
				}
				byte[] array = new byte[framesize + 1 + 2 + 2 - 1 + 1];
				st.protocolbuf.CopyTo(0, array, 0, array.Length);
				string text = "";
				int num = array.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					text = text + array[i].ToString("X2") + " ";
				}
				int num2 = array[1] + array[2] * 255;
				ushort num3 = ((num2 != 0) ? st.crcdef : ushort.MaxValue);
				int num4 = array.Length - 2 - 1;
				for (int j = 1; j <= num4; j++)
				{
					num3 = unchecked((ushort)(crctable[(num3 ^ array[j]) & 0xFF] ^ (ushort)(num3 >>> 8)));
				}
				num3 = unchecked((ushort)(num3 ^ 0xFFFF));
				if (num3 != BitConverter.ToUInt16(array, framesize + 1 + 2 + 2 - 2))
				{
					if (num2 > 0 && num2 <= st.maxpacketsnum)
					{
						if (!st.packets.ContainsKey(num2))
						{
							st.packets[num2] = false;
						}
						st.sendpacketnum = num2;
					}
					StateHolder stateHolder = st;
					stateHolder.totalerrors++;
					st.protocolbuf.RemoveAt(0);
					continue;
				}
				st.sendpacketnum = num2;
				if (num2 > st.maxpacketsnum)
				{
					StateHolder stateHolder = st;
					stateHolder.totalerrors++;
					st.protocolbuf.RemoveRange(0, array.Length);
					continue;
				}
				if (st.packets.ContainsKey(num2) && st.packets[num2])
				{
					st.protocolbuf.RemoveRange(0, array.Length);
					return num2;
				}
				if (num2 == 0)
				{
					st.filesize = BitConverter.ToUInt32(array, 3);
					st.maxpacketsnum = (int)unchecked(checked(st.filesize + framesize - 1) / framesize);
					int num5 = -1;
					int num6 = array.Length - 8;
					for (int k = 0; k <= num6; k++)
					{
						if (array[k + 7] == 0)
						{
							num5 = k;
							break;
						}
					}
					if (num5 < 0)
					{
						st.filename = "noname";
					}
					else
					{
						st.filename = Encoding.UTF8.GetString(array, 7, num5);
					}
					if (st.packets.ContainsKey(num2))
					{
						st.packets[num2] = true;
					}
					else
					{
						st.packets.Add(num2, value: true);
					}
					st.crcdef = num3;
				}
				else
				{
					int num7 = framesize;
					if ((num2 - 1) * framesize + num7 > st.filesize)
					{
						num7 = (int)(st.filesize - (num2 - 1) * framesize);
					}
					int count = st.filecontents.Count;
					int num8 = (num2 - 1) * framesize + num7 - 1;
					for (int l = count; l <= num8; l++)
					{
						st.filecontents.Add(63);
					}
					int num9 = num7 - 1;
					for (int m = 0; m <= num9; m++)
					{
						st.filecontents[(num2 - 1) * framesize + m] = array[m + 3];
					}
					if (st.packets.ContainsKey(num2))
					{
						st.packets[num2] = true;
					}
					else
					{
						st.packets.Add(num2, value: true);
					}
					StateHolder stateHolder = st;
					stateHolder.receivebytes += num7;
				}
				bool flag = true;
				int maxpacketsnum = st.maxpacketsnum;
				for (int n = 0; n <= maxpacketsnum; n++)
				{
					if (!st.packets.ContainsKey(n) || !st.packets[n])
					{
						flag = false;
						break;
					}
				}
				st.receivefin = ((st.receivefin || flag) ? true : false);
				st.protocolbuf.RemoveRange(0, array.Length);
				return num2;
			}
			return -1;
		}
	}

	private void AboutToolStripMenuItem_Click(object sender, EventArgs e)
	{
		AboutForm aboutForm = new AboutForm();
		aboutForm.ShowDialog();
	}

	private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void SendSimplexToolStripMenuItem_Click(object sender, EventArgs e)
	{
		StartSendSimplex();
	}

	private void SendToWAVFileToolStripMenuItem_Click(object sender, EventArgs e)
	{
		StartSendToWAVFile();
	}

	private void SendWithRetryToolStripMenuItem_Click(object sender, EventArgs e)
	{
		StartSendWithRetry();
	}

	private void ReceiveSimplexToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (SelectAutoSaveDirectory())
		{
			StartReceiveSimplex();
		}
	}

	private void ReceiveFromWAVFileToolStripMenuItem_Click(object sender, EventArgs e)
	{
		StartReceiveFromWAVFile();
	}

	private void ReceiveWithRetryToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (SelectAutoSaveDirectory())
		{
			StartReceiveWithRetry();
		}
	}

	private void SendSimplexButton_Click(object sender, EventArgs e)
	{
		StartSendSimplex();
	}

	private void SendToWAVFileButton_Click(object sender, EventArgs e)
	{
		StartSendToWAVFile();
	}

	private void SendWithRetryButton_Click(object sender, EventArgs e)
	{
		StartSendWithRetry();
	}

	private void ReceiveSimplexButton_Click(object sender, EventArgs e)
	{
		if (SelectAutoSaveDirectory())
		{
			StartReceiveSimplex();
		}
	}

	private void ReceiveFromWAVFileButton_Click(object sender, EventArgs e)
	{
		StartReceiveFromWAVFile();
	}

	private void ReceiveWithRetryButton_Click(object sender, EventArgs e)
	{
		if (SelectAutoSaveDirectory())
		{
			StartReceiveWithRetry();
		}
	}

	private void SendSimplexButton_DragDrop(object sender, DragEventArgs e)
	{
		if (e.Data.GetDataPresent(DataFormats.FileDrop))
		{
			string[] array = (string[])e.Data.GetData(DataFormats.FileDrop, autoConvert: false);
			if (array.Length == 1)
			{
				StartSendSimplex(array[0]);
			}
		}
	}

	private void SendButton_DragEnter(object sender, DragEventArgs e)
	{
		e.Effect = DragDropEffects.None;
		if (e.Data.GetDataPresent(DataFormats.FileDrop))
		{
			string[] array = (string[])e.Data.GetData(DataFormats.FileDrop, autoConvert: false);
			if (array.Length == 1)
			{
				e.Effect = DragDropEffects.Copy;
			}
		}
	}

	private void ReceiveFromWAVFileButton_DragDrop(object sender, DragEventArgs e)
	{
		if (e.Data.GetDataPresent(DataFormats.FileDrop))
		{
			string[] array = (string[])e.Data.GetData(DataFormats.FileDrop, autoConvert: false);
			if (array.Length == 1 && Operators.CompareString(Path.GetExtension(array[0]).ToLowerInvariant(), "wav", TextCompare: false) == 0)
			{
				StartReceiveFromWAVFile(array[0]);
			}
		}
	}

	private void ReceiveFromWAVFileButton_DragEnter(object sender, DragEventArgs e)
	{
		e.Effect = DragDropEffects.None;
		if (e.Data.GetDataPresent(DataFormats.FileDrop))
		{
			string[] array = (string[])e.Data.GetData(DataFormats.FileDrop, autoConvert: false);
			if (array.Length == 1 && Operators.CompareString(Path.GetExtension(array[0]).ToLowerInvariant(), "wav", TextCompare: false) == 0)
			{
				e.Effect = DragDropEffects.Copy;
			}
		}
	}

	private void SendWithRetryButton_DragDrop(object sender, DragEventArgs e)
	{
		string[] array = (string[])e.Data.GetData(DataFormats.FileDrop, autoConvert: false);
		StartSendWithRetry(array[0]);
	}

	private void EnableButtons(bool enable)
	{
		ComboBoxSpeed.Enabled = enable;
		SendGroupBox.Enabled = enable;
		ReceiveGroupBox.Enabled = enable;
		SendToolStripMenuItem.Enabled = enable;
		ReceiveToolStripMenuItem.Enabled = enable;
		ConvertScreenShotToolStripMenuItem.Enabled = enable;
	}

	private ITUTStandardType GetITUTMode()
	{
		return ComboBoxSpeed.SelectedIndex switch
		{
			0 => ITUTStandardType.V21_300bps, 
			1 => ITUTStandardType.V23_600bps, 
			2 => ITUTStandardType.V23_1200bps, 
			3 => ITUTStandardType.V26_2400bps, 
			4 => ITUTStandardType.Vxx_75bps, 
			_ => throw new Exception(), 
		};
	}

	private void Timer1_Tick(object sender, EventArgs e)
	{
		Timer1.Stop();
		switch (mode)
		{
		case RunModeType.SendSimplex:
			ProcessSendSimplex();
			break;
		case RunModeType.SendToWAV:
			ProcessSendSimplex();
			break;
		case RunModeType.SendWithRetry:
			ProcessSendWithRetry();
			break;
		case RunModeType.ReceiveSimplex:
			ProcessReceiveSimplex();
			break;
		case RunModeType.ReceiveFromWAV:
			ProcessReceiveFromWAVFile();
			break;
		case RunModeType.ReceiveWithRetry:
			ProcessReceiveWithRetry();
			break;
		}
		Timer1.Start();
	}

	private void StopButton_Click(object sender, EventArgs e)
	{
		stopflag = true;
		StopButton.Enabled = false;
	}

	private void PictureBox1_SizeChanged(object sender, EventArgs e)
	{
		if (bmp != null)
		{
			bmp.Dispose();
		}
		bmp = new Bitmap(PictureBox1.Width, PictureBox1.Height);
		PictureBox1.Image = bmp;
	}

	private void UpdateProgress(StateHolder st)
	{
		if (st.filename == null || st.filesize < 0)
		{
			FileNameTextBox.Text = "";
			InfoTextBox.Text = "";
			using (Graphics graphics = Graphics.FromImage(PictureBox1.Image))
			{
				graphics.Clear(Color.Black);
			}
			PictureBox1.Refresh();
			DrawLevelMeter();
			return;
		}
		FileNameTextBox.Text = st.filename + "(" + Conversions.ToString(st.filesize) + ")";
		checked
		{
			switch (mode)
			{
			case RunModeType.Idle:
				break;
			case RunModeType.SendSimplex:
			case RunModeType.SendWithRetry:
			{
				int num = st.sendpacketnum * st.snd_framesize;
				int num2 = st.maxpacketsnum * st.snd_framesize;
				InfoTextBox.Text = Conversions.ToString(num) + "/" + Conversions.ToString(num2) + " (" + GetRemainingTime(num, num2, st) + ")";
				using (Graphics graphics3 = Graphics.FromImage(bmp))
				{
					graphics3.Clear(Color.Black);
					graphics3.FillRectangle(rect: new Rectangle(0, 0, unchecked(checked((st.sendpacketnum + 1) * PictureBox1.Width) / checked(st.maxpacketsnum + 1)), PictureBox1.Height - 2), brush: Brushes.Green);
					graphics3.DrawRectangle(rect: new Rectangle(unchecked(checked(st.sendpacketnum * PictureBox1.Width) / checked(st.maxpacketsnum + 1)), 0, unchecked(checked((st.sendpacketnum + 1) * PictureBox1.Width) / checked(st.maxpacketsnum + 1)) - unchecked(checked(st.sendpacketnum * PictureBox1.Width) / checked(st.maxpacketsnum + 1)) - 1, PictureBox1.Height - 3), pen: Pens.Red);
				}
				PictureBox1.Refresh();
				if (mode == RunModeType.SendWithRetry)
				{
					DrawLevelMeter();
				}
				break;
			}
			case RunModeType.SendToWAV:
			{
				int num4 = st.sendpacketnum * st.snd_framesize;
				int num5 = st.maxpacketsnum * st.snd_framesize;
				InfoTextBox.Text = Conversions.ToString(num4) + "/" + Conversions.ToString(num5) + " (" + GetRemainingTime(num4, num5, st) + ")";
				using (Graphics graphics4 = Graphics.FromImage(bmp))
				{
					graphics4.Clear(Color.Black);
					graphics4.FillRectangle(rect: new Rectangle(0, 0, unchecked(checked((st.sendpacketnum + 1) * PictureBox1.Width) / checked(st.maxpacketsnum + 1)), PictureBox1.Height - 2), brush: Brushes.Green);
					graphics4.DrawRectangle(rect: new Rectangle(unchecked(checked(st.sendpacketnum * PictureBox1.Width) / checked(st.maxpacketsnum + 1)), 0, unchecked(checked((st.sendpacketnum + 1) * PictureBox1.Width) / checked(st.maxpacketsnum + 1)) - unchecked(checked(st.sendpacketnum * PictureBox1.Width) / checked(st.maxpacketsnum + 1)) - 1, PictureBox1.Height - 3), pen: Pens.Red);
				}
				PictureBox1.Refresh();
				break;
			}
			case RunModeType.ReceiveSimplex:
			case RunModeType.ReceiveFromWAV:
			case RunModeType.ReceiveWithRetry:
			{
				InfoTextBox.Text = Conversions.ToString(st.receivebytes) + "/" + Conversions.ToString(st.filesize) + " (" + GetRemainingTime(st.receivebytes, st.filesize, st) + ")";
				using (Graphics graphics2 = Graphics.FromImage(bmp))
				{
					graphics2.Clear(Color.Black);
					int maxpacketsnum = st.maxpacketsnum;
					for (int i = 0; i <= maxpacketsnum; i++)
					{
						Rectangle rect = new Rectangle(unchecked(checked(i * PictureBox1.Width) / checked(st.maxpacketsnum + 1)), 0, unchecked(checked((i + 1) * PictureBox1.Width) / checked(st.maxpacketsnum + 1)) - unchecked(checked(i * PictureBox1.Width) / checked(st.maxpacketsnum + 1)), PictureBox1.Height - 2);
						if (st.packets.ContainsKey(i))
						{
							if (st.packets[i])
							{
								graphics2.FillRectangle(Brushes.LightGreen, rect);
							}
							else
							{
								graphics2.FillRectangle(Brushes.Red, rect);
							}
						}
						else
						{
							graphics2.FillRectangle(Brushes.Black, rect);
						}
						if (i == st.sendpacketnum)
						{
							graphics2.DrawRectangle(rect: new Rectangle(unchecked(checked(i * PictureBox1.Width) / checked(st.maxpacketsnum + 1)), 0, unchecked(checked((i + 1) * PictureBox1.Width) / checked(st.maxpacketsnum + 1)) - unchecked(checked(i * PictureBox1.Width) / checked(st.maxpacketsnum + 1)) - 1, PictureBox1.Height - 3), pen: Pens.Yellow);
						}
					}
				}
				PictureBox1.Refresh();
				DrawLevelMeter();
				break;
			}
			}
		}
	}

	private string GetRemainingTime(long current, long total, StateHolder st)
	{
		if (st.lastProgressBytes == -1)
		{
			st.lastProgressBytes = current;
			st.lastProgressTime = st.starttime;
			st.lastCalculatedSpeed = 0.0;
		}
		else if (current != st.lastProgressBytes)
		{
			double elapsedFromStart = DateTime.Now.Subtract(st.starttime).TotalSeconds;
			if (elapsedFromStart > 0.5 && current > 0)
			{
				st.lastCalculatedSpeed = (double)current / elapsedFromStart;
				st.lastProgressTime = DateTime.Now;
				st.lastProgressBytes = current;
			}
		}

		if (st.lastCalculatedSpeed <= 0.0)
		{
			return "残り --:--";
		}

		double timeSinceLastUpdate = DateTime.Now.Subtract(st.lastProgressTime).TotalSeconds;
		if (timeSinceLastUpdate > 20.0)
		{
			return "残り --:--";
		}

		long remainingBytesAtLastUpdate = total - st.lastProgressBytes;
		double remainingSeconds = (double)remainingBytesAtLastUpdate / st.lastCalculatedSpeed - timeSinceLastUpdate;
		if (remainingSeconds < 0.0)
		{
			remainingSeconds = 0.0;
		}

		TimeSpan timeSpan = TimeSpan.FromSeconds(remainingSeconds);
		if (timeSpan.TotalHours >= 1.0)
		{
			return string.Format("残り {0}:{1:00}:{2:00}", (int)timeSpan.TotalHours, timeSpan.Minutes, timeSpan.Seconds);
		}
		return string.Format("残り {0:00}:{1:00}", timeSpan.Minutes, timeSpan.Seconds);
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

	private void StartSendSimplex(string filename = null)
	{
		if (filename == null)
		{
			OpenFileDialog1.Title = "Select File To Send (Simplex Send)";
			OpenFileDialog1.Filter = "All Files (*.*)|*.*";
			OpenFileDialog1.FileName = "";
			if (OpenFileDialog1.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			filename = OpenFileDialog1.FileName;
		}
		states = new StateHolder();
		states.filecontents.Clear();
		states.sendbytes = 0;
		states.protocolbuf.Clear();
		states.starttime = DateTime.Now;
		states.sendpacketnum = 0;
		mode = RunModeType.SendSimplex;
		UseWaitCursor = true;
		checked
		{
			using (FileStream fileStream = new FileStream(filename, FileMode.Open))
			{
				FileInfo fileInfo = new FileInfo(filename);
				states.filesize = fileInfo.Length;
				byte[] array = new byte[65537];
				while (true)
				{
					int num = fileStream.Read(array, 0, array.Length);
					if (num == 0)
					{
						break;
					}
					int num2 = num - 1;
					for (int i = 0; i <= num2; i++)
					{
						states.filecontents.Add(array[i]);
					}
				}
			}
			switch (GetITUTMode())
			{
			case ITUTStandardType.V21_300bps:
				InitPlay(Handle, ModulationType.FSK300bps_1080Hz);
				break;
			case ITUTStandardType.V23_600bps:
				InitPlay(Handle, ModulationType.FSK600bps);
				break;
			case ITUTStandardType.V23_1200bps:
				InitPlay(Handle, ModulationType.FSK1200bps);
				break;
			case ITUTStandardType.V26_2400bps:
				InitPlay(Handle, ModulationType.PSK2400bps);
				break;
			case ITUTStandardType.Vxx_75bps:
				InitPlay(Handle, ModulationType.FSK75bps);
				break;
			default:
				throw new Exception();
			}
			states.filename = Path.GetFileName(filename);
			states.filesize = states.filecontents.Count;
			states.maxpacketsnum = (int)unchecked(checked(states.filesize + states.snd_framesize - 1) / states.snd_framesize);
			stopflag = false;
			SetPlayTone(states.snd_framesize);
			SetPlayBytes(CreateInitialPacket(states, states.snd_framesize, states.snd_headersize));
			SetPlayBytes(CreateInitialPacket(states, states.snd_framesize, states.snd_headersize));
			SetPlayBytes(CreateInitialPacket(states, states.snd_framesize, states.snd_headersize));
			StateHolder stateHolder = states;
			stateHolder.sendpacketnum++;
			EnableButtons(enable: false);
			StopButton.Enabled = true;
			stopflag = false;
			Text = Application.ProductName + " Send Simplex";
			Timer1.Start();
		}
	}

	private void ProcessSendSimplex()
	{
		checked
		{
			if (IsPlayBufferEmpty())
			{
				if (states.sendpacketnum == states.maxpacketsnum + 1)
				{
					SetPlayTone(states.snd_framesize);
					StateHolder stateHolder = states;
					stateHolder.sendpacketnum++;
				}
				else if (states.sendpacketnum == states.maxpacketsnum + 2)
				{
					stopflag = true;
				}
				else
				{
					byte[] array = new byte[states.snd_framesize - 1 + 1];
					int num = array.Length;
					if (num + (states.sendpacketnum - 1) * states.snd_framesize > states.filesize)
					{
						num = (int)(states.filesize - (states.sendpacketnum - 1) * states.snd_framesize);
					}
					int num2 = num - 1;
					for (int i = 0; i <= num2; i++)
					{
						array[i] = states.filecontents[i + (states.sendpacketnum - 1) * states.snd_framesize];
					}
					SetPlayBytes(CreateDataPacket(states.sendpacketnum, array, states.snd_framesize, states.snd_headersize, states));
					StateHolder stateHolder = states;
					stateHolder.sendpacketnum++;
				}
			}
			if (stopflag)
			{
				StopPlay();
				mode = RunModeType.Idle;
				EnableButtons(enable: true);
				StopButton.Enabled = false;
				UseWaitCursor = false;
				Text = Application.ProductName;
			}
			UpdateProgress(states);
		}
	}

	private void StartSendToWAVFile(string filename = null)
	{
		if (filename == null)
		{
			OpenFileDialog1.Title = "Select File To Modulate (Save to WAV File)";
			OpenFileDialog1.Filter = "All Files (*.*)|*.*";
			OpenFileDialog1.FileName = "";
			if (OpenFileDialog1.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			filename = OpenFileDialog1.FileName;
			if (File.Exists(filename + ".wav") && MessageBox.Show("wav file exists. overwrite?", "alert", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) != DialogResult.OK)
			{
				return;
			}
		}
		states = new StateHolder();
		states.filecontents.Clear();
		states.sendbytes = 0;
		states.protocolbuf.Clear();
		states.starttime = DateTime.Now;
		states.filename = Path.GetFileName(filename);
		states.sendpacketnum = 0;
		checked
		{
			using (FileStream fileStream = new FileStream(filename, FileMode.Open))
			{
				FileInfo fileInfo = new FileInfo(filename);
				states.filesize = fileInfo.Length;
				byte[] array = new byte[65537];
				while (true)
				{
					int num = fileStream.Read(array, 0, array.Length);
					if (num == 0)
					{
						break;
					}
					int num2 = num - 1;
					for (int i = 0; i <= num2; i++)
					{
						states.filecontents.Add(array[i]);
					}
				}
			}
			switch (GetITUTMode())
			{
			case ITUTStandardType.V21_300bps:
				InitPlay(IntPtr.Zero, ModulationType.FSK300bps_1080Hz, filename + ".300.wav");
				break;
			case ITUTStandardType.V23_600bps:
				InitPlay(IntPtr.Zero, ModulationType.FSK600bps, filename + ".600.wav");
				break;
			case ITUTStandardType.V23_1200bps:
				InitPlay(IntPtr.Zero, ModulationType.FSK1200bps, filename + ".1200.wav");
				break;
			case ITUTStandardType.V26_2400bps:
				InitPlay(IntPtr.Zero, ModulationType.PSK2400bps, filename + ".2400.wav");
				break;
			case ITUTStandardType.Vxx_75bps:
				InitPlay(IntPtr.Zero, ModulationType.FSK75bps, filename + ".75.wav");
				break;
			default:
				throw new Exception();
			}
			states.filesize = states.filecontents.Count;
			states.maxpacketsnum = (int)unchecked(checked(states.filesize + states.snd_framesize - 1) / states.snd_framesize);
			stopflag = false;
			SetPlayTone(states.snd_framesize);
			SetPlayBytes(CreateInitialPacket(states, states.snd_framesize, states.snd_headersize));
			SetPlayBytes(CreateInitialPacket(states, states.snd_framesize, states.snd_headersize));
			SetPlayBytes(CreateInitialPacket(states, states.snd_framesize, states.snd_headersize));
			StateHolder stateHolder = states;
			stateHolder.sendpacketnum++;
			EnableButtons(enable: false);
			StopButton.Enabled = true;
			stopflag = false;
			mode = RunModeType.SendToWAV;
			UseWaitCursor = true;
			Text = Application.ProductName + " Send To Wav";
			Timer1.Start();
		}
	}

	private void StartSendWithRetry(string filename = null)
	{
		if (filename == null)
		{
			OpenFileDialog1.Title = "Select File To Send (Send with Retry)";
			OpenFileDialog1.Filter = "All Files (*.*)|*.*";
			OpenFileDialog1.FileName = "";
			if (OpenFileDialog1.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			filename = OpenFileDialog1.FileName;
		}
		states = new StateHolder();
		states.filecontents.Clear();
		states.sendbytes = 0;
		states.protocolbuf.Clear();
		states.starttime = DateTime.Now;
		states.filename = Path.GetFileName(filename);
		states.sendpacketnum = 0;
		checked
		{
			using (FileStream fileStream = new FileStream(filename, FileMode.Open))
			{
				FileInfo fileInfo = new FileInfo(filename);
				states.filesize = fileInfo.Length;
				byte[] array = new byte[65537];
				while (true)
				{
					int num = fileStream.Read(array, 0, array.Length);
					if (num == 0)
					{
						break;
					}
					int num2 = num - 1;
					for (int i = 0; i <= num2; i++)
					{
						states.filecontents.Add(array[i]);
					}
				}
			}
			switch (GetITUTMode())
			{
			case ITUTStandardType.V21_300bps:
				InitPlay(Handle, ModulationType.FSK300bps_1080Hz);
				InitRecord(Handle, ModulationType.FSK300bps_1750Hz);
				break;
			case ITUTStandardType.V23_600bps:
				InitPlay(Handle, ModulationType.FSK600bps);
				InitRecord(Handle, ModulationType.FSK75bps);
				break;
			case ITUTStandardType.V23_1200bps:
				InitPlay(Handle, ModulationType.FSK1200bps);
				InitRecord(Handle, ModulationType.FSK75bps);
				break;
			case ITUTStandardType.V26_2400bps:
				InitPlay(Handle, ModulationType.PSK2400bps);
				InitRecord(Handle, ModulationType.FSK75bps);
				break;
			case ITUTStandardType.Vxx_75bps:
				InitPlay(Handle, ModulationType.FSK75bps);
				InitRecord(Handle, ModulationType.FSK75bps);
				break;
			default:
				throw new Exception();
			}
			states.filesize = states.filecontents.Count;
			states.maxpacketsnum = (int)unchecked(checked(states.filesize + states.snd_framesize - 1) / states.snd_framesize);
			stopflag = false;
			EnableButtons(enable: false);
			StopButton.Enabled = true;
			stopflag = false;
			mode = RunModeType.SendWithRetry;
			UseWaitCursor = true;
			Text = Application.ProductName + " Send w/ ARQ";
			submode = 0;
			packetnums.Clear();
			Timer1.Start();
		}
	}

	private void ProcessSendWithRetry()
	{
		checked
		{
			switch (submode)
			{
			case 0:
				if (!IsRecordBufferEmpty())
				{
					timer = DateTime.Now;
					submode = 2;
				}
				break;
			case 2:
			{
				byte[] recordBytes = GetRecordBytes();
				packetnums.AddRange(AnalyzeRequestPacket(recordBytes, states, 5));
				if (packetnums.Count == 0)
				{
					break;
				}
				states.protocolbuf.Clear();
				SetPlayTone(10);
				goto case 3;
			}
			case 3:
			{
				states.sendpacketnum = packetnums[0];
				packetnums.RemoveAt(0);
				if (states.sendpacketnum > states.maxpacketsnum)
				{
					stopflag = true;
					break;
				}
				if (states.sendpacketnum == 0)
				{
					SetPlayBytes(CreateInitialPacket(states, states.snd_framesize, states.snd_headersize));
					SetPlayBytes(CreateInitialPacket(states, states.snd_framesize, states.snd_headersize));
					SetPlayBytes(CreateInitialPacket(states, states.snd_framesize, states.snd_headersize));
					submode = 1;
					break;
				}
				byte[] array = new byte[states.snd_framesize - 1 + 1];
				int num = array.Length;
				if (num + (states.sendpacketnum - 1) * states.snd_framesize > states.filesize)
				{
					num = (int)(states.filesize - (states.sendpacketnum - 1) * states.snd_framesize);
				}
				int num2 = num - 1;
				for (int i = 0; i <= num2; i++)
				{
					array[i] = states.filecontents[i + (states.sendpacketnum - 1) * states.snd_framesize];
				}
				SetPlayBytes(CreateDataPacket(states.sendpacketnum, array, states.snd_framesize, states.snd_headersize, states));
				submode = 1;
				break;
			}
			case 1:
				if (IsPlayBufferEmpty())
				{
					if (packetnums.Count == 0)
					{
						submode = 0;
					}
					else
					{
						submode = 3;
					}
				}
				break;
			}
			if (stopflag)
			{
				StopRecord();
				StopPlay();
				mode = RunModeType.Idle;
				EnableButtons(enable: true);
				StopButton.Enabled = false;
				UseWaitCursor = false;
				Text = Application.ProductName;
			}
			UpdateProgress(states);
		}
	}

	private void SaveReceivedFile(StateHolder states)
	{
		if (string.IsNullOrEmpty(_autoSaveDirectory))
		{
			return;
		}

		if (states.receivebytes > 0)
		{
			string baseName = string.IsNullOrEmpty(states.filename) ? ("received_" + DateTime.Now.ToString("yyyyMMdd_HHmmss")) : states.filename;
			if (!states.receivefin)
			{
				baseName += ".partial";
			}

			string fullPath = Path.Combine(_autoSaveDirectory, baseName);
			if (File.Exists(fullPath))
			{
				string dir = Path.GetDirectoryName(fullPath);
				string fileNoExt = Path.GetFileNameWithoutExtension(fullPath);
				string ext = Path.GetExtension(fullPath);
				int count = 1;
				while (File.Exists(fullPath))
				{
					fullPath = Path.Combine(dir, $"{fileNoExt} ({count}){ext}");
					count++;
				}
			}

			try
			{
				using (FileStream fileStream = new FileStream(fullPath, FileMode.Create))
				{
					fileStream.Write(states.filecontents.ToArray(), 0, states.filecontents.Count);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Failed to save file: " + ex.Message, "Error");
			}
		}
		else if (states.receivefin)
		{
			MessageBox.Show("Cannot Receive File Information", "Error");
		}
	}

	private bool SelectAutoSaveDirectory()
	{
		using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
		{
			folderBrowserDialog.Description = "Select Folder to Save Received Files";
			if (folderBrowserDialog.ShowDialog(this) == DialogResult.OK)
			{
				_autoSaveDirectory = folderBrowserDialog.SelectedPath;
				return true;
			}
		}
		return false;
	}

	private void StartReceiveSimplex()
	{
		EnableButtons(enable: false);
		StopButton.Enabled = true;
		stopflag = false;
		mode = RunModeType.ReceiveSimplex;
		UseWaitCursor = true;
		states = new StateHolder();
		states.starttime = DateTime.Now;
		states.filename = null;
		states.filesize = -1L;
		states.crcdef = ushort.MaxValue;
		states.receivebytes = 0;
		states.filecontents.Clear();
		states.protocolbuf.Clear();
		switch (GetITUTMode())
		{
		case ITUTStandardType.V21_300bps:
			InitRecord(Handle, ModulationType.FSK300bps_1080Hz);
			break;
		case ITUTStandardType.V23_600bps:
			InitRecord(Handle, ModulationType.FSK600bps);
			break;
		case ITUTStandardType.V23_1200bps:
			InitRecord(Handle, ModulationType.FSK1200bps);
			break;
		case ITUTStandardType.V26_2400bps:
			InitRecord(Handle, ModulationType.PSK2400bps);
			break;
		case ITUTStandardType.Vxx_75bps:
			InitRecord(Handle, ModulationType.FSK75bps);
			break;
		default:
			throw new Exception();
		}
		UpdateProgress(states);
		Text = Application.ProductName + " Receive Simplex";
		Timer1.Start();
	}

	private void ProcessReceiveSimplex()
	{
		if (!IsRecordBufferEmpty())
		{
			byte[] array = GetRecordBytes();
			if (array.Length == 0)
			{
				stopflag = false;
			}
			else
			{
				if (states.filesize < 0)
				{
					states.starttime = DateTime.Now;
				}
				int num = 0;
				while (num >= 0)
				{
					num = AnalyzeDataPacket(array, states.rcv_framesize, states);
					array = new byte[0];
				}
			}
		}
		UpdateProgress(states);
		if (!stopflag && !states.receivefin)
		{
			return;
		}
		StopRecord();
		if (_autoSaveDirectory != null)
		{
			SaveReceivedFile(states);
			if (!stopflag)
			{
				StartReceiveSimplex();
				return;
			}
			_autoSaveDirectory = null;
		}
		else
		{
			if (states.receivebytes > 0)
			{
				if (states.receivefin)
				{
					SaveFileDialog1.FileName = states.filename;
				}
				else
				{
					SaveFileDialog1.FileName = states.filename + ".partial";
				}
				SaveFileDialog1.Filter = "All Files(*.*)|*.*";
				SaveFileDialog1.OverwritePrompt = true;
				if (SaveFileDialog1.ShowDialog() == DialogResult.OK)
				{
					using FileStream fileStream = new FileStream(SaveFileDialog1.FileName, FileMode.Create);
					fileStream.Write(states.filecontents.ToArray(), 0, states.filecontents.Count);
				}
			}
			else if (states.receivefin)
			{
				MessageBox.Show("Cannot Receive File Information", "Error");
			}
		}
		mode = RunModeType.Idle;
		EnableButtons(enable: true);
		StopButton.Enabled = false;
		UseWaitCursor = false;
		Text = Application.ProductName;
	}

	private void StartReceiveFromWAVFile(string filename = null)
	{
		states = new StateHolder();
		states.starttime = DateTime.Now;
		states.filesize = -1L;
		states.crcdef = ushort.MaxValue;
		states.receivebytes = 0;
		states.filecontents.Clear();
		states.protocolbuf.Clear();
		if (filename == null)
		{
			OpenFileDialog1.Title = "Select File To Demodulate (Save from WAV File)";
			OpenFileDialog1.Filter = "WAV Files (*.wav)|*.wav|All Files (*.*)|*.*";
			OpenFileDialog1.FileName = "";
			if (OpenFileDialog1.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			filename = OpenFileDialog1.FileName;
			states.filename = filename;
			try
			{
				Environment.CurrentDirectory = Path.GetDirectoryName(filename);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
		IntPtr windowhandle = default(IntPtr);
		switch (GetITUTMode())
		{
		case ITUTStandardType.V21_300bps:
			InitRecord(windowhandle, ModulationType.FSK300bps_1080Hz, filename);
			break;
		case ITUTStandardType.V23_600bps:
			InitRecord(windowhandle, ModulationType.FSK600bps, filename);
			break;
		case ITUTStandardType.V23_1200bps:
			InitRecord(windowhandle, ModulationType.FSK1200bps, filename);
			break;
		case ITUTStandardType.V26_2400bps:
			InitRecord(windowhandle, ModulationType.PSK2400bps, filename);
			break;
		case ITUTStandardType.Vxx_75bps:
			InitRecord(windowhandle, ModulationType.FSK75bps, filename);
			break;
		default:
			throw new Exception();
		}
		EnableButtons(enable: false);
		StopButton.Enabled = true;
		stopflag = false;
		mode = RunModeType.ReceiveFromWAV;
		UseWaitCursor = true;
		UpdateProgress(states);
		Text = Application.ProductName + " Receive From WAV";
		Timer1.Start();
	}

	private void ProcessReceiveFromWAVFile()
	{
		if (!IsRecordBufferEmpty())
		{
			byte[] array = GetRecordBytes();
			if (array.Length == 0)
			{
				stopflag = true;
			}
			int num = 0;
			while (num >= 0)
			{
				num = AnalyzeDataPacket(array, states.rcv_framesize, states);
				array = new byte[0];
			}
		}
		UpdateProgress(states);
		if (!stopflag && !states.receivefin)
		{
			return;
		}
		StopRecord();
		if (states.receivebytes > 0)
		{
			if (states.receivefin)
			{
				SaveFileDialog1.FileName = states.filename;
			}
			else
			{
				SaveFileDialog1.FileName = states.filename + ".partial";
			}
			SaveFileDialog1.Filter = "All Files(*.*)|*.*";
			SaveFileDialog1.OverwritePrompt = true;
			if (SaveFileDialog1.ShowDialog() == DialogResult.OK)
			{
				using FileStream fileStream = new FileStream(SaveFileDialog1.FileName, FileMode.Create);
				fileStream.Write(states.filecontents.ToArray(), 0, states.filecontents.Count);
			}
		}
		else if (states.receivefin)
		{
			MessageBox.Show("Cannot Receive File Information", "Error");
		}
		mode = RunModeType.Idle;
		EnableButtons(enable: true);
		StopButton.Enabled = false;
		UseWaitCursor = false;
		Text = Application.ProductName;
	}

	private void StartReceiveWithRetry()
	{
		states = new StateHolder();
		states.starttime = DateTime.Now;
		states.filename = null;
		states.filesize = -1L;
		states.crcdef = ushort.MaxValue;
		states.receivebytes = 0;
		states.filecontents.Clear();
		states.protocolbuf.Clear();
		switch (GetITUTMode())
		{
		case ITUTStandardType.V21_300bps:
			InitRecord(Handle, ModulationType.FSK300bps_1080Hz);
			InitPlay(Handle, ModulationType.FSK300bps_1750Hz);
			break;
		case ITUTStandardType.V23_600bps:
			InitRecord(Handle, ModulationType.FSK600bps);
			InitPlay(Handle, ModulationType.FSK75bps);
			break;
		case ITUTStandardType.V23_1200bps:
			InitRecord(Handle, ModulationType.FSK1200bps);
			InitPlay(Handle, ModulationType.FSK75bps);
			break;
		case ITUTStandardType.V26_2400bps:
			InitRecord(Handle, ModulationType.PSK2400bps);
			InitPlay(Handle, ModulationType.FSK75bps);
			break;
		case ITUTStandardType.Vxx_75bps:
			InitRecord(Handle, ModulationType.FSK75bps);
			InitPlay(Handle, ModulationType.FSK75bps);
			break;
		default:
			throw new Exception();
		}
		EnableButtons(enable: false);
		StopButton.Enabled = true;
		stopflag = false;
		mode = RunModeType.ReceiveWithRetry;
		UseWaitCursor = true;
		UpdateProgress(states);
		submode = 0;
		Text = Application.ProductName + " Receive w/ ARQ";
		Timer1.Start();
	}

	private void ProcessReceiveWithRetry()
	{
		checked
		{
			bool finishedflag = false;
			switch (submode)
			{
			case 0:
			{
				if (!IsPlayBufferEmpty())
				{
					break;
				}
				List<int> list = new List<int>();
				int lastreqpacket = -1;
				if (states.filesize < 0)
				{
					list.Add(0);
					list.Add(0);
					list.Add(0);
					list.Add(0);
					list.Add(0);
					lastreqpacket = 0;
				}
				else
				{
					int maxpacketsnum = states.maxpacketsnum;
					for (int i = 0; i <= maxpacketsnum; i++)
					{
						if (!states.packets.ContainsKey(i) || !states.packets[i])
						{
							list.Add(i);
							lastreqpacket = i;
						}
						if (list.Count >= 5)
						{
							break;
						}
					}
					if (list.Count == 0)
					{
						list.Add(states.maxpacketsnum + 1);
					}
				}
				while (list.Count < 5)
				{
					list.Add(65279);
				}
				states.lastreqpacket = lastreqpacket;
				SetPlayTone(2);
				SetPlayBytes(CreateRequestPacket(list.ToArray(), states.snd_headersize));
				submode = 3;
				timer = DateTime.Now;
				if (states.receivefin)
				{
					SetPlayBytes(new byte[1] { 0 });
					SetPlayBytes(new byte[1] { 0 });
					submode = 2;
				}
				break;
			}
			case 3:
				if (IsPlayBufferEmpty())
				{
					timer = DateTime.Now;
					submode = 4;
				}
				break;
			case 4:
				if (DateTime.Now.Subtract(timer).TotalMilliseconds > 100.0)
				{
					GetRecordBytes();
					states.protocolbuf.Clear();
					submode = 1;
					timer = DateTime.Now;
				}
				break;
			case 1:
			{
				int num = -1;
				if (IsRecordBufferEmpty())
				{
					if (DateTime.Now.Subtract(timer).TotalSeconds > 10.0)
					{
						submode = 0;
					}
				}
				else
				{
					if (states.filesize < 0)
					{
						states.starttime = DateTime.Now;
					}
					byte[] recordBytes = GetRecordBytes();
					if (recordBytes.Length == 0)
					{
						finishedflag = true;
					}
					num = AnalyzeDataPacket(recordBytes, states.rcv_framesize, states);
				}
				if (num == states.lastreqpacket)
				{
					submode = 0;
				}
				else if (num >= 0)
				{
					timer = DateTime.Now;
				}
				else if (DateTime.Now.Subtract(timer).TotalSeconds > 10.0)
				{
					submode = 0;
				}
				break;
			}
			case 2:
				if (IsPlayBufferEmpty())
				{
					finishedflag = true;
				}
				break;
			}
			UpdateProgress(states);
			if (stopflag)
			{
				finishedflag = true;
			}
			if (!finishedflag)
			{
				return;
			}
			StopRecord();
			StopPlay();
			if (_autoSaveDirectory != null)
			{
				SaveReceivedFile(states);
				if (!stopflag)
				{
					StartReceiveWithRetry();
					return;
				}
				_autoSaveDirectory = null;
			}
			else
			{
				if (states.receivebytes > 0)
				{
					if (states.receivefin)
					{
						SaveFileDialog1.FileName = states.filename;
					}
					else
					{
						SaveFileDialog1.FileName = states.filename + ".partial";
					}
					SaveFileDialog1.Filter = "All Files(*.*)|*.*";
					SaveFileDialog1.OverwritePrompt = true;
					if (SaveFileDialog1.ShowDialog() == DialogResult.OK)
					{
						using FileStream fileStream = new FileStream(SaveFileDialog1.FileName, FileMode.Create);
						fileStream.Write(states.filecontents.ToArray(), 0, states.filecontents.Count);
					}
				}
				else if (states.receivefin)
				{
					MessageBox.Show("Cannot Receive File Information", "Error");
				}
			}
			mode = RunModeType.Idle;
			EnableButtons(enable: true);
			StopButton.Enabled = false;
			UseWaitCursor = false;
			Text = Application.ProductName;
		}
	}

	private void DrawLevelMeter()
	{
		float num = (float)((Math.Log(wi_level, 2.0) + 8.0) * 256.0 / 8.0);
		using (Graphics graphics = Graphics.FromImage(levelmeter))
		{
			graphics.Clear(Color.Black);
			graphics.FillRectangle(Brushes.Red, 0f, 0f, num, levelmeter.Height);
			graphics.DrawLine(Pens.Red, 240, 0, 240, levelmeter.Height);
			graphics.DrawLine(Pens.Yellow, 96, 0, 96, levelmeter.Height);
		}
		PictureBoxLevelMeter.Invalidate();
	}

	private void SettingsToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
	{
		InputDeviceToolStripMenuItem.DropDownItems.Clear();
		InputDeviceToolStripMenuItem.DropDownItems.Add(new ToolStripMenuItem(""));
		OutputDeviceToolStripMenuItem.DropDownItems.Clear();
		OutputDeviceToolStripMenuItem.DropDownItems.Add(new ToolStripMenuItem(""));
	}

	private void InputDeviceToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
	{
		int num = 0;
		try
		{
			num = waveInGetNumDevs();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		InputDeviceToolStripMenuItem.DropDownItems.Clear();
		List<int> list = new List<int>();
		list.Add(WAVE_MAPPER);
		checked
		{
			int num2 = num - 1;
			for (int i = 0; i <= num2; i++)
			{
				list.Add(i);
			}
			foreach (int item in list)
			{
				WAVEINCAPS pwoc = default(WAVEINCAPS);
				int num3 = waveInGetDevCaps(item, ref pwoc, Marshal.SizeOf((object)pwoc));
				ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
				toolStripMenuItem.Text = pwoc.szPname;
				toolStripMenuItem.Tag = item;
				if (item == InputDeviceID)
				{
					toolStripMenuItem.Checked = true;
				}
				toolStripMenuItem.Click += InputDeviceToolStripMenuItem_Click;
				InputDeviceToolStripMenuItem.DropDownItems.Add(toolStripMenuItem);
			}
		}
	}

	private void InputDeviceToolStripMenuItem_Click(object sender, EventArgs e)
	{
		InputDeviceID = Conversions.ToInteger(((ToolStripMenuItem)sender).Tag);
		checked
		{
			int num = InputDeviceToolStripMenuItem.DropDownItems.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)InputDeviceToolStripMenuItem.DropDownItems[i];
				toolStripMenuItem.Checked = Conversions.ToInteger(toolStripMenuItem.Tag) == InputDeviceID;
			}
		}
	}

	private void OutputDeviceToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
	{
		int num = 0;
		try
		{
			num = waveOutGetNumDevs();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		OutputDeviceToolStripMenuItem.DropDownItems.Clear();
		List<int> list = new List<int>();
		list.Add(WAVE_MAPPER);
		checked
		{
			int num2 = num - 1;
			for (int i = 0; i <= num2; i++)
			{
				list.Add(i);
			}
			foreach (int item in list)
			{
				WAVEOUTCAPS pwoc = default(WAVEOUTCAPS);
				int num3 = waveOutGetDevCaps(item, ref pwoc, Marshal.SizeOf((object)pwoc));
				ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
				toolStripMenuItem.Text = pwoc.szPname;
				toolStripMenuItem.Tag = item;
				if (item == OutputDeviceID)
				{
					toolStripMenuItem.Checked = true;
				}
				toolStripMenuItem.Click += OutputDeviceToolStripMenuItem_Click;
				OutputDeviceToolStripMenuItem.DropDownItems.Add(toolStripMenuItem);
			}
		}
	}

	private void OutputDeviceToolStripMenuItem_Click(object sender, EventArgs e)
	{
		OutputDeviceID = Conversions.ToInteger(((ToolStripMenuItem)sender).Tag);
		checked
		{
			int num = OutputDeviceToolStripMenuItem.DropDownItems.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)OutputDeviceToolStripMenuItem.DropDownItems[i];
				toolStripMenuItem.Checked = Conversions.ToInteger(toolStripMenuItem.Tag) == OutputDeviceID;
			}
		}
	}

	private void ConvertScreenShotToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (scfrm != null && !scfrm.IsDisposed)
		{
			scfrm.Focus();
			return;
		}
		scfrm = new ConvertScreenshot();
		scfrm.Show();
	}
}

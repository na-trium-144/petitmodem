using System;
using System.Collections.Generic;
using System.IO;

namespace PetitModem;

public class JpegManager : IDisposable
{
	public class BitReader : IDisposable
	{
		private int _cnt;

		private uint _buf;

		private Stream _stream;

		public BitReader(Stream stream)
		{
			_cnt = 0;
			_buf = 0u;
			_stream = stream;
		}

		private void EnsureData(int bitCount)
		{
			int num = checked(bitCount - _cnt + 7) / 8;
			checked
			{
				int num2 = num - 1;
				for (int i = 0; i <= num2; i++)
				{
					_buf = (_buf << 8) | (uint)_stream.ReadByte();
				}
				if (num > 0)
				{
					_cnt += num * 8;
				}
			}
		}

		public int Peek(int bitCount)
		{
			EnsureData(bitCount);
			checked
			{
				int num = ((1 << _cnt) - 1) ^ ((1 << _cnt - bitCount) - 1);
				return (int)(_buf & num) >> _cnt - bitCount;
			}
		}

		public int Read(int bitCount)
		{
			EnsureData(bitCount);
			checked
			{
				int num = ((1 << _cnt) - 1) ^ ((1 << _cnt - bitCount) - 1);
				int result = (int)(_buf & num) >> _cnt - bitCount;
				_cnt -= bitCount;
				return result;
			}
		}

		public void Skip(int bitCount)
		{
			EnsureData(bitCount);
			checked
			{
				_cnt -= bitCount;
			}
		}

		public void Dispose()
		{
			if (_stream != null)
			{
				_stream.Dispose();
				_stream = null;
			}
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in Dispose
			this.Dispose();
		}
	}

	private struct Huff
	{
		public int b;

		public int v;
	}

	private static double[] idcttable;

	private static byte[] InverseZigZag;

	private int _xres;

	private int _yres;

	private byte[][] _dqt;

	private Huff[][] _dht;

	private byte[] _scandata;

	private int dY;

	private int dCb;

	private int dCr;

	internal int _currentmcu;

	private MemoryStream ms;

	private BitReader msbitreader;

	public int Width => _xres;

	public int Height => _yres;

	static JpegManager()
	{
		InverseZigZag = new byte[64]
		{
			0, 1, 8, 16, 9, 2, 3, 10, 17, 24,
			32, 25, 18, 11, 4, 5, 12, 19, 26, 33,
			40, 48, 41, 34, 27, 20, 13, 6, 7, 14,
			21, 28, 35, 42, 49, 56, 57, 50, 43, 36,
			29, 22, 15, 23, 30, 37, 44, 51, 58, 59,
			52, 45, 38, 31, 39, 46, 53, 60, 61, 54,
			47, 55, 62, 63
		};
		idcttable = new double[4096];
		double num = 1.0 / Math.Sqrt(2.0);
		double num2 = Math.PI / 16.0;
		int num3 = 0;
		int num4 = 0;
		checked
		{
			do
			{
				int num5 = 0;
				do
				{
					int num6 = 0;
					do
					{
						int num7 = 0;
						do
						{
							double num8 = 0.25;
							if (num7 == 0)
							{
								num8 *= num;
							}
							if (num6 == 0)
							{
								num8 *= num;
							}
							idcttable[num3] = num8 * Math.Cos((double)((2 * num5 + 1) * num7) * num2) * Math.Cos((double)((2 * num4 + 1) * num6) * num2);
							num3++;
							num7++;
						}
						while (num7 <= 7);
						num6++;
					}
					while (num6 <= 7);
					num5++;
				}
				while (num5 <= 7);
				num4++;
			}
			while (num4 <= 7);
		}
	}

	public static short ReadInt16BE(BinaryReader reader)
	{
		byte[] array = reader.ReadBytes(2);
		return (short)((short)(array[0] << 8) | array[1]);
	}

	private static int[] IQT(int[] block, byte[] dqt)
	{
		int[] array = new int[64];
		int num = 0;
		checked
		{
			do
			{
				array[num] = block[num] * dqt[num];
				num++;
			}
			while (num <= 63);
			return array;
		}
	}

	private static double[] IDCT(int[] data)
	{
		double[] array = new double[64];
		int num = 0;
		int num2 = 0;
		checked
		{
			do
			{
				double num3 = 0.0;
				int num4 = 0;
				do
				{
					num3 += (double)data[num4] * idcttable[num];
					num++;
					num4++;
				}
				while (num4 <= 63);
				array[num2] = num3;
				num2++;
			}
			while (num2 <= 63);
			return array;
		}
	}

	private static int DecodeNumber(int num, int bits)
	{
		checked
		{
			if (num < 1 << bits - 1)
			{
				return num - ((1 << bits) - 1);
			}
			return num;
		}
	}

	public JpegManager(string filename)
	{
		_dqt = new byte[4][];
		_dht = new Huff[4][];
		dY = 0;
		dCb = 0;
		dCr = 0;
		_currentmcu = 0;
		if (string.IsNullOrEmpty(filename))
		{
			throw new ArgumentNullException("filename");
		}
		using FileStream input = File.OpenRead(filename);
		using BinaryReader reader = new BinaryReader(input);
		ParseFile(reader);
	}

	private void ParseFile(BinaryReader reader)
	{
		while (reader.PeekChar() >= 0)
		{
			if (reader.ReadByte() != byte.MaxValue)
			{
				throw new Exception("Cannot find next marker");
			}
			switch (reader.ReadByte())
			{
			case 217:
				return;
			case 219:
				ParseDqt(reader);
				break;
			case 196:
				ParseDht(reader);
				break;
			case 221:
				throw new Exception("dont support DRI");
			case 220:
				throw new Exception("dont support DNL");
			case 192:
				ParseSof0(reader);
				break;
			case 218:
				ParseSos(reader);
				break;
			case 254:
				IgnoreSegment(reader);
				break;
			case 224:
			case 225:
			case 226:
			case 227:
			case 228:
			case 229:
			case 230:
			case 231:
			case 232:
			case 233:
			case 234:
			case 235:
			case 236:
			case 237:
			case 238:
			case 239:
				IgnoreSegment(reader);
				break;
			default:
				throw new Exception("Unknown marker");
			case 216:
				break;
			}
		}
	}

	private void IgnoreSegment(BinaryReader reader)
	{
		int num = ReadInt16BE(reader);
		reader.BaseStream.Seek(checked(num - 2), SeekOrigin.Current);
	}

	private void ParseSof0(BinaryReader reader)
	{
		int num = ReadInt16BE(reader);
		if (reader.ReadByte() != 8)
		{
			throw new NotImplementedException();
		}
		_yres = ReadInt16BE(reader);
		_xres = ReadInt16BE(reader);
		if (reader.ReadByte() != 3)
		{
			throw new NotImplementedException();
		}
		for (int i = 0; i < 3; i = checked(i + 1))
		{
			reader.ReadByte();
			int num2 = reader.ReadByte();
			if (i == 0 && num2 != 33)
			{
				throw new NotImplementedException();
			}
			if (i != 0 && num2 != 17)
			{
				throw new NotImplementedException();
			}
			reader.ReadByte();
		}
	}

	private void ParseDqt(BinaryReader reader)
	{
		int num = ReadInt16BE(reader);
		checked
		{
			for (num -= 2; num >= 65; num -= 65)
			{
				byte b = reader.ReadByte();
				if ((b & 0xF0) >> 4 != 0)
				{
					throw new NotImplementedException();
				}
				if (_dqt[b] == null)
				{
					_dqt[b] = new byte[64];
				}
				int num2 = 0;
				do
				{
					_dqt[b][InverseZigZag[num2]] = reader.ReadByte();
					num2++;
				}
				while (num2 <= 63);
			}
			if (num > 0)
			{
				reader.ReadBytes(num);
			}
		}
	}

	private void ParseDht(BinaryReader reader)
	{
		int num = ReadInt16BE(reader);
		checked
		{
			num -= 2;
			while (num > 0)
			{
				int num2 = reader.ReadByte();
				num--;
				num2 = ((num2 & 0xF0) >> 3) | (num2 & 0xF);
				if (_dht[num2] == null)
				{
					_dht[num2] = new Huff[65536];
				}
				byte[] array = reader.ReadBytes(16);
				num -= 16;
				int num3 = 0;
				int num4 = 1;
				do
				{
					int num5 = array[num4 - 1] - 1;
					for (int i = 0; i <= num5; i++)
					{
						byte v = reader.ReadByte();
						num--;
						int num6 = 16 - num4;
						int num7 = num3 << num6;
						int num8 = (num3 << num6) | ((1 << num6) - 1);
						int num9 = num8;
						for (int j = num7; j <= num9; j++)
						{
							_dht[num2][j] = default(Huff);
							_dht[num2][j].b = num4;
							_dht[num2][j].v = v;
						}
						num3++;
					}
					num3 <<= 1;
					num4++;
				}
				while (num4 <= 16);
			}
		}
	}

	private void ParseSos(BinaryReader reader)
	{
		int num = ReadInt16BE(reader);
		if (reader.ReadByte() != 3)
		{
			throw new NotImplementedException();
		}
		int num2 = 0;
		do
		{
			reader.ReadByte();
			int num3 = reader.ReadByte();
			if (num2 == 0 && num3 != 0)
			{
				throw new NotImplementedException();
			}
			if (num2 != 0 && num3 != 17)
			{
				throw new NotImplementedException();
			}
			num2 = checked(num2 + 1);
		}
		while (num2 <= 2);
		if (reader.ReadByte() != 0)
		{
			throw new NotImplementedException();
		}
		if (reader.ReadByte() != 63)
		{
			throw new NotImplementedException();
		}
		reader.ReadByte();
		ReadScanData(reader);
	}

	private void ReadScanData(BinaryReader reader)
	{
		List<byte> list = new List<byte>(1024);
		while (true)
		{
			byte b = reader.ReadByte();
			if (b == byte.MaxValue)
			{
				if (reader.ReadByte() != 0)
				{
					break;
				}
				list.Add(byte.MaxValue);
			}
			else
			{
				list.Add(b);
			}
		}
		reader.BaseStream.Seek(-2L, SeekOrigin.Current);
		list.Add(0);
		list.Add(0);
		_scandata = list.ToArray();
		ms = new MemoryStream(_scandata);
		msbitreader = new BitReader(ms);
	}

	public double[][] DecodeMCU()
	{
		int num = checked(_xres + 15) / 16;
		int num2 = checked(_yres + 7) / 8;
		checked
		{
			int num3 = num * num2;
			if (_currentmcu >= num3)
			{
				return null;
			}
			int[] array = DecodeBlock(msbitreader, chroma: false);
			int[] array2 = array;
			int[] array3 = array2;
			int num4 = 0;
			array3[num4] = array2[num4] + dY;
			dY = array[0];
			int[] array4 = DecodeBlock(msbitreader, chroma: false);
			array2 = array4;
			int[] array5 = array2;
			num4 = 0;
			array5[num4] = array2[num4] + dY;
			dY = array4[0];
			int[] array6 = DecodeBlock(msbitreader, chroma: true);
			array2 = array6;
			int[] array7 = array2;
			num4 = 0;
			array7[num4] = array2[num4] + dCb;
			dCb = array6[0];
			int[] array8 = DecodeBlock(msbitreader, chroma: true);
			array2 = array8;
			int[] array9 = array2;
			num4 = 0;
			array9[num4] = array2[num4] + dCr;
			dCr = array8[0];
			int[] data = IQT(array, _dqt[0]);
			int[] data2 = IQT(array4, _dqt[0]);
			int[] data3 = IQT(array6, _dqt[1]);
			int[] data4 = IQT(array8, _dqt[1]);
			double[] array10 = IDCT(data);
			double[] array11 = IDCT(data2);
			double[] array12 = IDCT(data3);
			double[] array13 = IDCT(data4);
			_currentmcu++;
			return new double[4][] { array10, array11, array12, array13 };
		}
	}

	private int[] DecodeBlock(BitReader reader, bool chroma)
	{
		int num = 0;
		if (chroma)
		{
			num = 1;
		}
		int[] array = new int[64];
		checked
		{
			Huff huff = _dht[0 + num][reader.Peek(16)];
			reader.Skip(huff.b);
			array[0] = DecodeNumber(reader.Read(huff.v), huff.v);
			int num2 = 1;
			while (num2 < 64)
			{
				huff = _dht[2 + num][reader.Peek(16)];
				reader.Skip(huff.b);
				switch (huff.v)
				{
				case 0:
					num2 = 63;
					break;
				case 240:
					num2 += 16;
					continue;
				default:
					num2 += (huff.v & 0xF0) >> 4;
					array[InverseZigZag[num2]] = DecodeNumber(reader.Read(huff.v & 0xF), huff.v & 0xF);
					break;
				}
				num2++;
			}
			return array;
		}
	}

	public void Dispose()
	{
		if (msbitreader != null)
		{
			msbitreader.Dispose();
			msbitreader = null;
		}
		if (ms != null)
		{
			ms.Dispose();
			ms = null;
		}
	}

	void IDisposable.Dispose()
	{
		//ILSpy generated this explicit interface implementation from .override directive in Dispose
		this.Dispose();
	}
}

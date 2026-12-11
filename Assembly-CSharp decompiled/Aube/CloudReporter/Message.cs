using System;

namespace Aube.CloudReporter;

public class Message
{
	public enum Completion
	{
		NO_COMMAND_YET,
		LENGTH_BYTE_0,
		LENGTH_BYTE_1,
		LENGTH_BYTE_2,
		PARAMETERS
	}

	public const byte PARAM_FLAG_HAS_STRING = 128;

	public const byte PARAM_FLAG_HAS_BINARY = 64;

	public const byte PARAM_FLAG_INTCOUNT_MASK = 15;

	private byte[] m_content;

	private int m_actualSize;

	private Completion m_completion;

	private int m_commandLen;

	private int m_paramExpectedLen;

	public bool IsInParameterMode => m_completion == Completion.PARAMETERS;

	public int CommandLen => m_commandLen;

	public int ParameterSizeLen => 3;

	public int ExpectedParameterLen => m_paramExpectedLen;

	public int ParameterOffset => CommandLen + ParameterSizeLen;

	public int AvailableBytes => m_content.Length - m_actualSize;

	public byte[] Content => m_content;

	public int ContentSize => m_actualSize;

	public int RemainingParameterBytes
	{
		get
		{
			int num = m_actualSize - ParameterOffset;
			return m_paramExpectedLen - num;
		}
	}

	public Message(int size)
	{
		m_content = new byte[size];
		m_actualSize = 0;
		m_completion = Completion.NO_COMMAND_YET;
		m_commandLen = 0;
		m_paramExpectedLen = 0;
	}

	public void ResetContent(string id)
	{
		m_paramExpectedLen = 0;
		if (id == null)
		{
			m_actualSize = 0;
			m_completion = Completion.NO_COMMAND_YET;
			m_commandLen = 0;
			return;
		}
		int length = id.Length;
		for (int i = 0; i < length; i++)
		{
			m_content[i] = (byte)id[i];
		}
		m_content[length] = 32;
		m_actualSize = length + 1;
		m_completion = Completion.LENGTH_BYTE_0;
		m_commandLen = m_actualSize;
		m_paramExpectedLen = 0;
	}

	public bool AppendNetworkPacketByte(byte b)
	{
		if (m_actualSize >= m_content.Length)
		{
			return false;
		}
		m_content[m_actualSize++] = b;
		switch (m_completion)
		{
		case Completion.NO_COMMAND_YET:
			m_commandLen++;
			if (b == 32)
			{
				m_completion = Completion.LENGTH_BYTE_0;
				m_paramExpectedLen = 0;
			}
			break;
		case Completion.LENGTH_BYTE_0:
			m_paramExpectedLen = b;
			m_completion = Completion.LENGTH_BYTE_1;
			break;
		case Completion.LENGTH_BYTE_1:
			m_paramExpectedLen |= b << 8;
			m_completion = Completion.LENGTH_BYTE_2;
			break;
		case Completion.LENGTH_BYTE_2:
			m_paramExpectedLen |= b << 16;
			m_completion = Completion.PARAMETERS;
			if (m_paramExpectedLen > AvailableBytes)
			{
				return false;
			}
			break;
		}
		return true;
	}

	public void ExtractParameters(out int strStartOffset, out int strSize, out int binStartOffset, out int binSize, out int intCount, int[] words)
	{
		strStartOffset = (strSize = (binStartOffset = (binSize = -1)));
		Array.Clear(words, 0, words.Length);
		int offset = ParameterOffset;
		byte b = m_content[offset++];
		if ((b & 0x80) != 0)
		{
			strSize = ExtractStringSizeFromBuffer(ref offset);
			strStartOffset = offset;
			offset += strSize * 2;
		}
		if ((b & 0x40) != 0)
		{
			int num = ExtractInt32FromBuffer(ref offset);
			binStartOffset = offset;
			binSize = num;
		}
		intCount = b & 0xF;
		for (int i = 0; i < intCount; i++)
		{
			words[i] = ExtractInt32FromBuffer(ref offset);
		}
	}

	public bool SetupParameters(string str, byte[] bytes, int intCount, int w1, int w2, int w3, int w4, int w5, int w6, int w7, int w8, int w9, int w10)
	{
		try
		{
			AddDummyParameterLen();
			byte b = (byte)((str != null) ? 128 : 0);
			if (bytes != null)
			{
				b |= 0x40;
			}
			b |= (byte)(intCount & 0xF);
			AppendNetworkPacketByte(b);
			if (str != null)
			{
				AppendStringToParameters(str);
			}
			if (bytes != null)
			{
				int num = bytes.Length;
				AppendInt32ToParameters(num);
				byte[] dst = GrabNewParameterBytes(num, out var currentOffset);
				Buffer.BlockCopy(bytes, 0, dst, currentOffset, num);
			}
			if (intCount >= 1)
			{
				AppendInt32ToParameters(w1);
				if (intCount >= 2)
				{
					AppendInt32ToParameters(w2);
					if (intCount >= 3)
					{
						AppendInt32ToParameters(w3);
						if (intCount >= 4)
						{
							AppendInt32ToParameters(w4);
							if (intCount >= 5)
							{
								AppendInt32ToParameters(w5);
								if (intCount >= 6)
								{
									AppendInt32ToParameters(w6);
									if (intCount >= 7)
									{
										AppendInt32ToParameters(w7);
										if (intCount >= 8)
										{
											AppendInt32ToParameters(w8);
											if (intCount >= 9)
											{
												AppendInt32ToParameters(w9);
												if (intCount == 10)
												{
													AppendInt32ToParameters(w10);
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			PatchArgumentLengthToActualSize();
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}

	public void AddDummyParameterLen()
	{
		int num = 0;
		for (int i = 0; i < ParameterSizeLen; i++)
		{
			AppendNetworkPacketByte((byte)((num >> i * 8) & 0xFF));
		}
		m_paramExpectedLen = num;
	}

	public void PatchArgumentLengthToActualSize()
	{
		int commandLen = m_commandLen;
		int num = m_actualSize - ParameterOffset;
		for (int i = 0; i < ParameterSizeLen; i++)
		{
			m_content[commandLen + i] = (byte)((num >> i * 8) & 0xFF);
		}
	}

	public byte[] GrabNewParameterBytes(int count, out int currentOffset)
	{
		int num = m_actualSize + count;
		currentOffset = m_actualSize;
		if (num > m_content.Length)
		{
			return null;
		}
		m_actualSize = num;
		return m_content;
	}

	public void AppendInt32ToParameters(int val)
	{
		byte[] array = GrabNewParameterBytes(4, out var currentOffset);
		array[currentOffset] = (byte)(val & 0xFF);
		array[currentOffset + 1] = (byte)((val >> 8) & 0xFF);
		array[currentOffset + 2] = (byte)((val >> 16) & 0xFF);
		array[currentOffset + 3] = (byte)((val >> 24) & 0xFF);
	}

	public void AppendStringToParameters(string str)
	{
		int length = str.Length;
		AppendInt32ToParameters(length);
		byte[] array = GrabNewParameterBytes(length * 2, out var currentOffset);
		for (int i = 0; i < length; i++)
		{
			char c = str[i];
			array[currentOffset++] = (byte)(c & 0xFF);
			array[currentOffset++] = (byte)(((int)c >> 8) & 0xFF);
		}
	}

	private int ExtractStringSizeFromBuffer(ref int offset)
	{
		return ExtractInt32FromBuffer(ref offset);
	}

	private int ExtractInt32FromBuffer(ref int offset)
	{
		return m_content[offset++] | (m_content[offset++] << 8) | (m_content[offset++] << 16) | (m_content[offset++] << 24);
	}
}

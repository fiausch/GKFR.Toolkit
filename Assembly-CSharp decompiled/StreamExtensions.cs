using System.IO;
using System.IO.Compression;
using UnityEngine;

public static class StreamExtensions
{
	public static byte[] Compress(byte[] input)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress))
		{
			gZipStream.Write(input, 0, input.Length);
		}
		return memoryStream.ToArray();
	}

	public static void CompressTo(this Stream source, Stream destination)
	{
		byte[] array = new byte[source.Length];
		source.Read(array, 0, array.Length);
		array = Compress(array);
		destination.Write(array, 0, array.Length);
	}

	public static void CopyTo(this Stream source, Stream destination)
	{
		byte[] array = new byte[source.CanSeek ? Mathf.Min((int)(source.Length - source.Position), 8192) : 8192];
		int num = 0;
		do
		{
			num = source.Read(array, 0, array.Length);
			destination.Write(array, 0, num);
		}
		while (num != 0);
	}

	public static void CopyTo(this MemoryStream source, Stream destination)
	{
		source.WriteTo(destination);
	}

	public static void CopyTo(this Stream source, MemoryStream destination)
	{
		if (source.CanSeek)
		{
			int i = (int)destination.Position;
			int num = (int)(source.Length - source.Position) + i;
			destination.SetLength(num);
			for (; i < num; i += source.Read(destination.GetBuffer(), i, num - i))
			{
			}
		}
		else
		{
			source.CopyTo(destination);
		}
	}

	public static byte[] Decompress(byte[] input)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (MemoryStream stream = new MemoryStream(input))
		{
			using GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress);
			gZipStream.CopyTo(memoryStream);
		}
		return memoryStream.ToArray();
	}

	public static void DecompressTo(this Stream source, Stream destination)
	{
		byte[] array = new byte[source.Length];
		source.Read(array, 0, array.Length);
		array = Decompress(array);
		destination.Write(array, 0, array.Length);
	}
}

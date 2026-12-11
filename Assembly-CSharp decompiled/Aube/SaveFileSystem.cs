using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;

namespace Aube;

public class SaveFileSystem : SaveSystem
{
	private ISaveFormatter m_fileFormatter;

	private ISaveFormatter m_memoryFormatter;

	public override void Delete(SavePath path)
	{
		File.Delete(path.Value);
	}

	public override AList<SavePath> GetSaveGames(string directory, string extension)
	{
		AList<SavePath> aList = new AList<SavePath>();
		if (Directory.Exists(directory))
		{
			foreach (FileInfo item in from x in new DirectoryInfo(directory).GetFiles($"*.{extension}", SearchOption.AllDirectories).ToList()
				orderby x.CreationTime
				select x)
			{
				aList.Add(new SavePath(directory, Path.GetFileNameWithoutExtension(item.Name), extension));
			}
		}
		return aList;
	}

	public override void LoadHeader(SaveContainer saveGame, SavePath path)
	{
		if (File.Exists(path.Value))
		{
			using (FileStream stream = File.OpenRead(path.Value))
			{
				LoadHeader(saveGame, GetFileFormatter(stream));
			}
			ClearFileFormatter();
		}
		else
		{
			Log.Error("SaveFileSystem: '" + path.Value + "' does not exist!");
		}
	}

	public override IEnumerator Load(SaveContainer saveGame, SavePath path, SaveContainer.LoadOption options)
	{
		if (File.Exists(path.Value))
		{
			using (FileStream stream = File.OpenRead(path.Value))
			{
				ISaveFormatter fileFormatter = GetFileFormatter(stream);
				if (LoadHeader(saveGame, fileFormatter))
				{
					if (options != SaveContainer.LoadOption.HEADER && options == SaveContainer.LoadOption.ALL)
					{
						if (saveGame.Header.HasFlag(SaveHeader.Flag.COMPRESSED))
						{
							ISaveFormatter memoryFormatter = GetMemoryFormatter();
							fileFormatter.Stream.DecompressTo(memoryFormatter.Stream);
							memoryFormatter.Stream.Seek(0L, SeekOrigin.Begin);
							yield return saveGame.LoadData(memoryFormatter);
							ClearMemoryFormatter();
						}
						else
						{
							yield return saveGame.LoadData(fileFormatter);
						}
					}
				}
			}
			ClearFileFormatter();
		}
		else
		{
			Log.Error("SaveFileSystem: '" + path.Value + "' does not exist!");
		}
	}

	public override void Save(SaveContainer saveGame, SavePath path, SaveHeader.Flags flags)
	{
		_ = DateTime.Now.Millisecond;
		if (!Directory.Exists(path.Directory))
		{
			Directory.CreateDirectory(path.Directory);
		}
		using (FileStream stream = File.Create(path.Value))
		{
			ISaveFormatter fileFormatter = GetFileFormatter(stream);
			saveGame.SaveHeader(fileFormatter, flags);
			if (flags.HasFlag(SaveHeader.Flag.COMPRESSED))
			{
				ISaveFormatter memoryFormatter = GetMemoryFormatter();
				saveGame.SaveData(memoryFormatter);
				memoryFormatter.Stream.Seek(0L, SeekOrigin.Begin);
				memoryFormatter.Stream.CompressTo(fileFormatter.Stream);
				ClearMemoryFormatter();
			}
			else
			{
				saveGame.SaveData(fileFormatter);
			}
		}
		ClearFileFormatter();
	}

	protected bool LoadHeader(SaveContainer saveGame, ISaveFormatter formatter)
	{
		if (saveGame.LoadHeader(formatter))
		{
			if (saveGame.Header.Version < saveGame.CurrentVersion)
			{
				Log.Warning(string.Format("{0}: version {1} < {2}", "SaveFileSystem", saveGame.Header.Version, saveGame.CurrentVersion));
			}
			return true;
		}
		Log.Error("Loading: invalid header");
		return false;
	}

	protected ISaveFormatter GetFileFormatter(Stream stream)
	{
		ISaveFormatter saveFormatter = m_fileFormatter ?? (m_fileFormatter = CreateFormatter(stream));
		saveFormatter.Stream = stream;
		return saveFormatter;
	}

	protected ISaveFormatter GetMemoryFormatter()
	{
		return m_memoryFormatter ?? (m_memoryFormatter = CreateFormatter(new MemoryStream()));
	}

	protected void ClearMemoryFormatter()
	{
		m_memoryFormatter.Stream.SetLength(0L);
	}

	protected void ClearFileFormatter()
	{
		m_fileFormatter.Stream = null;
	}

	protected virtual ISaveFormatter CreateFormatter(Stream stream)
	{
		return new SaveFormatter(new BinaryFormatter(), stream);
	}
}

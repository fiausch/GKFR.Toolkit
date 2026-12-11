using System;
using UnityEngine;

namespace Aube;

public class SaveManagerSwitch : SaveManager
{
	[SerializeField]
	private int m_journalSaveDataSize;

	public int JournalSaveDataSize => m_journalSaveDataSize;

	public override void initialize(Action<bool> initCallback, BasePlayerHandle.PlayerId playerId)
	{
		initCallback(obj: false);
	}

	public override void Load(string filename, Action<bool, byte[]> loadCallback)
	{
		loadCallback(arg1: false, null);
	}

	public override void Save(byte[] dataByteToSave, string filename, Action<bool> saveCallback)
	{
		saveCallback(obj: false);
	}

	public override void CleanUp()
	{
		throw new NotImplementedException();
	}

	public override void Delete(DeleteRequest request)
	{
		throw new NotImplementedException();
	}

	protected SaveManagerSwitch()
	{
	}
}

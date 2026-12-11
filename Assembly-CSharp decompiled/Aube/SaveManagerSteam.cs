using System;

namespace Aube;

public class SaveManagerSteam : SaveManager
{
	public override void initialize(Action<bool> initCallback, BasePlayerHandle.PlayerId playerId)
	{
		Log.Error("SaveManager.initialize() not working on Steam");
		initCallback?.Invoke(obj: false);
	}

	public override void Load(string filename, Action<bool, byte[]> loadCallback)
	{
		Log.Error("SaveManager.Load() not working on Steam");
		loadCallback?.Invoke(arg1: false, null);
	}

	public override void Save(byte[] dataByteToSave, string filename, Action<bool> saveCallback)
	{
		Log.Error("SaveManager.Save() not working on Steam");
		saveCallback?.Invoke(obj: false);
	}

	public override void CleanUp()
	{
	}

	public override void Delete(DeleteRequest request)
	{
		throw new NotImplementedException();
	}

	protected SaveManagerSteam()
	{
	}
}

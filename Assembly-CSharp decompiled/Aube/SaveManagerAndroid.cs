using System;

namespace Aube;

public class SaveManagerAndroid : SaveManager
{
	public override void initialize(Action<bool> initCallback, BasePlayerHandle.PlayerId playerId)
	{
		throw new NotImplementedException();
	}

	public override void Load(string filename, Action<bool, byte[]> loadCallback)
	{
		throw new NotImplementedException();
	}

	public override void Save(byte[] dataByteToSave, string filename, Action<bool> saveCallback)
	{
		throw new NotImplementedException();
	}

	public override void CleanUp()
	{
	}

	public override void Delete(DeleteRequest request)
	{
		throw new NotImplementedException();
	}

	protected SaveManagerAndroid()
	{
	}
}

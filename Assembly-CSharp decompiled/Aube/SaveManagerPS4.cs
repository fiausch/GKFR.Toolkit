using System;

namespace Aube;

public class SaveManagerPS4 : SaveManager
{
	public override void initialize(Action<bool> initCallback, BasePlayerHandle.PlayerId playerId)
	{
		throw new NotImplementedException();
	}

	public override void Load(LoadRequest request)
	{
		throw new NotImplementedException();
	}

	public override void Save(SaveRequest request)
	{
		throw new NotImplementedException();
	}

	public override void CleanUp()
	{
		throw new NotImplementedException();
	}

	public override void Delete(DeleteRequest request)
	{
		throw new NotImplementedException();
	}

	protected SaveManagerPS4()
	{
	}
}

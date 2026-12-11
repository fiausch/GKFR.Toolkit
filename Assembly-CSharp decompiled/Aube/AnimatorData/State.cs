namespace Aube.AnimatorData;

public abstract class State : Item
{
	public State(string name, bool optional = false)
		: base(name, optional)
	{
	}
}

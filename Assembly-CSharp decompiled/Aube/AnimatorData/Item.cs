using UnityEngine;

namespace Aube.AnimatorData;

public abstract class Item : AEnumKey
{
	public string Name { get; private set; }

	public int NameHash => Value;

	public virtual bool Optional { get; private set; }

	public Item(string name, bool optional)
		: base(Animator.StringToHash(name))
	{
		Name = name;
		Optional = optional;
	}
}

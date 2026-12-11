public interface IBonusItem
{
	int IName { get; }

	ECharacter ICharacter { get; }

	ERarity IRarity { get; }

	bool IsCommon();

	bool IsDefault();

	ECharacter GetOwner();
}

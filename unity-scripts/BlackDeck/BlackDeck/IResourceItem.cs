using System;

namespace BlackDeck;

public interface IResourceItem
{
	ConfigEnums.ResourceType ResourceType { get; }

	string Name { get; }

	int Amount { get; }

	int Selected { get; }

	bool IsMergeResource { get; }

	event Action OnSelectedChanged;

	void AddSelected(int addSelected = 1);

	void Unselect();
}

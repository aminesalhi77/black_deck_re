using System;
using System.Runtime.CompilerServices;

namespace BlackDeck.Data;

internal class ResourceItem : IResourceItem
{
	[CompilerGenerated]
	private Action m_OnSelectedChanged;

	public ConfigEnums.ResourceType ResourceType { get; }

	public string Name { get; }

	public int Amount { get; }

	public int Selected { get; private set; }

	public bool IsMergeResource { get; private set; }

	public event Action OnSelectedChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public ResourceItem(ConfigEnums.ResourceType resType, int amount)
	{
	}

	public ResourceItem(ConfigEnums.ResourceType resType, int amount, bool isMergeResource)
	{
	}

	public void AddSelected(int addSelected = 1)
	{
	}

	public void Unselect()
	{
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class FilterArtifactPopUp : BasePopUp
{
	public enum FilterSetsSlot
	{
		All = 0,
		Sword = 1,
		Helmet = 2,
		Shield = 3,
		Gloves = 4,
		Chest = 5,
		Foot = 6
	}

	public enum FilterAccessoriesSlot
	{
		All = 0,
		Ring = 1,
		Necklace = 2,
		Banner = 3
	}

	public enum FilterArtifactType
	{
		All = 0,
		Melee = 1,
		Ranged = 2
	}

	[CompilerGenerated]
	private Action m_OnChanged;

	[SerializeField]
	private GameObject disableFilterState;

	[SerializeField]
	private GameObject setsState;

	[SerializeField]
	private GameObject accessoriesState;

	[SerializeField]
	private GameObject resetFiltersNormalState;

	[SerializeField]
	private GameObject resetFiltersDisabledState;

	[SerializeField]
	private TabsPanel setsTabs;

	[SerializeField]
	private TabsPanel accessoriesTabs;

	[SerializeField]
	private TabsPanel artifactTypeTabs;

	[SerializeField]
	private TabsPanel fractionTabs;

	[SerializeField]
	private TabsPanel rankTabs;

	private bool _ignoreChanged;

	public FilterSetsSlot SetsSlot
	{
		get
		{
			return FilterSetsSlot.All;
		}
		set
		{
		}
	}

	public FilterAccessoriesSlot AccessoriesSlot
	{
		get
		{
			return FilterAccessoriesSlot.All;
		}
		set
		{
		}
	}

	public FilterArtifactType ArtifactType
	{
		get
		{
			return FilterArtifactType.All;
		}
		set
		{
		}
	}

	public ConfigEnums.FractionType Fraction
	{
		get
		{
			return ConfigEnums.FractionType.None;
		}
		set
		{
		}
	}

	public int Rank
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool IsFilter => false;

	public event Action OnChanged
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

	public override void OnCreate()
	{
	}

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	public void SetAccessoriesState(bool isAccessoriesState)
	{
	}

	public void ResetFilters()
	{
	}

	private void OnTabSelected(TabInfo tabInfo)
	{
	}

	private void Changed()
	{
	}

	protected override List<GameObject> GetTapGameObjects()
	{
		return null;
	}
}

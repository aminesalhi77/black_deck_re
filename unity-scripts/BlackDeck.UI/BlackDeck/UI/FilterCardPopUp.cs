using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class FilterCardPopUp : BasePopUp
{
	public enum FilterAttackType
	{
		All = 0,
		Melee = 1,
		Ranged = 2
	}

	[CompilerGenerated]
	private Action<CardFilter> m_OnChanged;

	[SerializeField]
	private GameObject disableFilterState;

	[SerializeField]
	[Space]
	private GameObject resetFiltersNormalState;

	[SerializeField]
	private GameObject resetFiltersDisabledState;

	[SerializeField]
	[Space]
	private TabsPanel attackTypeTabs;

	[SerializeField]
	private TabsPanel fractionTabs;

	[SerializeField]
	private TabsPanel rankTabs;

	[SerializeField]
	private TribesTabsPanel tribesTabs;

	private Vector2 _startAnchorMin;

	private Vector2 _startAnchorMax;

	private Vector2 _startPivot;

	private Vector2 _startAnchoredPosition;

	private bool _isStartSavePosition;

	private bool _ignoreChanged;

	public FilterAttackType AttackType
	{
		get
		{
			return FilterAttackType.All;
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

	public int TribeId
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public virtual bool IsFilter => false;

	public event Action<CardFilter> OnChanged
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

	public virtual void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	public void ResetFilters()
	{
	}

	public void OnResetFiltersClick()
	{
	}

	protected virtual void SilentResetFilters()
	{
	}

	protected virtual void OnChangedInvoke()
	{
	}

	protected void OnTabSelected(TabInfo tabInfo)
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

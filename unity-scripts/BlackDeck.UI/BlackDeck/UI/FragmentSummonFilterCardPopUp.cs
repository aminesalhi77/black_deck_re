using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class FragmentSummonFilterCardPopUp : BasePopUp
{
	public struct FilterChanges((int, int) quantityValues, ConfigEnums.RarityType rarityType, ConfigEnums.CardTypes cardType, ConfigEnums.FractionType fraction, int tribe)
	{
		public (int, int) QuantityValues { get; } = default;

		public ConfigEnums.RarityType RarityType { get; } = ConfigEnums.RarityType.None;

		public ConfigEnums.CardTypes CardType { get; } = ConfigEnums.CardTypes.Unit;

		public ConfigEnums.FractionType Fraction { get; } = ConfigEnums.FractionType.None;

		public int Tribe { get; } = 0;
	}

	[CompilerGenerated]
	private Action<FilterChanges> m_OnChanged;

	[SerializeField]
	private GameObject disableFilterState;

	[Space]
	[SerializeField]
	private GameObject resetFiltersNormalState;

	[SerializeField]
	private GameObject resetFiltersDisabledState;

	[SerializeField]
	[Space]
	private TabsPanel quantityTabs;

	[SerializeField]
	private TabsPanel rarityTabs;

	[SerializeField]
	private TabsPanel typeTabs;

	[SerializeField]
	private TabsPanel fractionTabs;

	[SerializeField]
	private TribesTabsPanel tribesTabs;

	private Vector2 _startAnchorMin;

	private Vector2 _startAnchorMax;

	private Vector2 _startPivot;

	private Vector2 _startAnchoredPosition;

	private bool _isStartSavePosition;

	private readonly Vector3[] _corners;

	private bool _ignoreChanged;

	public int Quantity
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public ConfigEnums.RarityType RarityType
	{
		get
		{
			return ConfigEnums.RarityType.None;
		}
		set
		{
		}
	}

	public ConfigEnums.CardTypes CardType
	{
		get
		{
			return ConfigEnums.CardTypes.Unit;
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

	public int Tribe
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

	public event Action<FilterChanges> OnChanged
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

	public (int, int) GetQuantityValues()
	{
		return default;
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

	protected override List<GameObject> GetTapGameObjects()
	{
		return null;
	}

	private void Changed()
	{
	}
}

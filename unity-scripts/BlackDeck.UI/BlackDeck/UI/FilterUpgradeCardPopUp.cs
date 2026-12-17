using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class FilterUpgradeCardPopUp : FilterCardPopUp
{
	public enum FilterUpgradeType
	{
		All = 0,
		Cards = 1,
		Items = 2
	}

	[CompilerGenerated]
	private Action<FilterUpgradeType> m_OnUpgradeTypeChanged;

	[SerializeField]
	private TabsPanel upgradeTypeTabs;

	public FilterUpgradeType UpgradeType
	{
		get
		{
			return FilterUpgradeType.All;
		}
		set
		{
		}
	}

	public override bool IsFilter => false;

	public event Action<FilterUpgradeType> OnUpgradeTypeChanged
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

	public override void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	protected override void SilentResetFilters()
	{
	}

	protected override void OnChangedInvoke()
	{
	}
}

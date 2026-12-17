using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class FilterSparringPitCardPopUp : FilterCardPopUp
{
	[CompilerGenerated]
	private Action<ConfigEnums.CardTypes> m_OnCardTypeChanged;

	[SerializeField]
	private TabsPanel cardTypeTabs;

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

	public override bool IsFilter => false;

	public event Action<ConfigEnums.CardTypes> OnCardTypeChanged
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

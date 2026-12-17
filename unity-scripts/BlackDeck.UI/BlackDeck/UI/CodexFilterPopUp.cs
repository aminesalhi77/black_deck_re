using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class CodexFilterPopUp : BasePopUp
{
	[CompilerGenerated]
	private Action<ConfigEnums.RarityType> m_OnRarityChanged;

	[CompilerGenerated]
	private Action<ConfigEnums.AttackTypes> m_OnAttackTypeChanged;

	[CompilerGenerated]
	private Action<ConfigEnums.CardTypes> m_OnCardTypeChanged;

	[CompilerGenerated]
	private Action<int> m_OnCardTribeChanged;

	[CompilerGenerated]
	private Action m_OnResetFiltersClicked;

	[SerializeField]
	private SwapStateButton resetFiltersButton;

	[SerializeField]
	private GameObject disableFilterState;

	[SerializeField]
	[Space]
	private RarityFilterButtonData[] rarityFilterButtons;

	[SerializeField]
	private AttackFilterButtonData[] attackFilterButtons;

	[SerializeField]
	private CardFilterButtonData[] cardFilterButtons;

	[SerializeField]
	private TribesTabsPanel tribesTabs;

	private ConfigEnums.RarityType _selectedRarity;

	private ConfigEnums.CardTypes _selectedCardType;

	private ConfigEnums.AttackTypes _selectedAttackType;

	public bool IsFilterActive => false;

	public event Action<ConfigEnums.RarityType> OnRarityChanged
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

	public event Action<ConfigEnums.AttackTypes> OnAttackTypeChanged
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

	public event Action<int> OnCardTribeChanged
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

	public event Action OnResetFiltersClicked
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

	public void Setup(ConfigEnums.RarityType selectedRarity, ConfigEnums.AttackTypes selectedAttackType, ConfigEnums.CardTypes selectedCardType, int tribe)
	{
	}

	public override void OnCreate()
	{
	}

	protected void OnDestroy()
	{
	}

	public override void ResetElement()
	{
	}

	public void OnRarityButtonClick(SwapStateButton button)
	{
	}

	public void OnAttackTypeButtonClick(SwapStateButton button)
	{
	}

	public void OnCardTypeButtonClick(SwapStateButton button)
	{
	}

	public void OnResetFiltersClick()
	{
	}

	private void SetupRarityFilterButtons()
	{
	}

	private void SetupAttackFilterButtons()
	{
	}

	private void SetupCardFilterButtons()
	{
	}

	private void SetupResetFilterButton()
	{
	}

	protected override List<GameObject> GetTapGameObjects()
	{
		return null;
	}

	private void OnTribesFilterChanged(TabInfo tabInfo)
	{
	}
}

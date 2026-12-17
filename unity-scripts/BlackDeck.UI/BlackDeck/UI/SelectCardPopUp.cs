using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class SelectCardPopUp : BaseWindow
{
	[CompilerGenerated]
	private sealed class _003CScrollToCard_003Ed__39 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SelectCardPopUp _003C_003E4__this;

		private List<DynamicElement<SelectCard, IDeckCard>>.Enumerator _003C_003E7__wrap1;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CScrollToCard_003Ed__39(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[SerializeField]
	private EffectScroll scroll;

	[SerializeField]
	private SelectCardDynamicGrid selectCardDynamicGrid;

	[SerializeField]
	private SwapStateButton cardSortButton;

	[SerializeField]
	private CardsSortSwitcherPopUp cardsSortSwitcherPopUp;

	[SerializeField]
	private FilterSparringPitCardPopUp filterSparringPitCardPopUp;

	[SerializeField]
	private FilterStateButton filterStateButton;

	[SerializeField]
	private SwapStateButton confirmButton;

	[SerializeField]
	[Space]
	private Vector2 useExpCardSpacing;

	[SerializeField]
	private Vector2 onlyCardSpacing;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureSparringPit _featureSparringPit;

	private IFeatureDecks _featureDecks;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private IFeatureFoil _featureFoil;

	private IDeckCard _deckCard;

	private DataTypes.CardsSortType _cardsSortType;

	private Action<IDeckCard> _confirmTap;

	private Predicate<IDeckCard> _selectRules;

	private Action<IDeckCard> _notRuleCardSelect;

	private bool _isCanSelectCardWithArtifacts;

	private List<IDeckCard> _cards;

	private CardFilter _cardFilter;

	private ConfigEnums.SelectCardPopupSource _setupSource;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	public void Setup(IDeckCard deckCard, Predicate<IDeckCard> predicate, Action<IDeckCard> confirmTap, Predicate<IDeckCard> selectRules, Action<IDeckCard> notRuleCardSelect, ConfigEnums.SelectCardPopupSource setupSource, bool isUseMaxState = true, bool autoScroll = true, bool isCanSelectCardWithArtifacts = true, bool isUseCardExpSlider = true, bool isShowSortButton = true)
	{
	}

	protected override void OnClose()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnConfirmTap()
	{
	}

	public void OnSortTap()
	{
	}

	public void OnFilterTap()
	{
	}

	private void OnCardSelected(SelectCard card)
	{
	}

	private void CheckCard(SelectCard card, Action onComplete)
	{
	}

	private void CheckEquipments(SelectCard card, Action onComplete)
	{
	}

	private void CheckFoil(SelectCard card, Action onComplete)
	{
	}

	private void ResetCardFoil(SelectCard card, Action onComplete)
	{
	}

	private void UnEquipAllEquipment(SelectCard card, Action onComplete)
	{
	}

	private void OnCardSelected(IDeckCard cardData)
	{
	}

	[IteratorStateMachine(typeof(_003CScrollToCard_003Ed__39))]
	private IEnumerator ScrollToCard()
	{
		return null;
	}

	private void ApplyFilters()
	{
	}

	private void SortCards()
	{
	}

	private int SortComparison(DynamicElement<SelectCard, IDeckCard> item1, DynamicElement<SelectCard, IDeckCard> item2)
	{
		return 0;
	}

	private void OnSelectedEvent(int sortTypeValue)
	{
	}

	private void OnDeckChanged(string changedDeckId)
	{
	}

	private void CheckInUseCards()
	{
	}

	private void OnFilterChanged(CardFilter cardFilter)
	{
	}

	private void OnCardTypeChanged(ConfigEnums.CardTypes cardType)
	{
	}

	private void OnSortSwitcherPopUpClose()
	{
	}

	private void OnFilterPopUpClose()
	{
	}

	private void SetupCardSortButton()
	{
	}

	private void SetupFilterButton()
	{
	}

	private void SetSelectedCard()
	{
	}

	private void OnCardDestroyed(string id)
	{
	}
}

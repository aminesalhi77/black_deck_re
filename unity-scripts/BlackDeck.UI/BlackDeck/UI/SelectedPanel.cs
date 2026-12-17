using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class SelectedPanel : BaseElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CUpgrade_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SelectedPanel _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[CompilerGenerated]
	private static Action<SelectedPanel> m_OnCardSelected;

	[SerializeField]
	private CanvasGroup levelUpState;

	[SerializeField]
	private CanvasGroup rarityState;

	[SerializeField]
	private CanvasGroup skillsState;

	[SerializeField]
	private CanvasGroup traitState;

	[SerializeField]
	private BigAlertPanel bigAlertPanel;

	[SerializeField]
	private GameObject statsState;

	[SerializeField]
	private GameObject strengthParamState;

	[SerializeField]
	private GameObject skillUpgradeState;

	[SerializeField]
	private GameObject converterState;

	[SerializeField]
	private UpgradeLevelPanel upgradeLevelPanel;

	[SerializeField]
	private RarityPanel rarityPanel;

	[SerializeField]
	private CardSkillsPanel skillsPanel;

	[SerializeField]
	private TraitIcon traitIcon;

	[SerializeField]
	private TraitIcon nextTraitIcon;

	[SerializeField]
	private ConverterPanel converterPanel;

	[SerializeField]
	private ConverterParamPanel converterParamPanel;

	[SerializeField]
	private CardUI cardMain;

	[SerializeField]
	private TMP_Text selectedText;

	[SerializeField]
	private StatParam levelUpStrengthParam;

	[SerializeField]
	private StatParam maxLevelParam;

	[SerializeField]
	private StatParam levelParam;

	[SerializeField]
	private StatParam strengthParam;

	[SerializeField]
	private StatParam traitSkillLevelParam;

	[SerializeField]
	private CoinButton button;

	[SerializeField]
	private TMP_Text buttonNormalLabelText;

	[SerializeField]
	private TMP_Text buttonDisabledLabelText;

	[SerializeField]
	private GameObject buttonRewardPanel;

	[SerializeField]
	private TMP_Text buttonRewardPanelText;

	[SerializeField]
	private ScrollRect selectedCardsScroll;

	[SerializeField]
	private RectTransform selectedCardsScrollContent;

	[SerializeField]
	private GameObject scrollHintLeft;

	[SerializeField]
	private GameObject scrollHintRight;

	[SerializeField]
	private int visibleCardCount;

	private IFeatureCardLevelUp _featureCardLevelUp;

	private IFeatureCardEvolve _featureCardEvolve;

	private IFeatureCardAbilityUpgrade _featureCardAbilityUpgrade;

	private IFeatureCardTraits _featureCardTraits;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureCardConverter _featureCardConverter;

	private IFeatureFastSacrifice _featureFastSacrifice;

	private IAssets _assetsManager;

	private UsedState _state;

	private int _cardCount;

	private int _cardRank;

	private int _maxCardCount;

	private readonly List<SelectedPanelElement> _selectedElements;

	private UniTask _upgrade;

	private bool _cardsSelectedCreated;

	private string _selectedElementTag;

	public List<CardUI> CardsSelected => null;

	public static event Action<SelectedPanel> OnCardSelected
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

	public void Setup(ICardBase cardBase)
	{
	}

	public override void ResetElement()
	{
	}

	public void Refresh()
	{
	}

	public void SetConverterState(bool isConverterState)
	{
	}

	public void SetLevelUpState(bool isLevelUpState)
	{
	}

	public void SetEvolveState(bool isEvolveState)
	{
	}

	public void SetUpgradeSkillsState(bool isUpgradeSkillsState)
	{
	}

	public void SetTraitifyState(bool isTraitifyState)
	{
	}

	public bool CheckSelectedCard(CardDynamicElement card)
	{
		return false;
	}

	public void SetSelectedCard(CardDynamicElement card, bool isSelected, CardUI tappedCard = null)
	{
	}

	public void SetSelectedCard(ICardBase cardBase, bool isSelected, CardUI tappedCard = null)
	{
	}

	public void OnButtonTap()
	{
	}

	private void OnResourceChanged(IEventBase eventBase)
	{
	}

	[AsyncStateMachine(typeof(_003CUpgrade_003Ed__68))]
	private UniTask Upgrade()
	{
		return default;
	}

	private void SetCoinPrice(int price)
	{
	}

	private List<ICardBase> GetSelectedCards()
	{
		return null;
	}

	private void SetState(UsedState state)
	{
	}

	private SelectedPanelElement GetEmptyElement()
	{
		return null;
	}

	private SelectedPanelElement FindCard(ICardBase cardBase)
	{
		return null;
	}

	private void RemoveSlot(SelectedPanelElement element)
	{
	}

	private SelectedPanelElement FindResourceElement(IResourceItem resourceItem)
	{
		return null;
	}

	private void UpdateSelected()
	{
	}

	private int GetSelectedCount()
	{
		return 0;
	}

	private int GetNotEmptyCount()
	{
		return 0;
	}

	private void CheckScroll(bool isSelect)
	{
	}

	private void EnableScroll(bool isEnable)
	{
	}

	private void MoveElements()
	{
	}

	private SelectedPanelElement CreateEmptyElement()
	{
		return null;
	}
}

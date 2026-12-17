using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class DeckBuilderWindow : BaseWindowWithData<DeckBuilderWindowData>, ITopPanelWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetupTutorialOverrideCardItemIdInCollection_003Ed__80 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public DeckBuilderWindow _003C_003E4__this;

		public Func<IDeckCard, bool> condition;

		public string tutorialOverrideId;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetupTutorialOverrideCardItemIdInDeck_003Ed__79 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public DeckBuilderWindow _003C_003E4__this;

		public Func<IDeckCard, bool> condition;

		public string tutorialOverrideId;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSwapCardsAsync_003Ed__74 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ICardBase card1;

		public DeckBuilderWindow _003C_003E4__this;

		public CancellationToken token;

		public CardUI card2;

		private string _003CswapCardId_003E5__2;

		private bool _003CsimpleDeck_003E5__3;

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

	[SerializeField]
	private ScrollRect scrollRect;

	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private DecksPanel decksPanel;

	[SerializeField]
	private LayoutElement decksPanelLayoutElement;

	[SerializeField]
	private RectTransform decksBlockRect;

	[SerializeField]
	private CardCollectionPanel cardCollectionPanel;

	[SerializeField]
	private CanvasGroup buttonsBarCanvasGroup;

	[SerializeField]
	private PositionPanel positionPanel;

	[SerializeField]
	private GameObject attackState;

	[SerializeField]
	private GameObject defendState;

	[SerializeField]
	private GameObject positionState;

	[SerializeField]
	private GameObject selectModeState;

	[SerializeField]
	private RectTransform godsPreviewInfoButton;

	[SerializeField]
	private RectTransform decksRect;

	[SerializeField]
	private RectTransform decksDynamicScrollRect;

	[SerializeField]
	private float normalDecksHeight;

	[SerializeField]
	private float godsDecksHeight;

	[SerializeField]
	private float decksPanelHeight;

	[SerializeField]
	private float decksPanelPositionHeight;

	[SerializeField]
	private float decksPanelGodsDeltaHeight;

	[SerializeField]
	private float decksBlockTop;

	[SerializeField]
	private float decksBlockPositionTop;

	private IFeatureDecks _featureDecks;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureTutorial _featureTutorial;

	private IFeatureAutoEquipDeck _featureAutoEquipDeck;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private IFeatureGods _featureGods;

	private IFeatureGodsDecks _featureGodsDecks;

	private IFeatureFoil _featureFoil;

	private bool _isGods;

	private IDeckCard _useCard;

	private bool _isEquipState;

	private IDeckCard _deckCardSelected;

	private CardInfoPopUp _hiddenCardInfoPopUp;

	private bool _isCardTapSubscribe;

	private bool _tutorialScrolling;

	private int _selectDeckIndex;

	private Vector2 _decksDynamicScrollRectAnchoredPosition;

	private const string OverrideCardItemIdRareCard = "Card.DeckBuilder.TutorialRareCard";

	private const string OverrideCardItemIdCardGod = "Card.DeckBuilder.TutorialCardGod";

	private const string OverrideCardItemIdCardForFoil = "Card.DeckBuilder.TutorialCardForFoil";

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public string DeckSid => null;

	public int SelectDeckIndex => 0;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	protected override void AfterOpen()
	{
	}

	protected override void AfterClose()
	{
	}

	public override void OnVisible()
	{
	}

	public override void OnBack()
	{
	}

	private void OnAutoEquipDeckHandler(string changedDeckId)
	{
	}

	public void OnGodsPreviewInfoTap()
	{
	}

	public void OnApplyDeck()
	{
	}

	public void ResetSelectDeckIndex()
	{
	}

	private void OpenTriggers()
	{
	}

	private void OnDeckChanged(string changedDeckId)
	{
	}

	private void OnCardTap(CardUI cardUi)
	{
	}

	private void ResetState()
	{
	}

	private void OnEquip(IDeckCard deckCard)
	{
	}

	private void OnUnEquip(IDeckCard deckCard)
	{
	}

	private void OnLevelUp(IDeckCard deckCard)
	{
	}

	private void OnEvolve(IDeckCard deckCard)
	{
	}

	private void OnAscension(IDeckCard deckCard)
	{
	}

	private void OnUpgradeSkills(IDeckCard deckCard)
	{
	}

	private void SetEquipState(bool isEquipState, IDeckCard deckCard = null)
	{
	}

	private void SwapCards(ICardBase card1, CardUI card2)
	{
	}

	[AsyncStateMachine(typeof(_003CSwapCardsAsync_003Ed__74))]
	private UniTask SwapCardsAsync(ICardBase card1, CardUI card2, CancellationToken token)
	{
		return default;
	}

	private void OnDisableUseState(CardCollectionPanel cardCollection)
	{
	}

	private void OnCardsChanged()
	{
	}

	private void OnShardsChanged()
	{
	}

	private void SetupTutorialOverrideCardItemId()
	{
	}

	[AsyncStateMachine(typeof(_003CSetupTutorialOverrideCardItemIdInDeck_003Ed__79))]
	private UniTask SetupTutorialOverrideCardItemIdInDeck(Func<IDeckCard, bool> condition, string tutorialOverrideId, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CSetupTutorialOverrideCardItemIdInCollection_003Ed__80))]
	private UniTask SetupTutorialOverrideCardItemIdInCollection(Func<IDeckCard, bool> condition, string tutorialOverrideId, CancellationToken token)
	{
		return default;
	}

	private void UpToFirstCard(string id)
	{
	}

	private void TutorialUpToFirstCard(IFeatureTutorialStep step)
	{
	}

	private void OnStepStart(IFeatureTutorialStep step)
	{
	}

	private void CheckTutorialUpToFirstCard()
	{
	}

	private void OnUpdateScroll()
	{
	}

	private void OnSelectedDeckChanged(int deckIndex)
	{
	}
}

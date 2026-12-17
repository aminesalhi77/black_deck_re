using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI.Extensions;

namespace BlackDeck.UI;

public class DecksBasePanel<T> : BaseElement where T : notnull, DynamicGrid<DeckPanel, DeckDynamicController>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnDefenceTapAsync_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public DecksBasePanel<T> _003C_003E4__this;

		public CancellationToken token;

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
	private struct _003COnSelectDeckAsync_003Ed__71 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public DecksBasePanel<T> _003C_003E4__this;

		public CancellationToken token;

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
	private Action<int> m_OnSelectedDeckChanged;

	[SerializeField]
	protected T deckDynamicGrid;

	[SerializeField]
	private DeckPanel singleDeck;

	[SerializeField]
	private EffectScroll scroll;

	[SerializeField]
	private HorizontalScrollSnap scrollSnap;

	[SerializeField]
	private GameObject scrollDecksState;

	[SerializeField]
	private GameObject singleDeckState;

	[SerializeField]
	private GameObject deckDescriptionState;

	[SerializeField]
	private TMP_Text deckDescriptionText;

	[SerializeField]
	[Space]
	private GameObject defenceDeckIconState;

	[SerializeField]
	private ParticlePlay defenceIconEffect;

	[SerializeField]
	private GameObject defenceDeckButtonState;

	[SerializeField]
	private GameObject defenceDeckButtonIconState;

	[SerializeField]
	private GameObject defenceDeckButtonNormalState;

	[SerializeField]
	private GameObject defenceDeckButtonDisabledState;

	[Space]
	[SerializeField]
	private GameObject deckPowerIconState;

	[SerializeField]
	private GameObject deckPowerIconFoilState;

	[SerializeField]
	private TMP_Text deckPowerText;

	[SerializeField]
	private TMP_Text deckNameText;

	[SerializeField]
	private GameObject textBarState;

	[SerializeField]
	private GameObject buttonsBarState;

	[Space]
	[SerializeField]
	private ButtonsBar buttonsBar;

	[Space]
	[SerializeField]
	private GameObject paginationState;

	[Space]
	[SerializeField]
	private AutoEquipPanel autoEquipPanel;

	[SerializeField]
	private bool showAutoEquipButton;

	private IFeatureDecks _featureDecks;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGods _featureGods;

	private IFeatureGodsDecks _featureGodsDecks;

	private IFeatureRank _featureRank;

	protected IFeatureAutoEquipDeck FeatureAutoEquipDeck;

	protected IFeatureEquipmentCollection FeatureEquipmentCollection;

	private IReadOnlyList<IDeckCard> _deckCards;

	private readonly List<IReadOnlyList<IDeckCard>> _cards;

	private bool _isDefenceDeck;

	private bool _isDefencePressedOnSelectedDeck;

	private bool _isGray;

	public int _deckCount;

	public int _deckGodsCount;

	private bool _isCardEquipState;

	protected ConfigEnums.DeckType DeckType;

	protected ConfigEnums.DeckType GodsDeckType;

	protected string DeckId;

	protected IReadOnlyList<string> AvailableTags;

	protected bool IsSingleDeck;

	public int CurrentDeckIndex => 0;

	public string CurrentDeckSId => null;

	public ConfigEnums.DeckType SelectedDeckType => ConfigEnums.DeckType.SimpleDeck;

	public DeckPanel CurrentDeckPanel => null;

	protected bool IsEnemy { get; private set; }

	public event Action<int> OnSelectedDeckChanged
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

	public void Setup(string deckId = null, bool isDefenceDeck = false, string selectedDeck = "", ConfigEnums.DeckType deckType = ConfigEnums.DeckType.SimpleDeck, IReadOnlyList<string> availableTags = null)
	{
	}

	public void Setup(ConfigEnums.DeckType deckType, string selectedDeck = "")
	{
	}

	public void SetupEnemy(IReadOnlyList<IDeckCard> deckCards, ConfigEnums.DeckType deckType, bool isGray)
	{
	}

	public void SetupGuildWarEnemy(IReadOnlyList<IDeckCard> cards0, IReadOnlyList<IDeckCard> cards1, IReadOnlyList<IDeckCard> cards2, IReadOnlyList<IDeckCard> cardsGods0, IReadOnlyList<IDeckCard> cardsGods1, IReadOnlyList<IDeckCard> cardsGods2, bool attackDeck, int deckIndex, bool forceSelectButtonsState)
	{
	}

	public override void ResetElement()
	{
	}

	public void Restart()
	{
	}

	public virtual void Refresh()
	{
	}

	public void SetUsedEquipState(bool isUseState, bool isLeader = false)
	{
	}

	public void UnEquip(IDeckCard cardData)
	{
	}

	public void OnSelectDeck()
	{
	}

	[AsyncStateMachine(typeof(DecksBasePanel<>._003COnSelectDeckAsync_003Ed__71))]
	private UniTaskVoid OnSelectDeckAsync(CancellationToken token)
	{
		return default;
	}

	public void OnDefenceTap()
	{
	}

	public void OnDefenceDisabledTap()
	{
	}

	public bool CheckSwapCards(ICardBase card1, CardUI card2)
	{
		return false;
	}

	public void OnChangePageTap(int page)
	{
	}

	private void UpdatePages(int count, bool isMulti = false)
	{
	}

	[AsyncStateMachine(typeof(DecksBasePanel<>._003COnDefenceTapAsync_003Ed__77))]
	private UniTaskVoid OnDefenceTapAsync(CancellationToken token)
	{
		return default;
	}

	private void SetupDeckPanels(List<DeckDynamicController> decks)
	{
	}

	private DeckPanel GetDeckPanel(int index)
	{
		return null;
	}

	private string GetDeckId(int index)
	{
		return null;
	}

	protected void UpdateInfo(bool isDefenceAnimation = false)
	{
	}

	private void OnDeckChanged(string changedDeckId)
	{
	}

	private void OnCardChanged(IDeckCard deckCard, bool isUpdateAutoEquipDeck)
	{
	}

	private void OnCardGodsChanged(IDeckCard deckCard)
	{
	}

	private void UpdateAutoEquipState(bool isActive)
	{
	}

	public void OnAutoEquipTap()
	{
	}
}

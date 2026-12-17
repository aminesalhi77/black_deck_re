using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureAutoEquipDeck : FeatureBase, IFeatureAutoEquipDeck, IFeature
{
	private class DeckState
	{
		public bool IsGodsDeck;

		public IDeckCard? PreviousLeaderCard;

		public IReadOnlyList<IDeckCard> PreviousAcolyteCards;

		public IDeckCard? NextLeaderCard;

		public IReadOnlyList<IDeckCard> NextAcolyteCards;

		public (Dictionary<DeckCardEquipUnEquip, List<string>> changedCardsMap, List<string> allAcoluteCardsIds) DiffNextCardsIds => default;

		public (Dictionary<DeckCardEquipUnEquip, List<string>> changedCardsMap, List<string> allAcoluteCardsIds) DiffPreviousCardsIds => default;

		private (Dictionary<DeckCardEquipUnEquip, List<string>>, List<string>) GetDiff(IDeckCard? previousLeaderCard, IReadOnlyList<IDeckCard> previousAcolyteCards, IDeckCard? nextLeaderCard, IReadOnlyList<IDeckCard> nextAcolyteCards)
		{
			return default;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAutoEquipDeck_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureAutoEquipDeck _003C_003E4__this;

		public string deckId;

		public IReadOnlyList<string> availableTags;

		public CancellationToken token;

		private ConfigEnums.DeckType _003CdeckType_003E5__2;

		private bool _003CisGodsDeck_003E5__3;

		private DeckState _003CdeckState_003E5__4;

		private List<IDeckCard> _003CallNextCards_003E5__5;

		private List<string> _003CallNextCardIds_003E5__6;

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
	private struct _003CAutoEquipEquipments_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isGodsDeck;

		public FeatureAutoEquipDeck _003C_003E4__this;

		public IReadOnlyList<string> cardIds;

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
	private struct _003CUndoAutoEquipDeck_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureAutoEquipDeck _003C_003E4__this;

		public string deckId;

		public CancellationToken token;

		private DeckState _003CdeckState_003E5__2;

		private List<string> _003CallNextCardIds_003E5__3;

		private ConfigEnums.DeckType _003CdeckType_003E5__4;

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
	private struct _003CUndoAutoEquipEquipments_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isGodsDeck;

		public FeatureAutoEquipDeck _003C_003E4__this;

		public IEnumerable<string> cardIds;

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
	private Action<string>? m_OnAutoEquipDeck;

	private IFeatureDecks _featureDecks;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureApplication _featureApplication;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureGuildBoss _featureGuildBoss;

	private IFeatureSparringPit _featureSparringPit;

	private IFeatureGods _featureGods;

	private IFeatureGodsDecks _featureGodsDecks;

	private DataFeatureRank _dataFeatureRank;

	private readonly Dictionary<string, DeckState> _decksState;

	public event Action<string>? OnAutoEquipDeck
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

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	private int GetDeckCapacity(bool isGodsDeck)
	{
		return 0;
	}

	private ConfigEnums.CardTypes GetLeaderType(bool isGodsDeck)
	{
		return ConfigEnums.CardTypes.Unit;
	}

	private ConfigEnums.CardTypes GetAcolyteType(bool isGodsDeck)
	{
		return ConfigEnums.CardTypes.Unit;
	}

	private IDeckCard GetLeaderCard(string deckId, bool isGodsDeck)
	{
		return null;
	}

	private IReadOnlyList<IDeckCard> GetAcolyteCards(string deckId, bool isGodsDeck)
	{
		return null;
	}

	private void OnCardChangedHandler(IEventBase eventBase)
	{
	}

	private IEnumerable<IDeckCard> GetFreeCards(ConfigEnums.DeckType deckType, IReadOnlyList<string> availableTags)
	{
		return null;
	}

	private BigNumber GetCardPower(IDeckCard? card)
	{
		return default;
	}

	public ConfigEnums.AutoEquipState GetAutoEquipState(string deckId, IReadOnlyList<string> availableTags)
	{
		return ConfigEnums.AutoEquipState.Locked;
	}

	private bool HasNoLeaderCard(IDeckCard? leaderCard, IEnumerable<IDeckCard> freeCards, bool isGod)
	{
		return false;
	}

	private bool HasNoPowerfulCards(IDeckCard? leaderCard, IReadOnlyList<IDeckCard> acolyteCards, IEnumerable<IDeckCard> freeCards, bool isGod)
	{
		return false;
	}

	private bool HasAlertState(IDeckCard? leaderCard, IReadOnlyCollection<IDeckCard> acolyteCards, IEnumerable<IDeckCard> freeCards, bool isGod)
	{
		return false;
	}

	private DeckState CalculateDeckState(IDeckCard? previousLeaderCard, IReadOnlyList<IDeckCard> previousUnitCards, IEnumerable<IDeckCard> freeCards, bool isGod)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CAutoEquipDeck_003Ed__31))]
	public UniTask AutoEquipDeck(string deckId, IReadOnlyList<string> availableTags, CancellationToken token)
	{
		return default;
	}

	private void RemoveIsNewFromCards(IEnumerable<IDeckCard> allCardsIds, bool isGodsDeck)
	{
	}

	private void SendAutoEquipEvent(string deckId, ConfigEnums.DeckType deckType, DeckState deckState)
	{
	}

	[AsyncStateMachine(typeof(_003CAutoEquipEquipments_003Ed__34))]
	private UniTask AutoEquipEquipments(IReadOnlyList<string> cardIds, bool isGodsDeck, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CUndoAutoEquipDeck_003Ed__35))]
	public UniTask UndoAutoEquipDeck(string deckId, CancellationToken token)
	{
		return default;
	}

	private List<string> MergeAllGodsCards(string altar, List<string> gods)
	{
		return null;
	}

	private void SendUndoAutoEquipEvent(string deckId, ConfigEnums.DeckType deckType, DeckState deckState)
	{
	}

	[AsyncStateMachine(typeof(_003CUndoAutoEquipEquipments_003Ed__38))]
	private UniTask UndoAutoEquipEquipments(IEnumerable<string> cardIds, bool isGodsDeck, CancellationToken token)
	{
		return default;
	}

	public void ResetDeck(string deckId)
	{
	}

	public void ResetAllDecks()
	{
	}
}

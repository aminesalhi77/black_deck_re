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

public class FeatureDecks : FeatureBase, IFeatureDecks, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CChangeDefenceDeck_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureDecks _003C_003E4__this;

		public int tab;

		public CancellationToken token;

		private UniTask<ChangeDefendDeckRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CChangeSelectedDeck_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureDecks _003C_003E4__this;

		public int tab;

		public ConfigEnums.DeckType deckType;

		public CancellationToken token;

		private UniTask<ChangeSelectedDeckRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CCheckCurrentWarDecks_003Ed__76 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureDecks _003C_003E4__this;

		public CancellationToken token;

		private UniTask<BlackDeck.Network.NetworkRequestBase2<NetworkResultDecksGet>>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private UniTask<DataRequestUpdateDecks>.Awaiter _003C_003Eu__3;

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
	private struct _003CCopyDeck_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureDecks _003C_003E4__this;

		public string sourceDeckId;

		public string targetDeckId;

		public CancellationToken token;

		private UniTask<CopyDeckRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CCopyGuildWarAttackDeck_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureDecks _003C_003E4__this;

		public CancellationToken token;

		private int _003CdeckCount_003E5__2;

		private int _003Ci_003E5__3;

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
	private struct _003CEquipUnEquipCard_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string deckSid;

		public bool isActive;

		public Dictionary<DeckCardEquipUnEquip, List<string>> changedCardIds;

		public string leaderId;

		public List<string> allUnitCardIds;

		public CancellationToken token;

		private UniTask<DeckEquipUnEquipRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CProcessSyncDecks_003Ed__73 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureDecks _003C_003E4__this;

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
	private struct _003CSetDecksAsync_003Ed__81 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureDecks _003C_003E4__this;

		public CancellationToken token;

		public IReadOnlyList<NetworkPlayerDeck> newDecks;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<DataRequestUpdateDecks>.Awaiter _003C_003Eu__2;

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
	private struct _003CSyncDecksAsync_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureDecks _003C_003E4__this;

		public CancellationToken token;

		private List<NetworkPlayerDeck> _003CupdateDecks_003E5__2;

		private UniTask<BlackDeck.Network.NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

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
	private Action<string> m_OnDeckChanged;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureArena _featureArena;

	private IFeatureTownHall _featureTownHall;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureGods _featureGods;

	private IFeatureGodsDecks _featureGodsDecks;

	private ILocalization _localization;

	private DataFeatureDecks _dataFeatureDecks;

	private DataFeatureCardsStats _dataFeatureCardsStats;

	private IReadOnlyList<IDeckCard> _targetDeckCards;

	private readonly Dictionary<string, (NetworkPlayerDeck deck, IReadOnlyList<IDataModelCard> cards)> _cacheDecks;

	private bool _isSetDecks;

	private bool _dirtyDecks;

	private DateTime _syncDecksTime;

	public int DeckCapacity => 0;

	public int UnitsPoolCount => 0;

	public int HeroesPoolCount => 0;

	public IReadOnlyList<IDeckCard> TargetDeckCards
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string TargetDeckSId { get; set; }

	public string TargetDeckUniqId { get; set; }

	public event Action<string> OnDeckChanged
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

	private void InvokeOnDecksChanged(IEventBase eventBase)
	{
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	public string DeckIdByNumber(int number, ConfigEnums.DeckType deckType = ConfigEnums.DeckType.SimpleDeck)
	{
		return null;
	}

	public int GetDeckCount(ConfigEnums.DeckType deckType)
	{
		return 0;
	}

	[AsyncStateMachine(typeof(_003CChangeDefenceDeck_003Ed__40))]
	public UniTask ChangeDefenceDeck(int tab, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CChangeSelectedDeck_003Ed__41))]
	public UniTask ChangeSelectedDeck(int tab, ConfigEnums.DeckType deckType, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCopyDeck_003Ed__42))]
	public UniTask CopyDeck(string sourceDeckId, string targetDeckId, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCopyGuildWarAttackDeck_003Ed__43))]
	public UniTask CopyGuildWarAttackDeck(CancellationToken token)
	{
		return default;
	}

	public int DeckNumberByID(string deckId)
	{
		return 0;
	}

	public ConfigEnums.DeckType DeckTypeByID(string deckId)
	{
		return ConfigEnums.DeckType.SimpleDeck;
	}

	public string GetDeckNameShort(string deckId, bool isSingleDeck = false)
	{
		return null;
	}

	public string GetDeckName(string deckId, bool isSingleDeck = false)
	{
		return null;
	}

	public string GetFrozenDeckName(string deckId, bool isSingleDeck = false)
	{
		return null;
	}

	public string GetDeckDescriptionKey(string deckId, ConfigEnums.DeckType deckType)
	{
		return null;
	}

	public bool IsCardMatchingTag(IDeckCard card, IReadOnlyList<string> tags)
	{
		return false;
	}

	public IReadOnlyList<IDeckCard> GetDeckCards(string deckId, IReadOnlyList<string> availableCardTags = null)
	{
		return null;
	}

	public IDeckCard GetDeckLeaderCard(string deckId, IReadOnlyList<string> availableCardTags = null)
	{
		return null;
	}

	public bool IsAnyCardFoil(string deckId)
	{
		return false;
	}

	public bool IsAnyCardFoil(IReadOnlyList<IDeckCard> cards)
	{
		return false;
	}

	public BigNumber GetDeckPower(string deckId)
	{
		return default;
	}

	public BigNumber GetDeckPower(IReadOnlyList<IDeckCard> cards)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CEquipUnEquipCard_003Ed__57))]
	public UniTask EquipUnEquipCard(string deckSid, bool isActive, Dictionary<DeckCardEquipUnEquip, List<string>> changedCardIds, string leaderId, List<string> allUnitCardIds, CancellationToken token)
	{
		return default;
	}

	public bool IsDeckContainsCard(string deckSid, IDeckCard card)
	{
		return false;
	}

	public bool IsDeckContains(string deckSid, IDeckCard card)
	{
		return false;
	}

	public bool IsAnyDeckContains(IDeckCard card)
	{
		return false;
	}

	public void SetDecks(IReadOnlyList<NetworkPlayerDeck> newDecks)
	{
	}

	public int GetFreeUnitsSlots()
	{
		return 0;
	}

	public int GetFreeHeroSlots()
	{
		return 0;
	}

	private void OnTownHallCardClassUpgraded()
	{
	}

	private void OnCardChanged(IDeckCard _, bool __)
	{
	}

	private void OnGodsCardsChanged()
	{
	}

	private void OnGodsCardChanged(IDeckCard card)
	{
	}

	private void OnArenaChanged(bool _)
	{
	}

	private void OnTownHallUpgraded(ConfigEnums.FractionType _)
	{
	}

	private void OnGuildWarsChanged()
	{
	}

	private void OnJoinLeaveGuild()
	{
	}

	private static int RemoveString(string startValue, string removeValue)
	{
		return 0;
	}

	[AsyncStateMachine(typeof(_003CProcessSyncDecks_003Ed__73))]
	private UniTask ProcessSyncDecks(CancellationToken token)
	{
		return default;
	}

	private void SetNextSyncDecksTime()
	{
	}

	private void SyncDecksNow()
	{
	}

	[AsyncStateMachine(typeof(_003CCheckCurrentWarDecks_003Ed__76))]
	private UniTask CheckCurrentWarDecks(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CSyncDecksAsync_003Ed__77))]
	private UniTask SyncDecksAsync(CancellationToken token)
	{
		return default;
	}

	private void CheckSyncDeck(List<NetworkPlayerDeck> updateDecks, IDataModelDeck deckModel, ConfigEnums.DeckType deckType, string deckTypeString)
	{
	}

	private void AddDeckToSync(List<NetworkPlayerDeck> updateDecks, IDataModelDeck deckModel, ConfigEnums.DeckType deckType, string deckTypeString)
	{
	}

	private (IDataModelDeck, bool) GetDeckModel(NetworkPlayerDeck deck, List<NetworkPlayerDeck> decksSetFrozenDecks, List<(NetworkPlayerDeck, string)> setDecks)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CSetDecksAsync_003Ed__81))]
	private UniTask SetDecksAsync(IReadOnlyList<NetworkPlayerDeck> newDecks, CancellationToken token)
	{
		return default;
	}

	private void SetDeck(NetworkPlayerDeck deck, List<(IDataModelDeck, string)> decksSetId, List<NetworkPlayerDeck> setFrozenDecks, List<(NetworkPlayerDeck, string)> setDecks, ConfigEnums.DeckType deckType)
	{
	}

	private NetworkPlayerDeck CreatePlayerDeck(IDataModelDeck deckModel, ConfigEnums.DeckType deckType, string deckTypeString)
	{
		return null;
	}

	private string GetTraitsJson(List<string> cardIds)
	{
		return null;
	}

	private string GetCardSkinsJson(List<string> cardIds)
	{
		return null;
	}

	private IReadOnlyList<IDeckCard> GetDeckCards(IDataModelDeck deckModel)
	{
		return null;
	}

	private IDeckCard GetDeckLeaderCard(IDataModelDeck deckModel)
	{
		return null;
	}

	private IReadOnlyList<IDeckCard> GetDeckFull(string deckId, IReadOnlyList<string> availableCardTags = null)
	{
		return null;
	}

	private IReadOnlyList<IDeckCard> GetDeckFull(IDataModelDeck deckModel)
	{
		return null;
	}

	private IReadOnlyList<IDataModelCard> GetDeckCardModels(IDataModelDeck deckModel, ConfigEnums.DeckType deckType)
	{
		return null;
	}
}

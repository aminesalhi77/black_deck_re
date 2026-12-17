using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using BlackDeck.Data;
using BlackDeck.UI;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureCardCollection : FeatureBase, IFeatureCardCollection, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetFavoriteCard_003Ed__87 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string cardId;

		public CancellationToken token;

		private UniTask<SetFavoriteCardRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CUnEquipCardAll_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureCardCollection _003C_003E4__this;

		public ConfigEnums.DeckType deckType;

		public string cardId;

		public CancellationToken token;

		public Action onComplete;

		private UniTask<UnEquipCardAllRequest>.Awaiter _003C_003Eu__1;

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
	private Action<IDeckCard, bool> m_OnCardChanged;

	[CompilerGenerated]
	private Action m_OnCardsChanged;

	[CompilerGenerated]
	private Action<string> m_OnCardDestroyed;

	private static readonly Utf8PreparedFormat<ConfigEnums.CardTypes, string> FormatName;

	private static readonly Utf8PreparedFormat<ConfigEnums.CardTypes, string> FormatDescription;

	private static readonly Utf8PreparedFormat<ConfigEnums.CardTypes, string> FormatStory;

	private IFeatureDecks _featureDecks;

	private IFeatureArena _featureArena;

	private IFeatureGuilds _featureGuilds;

	private IFeatureSparringPit _featureSparringPit;

	private IFeatureCardSkins _featureCardSkins;

	private IFeatureAlerts _featureAlerts;

	private ILocalization _localization;

	private DataFeatureCardCollection _dataFeatureCardCollection;

	private DataFeatureArena _dataFeatureArena;

	private readonly Dictionary<string, string> _localizedDescriptionCache;

	private readonly Dictionary<string, string> _localizedStoryCache;

	private readonly Dictionary<string, string> _localizedNameCache;

	public IReadOnlyList<IDeckCard> Cards => null;

	public int UnitsPoolCount => 0;

	public int HeroesPoolCount => 0;

	public int MaxUnitsPoolAmount => 0;

	public int MaxHeroesPoolAmount => 0;

	public bool IsUnitsMaxPool => false;

	public bool IsHeroesMaxPool => false;

	public event Action<IDeckCard, bool> OnCardChanged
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

	public event Action OnCardsChanged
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

	public event Action<string> OnCardDestroyed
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

	private void InvokeOnDeckCardChanged(IEventBase e)
	{
	}

	private void InvokeOnCardsChanged(IEventBase e)
	{
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	public IDeckCard CreateDeckCard(IDataModelCard dataDeckCard, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally, IDataModelArenaPlayer arenaPlayer = null, bool isDead = false)
	{
		return null;
	}

	public IDeckCard CreateDeckCard(string name, int rank = 1, int level = 1, int exp = 0, int ascension = 0, IReadOnlyList<int> abilityLevels = null, IReadOnlyList<IDataModelEquipment> equipments = null, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally, bool inCage = false, int foilLevel = 0, bool isSupportFoil = true, IDataModelArenaPlayer arenaPlayer = null, string cardId = "", int traitLevel = 0, string? skinId = null)
	{
		return null;
	}

	public IDeckCard CreateDeckCard(IDeckCard inCard)
	{
		return null;
	}

	public IDeckCard CreateDeckCard(IStageCardsConfig inCard)
	{
		return null;
	}

	public IDeckCard CreateDeckCardGuildBoss(IStageCardsConfig inCard, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Enemy)
	{
		return null;
	}

	public IDeckCard CreateDeckCardGods(string name, bool isNotCollected, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally)
	{
		return null;
	}

	public IDeckCard CreateMaxDeckCardGods(string name, bool isNotCollected)
	{
		return null;
	}

	public IDeckCard CreateDeckCardGods(IDeckCard inCard, bool isNotCollected)
	{
		return null;
	}

	public IDeckCard CreateDeckCardGods(IDataModelCard dataDeckCard, bool isNotCollected, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally, IDataModelArenaPlayer arenaPlayer = null)
	{
		return null;
	}

	public IReadOnlyList<IDeckCard> CreateDeckCards(IReadOnlyList<IDataModelCard> dataDeckCards, IReadOnlyList<string> deadCards, IDataModelArenaPlayer arenaPlayer = null)
	{
		return null;
	}

	public IReadOnlyList<IDeckCard> CreateDeckCards(IReadOnlyList<IDataModelCard> dataDeckCards, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Enemy, IDataModelArenaPlayer arenaPlayer = null)
	{
		return null;
	}

	public IReadOnlyList<IDeckCard> CreateDeckCardsGods(IReadOnlyList<IDataModelCard> dataDeckCards, bool isNotCollected, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Enemy, IDataModelArenaPlayer arenaPlayer = null)
	{
		return null;
	}

	public IDeckCard GetCard(string cardId)
	{
		return null;
	}

	public List<IDeckCard> GetCards(IEnumerable<string> cardIds)
	{
		return null;
	}

	public List<IDeckCard> GetCards(Predicate<IDeckCard> predicate)
	{
		return null;
	}

	public string GetCardLocalizedName(IDeckCard card)
	{
		return null;
	}

	public string GetCardLocalizedDescription(IDeckCard card)
	{
		return null;
	}

	public string GetCardLocalizedStory(IDeckCard card)
	{
		return null;
	}

	public void RemoveNewCardsBadge(IReadOnlyList<IDeckCard>? cards = null)
	{
	}

	[AsyncStateMachine(typeof(_003CUnEquipCardAll_003Ed__61))]
	public UniTask UnEquipCardAll(string cardId, ConfigEnums.DeckType deckType, Action onComplete, CancellationToken token)
	{
		return default;
	}

	public string GetListDeckWithCard(string cardId)
	{
		return null;
	}

	public IReadOnlyList<string> GetDeckIds(string cardId)
	{
		return null;
	}

	public bool IsCardInAllDeck(string cardId)
	{
		return false;
	}

	public bool IsCardInSimpleDeck(string cardId)
	{
		return false;
	}

	public bool IsCardInGuildWarDefendDeck(string cardId, bool isCheckFrozen)
	{
		return false;
	}

	private IDeckCard RefreshCard(IDataModelCard dataDeckCard)
	{
		return null;
	}

	private void RefreshCards(IReadOnlyList<IDataModelCard> playerCards)
	{
	}

	private bool IsCardInGuildWarAttackDeck(string cardId)
	{
		return false;
	}

	private bool IsCardInGuildBossDeck(string cardId)
	{
		return false;
	}

	private bool IsCardInGuildWarGodAttackDeck(string cardId)
	{
		return false;
	}

	private bool IsCardInGuildWarGodDefendDeck(string cardId, bool isCheckFrozen)
	{
		return false;
	}

	private bool IsCardInDungeonFactionsDeck(string cardId)
	{
		return false;
	}

	public bool IsCardInDeck(string cardId, ConfigEnums.DeckType deckType)
	{
		return false;
	}

	public bool IsUniqueCardInCollection(IDeckCard card, IReadOnlyList<IDeckCard> excludeCards)
	{
		return false;
	}

	public IDeckCard GetCardForCraftExp(IDeckCard targetCard, ICardLevelProgress cardLevelProgress)
	{
		return null;
	}

	public IDeckCard GetCardNextEvolve(IDeckCard targetCard)
	{
		return null;
	}

	public IDeckCard GetCardNextAscension(IDeckCard targetCard)
	{
		return null;
	}

	public IDeckCard GetCardNextEquipmentLevel(IDeckCard targetCard, IDataModelEquipment equipment)
	{
		return null;
	}

	public IDeckCard GetFoilCard(IDeckCard targetCard, int foilLevel)
	{
		return null;
	}

	public IDeckCard GetLevelCapCard(IDeckCard targetCard)
	{
		return null;
	}

	public IDeckCard GetMaxDeckCard(IDeckCard targetCard, int foilLevel)
	{
		return null;
	}

	public IDeckCard GetGodNextLevelUp(IDeckCard targetCard)
	{
		return null;
	}

	public IDeckCard GetGodNextRank(IDeckCard targetCard)
	{
		return null;
	}

	public IDeckCard GetCardWithFakeTraitLevel(IDeckCard targetCard, int traitLevel)
	{
		return null;
	}

	public IDeckCard GetFakeCard(IDataModelCard card, int traitLevel, string cardSkinId, int cardSkinLevel, bool isSkinSelected)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CSetFavoriteCard_003Ed__87))]
	public UniTask SetFavoriteCard(string cardId, CancellationToken token)
	{
		return default;
	}

	public CardDisabledState GetDisableState(IDeckCard deckCard, bool isDisabled)
	{
		return CardDisabledState.None;
	}

	private void AppendDeck(StringBuilder value, string cardId, string deckSId, IDataModelDeck deck, bool isFrozen)
	{
	}

	private IReadOnlyList<int> GetMaxAbilityLevels(IDeckCard targetCard)
	{
		return null;
	}

	public IExpCard GetResourceCard(ConfigEnums.ResourceType resourceType, int amount)
	{
		return null;
	}
}

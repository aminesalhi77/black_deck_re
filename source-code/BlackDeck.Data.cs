using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Threading;
using BlackDeck.Config;
using BlackDeck.Data;
using BlackDeck.Data.V1192;
using BlackDeck.Network;
using BlackDeck.Tutorial;
using CodeStage.AntiCheat.ObscuredTypes;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Newtonsoft.Json;
using Sentry;
using UnityEngine;

[assembly: AssemblyVersion("0.0.0.0")]
namespace Microsoft.CodeAnalysis
{
	internal sealed class EmbeddedAttribute : Attribute
	{
		public EmbeddedAttribute()
		{
			throw null;
		}
	}
}
namespace System.Runtime.CompilerServices
{
	internal sealed class NullableAttribute : Attribute
	{
		public readonly byte[] NullableFlags;

		public NullableAttribute(byte P_0)
		{
			throw null;
		}

		public NullableAttribute(byte[] P_0)
		{
			throw null;
		}
	}
	internal sealed class NullableContextAttribute : Attribute
	{
		public readonly byte Flag;

		public NullableContextAttribute(byte P_0)
		{
			throw null;
		}
	}
}
internal class UnitySourceGeneratedAssemblyMonoScriptTypes_v1
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData;

		public byte[] TypesData;

		public int TotalTypes;

		public int TotalFiles;

		public bool IsEditorOnly;
	}

	[MethodImpl((MethodImplOptions)256)]
	private static MonoScriptData Get()
	{
		throw null;
	}

	public UnitySourceGeneratedAssemblyMonoScriptTypes_v1()
	{
		throw null;
	}
}
namespace BlackDeck
{
	[Serializable]
	public sealed class Collection
	{
		private string _guid;

		private Version _versionData;

		public Version VersionData
		{
			get
			{
				throw null;
			}
		}

		public CollectionType Type
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string Id
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string Version
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ulong Revision
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Json
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public byte[] Bytes
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public object Data
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Exception Exception
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsValidBinary
		{
			get
			{
				throw null;
			}
		}

		public bool IsValidJson
		{
			get
			{
				throw null;
			}
		}

		public bool IsValidData
		{
			get
			{
				throw null;
			}
		}

		public bool IsValid
		{
			get
			{
				throw null;
			}
		}

		public bool RawJson
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool NeedMigrate
		{
			get
			{
				throw null;
			}
		}

		public void SetDetails(string collectionId, CollectionType type, bool rawJson = false)
		{
			throw null;
		}

		public void SetVersion(Version version)
		{
			throw null;
		}

		public void SetRevision(ulong revision)
		{
			throw null;
		}

		public void SetData(ulong revision, object data)
		{
			throw null;
		}

		public void SetJson(ulong revision, string json, bool rawJson)
		{
			throw null;
		}

		public void SetBytes(ulong revision, byte[] bytes)
		{
			throw null;
		}

		public void SetException(Exception exception)
		{
			throw null;
		}

		public Collection()
		{
			throw null;
		}

		public Collection(Collection source, CollectionType type)
		{
			throw null;
		}

		public Collection(string collectionId, Version version, ulong revision, object data)
		{
			throw null;
		}

		public Collection(string collectionId, Version version, ulong revision, string json, bool rawJson)
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}
	}
	[Serializable]
	public class EventTime : IEventTime
	{
		private DateTime _timeEnd;

		private DateTime _timeStart;

		private TimeSpan _timeDiff;

		public DateTime timeEnd
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DateTime timeStart
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public TimeSpan timeDiff
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public double TimeToEndSeconds()
		{
			throw null;
		}

		public EventTime()
		{
			throw null;
		}
	}
	public class CommandCompleteEvent : ICommandCompleteEvent, IEventBase
	{
		public CommandCompleteEvent()
		{
			throw null;
		}
	}
	public class CommandErrorEvent : ICommandErrorEvent, IEventBase
	{
		public bool IsMigrationNotSupport
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public CommandErrorEvent()
		{
			throw null;
		}
	}
	public class DataClaimActivityRewardEvent : IDataClaimActivityRewardEvent, IDataEventBase, IEventBase
	{
		public int Id
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataClaimActivityRewardEvent()
		{
			throw null;
		}
	}
	public class DataClaimDailyRewardEvent : IDataClaimDailyRewardEvent, IDataEventBase, IEventBase
	{
		public int CurrentDay
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataClaimDailyRewardEvent()
		{
			throw null;
		}
	}
	public sealed class DataEquipUnEquipEquipmentChanged : IDataEquipUnEquipEquipmentChanged, IDataEventBase, IEventBase
	{
		public IReadOnlyList<IDataModelEquipment> EquipEquipmentID
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelEquipment> UnEquipEquipmentID
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string CardId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsDestroy
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsAll
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ConfigEnums.EquipUnEquipEquipmentEventSource Source
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataEquipUnEquipEquipmentChanged()
		{
			throw null;
		}
	}
	public class DataEventAddActiveOffer : IDataEventAddActiveOffer, IDataEventBase, IEventBase
	{
		public DataEventAddActiveOffer()
		{
			throw null;
		}
	}
	public class DataEventAvatarChanged : IDataEventAvatarChanged, IDataEventBase, IEventBase
	{
		public int AvatarIndex
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataEventAvatarChanged()
		{
			throw null;
		}
	}
	public class DataEventBattlePassXpReceived : IDataEventBattlePassXpReceived, IDataEventBase, IEventBase
	{
		public string EventId
		{
			get
			{
				throw null;
			}
		}

		public DataEventBattlePassXpReceived(string eventId)
		{
			throw null;
		}
	}
	public sealed class DataEventCardAbilityUpgraded : IDataEventCardAbilityUpgraded, IDataEventBase, IEventBase
	{
		public string CardId
		{
			get
			{
				throw null;
			}
		}

		public IDataModelCard OldCard
		{
			get
			{
				throw null;
			}
		}

		public HashSet<ConfigEnums.AbilitySlot> Skills
		{
			get
			{
				throw null;
			}
		}

		public DataEventCardAbilityUpgraded(string cardId, IDataModelCard oldCard, HashSet<ConfigEnums.AbilitySlot> skills)
		{
			throw null;
		}
	}
	public sealed class DataEventCardAscension : IDataEventCardAscension, IDataEventBase, IEventBase
	{
		public string CardId
		{
			get
			{
				throw null;
			}
		}

		public IDeckCard OldCard
		{
			get
			{
				throw null;
			}
		}

		public DataEventCardAscension(string cardId, IDeckCard oldCard)
		{
			throw null;
		}
	}
	public sealed class DataEventCardEvolve : IDataEventCardEvolve, IDataEventBase, IEventBase
	{
		public IDeckCard Card
		{
			get
			{
				throw null;
			}
		}

		public IDeckCard OldCard
		{
			get
			{
				throw null;
			}
		}

		public List<ICardBase> Sacrifices
		{
			get
			{
				throw null;
			}
		}

		public List<IDeckCard> SacrificesCards
		{
			get
			{
				throw null;
			}
		}

		public DataEventCardEvolve(IDeckCard card, IDeckCard oldCard, List<ICardBase> sacrifices, List<IDeckCard> sacrificesCards)
		{
			throw null;
		}
	}
	public sealed class DataEventCardLevelUp : IDataEventCardLevelUp, IDataEventBase, IEventBase
	{
		public string CardId
		{
			get
			{
				throw null;
			}
		}

		public IDataModelCard OldCard
		{
			get
			{
				throw null;
			}
		}

		public List<ICardBase> Sacrifices
		{
			get
			{
				throw null;
			}
		}

		public List<IDeckCard> SacrificesCards
		{
			get
			{
				throw null;
			}
		}

		public string Source
		{
			get
			{
				throw null;
			}
		}

		public DataEventCardLevelUp(string cardId, IDataModelCard oldCard, List<ICardBase> sacrifices, List<IDeckCard> sacrificesCards, string source)
		{
			throw null;
		}

		public DataEventCardLevelUp(string cardId, string source)
		{
			throw null;
		}
	}
	public sealed class DataEventCodexChanged : IDataEventCodexChanged, IDataEventBase, IEventBase
	{
		public DataEventCodexChanged()
		{
			throw null;
		}
	}
	public class DataEventDayCircleChanged : IDataEventDayCircleChanged, IDataEventBase, IEventBase
	{
		public DataEventDayCircleChanged()
		{
			throw null;
		}
	}
	public sealed class DataEventDeckCardsChanged : IDataEventDeckCardsChanged, IDataEventBase, IEventBase
	{
		public IReadOnlyList<IDataModelCard> Cards
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataEventDeckCardsChanged(IReadOnlyList<IDataModelCard> cards)
		{
			throw null;
		}
	}
	public class DataEventFuseUpdateAlerts : IDataEventFuseUpdateAlerts, IDataEventBase, IEventBase
	{
		public DataEventFuseUpdateAlerts()
		{
			throw null;
		}
	}
	public sealed class DataEventLevelUp : IDataEventLevelUp, IDataEventBase, IEventBase
	{
		public int LevelFrom
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int LevelTo
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataEventLevelUp()
		{
			throw null;
		}
	}
	public class DataEventMarketLootRefresh : IDataEventMarketLootRefresh, IDataEventBase, IEventBase
	{
		public bool IsBuy
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int TimeToFree
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataEventMarketLootRefresh()
		{
			throw null;
		}
	}
	public class DataEventMarketSlotPurchased : IDataEventMarketSlotPurchased, IDataEventBase, IEventBase
	{
		public int SlotId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataEventMarketSlotPurchased()
		{
			throw null;
		}
	}
	public class DataEventOfferPurchased : IDataEventOfferPurchased, IDataEventBase, IEventBase
	{
		public string OfferId
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelItem> Rewards
		{
			get
			{
				throw null;
			}
		}

		public DataEventOfferPurchased(string offerId, IReadOnlyList<IDataModelItem> rewards)
		{
			throw null;
		}
	}
	public class DataEventOffersChanged : IDataEventOffersChanged, IDataEventBase, IEventBase
	{
		public DataEventOffersChanged()
		{
			throw null;
		}
	}
	public class DataEventPlayerBanStatusChanged : IDataEventPlayerBanStatusChanged, IDataEventBase, IEventBase
	{
		public DataEventPlayerBanStatusChanged()
		{
			throw null;
		}
	}
	public class DataEventPlayerNameChanged : IDataEventPlayerNameChanged, IDataEventBase, IEventBase
	{
		public string OldName
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string NewName
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataEventPlayerNameChanged()
		{
			throw null;
		}
	}
	public sealed class DataEventResourceChanged : IDataEventResourceChanged, IDataEventBase, IEventBase
	{
		public ConfigEnums.ResourceType ResourceType
		{
			get
			{
				throw null;
			}
		}

		public int Amount
		{
			get
			{
				throw null;
			}
		}

		public DataEventResourceChanged(ConfigEnums.ResourceType resourceType, int amount)
		{
			throw null;
		}
	}
	public sealed class DataEventResourcesChanged : IDataEventResourcesChanged, IDataEventBase, IEventBase
	{
		public DataEventResourcesChanged()
		{
			throw null;
		}
	}
	public sealed class DataEventShopPackPurchase : IDataEventShopPackPurchase, IDataEventBase, IEventBase
	{
		public string PackId
		{
			get
			{
				throw null;
			}
		}

		public bool IsAdReward
		{
			get
			{
				throw null;
			}
		}

		public DataEventShopPackPurchase(string packId, bool isAdReward)
		{
			throw null;
		}
	}
	public class DataEventSoftCurrencyChanged : IDataEventSoftCurrencyChanged, IDataEventBase, IEventBase
	{
		public string SoftCurrencyId
		{
			get
			{
				throw null;
			}
		}

		public int Count
		{
			get
			{
				throw null;
			}
		}

		public int NewValue
		{
			get
			{
				throw null;
			}
		}

		public DataEventSoftCurrencyChanged(string softCurrencyId, int count, int newValue)
		{
			throw null;
		}
	}
	public sealed class DataEventSoulsMixed : IDataEventSoulsMixed, IDataEventBase, IEventBase
	{
		public ConfigEnums.ResourceType TargetSoul
		{
			get
			{
				throw null;
			}
		}

		public int Amount
		{
			get
			{
				throw null;
			}
		}

		public DataEventSoulsMixed(ConfigEnums.ResourceType targetSoul, int amount)
		{
			throw null;
		}
	}
	public sealed class DataEventSparingPitCardsChanged : IDataEventSparingPitCardsChanged, IDataEventBase, IEventBase
	{
		public DataEventSparingPitCardsChanged()
		{
			throw null;
		}
	}
	public sealed class DataEventSummon : IDataEventSummon, IDataEventBase, IEventBase
	{
		public IReadOnlyList<ISummonItem> SummonedItems
		{
			get
			{
				throw null;
			}
		}

		public DataEventSummon(IReadOnlyList<ISummonItem> summonedItems)
		{
			throw null;
		}
	}
	public sealed class DataEventTempleRaiding : IDataEventTempleRaiding, IDataEventBase, IEventBase
	{
		public string Id
		{
			get
			{
				throw null;
			}
		}

		public int Stage
		{
			get
			{
				throw null;
			}
		}

		public IDataEventTempleRaiding.EventType Type
		{
			get
			{
				throw null;
			}
		}

		public IDataEventTempleRaiding.TileContent Content
		{
			get
			{
				throw null;
			}
		}

		public IConfigTempleRaiding Config
		{
			get
			{
				throw null;
			}
		}

		public IEnumerable<RectInt> Items
		{
			get
			{
				throw null;
			}
		}

		public Vector2Int Cell
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelItem> Loot
		{
			get
			{
				throw null;
			}
		}

		public int ClosedTilesCounter
		{
			get
			{
				throw null;
			}
		}

		public int EmptyTilesCounter
		{
			get
			{
				throw null;
			}
		}

		public int StoneTilesCounter
		{
			get
			{
				throw null;
			}
		}

		public int RewardTilesCounter
		{
			get
			{
				throw null;
			}
		}

		public int UnlockedStones
		{
			get
			{
				throw null;
			}
		}

		public DataEventTempleRaiding(string eventId, int stage, IDataEventTempleRaiding.EventType type, IConfigTempleRaiding config, IEnumerable<RectInt> items)
		{
			throw null;
		}

		public DataEventTempleRaiding(string eventId, int stage, IDataEventTempleRaiding.EventType type, IConfigTempleRaiding config, IEnumerable<RectInt> items, IDataModelTempleRaiding dataModel, int unlockedStones)
		{
			throw null;
		}

		public DataEventTempleRaiding(string eventId, int stage, IDataEventTempleRaiding.EventType type, IConfigTempleRaiding config, IEnumerable<RectInt> items, IDataModelTempleRaiding dataModel, int unlockedStones, IReadOnlyList<IDataModelItem> randomLoot = null)
		{
			throw null;
		}

		public DataEventTempleRaiding(string eventId, int stage, IDataEventTempleRaiding.EventType type, IConfigTempleRaiding config, IEnumerable<RectInt> items, IDataModelTempleRaiding dataModel, int unlockedStones, IDataEventTempleRaiding.TileContent tileContent, Vector2Int cell, IReadOnlyList<IDataModelItem> randomLoot = null)
		{
			throw null;
		}
	}
	public class DataEventTownHallUpgraded : IDataEventTownHallUpgraded, IDataEventBase, IEventBase
	{
		public ConfigEnums.FractionType FractionType
		{
			get
			{
				throw null;
			}
		}

		public DataEventTownHallUpgraded(ConfigEnums.FractionType fractionType)
		{
			throw null;
		}
	}
	public sealed class DataEventUpdateDailyMissions : IDataEventUpdateDailyMissions, IDataEventBase, IEventBase
	{
		public DataEventUpdateDailyMissions()
		{
			throw null;
		}
	}
	public class DataEventUseResources : IDataEventUseResources, IDataEventBase, IEventBase
	{
		public IReadOnlyCollection<IDataModelItem> Items
		{
			get
			{
				throw null;
			}
		}

		public DataEventUseResources(IReadOnlyCollection<IDataModelItem> items)
		{
			throw null;
		}
	}
	public class DataEventWheelOfFortuneSpin : IDataEventWheelOfFortuneSpin, IDataEventBase, IEventBase
	{
		public bool IsGoldSpin
		{
			get
			{
				throw null;
			}
		}

		public int Counter
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelItem> Reward
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.ResourceType Currency
		{
			get
			{
				throw null;
			}
		}

		public int CurrencyAmount
		{
			get
			{
				throw null;
			}
		}

		public DataEventWheelOfFortuneSpin(bool isGoldSpin, int counter, IReadOnlyList<IDataModelItem> reward, ConfigEnums.ResourceType currency, int currencyAmount)
		{
			throw null;
		}
	}
	public class DataFragmentSummonEvent : IDataFragmentSummonEvent, IDataEventBase, IEventBase
	{
		public IConfigCard CardConfig
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataFragmentSummonEvent()
		{
			throw null;
		}
	}
	public class DataLevelUpEquipmentChanged : IDataLevelUpEquipmentChanged, IDataEventBase, IEventBase
	{
		public IDataModelEquipment LevelUpEquipment
		{
			get
			{
				throw null;
			}
		}

		public bool IsSuccess
		{
			get
			{
				throw null;
			}
		}

		public int Price
		{
			get
			{
				throw null;
			}
		}

		public int StartLevel
		{
			get
			{
				throw null;
			}
		}

		public DataLevelUpEquipmentChanged(IDataModelEquipment levelUpEquipment, bool isSuccess, int price, int startLevel)
		{
			throw null;
		}
	}
	public class DataRemovedNewBadgeChanged : IDataRemovedNewBadgeChanged, IDataEventBase, IEventBase
	{
		public IDataModelEquipment EquipmentId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRemovedNewBadgeChanged()
		{
			throw null;
		}
	}
	public class DataResetActivityRewardsEvent : IDataResetActivityRewardsEvent, IDataEventBase, IEventBase
	{
		public DataResetActivityRewardsEvent()
		{
			throw null;
		}
	}
	public class DataSellEquipments : IDataSellEquipments, IDataEventBase, IEventBase
	{
		public DataSellEquipments()
		{
			throw null;
		}
	}
	internal static class DataHandlerArenaUtils
	{
		private static int _counterBot;

		public static int GenerateDeckPower(IDataRequestContext context, int targetCups)
		{
			throw null;
		}

		public static string GenerateName(IReadOnlyList<string> enemies, IReadOnlyList<string> possibleNames, IGameRandom random)
		{
			throw null;
		}

		public static BlackDeck.Data.DataModelArenaPlayer GenerateBot(IDataRequestContext context, int targetCups, IGameRandom random, string presetDeckJson = null)
		{
			throw null;
		}

		private static List<BlackDeck.Data.DataModelCard> GenerateDeckFromJson(string presetDeckJson)
		{
			throw null;
		}

		private static int ClosestPower(IDataRequestContext context, BigNumber power)
		{
			throw null;
		}

		public static void ValidateLeaderboard(DataPlayer player)
		{
			throw null;
		}

		public static List<BlackDeck.Data.DataModelCard> GenerateDeck(IDataRequestContext context, int playerCups, int targetCups, int deckPower, IGameRandom random)
		{
			throw null;
		}

		public static DataTypes.Leagues GetLeague(DataPlayer player, IConfig contextConfig)
		{
			throw null;
		}
	}
	internal class DataHandlerChangeSubscription : DataHandlerBase<DataRequestChangeSubscription, DataResultChangeSubscription>
	{
		protected override bool HandleRequest(DataRequestChangeSubscription request, IDataRequestContext context)
		{
			throw null;
		}

		private bool IsSubscriptionAvatar(int avatarId, IDataRequestContext context)
		{
			throw null;
		}

		private IConfigSubscription GetSubscriptionConfig(string subscriptionId, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerChangeSubscription()
		{
			throw null;
		}
	}
	public class ModuleData : IData, IModule, IDataRequestContext, IDataContext, IModuleInitialize
	{
		[StructLayout((LayoutKind)3)]
		private struct <<CollectionsMigrateV1203ToV1210>g__ProcessInfo|120_0>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BlackDeck.Data.V1192.DataRootModelInfo info;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <<CollectionsMigrateV1203ToV1210>g__ProcessMissions|120_1>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BlackDeck.Data.V1192.DataRootModelMissions missions;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <<CollectionsMigrateV1211ToV1220>g__PostProcessCardsBase|121_5>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BlackDeck.Data.DataRootModelCards cards;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <<CollectionsMigrateV1211ToV1220>g__PostProcessCards|121_4>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BlackDeck.Data.DataRootModelCards cards;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <<CollectionsMigrateV1211ToV1220>g__PostProcessMain|121_3>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public DataRootModelMainBefore main;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <<CollectionsMigrateV1211ToV1220>g__ProcessInfo|121_0>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BlackDeck.Data.V1192.DataRootModelInfo info;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <<CollectionsMigrateV1211ToV1220>g__ProcessRewards|121_2>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BlackDeck.Data.V1192.DataRootModelRewards rewards;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <<CollectionsMigrateV1220ToV1230>g__ProcessMissions|122_0>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BlackDeck.Data.DataRootModelMissions missions;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <<CollectionsMigrateV1253ToV1254>g__ProcessInfo|123_1>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public DataRootModelInfoBefore info;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <<CollectionsMigrateV1253ToV1254>g__ProcessMain|123_0>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public DataRootModelMainBefore main;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <<CollectionsMigrateV1262ToV1270>g__ProcessInfo|124_0>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public DataRootModelInfoBefore info;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <<CollectionsMigrateV1307ToV1308>g__ProcessLiveOps|127_3>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BlackDeck.Data.DataRootModelLiveOps liveOps;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <<CollectionsMigrateV1307ToV1308>g__ProcessOffers|127_2>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public DataRootModelOffersBefore offers;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <<CollectionsMigrateV1347ToV1350>g__PostProcessDeckInfo|132_0>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public DataRootModelDeckInfo deckInfo;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <<CollectionsMigrateV1347ToV1350>g__PostProcessResources|132_1>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public DataRootModelResources resources;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <<TryCollectionsSave>g__SaveCollection|97_0>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public Collection collection;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private sealed class <>c__DisplayClass121_0
		{
			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1211ToV1220>g__PostProcessRewards|6>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass121_0 <>4__this;

				public BlackDeck.Data.DataRootModelRewards rewards;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1211ToV1220>g__ProcessMain|1>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public BlackDeck.Data.V1192.DataRootModelMain main;

				public <>c__DisplayClass121_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			public int rank;

			public <>c__DisplayClass121_0()
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1211ToV1220>g__ProcessMain|1(BlackDeck.Data.V1192.DataRootModelMain main)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1211ToV1220>g__PostProcessRewards|6(BlackDeck.Data.DataRootModelRewards rewards)
			{
				throw null;
			}
		}

		private sealed class <>c__DisplayClass125_0
		{
			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1280ToV1281>g__ProcessInfo|1>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass125_0 <>4__this;

				public DataRootModelInfoBefore info;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1280ToV1281>g__ProcessMain|0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass125_0 <>4__this;

				public DataRootModelMainBefore main;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			public bool needProcessInfo;

			public <>c__DisplayClass125_0()
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1280ToV1281>g__ProcessMain|0(DataRootModelMainBefore main)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1280ToV1281>g__ProcessInfo|1(DataRootModelInfoBefore info)
			{
				throw null;
			}
		}

		private sealed class <>c__DisplayClass126_0
		{
			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1306ToV1307>g__ProcessLiveOps|1>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public BlackDeck.Data.DataRootModelLiveOps liveOps;

				public <>c__DisplayClass126_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1306ToV1307>g__ProcessMain|0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelMainBefore main;

				public <>c__DisplayClass126_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			public bool wasPassPurchased;

			public <>c__DisplayClass126_0()
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1306ToV1307>g__ProcessMain|0(DataRootModelMainBefore main)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1306ToV1307>g__ProcessLiveOps|1(BlackDeck.Data.DataRootModelLiveOps liveOps)
			{
				throw null;
			}
		}

		private sealed class <>c__DisplayClass127_0
		{
			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1307ToV1308>g__ProcessMain|0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass127_0 <>4__this;

				public DataRootModelMainBefore main;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1307ToV1308>g__ProcessRewards|1>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass127_0 <>4__this;

				public BlackDeck.Data.DataRootModelRewards rewards;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			public int rank;

			public <>c__DisplayClass127_0()
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1307ToV1308>g__ProcessMain|0(DataRootModelMainBefore main)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1307ToV1308>g__ProcessRewards|1(BlackDeck.Data.DataRootModelRewards rewards)
			{
				throw null;
			}
		}

		private sealed class <>c__DisplayClass128_0
		{
			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1330ToV1334>g__ProcessCards0|6>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public BlackDeck.Data.DataRootModelCards cards;

				public <>c__DisplayClass128_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1330ToV1334>g__ProcessCards1|7>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public BlackDeck.Data.DataRootModelCards cards;

				public <>c__DisplayClass128_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1330ToV1334>g__ProcessCards2|8>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public BlackDeck.Data.DataRootModelCards cards;

				public <>c__DisplayClass128_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1330ToV1334>g__ProcessCards3|9>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public BlackDeck.Data.DataRootModelCards cards;

				public <>c__DisplayClass128_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1330ToV1334>g__ProcessCards|5>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public BlackDeck.Data.DataRootModelCards cards;

				public <>c__DisplayClass128_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1330ToV1334>g__ProcessEquipments0|1>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public BlackDeck.Data.DataRootModelEquipments equipments;

				public <>c__DisplayClass128_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1330ToV1334>g__ProcessEquipments1|2>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public BlackDeck.Data.DataRootModelEquipments equipments;

				public <>c__DisplayClass128_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1330ToV1334>g__ProcessEquipments2|3>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public BlackDeck.Data.DataRootModelEquipments equipments;

				public <>c__DisplayClass128_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1330ToV1334>g__ProcessEquipments3|4>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public BlackDeck.Data.DataRootModelEquipments equipments;

				public <>c__DisplayClass128_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1330ToV1334>g__ProcessEquipments|0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public BlackDeck.Data.DataRootModelEquipments equipments;

				public <>c__DisplayClass128_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1330ToV1334>g__ProcessMain|10>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelMainBefore main;

				public <>c__DisplayClass128_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			public ulong equipmentCounter;

			public <>c__DisplayClass128_0()
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessEquipments|0(BlackDeck.Data.DataRootModelEquipments equipments)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessEquipments0|1(BlackDeck.Data.DataRootModelEquipments equipments)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessEquipments1|2(BlackDeck.Data.DataRootModelEquipments equipments)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessEquipments2|3(BlackDeck.Data.DataRootModelEquipments equipments)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessEquipments3|4(BlackDeck.Data.DataRootModelEquipments equipments)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessCards|5(BlackDeck.Data.DataRootModelCards cards)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessCards0|6(BlackDeck.Data.DataRootModelCards cards)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessCards1|7(BlackDeck.Data.DataRootModelCards cards)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessCards2|8(BlackDeck.Data.DataRootModelCards cards)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessCards3|9(BlackDeck.Data.DataRootModelCards cards)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessMain|10(DataRootModelMainBefore main)
			{
				throw null;
			}
		}

		private sealed class <>c__DisplayClass129_0
		{
			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessActivityRewards|12>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelActivityRewards activityRewards;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessBaseDecks|22>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelBaseDecks baseDecks;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessBattlePuzzle|20>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelBattlePuzzle battlePuzzle;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessCampaign|34>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelCampaign campaign;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessDeckInfo|8>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelDeckInfo deckInfo;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessDungeons|35>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelDungeons dungeons;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessFeature|21>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelFeature feature;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessFragmentSummon|14>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelFragmentSummon fragmentSummon;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessFuse|15>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelFuse fuse;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessGemMine|6>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelGemMine gemMine;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessGodsDecks|31>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelGodsDecks godsDecks;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessGods|30>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelGods gods;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessGuildBosses|28>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelGuildBosses guildBosses;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessGuildFragments|26>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelGuildFragments guildFragments;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessGuildShop|27>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelGuildShop guildShop;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessGuildWars|29>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelGuildWars guildWars;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessGuilds|25>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelGuilds guilds;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessMail|16>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelMail mail;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessMarket|13>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelMarket market;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessOffersSegments|33>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelOffersSegments offersSegments;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessOffersState|32>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelOffersState offersState;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessPlayer|7>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelPlayer player;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessResources|5>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelResources resources;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessShop|18>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelShop shop;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessSparringPit|19>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelSparringPit sparringPit;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessStatistics|9>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelStatistics statistics;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessSubscription|24>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelSubscription subscription;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessTimers|10>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelTimers timers;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessTower|17>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelTower tower;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessTownHall|11>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelTownHall townHall;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessTutorial|23>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelTutorial tutorial;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__ProcessInfoBefore|1>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass129_0 <>4__this;

				public DataRootModelInfoBefore infoBefore;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__ProcessLevelsBefore|3>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass129_0 <>4__this;

				public DataRootModelLevelsBefore levelsBefore;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__ProcessMainBefore|0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass129_0 <>4__this;

				public DataRootModelMainBefore mainBefore;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__ProcessOffersBefore|2>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass129_0 <>4__this;

				public DataRootModelOffersBefore offersBefore;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1334ToV1335>g__ProcessRewards|4>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public BlackDeck.Data.DataRootModelRewards rewards;

				public <>c__DisplayClass129_0 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			public DataRootModelMainBefore mainModelBefore;

			public DataRootModelInfoBefore infoModelBefore;

			public DataRootModelOffersBefore offersModelBefore;

			public DataRootModelLevelsBefore levelsModelBefore;

			public <>c__DisplayClass129_0()
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__ProcessMainBefore|0(DataRootModelMainBefore mainBefore)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__ProcessInfoBefore|1(DataRootModelInfoBefore infoBefore)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__ProcessOffersBefore|2(DataRootModelOffersBefore offersBefore)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__ProcessLevelsBefore|3(DataRootModelLevelsBefore levelsBefore)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__ProcessRewards|4(BlackDeck.Data.DataRootModelRewards rewards)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessResources|5(DataRootModelResources resources)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessGemMine|6(DataRootModelGemMine gemMine)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessPlayer|7(DataRootModelPlayer player)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessDeckInfo|8(DataRootModelDeckInfo deckInfo)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessStatistics|9(DataRootModelStatistics statistics)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessTimers|10(DataRootModelTimers timers)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessTownHall|11(DataRootModelTownHall townHall)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessActivityRewards|12(DataRootModelActivityRewards activityRewards)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessMarket|13(DataRootModelMarket market)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessFragmentSummon|14(DataRootModelFragmentSummon fragmentSummon)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessFuse|15(DataRootModelFuse fuse)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessMail|16(DataRootModelMail mail)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessTower|17(DataRootModelTower tower)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessShop|18(DataRootModelShop shop)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessSparringPit|19(DataRootModelSparringPit sparringPit)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessBattlePuzzle|20(DataRootModelBattlePuzzle battlePuzzle)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessFeature|21(DataRootModelFeature feature)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessBaseDecks|22(DataRootModelBaseDecks baseDecks)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessTutorial|23(DataRootModelTutorial tutorial)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessSubscription|24(DataRootModelSubscription subscription)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessGuilds|25(DataRootModelGuilds guilds)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessGuildFragments|26(DataRootModelGuildFragments guildFragments)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessGuildShop|27(DataRootModelGuildShop guildShop)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessGuildBosses|28(DataRootModelGuildBosses guildBosses)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessGuildWars|29(DataRootModelGuildWars guildWars)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessGods|30(DataRootModelGods gods)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessGodsDecks|31(DataRootModelGodsDecks godsDecks)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessOffersState|32(DataRootModelOffersState offersState)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessOffersSegments|33(DataRootModelOffersSegments offersSegments)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessCampaign|34(DataRootModelCampaign campaign)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessDungeons|35(DataRootModelDungeons dungeons)
			{
				throw null;
			}
		}

		private sealed class <>c__DisplayClass131_0
		{
			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1337ToV1340>g__MigrateFirstSeasonPityTimers|0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass131_0 <>4__this;

				private <>c__DisplayClass131_1 <>8__1;

				private UniTask.Awaiter <>u__1;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			public Dictionary<string, Collection> result;

			public Version versionFrom;

			public Version versionTo;

			public <>c__DisplayClass131_0()
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1337ToV1340>g__MigrateFirstSeasonPityTimers|0()
			{
				throw null;
			}
		}

		private sealed class <>c__DisplayClass131_1
		{
			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1337ToV1340>g__ProcessSeasonPityTimerStatistics|2>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public DataRootModelStatistics main;

				public <>c__DisplayClass131_1 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout((LayoutKind)3)]
			private struct <<CollectionsMigrateV1337ToV1340>g__ProcessSeasonPityTimers|1>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncUniTaskMethodBuilder <>t__builder;

				public BlackDeck.Data.DataRootModelCards data;

				public <>c__DisplayClass131_1 <>4__this;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			public List<string> seasonSummonEventIds;

			public int weeksInSeason2;

			public List<string> season2SummonEventIds;

			public <>c__DisplayClass131_1()
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1337ToV1340>g__ProcessSeasonPityTimers|1(BlackDeck.Data.DataRootModelCards data)
			{
				throw null;
			}

			internal UniTask <CollectionsMigrateV1337ToV1340>g__ProcessSeasonPityTimerStatistics|2(DataRootModelStatistics main)
			{
				throw null;
			}
		}

		private sealed class <>c__DisplayClass55_0
		{
			public HashSet<string> usedFilesHashSet;

			public <>c__DisplayClass55_0()
			{
				throw null;
			}

			internal bool <CleanupCollections>b__0(string x)
			{
				throw null;
			}

			internal bool <CleanupCollections>b__1(string x)
			{
				throw null;
			}
		}

		private sealed class <>c__DisplayClass90_0
		{
			public ModuleData <>4__this;

			public List<DataOperation> operations;

			public int antiChatState;

			public Dictionary<string, ulong> rawRevisions;

			public NetworkRequestBase2<NetworkResultProfileSync> requestCheck;

			public <>c__DisplayClass90_0()
			{
				throw null;
			}

			internal void <SyncData>g__OnComplete|2(NetworkRequestBase2<NetworkResultProfileSync> request)
			{
				throw null;
			}

			internal NetworkEventType <SyncData>b__3()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CleanupCollections>d__55 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IEnumerable<string> usedFiles;

			public IReadOnlyList<string> allFiles;

			private <>c__DisplayClass55_0 <>8__1;

			private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter <>u__1;

			private SwitchToThreadPoolAwaitable.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CollectionsCreate>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IGameRandom random;

			public IGameTime time;

			public ModuleData <>4__this;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CollectionsFetch>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public IReadOnlyDictionary<string, string> data;

			public ModuleData <>4__this;

			public CancellationToken cancellationToken;

			private IEnumerator<KeyValuePair<string, string>> <>7__wrap1;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CollectionsLoad>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public ModuleData <>4__this;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CollectionsMigrate>d__117 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public ModuleData <>4__this;

			public CancellationToken cancellationToken;

			private List<VersionConfig> <migrateVersions>5__2;

			private int <index>5__3;

			private UniTask<Dictionary<string, Collection>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CollectionsMigrateV1203ToV1210>d__120 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> <>t__builder;

			public Dictionary<string, Collection> source;

			public Version versionTo;

			public Version versionFrom;

			private Dictionary<string, Collection> <result>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CollectionsMigrateV1211ToV1220>d__121 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> <>t__builder;

			public Dictionary<string, Collection> source;

			public Version versionTo;

			public Version versionFrom;

			private <>c__DisplayClass121_0 <>8__1;

			private Dictionary<string, Collection> <result>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CollectionsMigrateV1220ToV1230>d__122 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> <>t__builder;

			public Dictionary<string, Collection> source;

			public Version versionTo;

			public Version versionFrom;

			private Dictionary<string, Collection> <result>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CollectionsMigrateV1253ToV1254>d__123 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> <>t__builder;

			public Dictionary<string, Collection> source;

			public Version versionTo;

			public Version versionFrom;

			private Dictionary<string, Collection> <result>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CollectionsMigrateV1262ToV1270>d__124 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> <>t__builder;

			public Dictionary<string, Collection> source;

			public Version versionTo;

			public Version versionFrom;

			private Dictionary<string, Collection> <result>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CollectionsMigrateV1280ToV1281>d__125 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> <>t__builder;

			public Dictionary<string, Collection> source;

			public Version versionTo;

			public Version versionFrom;

			private <>c__DisplayClass125_0 <>8__1;

			private Dictionary<string, Collection> <result>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CollectionsMigrateV1306ToV1307>d__126 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> <>t__builder;

			public Dictionary<string, Collection> source;

			public Version versionTo;

			public Version versionFrom;

			private <>c__DisplayClass126_0 <>8__1;

			private Dictionary<string, Collection> <result>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CollectionsMigrateV1307ToV1308>d__127 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> <>t__builder;

			public Dictionary<string, Collection> source;

			public Version versionTo;

			public Version versionFrom;

			private <>c__DisplayClass127_0 <>8__1;

			private Dictionary<string, Collection> <result>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CollectionsMigrateV1330ToV1334>d__128 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> <>t__builder;

			public Dictionary<string, Collection> source;

			public Version versionTo;

			public Version versionFrom;

			private <>c__DisplayClass128_0 <>8__1;

			private Dictionary<string, Collection> <result>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CollectionsMigrateV1334ToV1335>d__129 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> <>t__builder;

			public Dictionary<string, Collection> source;

			public Version versionTo;

			public Version versionFrom;

			private <>c__DisplayClass129_0 <>8__1;

			private Dictionary<string, Collection> <result>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CollectionsMigrateV1335ToV1336>d__130 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> <>t__builder;

			public Dictionary<string, Collection> source;

			public Version versionTo;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CollectionsMigrateV1337ToV1340>d__131 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> <>t__builder;

			public Version versionFrom;

			public Version versionTo;

			public Dictionary<string, Collection> source;

			private <>c__DisplayClass131_0 <>8__1;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CollectionsMigrateV1347ToV1350>d__132 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> <>t__builder;

			public Dictionary<string, Collection> source;

			public Version versionTo;

			public Version versionFrom;

			private Dictionary<string, Collection> <result>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CollectionsRead>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public ModuleData <>4__this;

			public string playerId;

			public string sessionId;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <HandleRequest>d__93<T> : IAsyncStateMachine where T : class, IDataRequest
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public ModuleData <>4__this;

			public T request;

			public CancellationToken token;

			private string <operationId>5__2;

			private UniTask.Awaiter <>u__1;

			private UniTask<HashSet<string>>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <HandleRequestsLoop>d__92 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public ModuleData <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <HandleSyncAvatarAndName>d__86 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public ModuleData <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private UniTask<DataRequestChangePlayerName>.Awaiter <>u__2;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__3;

			private UniTask<DataRequestChangeAvatarIndex>.Awaiter <>u__4;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <HandleSyncData>d__89 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public ModuleData <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnLoad>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public string playerId;

			public ModuleData <>4__this;

			public CancellationToken cancellationToken;

			public Dictionary<string, string> collections;

			public IGameTime gameTime;

			private bool <isNeedMigrate>5__2;

			private UniTask.Awaiter <>u__1;

			private UniTask<bool>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnLoadLocal>d__54 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public ModuleData <>4__this;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private UniTask<bool>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ProcessCollection>d__118<TDataRoot> : IAsyncStateMachine where TDataRoot : class
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public Dictionary<string, Collection> source;

			public string collectionId;

			public Version versionFrom;

			public Version versionTo;

			public Func<TDataRoot, UniTask> process;

			public Dictionary<string, Collection> result;

			private Collection <collection>5__2;

			private DataCollectionSerializer <serializer>5__3;

			private TDataRoot <data>5__4;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ProcessHandler>d__103<T> : IAsyncStateMachine where T : class, IDataRequest
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public T request;

			public IDataRequest parent;

			public ModuleData <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ReadLocalCollections>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public string playerId;

			public string sessionId;

			public CancellationToken cancellationToken;

			public ModuleData <>4__this;

			private List<string> <files>5__2;

			private Dictionary<string, BlackDeck.Data.FileInfo> <infos>5__3;

			private UniTask<bool>.Awaiter <>u__1;

			private UniTask<Dictionary<string, Collection>>.Awaiter <>u__2;

			private Dictionary<string, Collection>.Enumerator <>7__wrap3;

			private UniTask.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Request>d__84<T> : IAsyncStateMachine where T : class, IDataRequest
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<T> <>t__builder;

			public T request;

			public ModuleData <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SyncData>d__90 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public ModuleData <>4__this;

			public CancellationToken token;

			private <>c__DisplayClass90_0 <>8__1;

			private UniTask.Awaiter <>u__1;

			private UniTask<NetworkRequestBase2<NetworkResultProfileSync>>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <TryCollectionsChangesCheck>d__96 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<HashSet<string>> <>t__builder;

			public ModuleData <>4__this;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <TryCollectionsSave>d__97 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public ModuleData <>4__this;

			public CancellationToken token;

			private UniTask<bool>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <TryInvokeHandler>d__102<T> : IAsyncStateMachine where T : class, IDataRequest
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IDataRequestHandler handler;

			public T request;

			public ModuleData <>4__this;

			public CancellationToken token;

			public IDataRequest parent;

			private ITransactionTracer <tracer>5__2;

			private T <>7__wrap2;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static readonly ILogger Logger;

		private readonly DataPlayer _playerData;

		private CollectionManifest _localDataManifest;

		internal TimeSpan TimeDelta;

		private IFeatureApplication _featureApplication;

		private DataFeaturePlayer _dataFeaturePlayer;

		private IFeatureLiveOps _featureLiveOps;

		private IFeatureGuilds _featureGuilds;

		private readonly Dictionary<(Version, Version), Func<Dictionary<string, Collection>, Version, Version, CancellationToken, UniTask<Dictionary<string, Collection>>>> _customMigrations;

		private readonly Dictionary<string, ObscuredLong> _resourcesBefore;

		private readonly Dictionary<string, ObscuredLong> _resourcesAfter;

		private readonly List<List<DataOperation>> _operations;

		private static readonly EnumStringMap<ConfigEnums.ResourceType> ResourceTypeHelper;

		private readonly Dictionary<Type, IDataFeature> _dataFeatures;

		private readonly Dictionary<Type, IDataRequestHandler> _requestHandlers;

		private readonly Queue<IDataRequest> _requestQueue;

		private readonly HashSet<string> _collectionsToSend;

		private Dictionary<string, int> _previousLiveOps;

		private DateTime _syncAvatarAndNameNextTime;

		private const float AVATAR_AND_NAME_SYNC_DELAY = 30f;

		private bool _isDataSyncProcess;

		private bool _saveEnable;

		private IDataRequest _activeRequest;

		public ICreateManager CreateManager
		{
			get
			{
				throw null;
			}
		}

		IDataPlayer IData.PlayerData
		{
			get
			{
				throw null;
			}
		}

		public bool IsLoadFromCache
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsLoad
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string PlayerId
		{
			get
			{
				throw null;
			}
		}

		public long PlayerTimeCreate
		{
			get
			{
				throw null;
			}
		}

		TimeSpan IData.TimeDelta
		{
			get
			{
				throw null;
			}
		}

		DataPlayer IDataContext.PlayerData
		{
			get
			{
				throw null;
			}
		}

		IConfig IDataContext.Config
		{
			get
			{
				throw null;
			}
		}

		IDataAnalytics IDataContext.Analytics
		{
			get
			{
				throw null;
			}
		}

		public int Order
		{
			get
			{
				throw null;
			}
		}

		public IDataRequest ActiveRequest
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsFoilMigration1295
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public Version VersionMigrate
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public void Reset()
		{
			throw null;
		}

		public bool IsHasData(CollectionType collectionType)
		{
			throw null;
		}

		public bool IsNeedCreate(CollectionType collectionType)
		{
			throw null;
		}

		public UniTask CollectionsRead(string playerId, string sessionId, CancellationToken cancellationToken)
		{
			throw null;
		}

		public UniTask ReadLocalCollections(string playerId, string sessionId, CancellationToken cancellationToken)
		{
			throw null;
		}

		public UniTask<bool> CollectionsFetch(IReadOnlyDictionary<string, string> data, CancellationToken cancellationToken)
		{
			throw null;
		}

		public UniTask CollectionsCreate(CancellationToken cancellationToken)
		{
			throw null;
		}

		public UniTask CollectionsCreate(CancellationToken cancellationToken, IGameTime time, IGameRandom random)
		{
			throw null;
		}

		public UniTask CollectionsLoad(CancellationToken cancellationToken)
		{
			throw null;
		}

		public UniTask OnLoad(string playerId, Dictionary<string, string> collections, IGameTime gameTime, CancellationToken cancellationToken)
		{
			throw null;
		}

		public void StartLoops()
		{
			throw null;
		}

		public IReadOnlyDictionary<string, ulong> CollectionsGetRevisions(CollectionType collectionType)
		{
			throw null;
		}

		public IReadOnlyDictionary<string, string> CollectionsGetJson(CollectionType collectionType)
		{
			throw null;
		}

		public IReadOnlyDictionary<string, ulong> CollectionsLocalRevisions()
		{
			throw null;
		}

		public IReadOnlyDictionary<string, string> CollectionsLocalVersions()
		{
			throw null;
		}

		void IData.UpdateTimeDelta(NetworkBackendResult result)
		{
			throw null;
		}

		public ModuleData()
		{
			throw null;
		}

		public void OnInitialize()
		{
			throw null;
		}

		public UniTask OnLoadLocal(CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask CleanupCollections(IReadOnlyList<string> allFiles, IEnumerable<string> usedFiles)
		{
			throw null;
		}

		private static int GetUsedEssence(IConfig config, DataPlayer player)
		{
			throw null;
		}

		private static int GetAllCards(DataPlayer player)
		{
			throw null;
		}

		private static int GetCards(DataPlayer player, ConfigEnums.RarityType rarityType)
		{
			throw null;
		}

		private static int GetAllEquipment(DataPlayer player)
		{
			throw null;
		}

		private static int GetEquipment(DataPlayer player, EquipmentRarity rarityType)
		{
			throw null;
		}

		private static int GetShardCount(DataPlayer player, string cardId)
		{
			throw null;
		}

		private static int GetGodsShardCount(DataPlayer player, string cardId)
		{
			throw null;
		}

		private static void CollectResources(IConfig config, DataPlayer player, Dictionary<string, ObscuredLong> resources)
		{
			throw null;
		}

		private void OperationBegan()
		{
			throw null;
		}

		private DataOperation OperationComplete(string operationId)
		{
			throw null;
		}

		private void OperationsClear(List<DataOperation> operations)
		{
			throw null;
		}

		private List<DataOperation> OperationsGet()
		{
			throw null;
		}

		private void InitFeatures()
		{
			throw null;
		}

		public T GetFeature<T>() where T : IDataFeature
		{
			throw null;
		}

		public void SaveEnable(bool isEnable)
		{
			throw null;
		}

		public UniTask<T> Request<T>(T request, CancellationToken token) where T : class, IDataRequest
		{
			throw null;
		}

		private void InitHandlers()
		{
			throw null;
		}

		private UniTask HandleSyncAvatarAndName(CancellationToken token)
		{
			throw null;
		}

		private void SetSyncAvatarAndNameNextTime()
		{
			throw null;
		}

		private void AddAllCollectionsToSync()
		{
			throw null;
		}

		private UniTask HandleSyncData(CancellationToken token)
		{
			throw null;
		}

		private UniTask SyncData(CancellationToken token)
		{
			throw null;
		}

		private IReadOnlyDictionary<string, int> GetChangedLiveOps()
		{
			throw null;
		}

		private UniTask HandleRequestsLoop(CancellationToken token)
		{
			throw null;
		}

		private UniTask HandleRequest<T>(T request, CancellationToken token) where T : class, IDataRequest
		{
			throw null;
		}

		private static bool Diff(string dataOld, string dataNew)
		{
			throw null;
		}

		private static bool Diff(byte[] arr0, byte[] arr1)
		{
			throw null;
		}

		public UniTask<HashSet<string>> TryCollectionsChangesCheck()
		{
			throw null;
		}

		public UniTask TryCollectionsSave(CancellationToken token)
		{
			throw null;
		}

		public void PrepareCollectionsCopyToStage(IGameRandom random, IGameTime time)
		{
			throw null;
		}

		private void DispatchEvents(IDataRequest request)
		{
			throw null;
		}

		private void OnComplete(IDataRequest request)
		{
			throw null;
		}

		private IDataRequestHandler TryGetHandler<T>(T request) where T : IDataRequest
		{
			throw null;
		}

		private UniTask TryInvokeHandler<T>(T request, IDataRequest parent, IDataRequestHandler handler, CancellationToken token) where T : class, IDataRequest
		{
			throw null;
		}

		public UniTask ProcessHandler<T>(T request, IDataRequest parent, CancellationToken token) where T : class, IDataRequest
		{
			throw null;
		}

		private void UpdateRevisionInfoForAnalytics(string collectionId)
		{
			throw null;
		}

		public bool IsNeedMigrate(CollectionType collectionType)
		{
			throw null;
		}

		public UniTask<bool> CollectionsMigrate(CancellationToken cancellationToken)
		{
			throw null;
		}

		private static UniTask ProcessCollection<TDataRoot>(Dictionary<string, Collection> source, Dictionary<string, Collection> result, string collectionId, Version versionFrom, Version versionTo, Func<TDataRoot, UniTask> process) where TDataRoot : class
		{
			throw null;
		}

		private void ConvertToRawJson(Collection collection)
		{
			throw null;
		}

		private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1203ToV1210(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1211ToV1220(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1220ToV1230(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1253ToV1254(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1262ToV1270(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1280ToV1281(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1306ToV1307(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1307ToV1308(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1330ToV1334(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1334ToV1335(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1335ToV1336(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1337ToV1340(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1347ToV1350(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
		{
			throw null;
		}

		private static Dictionary<string, Collection> CopyData(IReadOnlyDictionary<string, Collection> collectionsSource, Version overrideVersion = null)
		{
			throw null;
		}

		static ModuleData()
		{
			throw null;
		}

		internal static UniTask <TryCollectionsSave>g__SaveCollection|97_0(Collection collection, CancellationToken cancellationToken)
		{
			throw null;
		}

		internal static UniTask <CollectionsMigrateV1203ToV1210>g__ProcessInfo|120_0(BlackDeck.Data.V1192.DataRootModelInfo info)
		{
			throw null;
		}

		internal static UniTask <CollectionsMigrateV1203ToV1210>g__ProcessMissions|120_1(BlackDeck.Data.V1192.DataRootModelMissions missions)
		{
			throw null;
		}

		internal static UniTask <CollectionsMigrateV1211ToV1220>g__ProcessInfo|121_0(BlackDeck.Data.V1192.DataRootModelInfo info)
		{
			throw null;
		}

		internal static UniTask <CollectionsMigrateV1211ToV1220>g__ProcessRewards|121_2(BlackDeck.Data.V1192.DataRootModelRewards rewards)
		{
			throw null;
		}

		internal static UniTask <CollectionsMigrateV1211ToV1220>g__PostProcessMain|121_3(DataRootModelMainBefore main)
		{
			throw null;
		}

		internal static UniTask <CollectionsMigrateV1211ToV1220>g__PostProcessCards|121_4(BlackDeck.Data.DataRootModelCards cards)
		{
			throw null;
		}

		internal static UniTask <CollectionsMigrateV1211ToV1220>g__PostProcessCardsBase|121_5(BlackDeck.Data.DataRootModelCards cards)
		{
			throw null;
		}

		internal static UniTask <CollectionsMigrateV1220ToV1230>g__ProcessMissions|122_0(BlackDeck.Data.DataRootModelMissions missions)
		{
			throw null;
		}

		internal static UniTask <CollectionsMigrateV1253ToV1254>g__ProcessMain|123_0(DataRootModelMainBefore main)
		{
			throw null;
		}

		internal static UniTask <CollectionsMigrateV1253ToV1254>g__ProcessInfo|123_1(DataRootModelInfoBefore info)
		{
			throw null;
		}

		internal static UniTask <CollectionsMigrateV1262ToV1270>g__ProcessInfo|124_0(DataRootModelInfoBefore info)
		{
			throw null;
		}

		internal static UniTask <CollectionsMigrateV1307ToV1308>g__ProcessOffers|127_2(DataRootModelOffersBefore offers)
		{
			throw null;
		}

		internal static UniTask <CollectionsMigrateV1307ToV1308>g__ProcessLiveOps|127_3(BlackDeck.Data.DataRootModelLiveOps liveOps)
		{
			throw null;
		}

		internal static bool <CollectionsMigrateV1307ToV1308>g__IsObsoletedBrew|127_4(IDataModelItem item)
		{
			throw null;
		}

		internal static BlackDeck.Data.DataModelItem <CollectionsMigrateV1307ToV1308>g__GetBrewItem|127_5(int amount)
		{
			throw null;
		}

		internal static void <CollectionsMigrateV1307ToV1308>g__SwapBrews|127_6(List<BlackDeck.Data.DataModelItem> items)
		{
			throw null;
		}

		internal static UniTask <CollectionsMigrateV1347ToV1350>g__PostProcessDeckInfo|132_0(DataRootModelDeckInfo deckInfo)
		{
			throw null;
		}

		internal static UniTask <CollectionsMigrateV1347ToV1350>g__PostProcessResources|132_1(DataRootModelResources resources)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataOperation : IDataOperation
	{
		private string _id;

		private readonly Dictionary<string, long> values;

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<string, long> Values
		{
			get
			{
				throw null;
			}
		}

		public DataOperation()
		{
			throw null;
		}

		public DataOperation(string id)
		{
			throw null;
		}

		public void AddValue(string key, long value)
		{
			throw null;
		}
	}
}
namespace BlackDeck.SecuredFileOperations
{
	public class SecuredFileNoHashInfo : Exception
	{
		public SecuredFileNoHashInfo()
		{
			throw null;
		}
	}
	public class SecuredFileHashMismatch : Exception
	{
		public SecuredFileHashMismatch(string oldDebugData, string newDebugData)
		{
			throw null;
		}
	}
	public struct SecureData
	{
		[StructLayout((LayoutKind)3)]
		private struct <ObscureAndWrite>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public string destinationPath;

			public string notObscured;

			public CancellationToken token;

			private SecureData <obscuredData>5__2;

			private string <finalDestination>5__3;

			private string <tempPath>5__4;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Read>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<SecureData> <>t__builder;

			public string filePath;

			public CancellationToken token;

			private SecuredFileInfo <fileInfo>5__2;

			private UniTask<string>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Read>d__9<T> : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<T> <>t__builder;

			public string filePath;

			public CancellationToken token;

			private UniTask<SecureData>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <WriteBin>d__13<T> : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public string filePath;

			public T obj;

			private FileStream <file>5__2;

			private object <>7__wrap2;

			private int <>7__wrap3;

			private TaskAwaiter <>u__1;

			private ValueTaskAwaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <WriteCryptoBin>d__14<T> : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public string filePath;

			public bool isTempFile;

			public T obj;

			private string <fileName>5__2;

			private Aes <aesAlg>5__3;

			private ICryptoTransform <encryptor>5__4;

			private string <dataFilePath>5__5;

			private FileStream <fileStream>5__6;

			private CryptoStream <cryptoStream>5__7;

			private object <>7__wrap7;

			private int <>7__wrap8;

			private object <>7__wrap9;

			private int <>7__wrap10;

			private TaskAwaiter <>u__1;

			private ValueTaskAwaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public const string BIN_EXT = ".bin";

		public SecuredFileInfo FileInfo;

		public string NotObscured;

		public string Obscured;

		private string Md5OfNotObscured;

		private string ObscuredKey;

		private static SecureData FromNotObscured(string destinationPath, string notObscured)
		{
			throw null;
		}

		public static UniTask ObscureAndWrite<T>(string destinationPath, T obj, CancellationToken token)
		{
			throw null;
		}

		private static UniTask ObscureAndWrite(string destinationPath, string notObscured, CancellationToken token)
		{
			throw null;
		}

		public static UniTask<T> Read<T>(string filePath, CancellationToken token)
		{
			throw null;
		}

		private static UniTask<SecureData> Read(string filePath, CancellationToken token)
		{
			throw null;
		}

		private static T ReadBin<T>(string filePath)
		{
			throw null;
		}

		private static T ReadCryptoBin<T>(string filePath)
		{
			throw null;
		}

		private static UniTask WriteBin<T>(string filePath, T obj)
		{
			throw null;
		}

		private static UniTask WriteCryptoBin<T>(string filePath, T obj, bool isTempFile)
		{
			throw null;
		}

		private static void SaveAes(string fileName, Aes aes)
		{
			throw null;
		}

		private static Aes LoadAes(string fileName)
		{
			throw null;
		}

		private static SecureData FromObscured(SecuredFileInfo fileInfo, string obscured)
		{
			throw null;
		}

		private string GenerateDebugData(bool withFileInfo)
		{
			throw null;
		}

		private void SetPrefsKeys(bool andSave)
		{
			throw null;
		}
	}
	public struct SecuredFileInfo
	{
		public string Path
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string Filename
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string KeyKey
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string KeyHash
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string KeyDebugData
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string TempPath
		{
			get
			{
				throw null;
			}
		}

		public string BackupPath
		{
			get
			{
				throw null;
			}
		}

		public SecuredFileInfo(string filePath)
		{
			throw null;
		}

		public string GetSavedKey()
		{
			throw null;
		}

		public string GetSavedHash()
		{
			throw null;
		}

		public void HashPresenceCheck()
		{
			throw null;
		}

		public static void DeleteFiles(IEnumerable<string> files)
		{
			throw null;
		}

		public static void DeleteCryptoData(IEnumerable<string> files)
		{
			throw null;
		}
	}
}
namespace BlackDeck.Data
{
	public sealed class CollectionManifest
	{
		[Serializable]
		public sealed class ManifestData
		{
			public Dictionary<string, ulong> Table
			{
				get
				{
					throw null;
				}
			}

			public ManifestData()
			{
				throw null;
			}
		}

		public const string MANIFEST_ID = "Manifest";

		private static readonly DataCollectionSerializer<ManifestData> ManifestSerializer;

		private Collection _collection;

		private ManifestData _data;

		public static Version THRESHHOLD_VERSION
		{
			get
			{
				throw null;
			}
		}

		public IDictionary<string, ulong> Table
		{
			get
			{
				throw null;
			}
		}

		public CollectionManifest(Collection collection = null)
		{
			throw null;
		}

		public Collection GetCollection()
		{
			throw null;
		}

		static CollectionManifest()
		{
			throw null;
		}
	}
	public class CreateManager : ICreateManager, ICreateEquipmentManager, ICreateResolverManager, ICreateLootManager
	{
		private IDataContext _context;

		public IReadOnlyList<JsonConverter> GetConverters
		{
			get
			{
				throw null;
			}
		}

		public IDataModelEquipment GetEquipmentToLevel(IDataModelEquipment equipment, int toLevel)
		{
			throw null;
		}

		public CreateManager(IDataRequestContext context)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> MineRewards(int gemMineCount)
		{
			throw null;
		}

		public List<IDataModelItem> GenerateLoot(IEnumerable<IDataLootConfig> lootEntries, int rank, IGameRandom random, int limit = -1, bool withChanceLoot = true)
		{
			throw null;
		}

		public List<IDataModelItem> GetAllPossibleLootWithType(IReadOnlyList<IDataLootConfig> lootConfigs, ConfigEnums.GameItemType itemType, bool limitedLoot, int limit)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetLeagueReward(DataTypes.Leagues league, IGameRandom random)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetMergeRewards(IReadOnlyList<IDataOfferActive> groupOffers)
		{
			throw null;
		}

		public List<IDataModelItem> GetAllPossibleLoot(IReadOnlyList<IDataLootConfig> lootConfigs, bool limitedLoot, int limit, Dictionary<IDataLootConfig, int> limitOverrides = null)
		{
			throw null;
		}

		private List<IDataModelItem> GetItemsFromItemGroup(IDataLootConfig config, bool limitedLoot, int limit, Dictionary<IDataLootConfig, int> limitOverrides)
		{
			throw null;
		}

		private List<IDataModelItem> GetItemsFromItemGroup(IGameItemGroup group, int configLimit, bool limitedLoot, int limit, Dictionary<IDataLootConfig, int> limitOverrides)
		{
			throw null;
		}

		private HashSet<T> GetPossibleEquipmentGenerationParameters<T>(string key, ConfigEnums.WeightItemType weightType)
		{
			throw null;
		}

		private static HashSet<T> GetPossibleEquipmentGenerationParameters<T>(IConfigItemGenerationWeight parameter)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> SortRewards(IReadOnlyList<IDataModelItem> rawRewards)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> MergeRewards(IReadOnlyList<IDataModelItem> rawRewards)
		{
			throw null;
		}

		private int LootSortFunc(IDataModelItem a, IDataModelItem b)
		{
			throw null;
		}

		public IDataModelProgressCampaign GetLevelProgress()
		{
			throw null;
		}

		public IEventTime GetEventTime(DateTime startTime, DateTime endTime)
		{
			throw null;
		}

		public void RemoveAllItems(ref IReadOnlyList<IDataModelItem> items, ConfigEnums.GameItemType type)
		{
			throw null;
		}

		private static void RemoveAllItems(ref List<DataModelItem> items, ConfigEnums.GameItemType type)
		{
			throw null;
		}

		public List<IDeckCard> GetCardsFromFuseId(string fuseId)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelCard> DataCardsLoad(NetworkPlayerDeck deck)
		{
			throw null;
		}

		public ITowerCheckpointProgress GetTowerProgress(int startFloor)
		{
			throw null;
		}

		public IReadOnlyList<IBattleDataDeadResult> GetBattleDataDeadResults(IReadOnlyList<IBattleDataDeadResult> deadResults)
		{
			throw null;
		}

		public IReadOnlyList<IBattleDataCardEffect> GetBattleDataCardEffect(IReadOnlyList<IBattleDataCardEffect> cardEffects)
		{
			throw null;
		}
	}
	public sealed class DataConverterArenaPlayerInterface : DataConverterInterface<IDataModelArenaPlayer, DataModelArenaPlayer>
	{
		public DataConverterArenaPlayerInterface()
		{
			throw null;
		}
	}
	public sealed class DataConverterCardInterface : DataConverterInterface<IDataModelCard, DataModelCard>
	{
		public DataConverterCardInterface()
		{
			throw null;
		}
	}
	public sealed class DataConverterTowerCheckpointProgressInterface : DataConverterInterface<ITowerCheckpointProgress, TowerCheckpointProgress>
	{
		public DataConverterTowerCheckpointProgressInterface()
		{
			throw null;
		}
	}
	public sealed class DataConverterDataModelDeckInterface : DataConverterInterface<IDataModelDeck, DataModelDeck>
	{
		public DataConverterDataModelDeckInterface()
		{
			throw null;
		}
	}
	public sealed class DataConverterGuildWarDayliRewardInterface : DataConverterInterface<IGuildWarDayliReward, GuildWarDayliReward>
	{
		public DataConverterGuildWarDayliRewardInterface()
		{
			throw null;
		}
	}
	public sealed class DataConverterBattleDataDeadResultInterface : DataConverterInterface<IBattleDataDeadResult, BattleDataDeadResult>
	{
		public DataConverterBattleDataDeadResultInterface()
		{
			throw null;
		}
	}
	public sealed class DataConverterBattleDataCardEffectInterface : DataConverterInterface<IBattleDataCardEffect, BattleDataCardEffect>
	{
		public DataConverterBattleDataCardEffectInterface()
		{
			throw null;
		}
	}
	public static class DataAnalyticsUtils
	{
		private static readonly string AccrualTypePurchased;

		private static IDataContext _context;

		public static void SetContext(IDataContext context)
		{
			throw null;
		}

		public static DataEventAnalyticsCustom TryCreateAccrualEvent(AnalyticsCurrency currency, int amount, SourceData source, bool isPayment, string currencyName)
		{
			throw null;
		}

		public static DataEventAnalyticsCustom TryCreatePurchaseEvent(AnalyticsCurrency currency, int amount, SourceData source, string currencyName)
		{
			throw null;
		}

		private static DataEventAnalyticsCustom CreateEvent(AnalyticsEventType eventType, AnalyticsCurrency currency, int amount, SourceData source, bool isPayment, string currencyName)
		{
			throw null;
		}

		public static AnalyticsCurrency GetAnalyticsCurrencyFromResource(ConfigEnums.ResourceType inResource)
		{
			throw null;
		}

		public static AnalyticsCurrency GetAnalyticsCurrencyFromCard(IConfigCard configCard)
		{
			throw null;
		}

		public static DataEventAnalyticsCustom CreateEventFromModelItem(IDataModelItem item)
		{
			throw null;
		}

		private static int GetTotalAmount(AnalyticsCurrency currency, string currencyName)
		{
			throw null;
		}

		private static ConfigEnums.ResourceType TryGetResourceTypeFromAnalyticsEvent(AnalyticsCurrency currency, string currencyName)
		{
			throw null;
		}

		private static ConfigEnums.ResourceType AnalyticsCurrencyToResoursType(AnalyticsCurrency analyticsCurrency)
		{
			throw null;
		}

		private static bool IsCardAnalyticsResource(AnalyticsCurrency inCurrency)
		{
			throw null;
		}

		static DataAnalyticsUtils()
		{
			throw null;
		}
	}
	public static class DataBattleUtils
	{
		public static List<DataModelItem> CampaignStartBattle(IDataRequestContext context, int difficulty, int level, bool useStamina, int battlesCounter, List<IDataEventBase> events, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static List<DataModelItem> DungeonsStartBattle(IDataRequestContext context, string dungeonID, int dungeonLevel, int battlesCounter, List<IDataEventBase> events, IGameRandom random, IGameTime time)
		{
			throw null;
		}
	}
	public abstract class DataCollectionSerializer
	{
		protected static readonly MemoryStream CachedStream;

		protected static readonly StreamWriter StreamWriter;

		protected static readonly JsonTextWriter JsonTextWriter;

		protected static readonly JsonSerializer JsonSerializer;

		protected static readonly JsonSerializer JsonSerializerNoConveters;

		public bool IsSupportBinary
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		static DataCollectionSerializer()
		{
			throw null;
		}

		protected DataCollectionSerializer(bool isSupportBinary)
		{
			throw null;
		}

		public abstract string ToJson(object target, bool useConverters);

		public abstract string ToJsonGzip(object target, bool useConverters);

		public abstract byte[] ToBinary(object target);

		public abstract object FromJson(string json, bool useConverters);

		public abstract object FromBinary(byte[] bytes);
	}
	internal sealed class DataCollectionSerializer<TCollection> : DataCollectionSerializer
	{
		public string CollectionId
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public DataCollectionSerializer(string collectionId, bool isSupportBinary)
		{
			throw null;
		}

		public override string ToJson(object target, bool useConverters)
		{
			throw null;
		}

		public override string ToJsonGzip(object target, bool useConverters)
		{
			throw null;
		}

		public override byte[] ToBinary(object target)
		{
			throw null;
		}

		public override object FromJson(string json, bool useConverters)
		{
			throw null;
		}

		public override object FromBinary(byte[] bytes)
		{
			throw null;
		}
	}
	public static class DataCollectionUtils
	{
		public const string INFO = "Info";

		public const string MAIN = "Main";

		public const string LEVELS = "Levels";

		public const string MISSIONS = "Missions";

		public const string LIVE_OPS = "LiveOps";

		public const string OFFERS = "Offers";

		public const string OFFERS_STATE = "OffersState";

		public const string OFFERS_SEGMENTS = "OffersSegments";

		public const string CARDS = "Cards";

		public const string EQUIPMENTS = "Equipments";

		public const string ARENA = "Arena";

		public const string ARENA_DEFEND = "ArenaDefend";

		public const string REWARD = "Reward";

		public const string EQUIPMENTS0 = "Equipments0";

		public const string EQUIPMENTS1 = "Equipments1";

		public const string EQUIPMENTS2 = "Equipments2";

		public const string EQUIPMENTS3 = "Equipments3";

		public const string CARDS0 = "Cards0";

		public const string CARDS1 = "Cards1";

		public const string CARDS2 = "Cards2";

		public const string CARDS3 = "Cards3";

		public const string ARENA_INFO = "ArenaInfo";

		public const string CARD_CLASSES = "CardClasses";

		public const string TRAITS = "Traits";

		public const string RESOURCES = "Resources";

		public const string STATISTICS = "Statistics";

		public const string TOWN_HALL = "TownHall";

		public const string ACTIVITY_REWARDS = "ActivityRewards";

		public const string TIMERS = "Timers";

		public const string MARKET = "Market";

		public const string FRAGMENT_SUMMON = "FragmentSummon";

		public const string FUSE = "Fuse";

		public const string MAIL = "Mail";

		public const string TOWER = "Tower";

		public const string SHOP = "Shop";

		public const string SPARRING_PIT = "SparringPit";

		public const string GEM_MINE = "GemMine";

		public const string DECK_INFO = "DeckInfo";

		public const string BATTLE_PUZZLE = "BattlePuzzle";

		public const string PLAYER = "Player";

		public const string FEATURE = "Feature";

		public const string GODS = "Gods";

		public const string GODS_DECKS = "GodsDecks";

		public const string TUTORIAL = "Tutorial";

		public const string SUBSCRIPTION = "Subscription";

		public const string BASE_DECKS = "BaseDecks";

		public const string GUILDS = "Guilds";

		public const string GUILD_BOSSES = "GuildBosses";

		public const string GUILD_WARS = "GuildWars";

		public const string GUILD_FRAGMENTS = "GuildFragments";

		public const string GUILD_SHOP = "GuildShop";

		public const string GUILD_CHAT = "GuildChat";

		public const string CAMPAIGN = "Campaign";

		public const string DUNGEONS = "Dungeons";

		public const string CARD_SKINS = "CardSkins";

		public const string SETTINGS = "Settings";

		public const string IAP = "IAP";

		public const string OFFERWALL = "Offerwall";

		public const string NOTIFICATIONS = "Notifications";

		public const string SEEDS = "Seeds";

		private static readonly Dictionary<string, DataCollectionSerializer> SerializersBefore1220;

		private static readonly Dictionary<string, DataCollectionSerializer> SerializersBefore1335;

		private static readonly Dictionary<string, DataCollectionSerializer> Serializers;

		public static IReadOnlyList<string> CollectionsIds
		{
			get
			{
				throw null;
			}
		}

		public static DataCollectionSerializer GetSerializer(Version version, string collectionId)
		{
			throw null;
		}

		static DataCollectionUtils()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataDictionaryWrapper<TKeySource, TValueSource, TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDataWrapper
	{
		private sealed class <GetEnumerator>d__2 : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private KeyValuePair<TKey, TValue> <>2__current;

			public DataDictionaryWrapper<TKeySource, TValueSource, TKey, TValue> <>4__this;

			private IEnumerator<KeyValuePair<TKeySource, TValueSource>> <>7__wrap1;

			KeyValuePair<TKey, TValue> IEnumerator<KeyValuePair<TKey, TValue>>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetEnumerator>d__2(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}
		}

		private readonly IDictionary<TKeySource, TValueSource> _source;

		private readonly List<TKey> _keysCache;

		private readonly List<TValue> _valuesCache;

		public int Count
		{
			get
			{
				throw null;
			}
		}

		public bool IsReadOnly
		{
			get
			{
				throw null;
			}
		}

		// C# has no syntax for parameterized property 'Item'.
		public TValue get_Item(TKey key)
		{
			throw null;
		}

		public void set_Item(TKey key, TValue value)
		{
			throw null;
		}

		public ICollection<TKey> Keys
		{
			get
			{
				throw null;
			}
		}

		public ICollection<TValue> Values
		{
			get
			{
				throw null;
			}
		}

		public DataDictionaryWrapper(IDictionary<TKeySource, TValueSource> source)
		{
			throw null;
		}

		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			throw null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw null;
		}

		public void Add(KeyValuePair<TKey, TValue> item)
		{
			throw null;
		}

		public void Clear()
		{
			throw null;
		}

		public bool Contains(KeyValuePair<TKey, TValue> item)
		{
			throw null;
		}

		public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
			throw null;
		}

		public bool Remove(KeyValuePair<TKey, TValue> item)
		{
			throw null;
		}

		public void Add(TKey key, TValue value)
		{
			throw null;
		}

		public bool ContainsKey(TKey key)
		{
			throw null;
		}

		public bool Remove(TKey key)
		{
			throw null;
		}

		public bool TryGetValue(TKey key, out TValue value)
		{
			throw null;
		}
	}
	public sealed class DataDictionaryWrapperRead<TKeySource, TValueSource, TKey, TValue> : IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IDataWrapper
	{
		private sealed class <GetEnumerator>d__2 : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private KeyValuePair<TKey, TValue> <>2__current;

			public DataDictionaryWrapperRead<TKeySource, TValueSource, TKey, TValue> <>4__this;

			private IEnumerator<KeyValuePair<TKeySource, TValueSource>> <>7__wrap1;

			KeyValuePair<TKey, TValue> IEnumerator<KeyValuePair<TKey, TValue>>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetEnumerator>d__2(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}
		}

		private sealed class <get_Keys>d__11 : IEnumerable<TKey>, IEnumerable, IEnumerator<TKey>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private TKey <>2__current;

			private int <>l__initialThreadId;

			public DataDictionaryWrapperRead<TKeySource, TValueSource, TKey, TValue> <>4__this;

			private IEnumerator<TKeySource> <>7__wrap1;

			TKey IEnumerator<TKey>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <get_Keys>d__11(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<TKey> IEnumerable<TKey>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		private sealed class <get_Values>d__13 : IEnumerable<TValue>, IEnumerable, IEnumerator<TValue>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private TValue <>2__current;

			private int <>l__initialThreadId;

			public DataDictionaryWrapperRead<TKeySource, TValueSource, TKey, TValue> <>4__this;

			private IEnumerator<TValueSource> <>7__wrap1;

			TValue IEnumerator<TValue>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <get_Values>d__13(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<TValue> IEnumerable<TValue>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		private readonly IReadOnlyDictionary<TKeySource, TValueSource> _source;

		public int Count
		{
			get
			{
				throw null;
			}
		}

		// C# has no syntax for parameterized property 'Item'.
		public TValue get_Item(TKey key)
		{
			throw null;
		}

		public IEnumerable<TKey> Keys
		{
			get
			{
				throw null;
			}
		}

		public IEnumerable<TValue> Values
		{
			get
			{
				throw null;
			}
		}

		public DataDictionaryWrapperRead(IReadOnlyDictionary<TKeySource, TValueSource> source)
		{
			throw null;
		}

		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			throw null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw null;
		}

		public bool ContainsKey(TKey key)
		{
			throw null;
		}

		public bool TryGetValue(TKey key, out TValue value)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataListWrapper<TSource, TTarget> : IList<TTarget>, ICollection<TTarget>, IEnumerable<TTarget>, IEnumerable, IDataWrapper
	{
		private sealed class <GetEnumerator>d__17 : IEnumerator<TTarget>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private TTarget <>2__current;

			public DataListWrapper<TSource, TTarget> <>4__this;

			private IEnumerator<TSource> <>7__wrap1;

			TTarget IEnumerator<TTarget>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetEnumerator>d__17(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}
		}

		private readonly IList<TSource> _sourceList;

		// C# has no syntax for parameterized property 'Item'.
		public TTarget get_Item(int index)
		{
			throw null;
		}

		public void set_Item(int index, TTarget value)
		{
			throw null;
		}

		public int Count
		{
			get
			{
				throw null;
			}
		}

		public bool IsReadOnly
		{
			get
			{
				throw null;
			}
		}

		public DataListWrapper(IList<TSource> sourceList)
		{
			throw null;
		}

		public int IndexOf(TTarget item)
		{
			throw null;
		}

		public void Insert(int index, TTarget item)
		{
			throw null;
		}

		public void RemoveAt(int index)
		{
			throw null;
		}

		public void Add(TTarget item)
		{
			throw null;
		}

		public void Clear()
		{
			throw null;
		}

		public bool Contains(TTarget item)
		{
			throw null;
		}

		public void CopyTo(TTarget[] array, int arrayIndex)
		{
			throw null;
		}

		public bool Remove(TTarget item)
		{
			throw null;
		}

		public IEnumerator<TTarget> GetEnumerator()
		{
			throw null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw null;
		}
	}
	public sealed class DataListWrapperReadOnly<TSource, TTarget> : IReadOnlyList<TTarget>, IEnumerable<TTarget>, IEnumerable, IReadOnlyCollection<TTarget>, IDataWrapper
	{
		private sealed class <GetEnumerator>d__6 : IEnumerator<TTarget>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private TTarget <>2__current;

			public DataListWrapperReadOnly<TSource, TTarget> <>4__this;

			private IEnumerator<TSource> <>7__wrap1;

			TTarget IEnumerator<TTarget>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetEnumerator>d__6(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}
		}

		private readonly IReadOnlyList<TSource> _sourceList;

		// C# has no syntax for parameterized property 'Item'.
		public TTarget get_Item(int index)
		{
			throw null;
		}

		public int Count
		{
			get
			{
				throw null;
			}
		}

		public DataListWrapperReadOnly(IReadOnlyList<TSource> sourceList)
		{
			throw null;
		}

		public IEnumerator<TTarget> GetEnumerator()
		{
			throw null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw null;
		}
	}
	internal static class DataMissionsUtils
	{
		internal static DataRootModelMissions GenerateMissions(IConfig contextConfig)
		{
			throw null;
		}

		internal static DataRootModelLiveOps GenerateLiveOps(IConfig contextConfig, IGameRandom random)
		{
			throw null;
		}

		internal static DataModelMission GenerateMission(IConfigMission configMission)
		{
			throw null;
		}

		internal static void CheckIsAvailableAll(IDataRootModelMissions missions)
		{
			throw null;
		}

		internal static bool IsLiveOpsMission(MissionTrigger trigger)
		{
			throw null;
		}

		private static bool CheckLiveOpsMission(IDataPlayer dataPlayer, DataFeatureLiveOps featureLiveOps, IConfigMission mission, out string eventId)
		{
			throw null;
		}

		internal static bool TriggerMission(IDataRequestContext context, List<IDataEventBase> events, MissionTrigger trigger, int count, IGameRandom random, IGameTime time, DataMissionConditions conditions = null)
		{
			throw null;
		}

		internal static bool TriggerMission(IDataRequestContext context, List<IDataEventBase> events, DataRootModelMissions dataMissions, int playerRank, MissionTrigger trigger, int count, DataMissionConditions conditions, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		internal static bool TriggerMissionWithoutOverflow(IDataRequestContext context, List<IDataEventBase> events, DataRootModelMissions dataMissions, DataModelMission triggerMission, int playerRank, MissionTrigger trigger, int count, DataMissionConditions conditions, DataFeatureLiveOps featureLiveOps, DataFeatureMissions featureMissions, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		internal static bool TriggerMission(IDataRequestContext context, List<IDataEventBase> events, DataRootModelMissions dataMissions, Dictionary<string, int> idToOverFlowMap, DataModelMission triggerMission, int playerRank, MissionTrigger trigger, int count, DataMissionConditions conditions, DataFeatureLiveOps featureLiveOps, DataFeatureMissions featureMissions, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		internal static bool TriggerMissionFightArena(IDataRequestContext context, List<IDataEventBase> events, int count, DataTypes.Leagues league, bool haveDeadCards, bool isWin, int foil_1_Cards, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		internal static bool TriggerMissionFightCampaign(IDataRequestContext context, List<IDataEventBase> events, int count, int level, int chapter, int difficulty, int minCardLevel, int stars, bool haveDeadCards, bool autoBattle, bool isWin, bool isFullDeck, int foil_1_Cards, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		internal static bool TriggerMissionFightTower(IDataRequestContext context, List<IDataEventBase> events, int count, int startFloor, int currentFloor, int enemyDefeatAmount, int foil_1_Cards, int maxFloor, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		internal static bool TriggerMissionFightDungeon(IDataRequestContext context, List<IDataEventBase> events, int count, string dungeonId, int dungeonLevel, bool haveDeadCards, bool autoBattle, bool isWin, int foil_1_Cards, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		internal static bool TriggerChangeNickName(IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		internal static bool TriggerChangeAvatar(IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		internal static bool TriggerConnectToSocial(IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		internal static bool TriggerSetFavoriteCard(IDataRequestContext context, List<IDataEventBase> events, bool isAdd, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerFuseCard(IDataRequestContext context, List<IDataEventBase> events, int count, string fusionID, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerMissionSummonCard(IDataRequestContext context, List<IDataEventBase> events, int count, IConfigCard configCard, string summonType, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerGainStar(IDataRequestContext context, List<IDataEventBase> events, int count, int difficulty, int level, int chapter, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerGainCard(IDataRequestContext context, List<IDataEventBase> events, int count, int starsCount, ConfigEnums.AttackTypes attackType, ConfigEnums.RarityType rarityType, int ascension, ConfigEnums.CardTypes cardType, bool isNewCard, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerGainSoulstone(IDataRequestContext context, List<IDataEventBase> events, int count, ConfigEnums.ResourceType resourceType, string sourceId, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		private static (ConfigEnums.SoulStoneType, int) GetSoulstoneInfo(ConfigEnums.ResourceType resourceType)
		{
			throw null;
		}

		public static bool TriggerGainArtifact(IDataRequestContext context, List<IDataEventBase> events, int count, int campaignLevel, int campaignChapter, int difficulty, string dungeonId, IDataModelEquipment artifact, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerPromoteLeague(IDataRequestContext context, List<IDataEventBase> events, int count, DataTypes.Leagues league, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerDefendArena(IDataRequestContext context, List<IDataEventBase> events, int count, DataTypes.Leagues league, bool isWin, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerEquipCard(IDataRequestContext context, List<IDataEventBase> events, int count, IDataModelEquipment artifact, IDataModelCard card, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerUseEnergy(IDataRequestContext context, List<IDataEventBase> events, int count, ConfigEnums.GameMode mode, bool autoBattle, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerBuyMarket(IDataRequestContext context, List<IDataEventBase> events, int count, ConfigEnums.GameItemType gameItemType, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerSacrifice(IDataRequestContext context, List<IDataEventBase> events, int count, ConfigEnums.SacrificeTargetType mode, IDataModelCard card, IDeckCard sacrificeCard, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerUpgradeArtifact(IDataRequestContext context, List<IDataEventBase> events, int count, IDataModelEquipment equipment, bool resultIsSuccess, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool GainMedal(IDataRequestContext context, List<IDataEventBase> events, int count, ConfigEnums.ResourceType resource, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerCardToDeck(IDataRequestContext context, List<IDataEventBase> events, IDeckCard card, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerCardToDefence(IDataRequestContext context, List<IDataEventBase> events, IDataModelCard card, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerBuyGreatHall(IDataRequestContext context, List<IDataEventBase> events, ConfigEnums.FractionType fractionType, int level, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerCardAscend(IDataRequestContext context, List<IDataEventBase> events, int count, IConfigCard configCard, int upgradeCardAscension, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerMixSoulstone(IDataRequestContext context, List<IDataEventBase> events, int count, ConfigEnums.ResourceType resourceType, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool IsKillUnitsMission(IDataRequestContext context, List<IDataEventBase> events, ConfigEnums.GameMode gameMode, IReadOnlyList<IBattleDataDeadResult> deadEnemyCards, bool isWin, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		private static bool TriggerKillUnit(IDataRequestContext context, List<IDataEventBase> events, int count, ConfigEnums.GameMode gameMode, IBattleDataDeadResult deadResult, bool isWin, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerEvolveCard(IDataRequestContext context, List<IDataEventBase> events, int count, int upgradeCardRank, IConfigCard configCard, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerUpgradeAbility(IDataRequestContext context, List<IDataEventBase> events, int count, ConfigEnums.RarityType rarityType, bool useBook, ConfigEnums.AttackTypes attackType, ConfigEnums.CardTypes cardType, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerCardLevelUp(IDataRequestContext context, List<IDataEventBase> events, int count, int upgradeCardLevel, bool inFight, bool isCardSacrifice, bool isBottleSacrifice, bool isSparringPit, int rank, IConfigCard configCard, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerCardGainExp(IDataRequestContext context, List<IDataEventBase> events, int count, ConfigEnums.RarityType upgradeCardRarityType, int upgradeCardLevel, ConfigEnums.AttackTypes attackType, bool inFight, ConfigEnums.CardTypes cardType, bool isCardSacrifice, bool isBottleSacrifice, bool isSparringPit, int rank, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerUseExpBoost(IDataRequestContext context, List<IDataEventBase> events, int count, ConfigEnums.RarityType rarityType, ConfigEnums.ResourceType resourceType, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerDealDamageBoss(IDataRequestContext context, List<IDataEventBase> events, int damageCout, int bossNumber, int attackType, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerEventScore(IDataRequestContext context, List<IDataEventBase> events, int count, string eventId, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerFoilCard(IDataRequestContext context, List<IDataEventBase> events, int count, IDataModelCard card, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerApplyEffectArena(IDataRequestContext context, List<IDataEventBase> events, int count, IReadOnlyList<IBattleDataCardEffect> appliedEffects, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerApplyEffectCampaign(IDataRequestContext context, List<IDataEventBase> events, int count, int stage, int chapter, int difficulty, IReadOnlyList<IBattleDataCardEffect> appliedEffects, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerApplyEffectDungeon(IDataRequestContext context, List<IDataEventBase> events, int count, string dungeonId, int stage, IReadOnlyList<IBattleDataCardEffect> appliedEffects, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerApplyEffectTower(IDataRequestContext context, List<IDataEventBase> events, int count, IReadOnlyList<IBattleDataCardEffect> appliedEffects, int stage, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerCardInArena(IDataRequestContext context, List<IDataEventBase> events, int count, DataTypes.Leagues league, bool win, List<IDataModelCard> cards, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerCardInCampaign(IDataRequestContext context, List<IDataEventBase> events, int count, List<IDataModelCard> cards, int stage, int chapter, int difficulty, int stars, bool win, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerCardInDungeon(IDataRequestContext context, List<IDataEventBase> events, int count, string dungeonId, int stage, bool win, List<IDataModelCard> cards, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerCardInTower(IDataRequestContext context, List<IDataEventBase> events, int count, int stage, int result, List<IDataModelCard> cards, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerJoinGuild(IDataRequestContext context, List<IDataEventBase> events, int count, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerRequestGuildHelp(IDataRequestContext context, List<IDataEventBase> events, int count, IConfigCard card, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerSendGuildHelp(IDataRequestContext context, List<IDataEventBase> events, int count, IConfigCard card, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerReceiveGuildHelp(IDataRequestContext context, List<IDataEventBase> events, int count, IConfigCard card, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerFightGuildBoss(IDataRequestContext context, List<IDataEventBase> events, int count, string bossId, int stage, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerBuyGuildShop(IDataRequestContext context, List<IDataEventBase> events, int count, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		internal static bool TriggerOnCreate(IDataRequestContext context, List<IDataEventBase> events, DataModelMission mission, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerGainGodsFragment(IDataRequestContext context, List<IDataEventBase> events, int count, IConfigCard cardConfig, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerGodsLevelUp(IDataRequestContext context, List<IDataEventBase> events, int count, int level, ConfigEnums.CardTypes cardType, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerGodsRankUp(IDataRequestContext context, List<IDataEventBase> events, int count, int rank, ConfigEnums.CardTypes cardType, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerSummonGods(IDataRequestContext context, List<IDataEventBase> events, int count, string summonType, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerTraitCard(IDataRequestContext context, List<IDataEventBase> events, int count, int traitLevel, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerGainSoftCurrency(IDataRequestContext context, List<IDataEventBase> events, string softCurrencyId, int count, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerGainSkin(IDataRequestContext context, List<IDataEventBase> events, IConfigCard configCard, ConfigEnums.RarityType skinRarity, int count, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static bool TriggerLevelUpSkin(IDataRequestContext context, List<IDataEventBase> events, int level, IConfigCard configCard, ConfigEnums.RarityType skinRarity, int count, IGameRandom random, IGameTime time)
		{
			throw null;
		}
	}
	public class DataPlayer : IDataPlayer
	{
		private readonly IDataContext _context;

		private IReadOnlyCollection<IDataModelEquipment> _equipments;

		private readonly Dictionary<string, Collection> _collectionsLocal;

		private readonly Dictionary<string, Collection> _collectionsRemote;

		private readonly Dictionary<string, Collection> _collectionsRuntime;

		private readonly HashSet<string> _used;

		private object _previousInfoData;

		private object _previousInfoCollection;

		private IReadOnlyCollection<DataModelEquipment> _readAllEquipments;

		private IReadOnlyCollection<DataModelCard> _readAllCards;

		bool IDataPlayer.IsAvatarChanged
		{
			get
			{
				throw null;
			}
		}

		bool IDataPlayer.IsNameChanged
		{
			get
			{
				throw null;
			}
		}

		int IDataPlayer.Rank
		{
			get
			{
				throw null;
			}
		}

		bool IDataPlayer.IsNewAvatar
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<string> IDataPlayer.FoundCards
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<string> IDataPlayer.NewFoundCards
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<string> IDataPlayer.ClaimRewardCards
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyCollection<IDataModelEquipment> IDataPlayer.Equipments
		{
			get
			{
				throw null;
			}
		}

		IDataModelDecks IDataPlayer.Decks
		{
			get
			{
				throw null;
			}
		}

		IDataModelGodsDecks IDataPlayer.GodsDecks
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelRewardDaily> IDataPlayer.DailyRewards
		{
			get
			{
				throw null;
			}
		}

		int IDataPlayer.CurrentDailyRewardDay
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelRewardActivity> IDataPlayer.ActivityRewards
		{
			get
			{
				throw null;
			}
		}

		IDataModelMarket IDataPlayer.Market
		{
			get
			{
				throw null;
			}
		}

		IDataModelFragmentSummon IDataPlayer.FragmentSummon
		{
			get
			{
				throw null;
			}
		}

		IDataRootModelMissions IDataPlayer.Missions
		{
			get
			{
				throw null;
			}
		}

		IDataModelArena IDataPlayer.Arena
		{
			get
			{
				throw null;
			}
		}

		IDataModelArenaInfo IDataPlayer.ArenaInfo
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, bool> IDataPlayer.Stages
		{
			get
			{
				throw null;
			}
		}

		int IDataPlayer.UnitsPoolCount
		{
			get
			{
				throw null;
			}
		}

		int IDataPlayer.HeroesPoolCount
		{
			get
			{
				throw null;
			}
		}

		IDataModelTower IDataPlayer.Tower
		{
			get
			{
				throw null;
			}
		}

		IDataModelGuildBosses IDataPlayer.GuildBosses
		{
			get
			{
				throw null;
			}
		}

		IDataModelGuildWars IDataPlayer.GuildWars
		{
			get
			{
				throw null;
			}
		}

		IDataModelGuildFragments IDataPlayer.GuildFragments
		{
			get
			{
				throw null;
			}
		}

		IDataModelGuildShop IDataPlayer.GuildShop
		{
			get
			{
				throw null;
			}
		}

		IDataModelSettings IDataPlayer.Settings
		{
			get
			{
				throw null;
			}
		}

		public bool Loaded
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		IDataModelCampaign IDataPlayer.Campaign
		{
			get
			{
				throw null;
			}
		}

		IDataModelTimers IDataPlayer.Timers
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelLetter> IDataPlayer.Mail
		{
			get
			{
				throw null;
			}
		}

		int IDataPlayer.GemMineLevel
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelSparringPitSlot> IDataPlayer.PitSlots
		{
			get
			{
				throw null;
			}
		}

		string IDataPlayer.PlayerName
		{
			get
			{
				throw null;
			}
		}

		int IDataPlayer.AvatarIndex
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<int> IDataPlayer.AvailableAvatars
		{
			get
			{
				throw null;
			}
		}

		public bool IsBetaTest
		{
			get
			{
				throw null;
			}
		}

		IDataModelAdRewards IDataPlayer.AdRewards
		{
			get
			{
				throw null;
			}
		}

		IDataModelOffers IDataPlayer.Offers
		{
			get
			{
				throw null;
			}
		}

		IDataModelOffersState IDataPlayer.OffersState
		{
			get
			{
				throw null;
			}
		}

		IDataModelOffersSegments IDataPlayer.OffersSegments
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelShopPack> IDataPlayer.ShopPack
		{
			get
			{
				throw null;
			}
		}

		IDataModelInfo IDataPlayer.Info
		{
			get
			{
				throw null;
			}
		}

		public int ActiveTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IDataModelTraits IDataPlayer.Traits
		{
			get
			{
				throw null;
			}
		}

		IDataModelDungeons IDataPlayer.Dungeons
		{
			get
			{
				throw null;
			}
		}

		IDataModelGuildChat IDataPlayer.GuildChat
		{
			get
			{
				throw null;
			}
		}

		IDataModelIAP IDataPlayer.IAP
		{
			get
			{
				throw null;
			}
		}

		IDataModelOfferwall IDataPlayer.Offerwall
		{
			get
			{
				throw null;
			}
		}

		IDataModelNotifications IDataPlayer.Notifications
		{
			get
			{
				throw null;
			}
		}

		IDataRootModelLiveOps IDataPlayer.RootLiveOps
		{
			get
			{
				throw null;
			}
		}

		IDataModelSeeds IDataPlayer.Seeds
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<int, long> ActiveDays
		{
			get
			{
				throw null;
			}
		}

		int IDataPlayer.CompletedBattlePuzzles
		{
			get
			{
				throw null;
			}
		}

		bool IDataPlayer.IsStartMiniGameComplete
		{
			get
			{
				throw null;
			}
		}

		int IDataPlayer.LastUnlockedBattlePuzzle
		{
			get
			{
				throw null;
			}
		}

		public IGameTime ServerTime
		{
			get
			{
				throw null;
			}
		}

		public DateTime ServerTimeWithPlayerShift
		{
			get
			{
				throw null;
			}
		}

		public DateTime ServerTimeUtc
		{
			get
			{
				throw null;
			}
		}

		int IDataPlayer.PurchasesCount
		{
			get
			{
				throw null;
			}
		}

		IDataModelFuse IDataPlayer.Fuse
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<ConfigEnums.LockFeature> IDataPlayer.NeedShowWindow
		{
			get
			{
				throw null;
			}
		}

		public int HistoricalDeckPower
		{
			get
			{
				throw null;
			}
		}

		public string SubscriptionId
		{
			get
			{
				throw null;
			}
		}

		public long SubscriptionRewardTime
		{
			get
			{
				throw null;
			}
		}

		IDataModelGuilds IDataPlayer.Guilds
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<int, bool> IDataPlayer.GuildsLevelRewards
		{
			get
			{
				throw null;
			}
		}

		IDataModelGods IDataPlayer.Gods
		{
			get
			{
				throw null;
			}
		}

		IDataModelCardClasses IDataPlayer.CardClasses
		{
			get
			{
				throw null;
			}
		}

		IDataModelCardSkins IDataPlayer.CardSkins
		{
			get
			{
				throw null;
			}
		}

		public int CardLevelCapLevel
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelInfo ReadInfo
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelMain ReadMain
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelRewards ReadRewards
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelMissions ReadMissions
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelLiveOps ReadLiveOps
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelOffers ReadOffers
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelOffersState ReadOffersState
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelOffersSegments ReadOffersSegments
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelArena ReadArena
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelArenaInfo ReadArenaInfo
		{
			get
			{
				throw null;
			}
		}

		internal List<DataModelArenaLog> ReadArenaDefend
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelCards ReadCards
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelCards ReadCards0
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelCards ReadCards1
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelCards ReadCards2
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelCards ReadCards3
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelEquipments ReadEquipments
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelEquipments ReadEquipments0
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelEquipments ReadEquipments1
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelEquipments ReadEquipments2
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelEquipments ReadEquipments3
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelCardClasses ReadCardClasses
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelTraits ReadTraits
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelResources ReadResources
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelStatistics ReadStatistics
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelTownHall ReadTownHall
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelActivityRewards ReadActivityRewards
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelTimers ReadTimers
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelMarket ReadMarket
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelFragmentSummon ReadFragmentSummon
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelFuse ReadFuse
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelMail ReadMail
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelTower ReadTower
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelShop ReadShop
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelSparringPit ReadSparringPit
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelGemMine ReadGemMine
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelDeckInfo ReadDeckInfo
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelBattlePuzzle ReadBattlePuzzle
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelPlayer ReadPlayer
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelFeature ReadFeature
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelGods ReadGods
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelGodsDecks ReadGodsDecks
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelTutorial ReadTutorial
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelSubscription ReadSubscription
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelBaseDecks ReadBaseDecks
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelGuilds ReadGuilds
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelGuildBosses ReadGuildBosses
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelGuildWars ReadGuildWars
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelGuildFragments ReadGuildFragments
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelGuildShop ReadGuildShop
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelGuildChat ReadGuildChat
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelCampaign ReadCampaign
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelDungeons ReadDungeons
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelCardSkins ReadCardSkins
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelSettings ReadSettings
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelNotifications ReadNotifications
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelIAP ReadIAP
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelOfferwall ReadOfferwall
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelSeeds ReadSeeds
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelInfo Info
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelMain Main
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelRewards Rewards
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelMissions Missions
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelLiveOps LiveOps
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelOffers Offers
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelOffersState OffersState
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelOffersSegments OffersSegments
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelArena RootModelArena
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelArenaInfo RootModelArenaInfo
		{
			get
			{
				throw null;
			}
		}

		internal List<DataModelArenaLog> ArenaDefend
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelCards Cards
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelCards Cards0
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelCards Cards1
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelCards Cards2
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelCards Cards3
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelEquipments Equipments
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelEquipments Equipments0
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelEquipments Equipments1
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelEquipments Equipments2
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelEquipments Equipments3
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelCardClasses CardClasses
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelTraits Traits
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelResources Resources
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelStatistics Statistics
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelTownHall TownHall
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelActivityRewards ActivityRewards
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelTimers Timers
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelMarket Market
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelFragmentSummon FragmentSummon
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelFuse Fuse
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelMail Mail
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelTower Tower
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelShop Shop
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelSparringPit SparringPit
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelGemMine GemMine
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelDeckInfo DeckInfo
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelBattlePuzzle BattlePuzzle
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelPlayer Player
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelFeature Feature
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelGods Gods
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelGodsDecks GodsDecks
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelTutorial Tutorial
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelSubscription Subscription
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelBaseDecks BaseDecks
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelGuilds Guilds
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelGuildBosses GuildBosses
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelGuildWars GuildWars
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelGuildFragments GuildFragments
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelGuildShop GuildShop
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelGuildChat GuildChat
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelCampaign Campaign
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelDungeons Dungeons
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelCardSkins CardSkins
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelSettings Settings
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelNotifications Notifications
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelIAP IAP
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelOfferwall Offerwall
		{
			get
			{
				throw null;
			}
		}

		internal DataRootModelSeeds Seeds
		{
			get
			{
				throw null;
			}
		}

		internal IReadOnlyCollection<DataModelEquipment> ReadAllEquipments
		{
			get
			{
				throw null;
			}
		}

		internal IList<DataModelEquipment> AllEquipments
		{
			get
			{
				throw null;
			}
		}

		internal IReadOnlyCollection<DataModelCard> ReadAllCards
		{
			get
			{
				throw null;
			}
		}

		internal IList<DataModelCard> ReadAllGodsCards
		{
			get
			{
				throw null;
			}
		}

		internal IList<DataModelCard> AllCards
		{
			get
			{
				throw null;
			}
		}

		public DataPlayer(IDataContext context)
		{
			throw null;
		}

		public DataPlayer()
		{
			throw null;
		}

		public void SetLoaded()
		{
			throw null;
		}

		public bool IsDungeonAlert(bool isAllFactions)
		{
			throw null;
		}

		public int GetStatistic(string key, int defaultValue = 0)
		{
			throw null;
		}

		public void AddActiveDay(int index, long serverTime, int activeDaysHistoryLength)
		{
			throw null;
		}

		internal void SetStatistic(string statistic, int value, bool executeSegmentsActions = true)
		{
			throw null;
		}

		internal void IncrementStatistic(string statistic, int value = 1, bool executeSegmentsActions = true)
		{
			throw null;
		}

		public TimeSpan GetTimeShift()
		{
			throw null;
		}

		public DateTime GetTimeWithShift(DateTime time)
		{
			throw null;
		}

		public TimeSpan GetCheatTimeShift()
		{
			throw null;
		}

		public TimeSpan GetServerCheatTimeShift()
		{
			throw null;
		}

		public void UpdateServerCheatTimeShift(TimeSpan timeShift)
		{
			throw null;
		}

		public TimeSpan GetTotalTimeShift()
		{
			throw null;
		}

		public void AddCheatTimeShift(TimeSpan addSpan)
		{
			throw null;
		}

		public bool IsFeatureOpenContains(ConfigEnums.LockFeature feature)
		{
			throw null;
		}

		public bool IsCardInFavorites(string cardId)
		{
			throw null;
		}

		public bool IsNewbie()
		{
			throw null;
		}

		public bool IsNewFeature(ConfigEnums.LockFeature lockFeature)
		{
			throw null;
		}

		public bool IsUnlockFeature(ConfigEnums.UnlockFeature feature)
		{
			throw null;
		}

		internal void SetFeatureUnlockState(ConfigEnums.UnlockFeature feature, bool isUnLock)
		{
			throw null;
		}

		public string GetReport()
		{
			throw null;
		}

		internal void ClearUsed()
		{
			throw null;
		}

		internal void UsedCheckCardsAndEquipments()
		{
			throw null;
		}

		internal bool IsUsed(string collectionId)
		{
			throw null;
		}

		internal void SetUsed(string collectionId)
		{
			throw null;
		}

		private T GetData<T>(string collectionId, bool track) where T : class
		{
			throw null;
		}

		public void SetCollection(CollectionType type, Collection collection, string source)
		{
			throw null;
		}

		public IReadOnlyDictionary<string, Collection> GetCollections(CollectionType type)
		{
			throw null;
		}

		public Collection GetCollection(CollectionType type, string group)
		{
			throw null;
		}

		public int GetTownHallLevel(ConfigEnums.FractionType fractionType)
		{
			throw null;
		}

		public int GetResourceCount(ConfigEnums.ResourceType resourceType)
		{
			throw null;
		}

		public bool HasResource(ConfigEnums.ResourceType resourceType, int count)
		{
			throw null;
		}

		public void SetResourceCount(ConfigEnums.ResourceType resourceType, int count, List<IDataEventBase> events)
		{
			throw null;
		}

		public void AddResource(ConfigEnums.ResourceType resourceType, int amount, List<IDataEventBase> events)
		{
			throw null;
		}

		public bool TrySpendResource(ConfigEnums.ResourceType resourceType, int amount, SourceData source, List<IDataEventBase> analytics)
		{
			throw null;
		}

		internal bool TrySpendResource(string softCurrency, int amount, SourceData spendSource, List<IDataEventBase> events)
		{
			throw null;
		}

		public int AddCardShard(string cardId, int amount)
		{
			throw null;
		}

		public bool HasCardShard(string cardId, int amount)
		{
			throw null;
		}

		public bool TrySpendCardShard(string cardId, int amount)
		{
			throw null;
		}

		internal List<DataModelCard> AddCard(string cardConfigId, int amount)
		{
			throw null;
		}

		internal List<DataModelCard> AddGodCard(string cardConfigId)
		{
			throw null;
		}

		internal string GetCardUnicId(bool temp, string configId)
		{
			throw null;
		}

		internal ulong GetEquipmentUnicId()
		{
			throw null;
		}

		internal ulong GetLetterUnicId()
		{
			throw null;
		}

		internal void RemoveCard(DataModelCard card)
		{
			throw null;
		}

		internal bool RemoveCardInDecks(DataModelCard card)
		{
			throw null;
		}

		internal void AddEquipment(DataModelEquipment equipment)
		{
			throw null;
		}

		internal void RemoveEquipment(DataModelEquipment equipment)
		{
			throw null;
		}

		internal DataModelEquipment GetEquipment(ulong equipmentId)
		{
			throw null;
		}

		public IEnumerable<IDataModelCard> GetAllCards()
		{
			throw null;
		}

		internal DataModelCard GetCard(string cardId)
		{
			throw null;
		}

		public List<IDataModelCard> GetAllCardsOfType(ConfigEnums.CardTypes type)
		{
			throw null;
		}

		public List<IDataModelCard> GetAllCardsName(string name)
		{
			throw null;
		}

		public bool IsCardInDeck(string cardId)
		{
			throw null;
		}

		public IDataModelDeck GetSelectedDeckData()
		{
			throw null;
		}

		public void Reset()
		{
			throw null;
		}

		public void ResetLocalData()
		{
			throw null;
		}
	}
	public static class DataRequestTestUtils
	{
		[Serializable]
		private class RequestResultHashData
		{
			public int Index;

			public string TypeName;

			public string TypeAssembly;

			public string Request;

			public Dictionary<string, string> CollectionsJson;

			public RequestResultHashData()
			{
				throw null;
			}
		}

		[Serializable]
		private class CollectionsData
		{
			public Dictionary<string, string> CollectionsJson;

			public CollectionsData()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LoadCollections>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<Dictionary<string, string>> <>t__builder;

			public IReadOnlyDictionary<string, Collection> localCollections;

			private TaskAwaiter<string> <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LoadRequests>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<List<(IDataRequest, Dictionary<string, string>)>> <>t__builder;

			private List<RequestResultHashData> <requestsData>5__2;

			private string[] <>7__wrap2;

			private int <>7__wrap3;

			private string <filePath>5__5;

			private TaskAwaiter<string> <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SaveRequestResult>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IDataRequest request;

			public IReadOnlyDictionary<string, Collection> collections;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static readonly string PathApplication;

		private static readonly string PathSave;

		private static readonly string PathSaveData;

		private static readonly string PathSaveRequests;

		private static readonly string InitCollectionsName;

		private static int _counter;

		private static readonly List<Type> ExceptRequestTypes;

		internal static void SaveCollections(IReadOnlyDictionary<string, Collection> collections)
		{
			throw null;
		}

		internal static UniTask SaveRequestResult(IDataRequest request, IReadOnlyDictionary<string, Collection> collections)
		{
			throw null;
		}

		public static UniTask<Dictionary<string, string>> LoadCollections(IReadOnlyDictionary<string, Collection> localCollections)
		{
			throw null;
		}

		public static UniTask<List<(IDataRequest, Dictionary<string, string>)>> LoadRequests()
		{
			throw null;
		}

		static DataRequestTestUtils()
		{
			throw null;
		}
	}
	public sealed class DataUnionList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
	{
		private sealed class <GetEnumerator>d__16 : IEnumerator<T>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private T <>2__current;

			public DataUnionList<T> <>4__this;

			private List<IList<T>>.Enumerator <>7__wrap1;

			private IEnumerator<T> <>7__wrap2;

			T IEnumerator<T>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetEnumerator>d__16(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			private void <>m__Finally2()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}
		}

		private readonly List<IList<T>> _sourceList;

		private readonly Dictionary<IList<T>, bool> _changed;

		// C# has no syntax for parameterized property 'Item'.
		public T get_Item(int index)
		{
			throw null;
		}

		public void set_Item(int index, T value)
		{
			throw null;
		}

		public int Count
		{
			get
			{
				throw null;
			}
		}

		public bool IsReadOnly
		{
			get
			{
				throw null;
			}
		}

		public DataUnionList(IEnumerable<IList<T>> sources)
		{
			throw null;
		}

		public bool HasChanges(IList<T> list)
		{
			throw null;
		}

		public void ChangeReset()
		{
			throw null;
		}

		public void Add(T item)
		{
			throw null;
		}

		public void Clear()
		{
			throw null;
		}

		public bool Contains(T item)
		{
			throw null;
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
			throw null;
		}

		public IEnumerator<T> GetEnumerator()
		{
			throw null;
		}

		public int IndexOf(T item)
		{
			throw null;
		}

		public void Insert(int index, T item)
		{
			throw null;
		}

		public bool Remove(T item)
		{
			throw null;
		}

		public void RemoveAt(int index)
		{
			throw null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw null;
		}
	}
	public static class DataUtils
	{
		[StructLayout((LayoutKind)3)]
		private struct <CreateFolders>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public string playerId;

			public string sessionId;

			public CancellationToken token;

			private bool <result>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LoadDataFromFile>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<Collection> <>t__builder;

			public FileInfo fileInfo;

			public CancellationToken token;

			private Collection <result>5__2;

			private UniTask<Collection>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LoadDataFromFiles>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> <>t__builder;

			public CancellationToken token;

			public IReadOnlyDictionary<string, FileInfo> fileInfos;

			private UniTask<Collection[]>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const double MAX_DAYS_OLD = 7.0;

		public static string PathFolder;

		public static Dictionary<string, string> PathFiles;

		public static byte[] DataSaveBinary(string group, Version version, object data)
		{
			throw null;
		}

		public static string DataSave(string group, Version version, object data)
		{
			throw null;
		}

		public static object DataLoadBinary(string group, string version, byte[] data)
		{
			throw null;
		}

		public static object DataLoad(string group, Version version, string data)
		{
			throw null;
		}

		public static string DataCardsSave(string version, List<IDataModelCard> cards)
		{
			throw null;
		}

		public static List<DataModelCard> DataCardsLoad(string version, string data)
		{
			throw null;
		}

		public static List<DataModelCard> DataCardsLoad(NetworkPlayerDeck deck)
		{
			throw null;
		}

		public static IEnumerable<string> GetAllLocalFiles(string pathFolder)
		{
			throw null;
		}

		public static UniTask<Dictionary<string, Collection>> LoadDataFromFiles(IReadOnlyDictionary<string, FileInfo> fileInfos, CancellationToken token)
		{
			throw null;
		}

		private static UniTask<Collection> LoadDataFromFile(FileInfo fileInfo, CancellationToken token)
		{
			throw null;
		}

		public static UniTask<bool> CreateFolders(string playerId, string sessionId, CancellationToken token)
		{
			throw null;
		}

		public static IReadOnlyList<FileInfo> FilesGetOld(IEnumerable<string> files, IReadOnlyDictionary<string, FileInfo> lastLocalFiles)
		{
			throw null;
		}

		public static Dictionary<string, FileInfo> FilesGetLast(IReadOnlyList<string> files)
		{
			throw null;
		}

		public static void DeleteAllLocalFiles(string pathFolder)
		{
			throw null;
		}
	}
	internal interface IDataWrapper
	{
	}
	public static class DataWrapper
	{
		public static IList<T> To<TSource, T>(IList<TSource> source)
		{
			throw null;
		}

		public static IReadOnlyList<T> ToRead<TSource, T>(IReadOnlyList<TSource> source)
		{
			throw null;
		}

		public static IDictionary<TTargetKey, TTargetValue> To<TSourceKey, TSourceValue, TTargetKey, TTargetValue>(IDictionary<TSourceKey, TSourceValue> source)
		{
			throw null;
		}

		public static IReadOnlyDictionary<TTargetKey, TTargetValue> ToRead<TSourceKey, TSourceValue, TTargetKey, TTargetValue>(IReadOnlyDictionary<TSourceKey, TSourceValue> source)
		{
			throw null;
		}
	}
	public sealed class DataEventCardSkinAdded : IDataEventCardSkinAdded, IDataEventBase, IEventBase, IHasSourceData
	{
		public string SkinId
		{
			get
			{
				throw null;
			}
		}

		public SourceData Source
		{
			get
			{
				throw null;
			}
		}

		public DataEventCardSkinAdded(string skinId, SourceData source)
		{
			throw null;
		}
	}
	public sealed class DataEventCardSkinAssigned : IDataEventCardSkinAssigned, IDataEventBase, IEventBase
	{
		public string SkinId
		{
			get
			{
				throw null;
			}
		}

		public string CardId
		{
			get
			{
				throw null;
			}
		}

		public DataEventCardSkinAssigned(string skinId, string cardId)
		{
			throw null;
		}
	}
	public sealed class DataEventCardSkinChanged : IDataEventCardSkinChanged, IDataEventBase, IEventBase
	{
		public DataEventCardSkinChanged()
		{
			throw null;
		}
	}
	public sealed class DataEventCardSkinReset : IDataEventCardSkinReset, IDataEventBase, IEventBase, IHasSourceData
	{
		public IDataModelCard Card
		{
			get
			{
				throw null;
			}
		}

		public string SkinId
		{
			get
			{
				throw null;
			}
		}

		public SourceData Source
		{
			get
			{
				throw null;
			}
		}

		public int Level
		{
			get
			{
				throw null;
			}
		}

		public bool IsSelected
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<ConfigEnums.ResourceType, int> AddResources
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<ConfigEnums.ResourceType, int> RemoveResources
		{
			get
			{
				throw null;
			}
		}

		public DataEventCardSkinReset(IDataModelCard oldCard, string skinId, SourceData source, int level, IReadOnlyDictionary<ConfigEnums.ResourceType, int> addResources, IReadOnlyDictionary<ConfigEnums.ResourceType, int> removeResources, bool isSelected)
		{
			throw null;
		}

		public DataEventCardSkinReset(IDataModelCard oldCard, string skinId, SourceData source, int level, IReadOnlyDictionary<ConfigEnums.ResourceType, int> addResources, bool isSelected)
		{
			throw null;
		}
	}
	public sealed class DataEventCardSkinSelected : IDataEventCardSkinSelected, IDataEventBase, IEventBase
	{
		public string CardId
		{
			get
			{
				throw null;
			}
		}

		public string SkinIdBefore
		{
			get
			{
				throw null;
			}
		}

		public string SkinIdAfter
		{
			get
			{
				throw null;
			}
		}

		public DataEventCardSkinSelected(string cardId, string skinIdBefore, string skinIdAfter)
		{
			throw null;
		}
	}
	public sealed class DataEventCardSkinUpgraded : IDataEventCardSkinUpgraded, IDataEventBase, IEventBase
	{
		public string SkinId
		{
			get
			{
				throw null;
			}
		}

		public string Source
		{
			get
			{
				throw null;
			}
		}

		public string CardId
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<ConfigEnums.ResourceType, int> Price
		{
			get
			{
				throw null;
			}
		}

		public DataEventCardSkinUpgraded(string skinId, string source, string cardId, IReadOnlyDictionary<ConfigEnums.ResourceType, int> price)
		{
			throw null;
		}
	}
	public class DataEventAdRewardsBattleRewardShowed : IDataEventAdRewardsBattleRewardShowed, IDataEventBase, IEventBase
	{
		public IReadOnlyList<IDataModelItem> Rewards;

		public IReadOnlyList<IDataModelItem> ApplyRewards;

		public string LootTag;

		IReadOnlyList<IDataModelItem> IDataEventAdRewardsBattleRewardShowed.Rewards
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelItem> IDataEventAdRewardsBattleRewardShowed.ApplyRewards
		{
			get
			{
				throw null;
			}
		}

		string IDataEventAdRewardsBattleRewardShowed.LootTag
		{
			get
			{
				throw null;
			}
		}

		public DataEventAdRewardsBattleRewardShowed()
		{
			throw null;
		}
	}
	public class DataEventAdRewardShowed : IDataEventAdRewardShowed, IDataEventBase, IEventBase
	{
		public DataEventAdRewardShowed()
		{
			throw null;
		}
	}
	public class DataEventAdRewardsNotEnoughShowed : IDataEventAdRewardsNotEnoughShowed, IDataEventBase, IEventBase
	{
		public int RefillAmount;

		int IDataEventAdRewardsNotEnoughShowed.RefillAmount
		{
			get
			{
				throw null;
			}
		}

		public DataEventAdRewardsNotEnoughShowed()
		{
			throw null;
		}
	}
	public class DataEventAdRewardsSummonShowed : IDataEventAdRewardsSummonShowed, IDataEventBase, IEventBase
	{
		public DataEventAdRewardsSummonShowed()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataEventAnalyticsCustom : IDataAnalyticsEventCustom, IDataEventBase, IEventBase, IHasSourceData
	{
		public List<DataModelEquipment> Equipment;

		public bool NeedUpdateUserContext
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public AnalyticsEventType EventType
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public SourceData Source
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public AnalyticsCurrency Currency
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int Amount
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int TotalAmount
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string CurrencyName
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string AccrualType
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, IReadOnlyList<IDeckCard>> AddedCards
		{
			get
			{
				throw null;
			}
		}

		public IDeckChanged DeckChanged
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelEquipment> Equipments
		{
			get
			{
				throw null;
			}
		}

		public IFragmentSummonLoot FragmentSummonLoot
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataEventAnalyticsCustom()
		{
			throw null;
		}

		public DataEventAnalyticsCustom(DataEventAnalyticsCustom value)
		{
			throw null;
		}
	}
	public class DeckChanged : IDeckChanged
	{
		public string DeckID
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsActive
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DeckCardEquipUnEquip State
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string CardId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string PrevDeckPower
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DeckChanged()
		{
			throw null;
		}
	}
	public class FragmentSummonLoot : IFragmentSummonLoot
	{
		public bool IsIncome
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int Count
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int All
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string CardId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public FragmentSummonLoot()
		{
			throw null;
		}
	}
	public sealed class DataEventArena : IDataEventArena, IDataEventBase, IEventBase
	{
		public DataTypes.Leagues OldLeague
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataTypes.Leagues NewLeague
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataTypes.Leagues LeagueDown
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool UpdateUI
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataEventArena()
		{
			throw null;
		}
	}
	public class DataEventArenaGuildArenaPlayerLeave : IDataEventArenaGuildArenaPlayerLeave, IDataEventBase, IEventBase
	{
		public string PlayerId
		{
			get
			{
				throw null;
			}
		}

		public DataEventArenaGuildArenaPlayerLeave(string playerId)
		{
			throw null;
		}
	}
	public sealed class DataEventArenaMilestoneCollected : IDataEventArenaMilestoneCollected, IDataEventBase, IEventBase
	{
		public int LostBattles
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int MilestoneTier
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsAutoCollect
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataEventArenaMilestoneCollected()
		{
			throw null;
		}
	}
	public class DataEventArenaRewardClaimed : IDataEventArenaRewardClaimed, IDataEventBase, IEventBase
	{
		public DataTypes.Leagues League
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelItem> Loot
		{
			get
			{
				throw null;
			}
		}

		public int CrystalLeagueRewardPosition
		{
			get
			{
				throw null;
			}
		}

		public bool IsAutoClaim
		{
			get
			{
				throw null;
			}
		}

		public DataEventArenaRewardClaimed(DataTypes.Leagues league, IReadOnlyList<IDataModelItem> loot, int crystalLeagueRewardPosition, bool isAutoClaim)
		{
			throw null;
		}
	}
	public class DataEventArenaSeasonCompleted : IDataEventArenaSeasonCompleted, IDataEventBase, IEventBase
	{
		public DataTypes.Leagues OldLeague
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataTypes.Leagues NewLeague
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int OldCups
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int NewCups
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsChest
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool RefreshEnemies
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string LeagueSeasonChestId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int Position
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataEventArenaSeasonCompleted()
		{
			throw null;
		}
	}
	public class DataEventArenaSeasonStarted : IDataEventArenaSeasonStarted, IDataEventBase, IEventBase
	{
		public DataTypes.Leagues League
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int Cups
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string LeagueSeasonChestId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataEventArenaSeasonStarted()
		{
			throw null;
		}
	}
	public class DataEventArenaUpdateGuildInfo : IDataEventArenaUpdateGuildInfo, IDataEventBase, IEventBase
	{
		public NetworkGuildInfo GuildInfo
		{
			get
			{
				throw null;
			}
		}

		public DataEventArenaUpdateGuildInfo(NetworkGuildInfo guildInfo)
		{
			throw null;
		}
	}
	public sealed class DataEventAvatarAdded : IDataEventAvatarAdded, IDataEventBase, IEventBase
	{
		public DataEventAvatarAdded()
		{
			throw null;
		}
	}
	public class DataEventBattlePassTournamentUpdate : IDataEventBattlePassTournamentUpdate, IDataEventBase, IEventBase
	{
		public DataBattlePassTournamentUpdateRequest Request
		{
			get
			{
				throw null;
			}
		}

		public DataEventBattlePassTournamentUpdate(DataBattlePassTournamentUpdateRequest request)
		{
			throw null;
		}
	}
	public sealed class DataEventCardCollectionLimitReached : IDataEventCardCollectionLimitReached, IDataEventBase, IEventBase
	{
		public bool IsUnitCardsLimitReached
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsHeroCardsLimitReached
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataEventCardCollectionLimitReached()
		{
			throw null;
		}
	}
	public class DataEventCardConvert : IDataEventCardConvert, IDataEventBase, IEventBase
	{
		public IResourceItem ResourceItem
		{
			get
			{
				throw null;
			}
		}

		public List<ICardBase> SacrificesCards
		{
			get
			{
				throw null;
			}
		}

		public DataEventCardConvert(IResourceItem resourceItem, List<ICardBase> sacrificesCards)
		{
			throw null;
		}
	}
	public sealed class DataEventCardFoilLevelPurchased : IDataEventCardFoilLevelPurchased, IDataEventBase, IEventBase
	{
		public string CardId
		{
			get
			{
				throw null;
			}
		}

		public string Source
		{
			get
			{
				throw null;
			}
		}

		public int LevelsCount
		{
			get
			{
				throw null;
			}
		}

		public int TotalPrice
		{
			get
			{
				throw null;
			}
		}

		public bool IsMaxUpgrade
		{
			get
			{
				throw null;
			}
		}

		public DataEventCardFoilLevelPurchased(string cardId, string source, int levelsCount, int totalPrice, bool isMaxUpgrade)
		{
			throw null;
		}
	}
	public sealed class DataEventCardFoilReset : IDataEventCardFoilReset, IDataEventBase, IEventBase
	{
		public int ResetLevelsCount
		{
			get
			{
				throw null;
			}
		}

		public int ReturnEssenceAmount
		{
			get
			{
				throw null;
			}
		}

		public int LeftFoilCardsCount
		{
			get
			{
				throw null;
			}
		}

		public string CardId
		{
			get
			{
				throw null;
			}
		}

		public SourceData Source
		{
			get
			{
				throw null;
			}
		}

		public DataEventCardFoilReset(int resetLevelsCount, int returnEssenceAmount, int leftFoilCardsCount, string cardId, SourceData source)
		{
			throw null;
		}
	}
	public class DataEventCardLevelCapUpgraded : IDataEventCardLevelCapUpgraded, IDataEventBase, IEventBase
	{
		public DataEventCardLevelCapUpgraded()
		{
			throw null;
		}
	}
	public sealed class DataEventCardTraitify : IDataEventCardTraitify, IDataEventBase, IEventBase
	{
		public string CardId
		{
			get
			{
				throw null;
			}
		}

		public List<ICardBase> Sacrifices
		{
			get
			{
				throw null;
			}
		}

		public List<IDeckCard> SacrificesCards
		{
			get
			{
				throw null;
			}
		}

		public DataEventCardTraitify(string oldCardId, List<ICardBase> sacrifices, List<IDeckCard> sacrificesCards)
		{
			throw null;
		}
	}
	public class DataEventCardXpChanged : IDataEventCardXpChanged, IDataEventBase, IEventBase
	{
		public DataEventCardXpPlace DataEventPlace
		{
			get
			{
				throw null;
			}
		}

		public string CardId
		{
			get
			{
				throw null;
			}
		}

		public int GainedCardExp
		{
			get
			{
				throw null;
			}
		}

		public string Source
		{
			get
			{
				throw null;
			}
		}

		public bool IsBattleWin
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<ConfigEnums.ResourceType, (int, int)> ResourceSpendDict
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<IDeckCard, int> CardSpendDict
		{
			get
			{
				throw null;
			}
		}

		public int SparringPitSlotIndex
		{
			get
			{
				throw null;
			}
		}

		public int SparringPitSlotLevel
		{
			get
			{
				throw null;
			}
		}

		public bool IsSparringPitLevelUp
		{
			get
			{
				throw null;
			}
		}

		public int SparringPitTimeLevelUp
		{
			get
			{
				throw null;
			}
		}

		public int TimeFromPrevious
		{
			get
			{
				throw null;
			}
		}

		public DataEventCardXpChanged(string cardId, int gainedCardExp, DataEventCardXpPlace place)
		{
			throw null;
		}

		public DataEventCardXpChanged(string cardId, string source, int gainedCardExp, bool isBattleWin)
		{
			throw null;
		}

		public DataEventCardXpChanged(string cardId, int gainedCardExp, Dictionary<ConfigEnums.ResourceType, (int, int)> resourceSpendDict)
		{
			throw null;
		}

		public DataEventCardXpChanged(string cardId, int gainedCardExp, Dictionary<IDeckCard, int> cardSpendDict)
		{
			throw null;
		}

		public DataEventCardXpChanged(string cardId, int gainedCardExp, int sparringPitSlotIndex, int sparringPitSlotLevel, int timeToLevelUp, bool isLevelUp, int timeFromPrevious)
		{
			throw null;
		}
	}
	public class DataEventCheatDetected : IDataEventCheatDetected, IDataEventBase, IEventBase
	{
		public AntiCheatState AntiCheatState
		{
			get
			{
				throw null;
			}
		}

		public string CheatReason
		{
			get
			{
				throw null;
			}
		}

		public DataEventCheatDetected(AntiCheatState antiCheatState, string cheatReason)
		{
			throw null;
		}
	}
	public class DataEventClaimMissionReward : IDataEventClaimMissionReward, IDataEventBase, IEventBase
	{
		public IConfigMission MissionConfig
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsRewardFromAd
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataEventClaimMissionReward()
		{
			throw null;
		}
	}
	public class DataEventDeckCardChanged : IDataEventDeckCardChanged, IDataEventBase, IEventBase
	{
		public IDataModelCard DeckCard
		{
			get
			{
				throw null;
			}
		}

		public bool IsUpdateAutoEquipDeck
		{
			get
			{
				throw null;
			}
		}

		public DataEventDeckCardChanged()
		{
			throw null;
		}

		public DataEventDeckCardChanged(IDataModelCard deckCard)
		{
			throw null;
		}

		public DataEventDeckCardChanged(IDataModelCard deckCard, bool isUpdateAutoEquipDeck)
		{
			throw null;
		}
	}
	public class DataEventDeckChanged : IDataEventDeckChanged, IDataEventBase, IEventBase
	{
		public string ChangedDeckId
		{
			get
			{
				throw null;
			}
		}

		public DataEventDeckChanged(string changedDeck)
		{
			throw null;
		}
	}
	public sealed class DataEventDeckCreated : IDataEventDeckCreated, IDataEventBase, IEventBase
	{
		public string DeckId
		{
			get
			{
				throw null;
			}
		}

		public bool IsGodsDeck
		{
			get
			{
				throw null;
			}
		}

		public DataEventDeckCreated(bool isGodsDeck, string deckId)
		{
			throw null;
		}
	}
	public sealed class DataEventDeckEquipUnEquipCard : IDataEventDeckEquipUnEquipCard, IDataEventBase, IEventBase
	{
		public IReadOnlyList<IDataModelCard> Cards
		{
			get
			{
				throw null;
			}
		}

		public DataEventDeckEquipUnEquipCard()
		{
			throw null;
		}
	}
	public class DataEventDungeonUnlocked : IDataEventDungeonUnlocked, IDataEventBase, IEventBase
	{
		public DataEventDungeonUnlocked()
		{
			throw null;
		}
	}
	public class DataEventFuseRefresh : IDataEventFuseRefresh, IDataEventBase, IEventBase
	{
		public DataEventFuseRefresh()
		{
			throw null;
		}
	}
	public sealed class DataEventGainStars : IDataEventGainStars, IDataEventBase, IEventBase
	{
		public DataEventGainStars()
		{
			throw null;
		}
	}
	public class DataEventGemMineUpgraded : IDataEventGemMineUpgraded, IDataEventBase, IEventBase
	{
		public int Level
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataEventGemMineUpgraded()
		{
			throw null;
		}
	}
	public class DataEventGodsCardChanged : IDataEventGodsCardChanged, IDataEventBase, IEventBase
	{
		public IDataModelCard Card
		{
			get
			{
				throw null;
			}
		}

		public DataEventGodsCardChanged(IDataModelCard card)
		{
			throw null;
		}
	}
	public sealed class DataEventGodsCardCollected : IDataEventGodsCardCollected, IDataEventBase, IEventBase, IHasSourceData
	{
		public string CardName
		{
			get
			{
				throw null;
			}
		}

		public SourceData Source
		{
			get
			{
				throw null;
			}
		}

		public DataEventGodsCardCollected(string cardName, SourceData source)
		{
			throw null;
		}
	}
	public class DataEventGodsCardsChanged : IDataEventGodsCardsChanged, IDataEventBase, IEventBase
	{
		public DataEventGodsCardsChanged()
		{
			throw null;
		}
	}
	public sealed class DataEventGodsCardUpgraded : IDataEventGodsCardUpgraded, IDataEventBase, IEventBase
	{
		public string CardId
		{
			get
			{
				throw null;
			}
		}

		public GodsCardUpdateType GodsCardUpdateType
		{
			get
			{
				throw null;
			}
		}

		public DataEventGodsCardUpgraded(GodsCardUpdateType godsCardUpdateType, string cardId)
		{
			throw null;
		}
	}
	public class DataEventGodsGlobalStrengthMultiplChanged : IDataEventGodsGlobalStrengthMultiplChanged, IDataEventBase, IEventBase
	{
		public DataEventGodsGlobalStrengthMultiplChanged()
		{
			throw null;
		}
	}
	public class DataEventGodsShardsChanged : IDataEventGodsShardsChanged, IDataEventBase, IEventBase
	{
		public DataEventGodsShardsChanged()
		{
			throw null;
		}
	}
	public sealed class DataEventGuildBossChestClaimed : IDataEventGuildBossChestClaimed, IDataEventBase, IEventBase
	{
		public ConfigEnums.GuildBossDifficulty BossDifficulty
		{
			get
			{
				throw null;
			}
		}

		public string BossName
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelItem> Rewards
		{
			get
			{
				throw null;
			}
		}

		public string ChestId
		{
			get
			{
				throw null;
			}
		}

		public bool IsExtraChest
		{
			get
			{
				throw null;
			}
		}

		public DataEventGuildBossChestClaimed(ConfigEnums.GuildBossDifficulty bossDifficulty, string bossName, IReadOnlyList<IDataModelItem> rewards, string chestId, bool isExtraChest)
		{
			throw null;
		}
	}
	public sealed class DataEventGuildBossChestUnlocked : IDataEventGuildBossChestUnlocked, IDataEventBase, IEventBase
	{
		public IConfigGuildBossDifficulty BossDifficultyConfig
		{
			get
			{
				throw null;
			}
		}

		public string ChestId
		{
			get
			{
				throw null;
			}
		}

		public long Damage
		{
			get
			{
				throw null;
			}
		}

		public DataEventGuildBossChestUnlocked(IConfigGuildBossDifficulty bossDifficultyConfig, string chestId, long damage)
		{
			throw null;
		}
	}
	public sealed class DataEventGuildBossDifficultyUnlocked : IDataEventGuildBossDifficultyUnlocked, IDataEventBase, IEventBase
	{
		public ConfigEnums.GuildBossType BossType
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.GuildBossDifficulty BossDifficulty
		{
			get
			{
				throw null;
			}
		}

		public DataEventGuildBossDifficultyUnlocked(ConfigEnums.GuildBossType bossType, ConfigEnums.GuildBossDifficulty bossDifficulty)
		{
			throw null;
		}
	}
	public sealed class DataEventGuildFragmentsHelpChanged : IDataEventGuildFragmentsHelpChanged, IDataEventBase, IEventBase
	{
		public bool IsTimeOutReset
		{
			get
			{
				throw null;
			}
		}

		public bool IsResetCooldown
		{
			get
			{
				throw null;
			}
		}

		public DataEventGuildFragmentsHelpChanged()
		{
			throw null;
		}

		public DataEventGuildFragmentsHelpChanged(bool isResetCooldown, bool isTimeOutReset)
		{
			throw null;
		}
	}
	public sealed class DataEventGuildFragmentsHelpReceived : IDataEventGuildFragmentsHelpReceived, IDataEventBase, IEventBase
	{
		public IReadOnlyList<UserFragmentsDonationInfo> DonationHistory
		{
			get
			{
				throw null;
			}
		}

		public string CardId
		{
			get
			{
				throw null;
			}
		}

		public bool IsRealTimeDonation
		{
			get
			{
				throw null;
			}
		}

		public DataEventGuildFragmentsHelpReceived(bool isRealTimeDonation, List<UserFragmentsDonationInfo> donationHistory, string cardId)
		{
			throw null;
		}
	}
	public class DataEventGuildFragmentsSendEnd : IDataEventGuildFragmentsSendEnd, IDataEventBase, IEventBase
	{
		public string HelpId
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelItem> Loot
		{
			get
			{
				throw null;
			}
		}

		public DataEventGuildFragmentsSendEnd(string helpId, IReadOnlyList<IDataModelItem> loot)
		{
			throw null;
		}
	}
	public sealed class DataEventGuildLegendarySundayChanged : IDataEventGuildLegendarySundayChanged, IDataEventBase, IEventBase
	{
		public DataEventGuildLegendarySundayChanged()
		{
			throw null;
		}
	}
	public sealed class DataEventGuildQuestRewardCollected : IDataEventGuildQuestRewardCollected, IDataEventBase, IEventBase
	{
		public string QuestId
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelItem> Rewards
		{
			get
			{
				throw null;
			}
		}

		public DataEventGuildQuestRewardCollected(string questId, IReadOnlyList<IDataModelItem> rewards)
		{
			throw null;
		}
	}
	public sealed class DataEventGuildShopChanged : IDataEventGuildShopChanged, IDataEventBase, IEventBase
	{
		public GuildShopChangedType GuildShopChangedType
		{
			get
			{
				throw null;
			}
		}

		public DataEventGuildShopChanged(GuildShopChangedType guildShopChangedType)
		{
			throw null;
		}
	}
	public sealed class DataEventGuildShopItemPurchased : IDataEventGuildShopItemPurchased, IDataEventBase, IEventBase
	{
		public string SlotId
		{
			get
			{
				throw null;
			}
		}

		public int BuyCount
		{
			get
			{
				throw null;
			}
		}

		public DataEventGuildShopItemPurchased(string slotId, int buyCount)
		{
			throw null;
		}
	}
	public class DataEventGuildWarDailyRewardsClaimed : IDataEventGuildWarDailyRewardsClaimed, IDataEventBase, IEventBase
	{
		public DataEventGuildWarDailyRewardsClaimed()
		{
			throw null;
		}
	}
	public sealed class DataEventGuildWarRewardClaimed : IDataEventGuildWarRewardClaimed, IDataEventBase, IEventBase
	{
		public int Amount
		{
			get
			{
				throw null;
			}
		}

		public string Source
		{
			get
			{
				throw null;
			}
		}

		public bool IsOffenseMvp
		{
			get
			{
				throw null;
			}
		}

		public bool IsDefenseMvp
		{
			get
			{
				throw null;
			}
		}

		public DataEventGuildWarRewardClaimed(int ammount, string source, bool isOffenseMvp, bool isDefenseMvp)
		{
			throw null;
		}
	}
	public sealed class DataEventLetterChanged : IDataEventLetterChanged, IDataEventBase, IEventBase
	{
		public IDataModelLetter Letter
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataEventLetterChanged()
		{
			throw null;
		}
	}
	public sealed class DataEventLettersChanged : IDataEventLettersChanged, IDataEventBase, IEventBase
	{
		public DataEventLettersChanged()
		{
			throw null;
		}
	}
	public class DataEventLiveOpsChanged : IDataEventLiveOpsChanged, IDataEventBase, IEventBase
	{
		public string EventId
		{
			get
			{
				throw null;
			}
		}

		public DataEventLiveOpsChanged(string eventId)
		{
			throw null;
		}
	}
	public class DataEventLiveOpsEnded : IDataEventLiveOpsEnded, IDataEventBase, IEventBase
	{
		public string EventId
		{
			get
			{
				throw null;
			}
		}

		public DataEventLiveOpsEnded(string eventId)
		{
			throw null;
		}
	}
	public class DataEventLiveOpsLootClaim : IDataEventLiveOpsLootClaim, IDataEventBase, IEventBase
	{
		public IReadOnlyList<IDataModelItem> Loot
		{
			get
			{
				throw null;
			}
		}

		public string EventId
		{
			get
			{
				throw null;
			}
		}

		public DataEventLiveOpsLootClaim(IReadOnlyList<IDataModelItem> loot, string eventId)
		{
			throw null;
		}
	}
	public class DataEventLiveOpsMissionClaim : IDataEventLiveOpsMissionClaim, IDataEventBase, IEventBase
	{
		public List<string> MissionIds
		{
			get
			{
				throw null;
			}
		}

		public DataEventLiveOpsMissionClaim(List<string> ids)
		{
			throw null;
		}
	}
	public class DataEventLiveOpsRefresh : IDataEventLiveOpsRefresh, IDataEventBase, IEventBase
	{
		public DataEventLiveOpsRefresh()
		{
			throw null;
		}
	}
	public class DataEventLiveOpsScoreChanged : IDataEventLiveOpsScoreChanged, IDataEventBase, IEventBase
	{
		public string EventId
		{
			get
			{
				throw null;
			}
		}

		public DataEventLiveOpsScoreChanged(string eventId)
		{
			throw null;
		}
	}
	public class DataEventLootOverflow : IDataEventLootOverflow, IDataEventBase, IEventBase
	{
		public bool IsCards
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsEquipments
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataEventLootOverflow()
		{
			throw null;
		}
	}
	public sealed class DataEventLootOverflowToMail : IDataEventLootOverflowToMail, IDataEventBase, IEventBase
	{
		public bool IsWaitReact
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsCards
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsEquipments
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataEventLootOverflowToMail()
		{
			throw null;
		}
	}
	public class DataEventLuckyBoardTriggered : IDataEventLuckyBoardTriggered, IDataEventBase, IEventBase
	{
		public string PackId
		{
			get
			{
				throw null;
			}
		}

		public DataEventLuckyBoardTriggered(string packId)
		{
			throw null;
		}
	}
	public class DataEventMakeFoilCard : IDataEventMakeFoilCard, IDataEventBase, IEventBase
	{
		public IDataModelCard CardModel
		{
			get
			{
				throw null;
			}
		}

		public bool IsMigration
		{
			get
			{
				throw null;
			}
		}

		public string Source
		{
			get
			{
				throw null;
			}
		}

		public int FoilCardsCount
		{
			get
			{
				throw null;
			}
		}

		public DataEventMakeFoilCard(IDataModelCard cardModel, string source, int foilCardsCount)
		{
			throw null;
		}

		public DataEventMakeFoilCard(IDataModelCard cardModel, bool isMigration, int foilCardsCount)
		{
			throw null;
		}
	}
	public class DataEventMarketItemPurchased : IDataEventMarketItemPurchased, IDataEventBase, IEventBase
	{
		public ConfigEnums.ResourceType SpendResource
		{
			get
			{
				throw null;
			}
		}

		public int SpendAmount
		{
			get
			{
				throw null;
			}
		}

		public IDataModelItem BuyItem
		{
			get
			{
				throw null;
			}
		}

		public DataEventMarketItemPurchased(ConfigEnums.ResourceType spendResource, int spendAmount, IDataModelItem buyItem)
		{
			throw null;
		}
	}
	public class DataEventMissionComplete : IDataEventMissionComplete, IDataEventBase, IEventBase
	{
		public IDataModelMission Mission
		{
			get
			{
				throw null;
			}
		}

		public DataEventMissionComplete(IDataModelMission mission)
		{
			throw null;
		}
	}
	public sealed class DataEventMissionsChanged : IDataEventMissionsChanged, IDataEventBase, IEventBase
	{
		public DataEventMissionsChanged()
		{
			throw null;
		}
	}
	public class DataEventMoneyBoxChanged : IDataEventMoneyBoxChanged, IDataEventBase, IEventBase
	{
		public int Increment
		{
			get
			{
				throw null;
			}
		}

		public bool IsMoneyBoxOfferReady
		{
			get
			{
				throw null;
			}
		}

		public DataEventMoneyBoxChanged(int increment, bool isMoneyBoxOfferReady)
		{
			throw null;
		}
	}
	public class DataEventNotificationsReceiveBattlePassExp : IDataEventNotificationsReceiveBattlePassExp, IDataEventBase, IEventBase
	{
		public string EventId
		{
			get
			{
				throw null;
			}
		}

		public int EventScore
		{
			get
			{
				throw null;
			}
		}

		public SourceData Source
		{
			get
			{
				throw null;
			}
		}

		public DataEventNotificationsReceiveBattlePassExp(string eventId, int eventScore, SourceData source)
		{
			throw null;
		}
	}
	public class DataEventNotificationsReceiveEventCurrency : IDataEventNotificationsReceiveEventCurrency, IDataEventBase, IEventBase
	{
		public string EventId
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelItem> Items
		{
			get
			{
				throw null;
			}
		}

		public DataEventNotificationsReceiveEventCurrency(string eventId, IReadOnlyList<IDataModelItem> items)
		{
			throw null;
		}
	}
	public class DataEventNotificationsReceiveEventScore : IDataEventNotificationsReceiveEventScore, IDataEventBase, IEventBase
	{
		public string EventId
		{
			get
			{
				throw null;
			}
		}

		public int EventScore
		{
			get
			{
				throw null;
			}
		}

		public SourceData Source
		{
			get
			{
				throw null;
			}
		}

		public DataEventNotificationsReceiveEventScore(string eventId, int eventScore, SourceData source)
		{
			throw null;
		}
	}
	public class DataEventNotificationsReceiveSoftCurrency : IDataEventNotificationsReceiveSoftCurrency, IDataEventBase, IEventBase
	{
		public string EventId
		{
			get
			{
				throw null;
			}
		}

		public int EventScore
		{
			get
			{
				throw null;
			}
		}

		public DataEventNotificationsReceiveSoftCurrency(string eventId, int eventScore)
		{
			throw null;
		}
	}
	public class DataEventOnLogin : IDataEventOnLogin, IDataEventBase, IEventBase
	{
		public ConfigEnums.LoginSourceType SourceType
		{
			get
			{
				throw null;
			}
		}

		public IAuthProvider Provider
		{
			get
			{
				throw null;
			}
		}

		public bool FirstTime
		{
			get
			{
				throw null;
			}
		}

		public DataEventOnLogin(ConfigEnums.LoginSourceType sourceType, IAuthProvider provider, bool firstTime)
		{
			throw null;
		}
	}
	public sealed class DataEventRewardedVideoSkipped : IDataEventRewardedVideoSkipped, IDataEventBase, IEventBase
	{
		public SourceData Source
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataEventRewardedVideoSkipped(SourceData source)
		{
			throw null;
		}
	}
	public class DataEventSparringPitUpgraded : IDataEventSparringPitUpgraded, IDataEventBase, IEventBase
	{
		public DataEventSparringPitUpgraded()
		{
			throw null;
		}
	}
	public class DataEventSummonLiveOpsChanged : IDataEventSummonLiveOpsChanged, IDataEventBase, IEventBase
	{
		public List<ISummonLiveOpsAnalytics> Analytics
		{
			get
			{
				throw null;
			}
		}

		public DataEventSummonLiveOpsChanged(List<ISummonLiveOpsAnalytics> analytics)
		{
			throw null;
		}
	}
	public class SummonLiveOpsAnalytics : ISummonLiveOpsAnalytics
	{
		public string Id
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int Value
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsClaim
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public SummonLiveOpsAnalytics()
		{
			throw null;
		}
	}
	public sealed class DataEventTimeReduced : IDataEventTimeReduced, IDataEventBase, IEventBase
	{
		public int ReduceTime
		{
			get
			{
				throw null;
			}
		}

		public int LeftTimeAfterReduce
		{
			get
			{
				throw null;
			}
		}

		public string Placement
		{
			get
			{
				throw null;
			}
		}

		public SourceData Source
		{
			get
			{
				throw null;
			}
		}

		public DataEventTimeReduced(int reduceTime, int leftTimeAdterReduce, string placement, SourceData source)
		{
			throw null;
		}
	}
	public sealed class DataEventTownHallCardClassUpgraded : IDataEventTownHallCardClassUpgraded, IDataEventBase, IEventBase
	{
		public ConfigEnums.CardClassType ClassType
		{
			get
			{
				throw null;
			}
		}

		public int ClassLevel
		{
			get
			{
				throw null;
			}
		}

		public DataEventTownHallCardClassUpgraded(ConfigEnums.CardClassType classType, int classLevel)
		{
			throw null;
		}
	}
	public class DataEventUpdateAlerts : IDataEventUpdateAlerts, IDataEventBase, IEventBase
	{
		public DataEventUpdateAlerts()
		{
			throw null;
		}
	}
	public sealed class DataFuseEvent : IDataFuseEvent, IDataEventBase, IEventBase
	{
		public IReadOnlyList<IDeckCard> FusedCards
		{
			get
			{
				throw null;
			}
		}

		public string FuseId
		{
			get
			{
				throw null;
			}
		}

		public DataFuseEvent(List<IDeckCard> fusedCards, string fuseId)
		{
			throw null;
		}
	}
	public sealed class FuseSelectCardChanged : IFuseSelectCardChanged, IDataEventBase, IEventBase
	{
		public string FuseId
		{
			get
			{
				throw null;
			}
		}

		public int SlotIndex
		{
			get
			{
				throw null;
			}
		}

		public string FullCardId
		{
			get
			{
				throw null;
			}
		}

		public FuseSelectCardChanged(string fuseId, int slotIndex, string fullCardId)
		{
			throw null;
		}
	}
	[Serializable]
	public class DataPurchase : IDataPurchase, IShopItemConfig
	{
		public long time;

		public string shopItemId;

		public string productId;

		public string offerId;

		public List<DataModelItem> loot;

		public bool isConsumed;

		public string placementId;

		public long Time
		{
			get
			{
				throw null;
			}
		}

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public string ProductId
		{
			get
			{
				throw null;
			}
		}

		public string OfferId
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelItem> Loot
		{
			get
			{
				throw null;
			}
		}

		public bool IsConsumed
		{
			get
			{
				throw null;
			}
		}

		public string PlacementId
		{
			get
			{
				throw null;
			}
		}

		public DataPurchase()
		{
			throw null;
		}
	}
	public struct FileInfo
	{
		public string Group;

		public string Path;

		public Version Version;

		public long Session;

		public override string ToString()
		{
			throw null;
		}
	}
	public class DataConverterCard : JsonConverter<DataModelCard>
	{
		public override bool CanRead
		{
			get
			{
				throw null;
			}
		}

		public override bool CanWrite
		{
			get
			{
				throw null;
			}
		}

		public override void WriteJson(JsonWriter writer, DataModelCard value, JsonSerializer serializer)
		{
			throw null;
		}

		public override DataModelCard ReadJson(JsonReader reader, Type objectType, DataModelCard existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			throw null;
		}

		public DataConverterCard()
		{
			throw null;
		}
	}
	public class DataConverterGameItem : JsonConverter<DataModelItem>
	{
		public override bool CanRead
		{
			get
			{
				throw null;
			}
		}

		public override bool CanWrite
		{
			get
			{
				throw null;
			}
		}

		public override void WriteJson(JsonWriter writer, DataModelItem value, JsonSerializer serializer)
		{
			throw null;
		}

		public override DataModelItem ReadJson(JsonReader reader, Type objectType, DataModelItem existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			throw null;
		}

		public DataConverterGameItem()
		{
			throw null;
		}
	}
	public class DataConverterIGameItem : JsonConverter<IDataModelItem>
	{
		public override void WriteJson(JsonWriter writer, IDataModelItem value, JsonSerializer serializer)
		{
			throw null;
		}

		public override IDataModelItem ReadJson(JsonReader reader, Type objectType, IDataModelItem existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			throw null;
		}

		public DataConverterIGameItem()
		{
			throw null;
		}
	}
	public class DataConverterInterface<TInterface, TImplementation> : JsonConverter where TInterface : class where TImplementation : class, TInterface
	{
		public override bool CanConvert(Type objectType)
		{
			throw null;
		}

		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			throw null;
		}

		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			throw null;
		}

		public DataConverterInterface()
		{
			throw null;
		}
	}
	public sealed class DataConverterMission : JsonConverter<DataModelMission>
	{
		public override bool CanRead
		{
			get
			{
				throw null;
			}
		}

		public override bool CanWrite
		{
			get
			{
				throw null;
			}
		}

		public override void WriteJson(JsonWriter writer, DataModelMission value, JsonSerializer serializer)
		{
			throw null;
		}

		public override DataModelMission ReadJson(JsonReader reader, Type objectType, DataModelMission existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			throw null;
		}

		public DataConverterMission()
		{
			throw null;
		}
	}
	public class DataConverterPackageGenerateLoot : JsonConverter<PackageGenerateLoot>
	{
		public override bool CanRead
		{
			get
			{
				throw null;
			}
		}

		public override bool CanWrite
		{
			get
			{
				throw null;
			}
		}

		public override void WriteJson(JsonWriter writer, PackageGenerateLoot value, JsonSerializer serializer)
		{
			throw null;
		}

		public override PackageGenerateLoot ReadJson(JsonReader reader, Type objectType, PackageGenerateLoot existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			throw null;
		}

		public DataConverterPackageGenerateLoot()
		{
			throw null;
		}
	}
	public class DataConverterRewardsDaily : JsonConverter<DataModelRewardsDaily>
	{
		public override bool CanRead
		{
			get
			{
				throw null;
			}
		}

		public override bool CanWrite
		{
			get
			{
				throw null;
			}
		}

		public override void WriteJson(JsonWriter writer, DataModelRewardsDaily value, JsonSerializer serializer)
		{
			throw null;
		}

		public override DataModelRewardsDaily ReadJson(JsonReader reader, Type objectType, DataModelRewardsDaily existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			throw null;
		}

		public DataConverterRewardsDaily()
		{
			throw null;
		}
	}
	public sealed class DataConverterEquipment : JsonConverter<DataModelEquipment>
	{
		public override bool CanRead
		{
			get
			{
				throw null;
			}
		}

		public override bool CanWrite
		{
			get
			{
				throw null;
			}
		}

		public override void WriteJson(JsonWriter writer, DataModelEquipment value, JsonSerializer serializer)
		{
			throw null;
		}

		public override DataModelEquipment ReadJson(JsonReader reader, Type objectType, DataModelEquipment existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			throw null;
		}

		public DataConverterEquipment()
		{
			throw null;
		}
	}
	public sealed class DataConverterOfferActive : JsonConverter<DataModelOfferActive>
	{
		public override bool CanRead
		{
			get
			{
				throw null;
			}
		}

		public override bool CanWrite
		{
			get
			{
				throw null;
			}
		}

		public override void WriteJson(JsonWriter writer, DataModelOfferActive value, JsonSerializer serializer)
		{
			throw null;
		}

		public override DataModelOfferActive ReadJson(JsonReader reader, Type objectType, DataModelOfferActive existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			throw null;
		}

		public DataConverterOfferActive()
		{
			throw null;
		}
	}
	public sealed class DataConverterOfferInactive : JsonConverter<DataModelOfferInactive>
	{
		public override void WriteJson(JsonWriter writer, DataModelOfferInactive value, JsonSerializer serializer)
		{
			throw null;
		}

		public override DataModelOfferInactive ReadJson(JsonReader reader, Type objectType, DataModelOfferInactive existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			throw null;
		}

		public DataConverterOfferInactive()
		{
			throw null;
		}
	}
	public sealed class DataConverterOffersCooldown : JsonConverter<DataModelOffersCooldown>
	{
		public override void WriteJson(JsonWriter writer, DataModelOffersCooldown value, JsonSerializer serializer)
		{
			throw null;
		}

		public override DataModelOffersCooldown ReadJson(JsonReader reader, Type objectType, DataModelOffersCooldown existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			throw null;
		}

		public DataConverterOffersCooldown()
		{
			throw null;
		}
	}
	public sealed class DataConverterOffersStatistics : JsonConverter<DataModelOffersStatistics>
	{
		public override bool CanRead
		{
			get
			{
				throw null;
			}
		}

		public override bool CanWrite
		{
			get
			{
				throw null;
			}
		}

		public override void WriteJson(JsonWriter writer, DataModelOffersStatistics value, JsonSerializer serializer)
		{
			throw null;
		}

		public override DataModelOffersStatistics ReadJson(JsonReader reader, Type objectType, DataModelOffersStatistics existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			throw null;
		}

		public DataConverterOffersStatistics()
		{
			throw null;
		}
	}
	public sealed class DataConverterOffersStats : JsonConverter<DataModelOffersStats>
	{
		public override void WriteJson(JsonWriter writer, DataModelOffersStats value, JsonSerializer serializer)
		{
			throw null;
		}

		public override DataModelOffersStats ReadJson(JsonReader reader, Type objectType, DataModelOffersStats existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			throw null;
		}

		public DataConverterOffersStats()
		{
			throw null;
		}
	}
	public sealed class DataConverterOfferStateWeight : JsonConverter<DataOffersStateWeight>
	{
		public override bool CanRead
		{
			get
			{
				throw null;
			}
		}

		public override bool CanWrite
		{
			get
			{
				throw null;
			}
		}

		public override void WriteJson(JsonWriter writer, DataOffersStateWeight value, JsonSerializer serializer)
		{
			throw null;
		}

		public override DataOffersStateWeight ReadJson(JsonReader reader, Type objectType, DataOffersStateWeight existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			throw null;
		}

		public DataConverterOfferStateWeight()
		{
			throw null;
		}
	}
	public sealed class DataConverterOfferTrigger : JsonConverter<DataModelOfferTrigger>
	{
		public override void WriteJson(JsonWriter writer, DataModelOfferTrigger value, JsonSerializer serializer)
		{
			throw null;
		}

		public override DataModelOfferTrigger ReadJson(JsonReader reader, Type objectType, DataModelOfferTrigger existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			throw null;
		}

		public DataConverterOfferTrigger()
		{
			throw null;
		}
	}
	internal static class StaticCast
	{
		private static bool _isInit;

		public static void Init()
		{
			throw null;
		}
	}
	public static class StaticCast<T1, T2>
	{
		internal static Func<T1, T2> cast;

		public static Func<T1, T2> Cast
		{
			get
			{
				throw null;
			}
		}

		private static T2 UniversalCast(T1 value)
		{
			throw null;
		}
	}
	[Serializable]
	public class ArenaPlayerLocal : IDataModelArenaPlayer
	{
		protected IDataContext _context;

		protected IDataPlayer _player;

		protected IConfig _config;

		private DataFeatureDecks _dataFeatureDecks;

		private DataFeatureTownHall _dataFeatureTownHall;

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public bool Bot
		{
			get
			{
				throw null;
			}
		}

		public DataTypes.PlayerDifficulty Difficulty
		{
			get
			{
				throw null;
			}
		}

		public int Rank
		{
			get
			{
				throw null;
			}
		}

		public string Name
		{
			get
			{
				throw null;
			}
		}

		public int Position
		{
			get
			{
				throw null;
			}
		}

		public string Avatar
		{
			get
			{
				throw null;
			}
		}

		public int Cups
		{
			get
			{
				throw null;
			}
		}

		public DataTypes.Leagues League
		{
			get
			{
				throw null;
			}
		}

		public long LastSyncTime
		{
			get
			{
				throw null;
			}
		}

		public long TimeServer
		{
			get
			{
				throw null;
			}
		}

		public bool IsSubscription
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<ConfigEnums.FractionType, int> Faction
		{
			get
			{
				throw null;
			}
		}

		private IReadOnlyList<IDataModelCardClass> cardClasses
		{
			get
			{
				throw null;
			}
		}

		private IReadOnlyList<IDataModelTrait> traits
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> CardsDefendData
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> CardsAttackData
		{
			get
			{
				throw null;
			}
		}

		public int DeckPowerDefend
		{
			get
			{
				throw null;
			}
		}

		public int HistoricalDeckPower
		{
			get
			{
				throw null;
			}
		}

		public bool IsDefendTime
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> Cards0
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> Cards1
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> Cards2
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> CardsGods0
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> CardsGods1
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> CardsGods2
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<ConfigEnums.CardClassType, int> CardClasses
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<string, int> Traits
		{
			get
			{
				throw null;
			}
		}

		public virtual IReadOnlyDictionary<string, List<NetworkPlayerDeckCardSkin>> CardSkins
		{
			get
			{
				throw null;
			}
		}

		public ArenaPlayerLocal(IDataContext context)
		{
			throw null;
		}

		public void LoadCardsDefend(NetworkPlayerDeck deck)
		{
			throw null;
		}

		public void LoadDecks(IReadOnlyList<string> deckIds, IReadOnlyList<NetworkPlayerDeck> decks)
		{
			throw null;
		}

		public float GetAltarsMultiplier(DataTypes.CardPropertyMultiplierType multiplierType)
		{
			throw null;
		}

		public virtual int GetTraitLevel(IConfigCard card, string cardId)
		{
			throw null;
		}

		public bool Equals(IDataModelArenaPlayer other)
		{
			throw null;
		}

		private int <get_Faction>b__31_1(ConfigEnums.FractionType value)
		{
			throw null;
		}
	}
	internal class ArenaPlayerLocalFake : ArenaPlayerLocal
	{
		private readonly int _fakeTraitLevel;

		private readonly Dictionary<string, List<NetworkPlayerDeckCardSkin>> _cardSkins;

		public override IReadOnlyDictionary<string, List<NetworkPlayerDeckCardSkin>> CardSkins
		{
			get
			{
				throw null;
			}
		}

		public ArenaPlayerLocalFake(IDataContext context, int fakeTraitLevel, IReadOnlyDictionary<string, List<NetworkPlayerDeckCardSkin>> cardSkins)
		{
			throw null;
		}

		public override int GetTraitLevel(IConfigCard card, string cardId)
		{
			throw null;
		}
	}
	public class DataFeatureArena : DataFeatureBase
	{
		public IDataModelArenaPlayer Player
		{
			get
			{
				throw null;
			}
		}

		public IDataModelArenaPlayer FakePlayer(int fakeTraitLevel, IReadOnlyDictionary<string, List<NetworkPlayerDeckCardSkin>> cardSkins = null)
		{
			throw null;
		}

		public DataFeatureArena()
		{
			throw null;
		}
	}
	public class DataFeatureBattlePass : DataFeatureBase
	{
		private DataFeatureLiveOps _dataFeatureLiveOps;

		private DataFeatureRank _dataFeatureRanks;

		private IDataAnalytics _analytics;

		public IReadOnlyDictionary<int, List<IDataModelMission>> MissionsByLevel;

		public IConfigLiveOpsEvent SeasonConfig
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDataModelLiveOps SeasonData
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IConfigLiveOpsEvent TournamentConfig
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDataModelLiveOps TournamentData
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsDefaultPass
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsPremiumPass
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int CurrentLevel
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int FirstBonusLevel
		{
			get
			{
				throw null;
			}
		}

		internal override void OnInitialize(IDataContext context)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelMission> GetUncollectedMissions(string battlePassId, IDataModelLiveOps eventData, bool isDefaultPurchased, bool isPremiumPurchased)
		{
			throw null;
		}

		public bool IsOfferAvailable(string offerId)
		{
			throw null;
		}

		public bool IsActive()
		{
			throw null;
		}

		public bool IsDisplayMode()
		{
			throw null;
		}

		public bool IsCompleted()
		{
			throw null;
		}

		public bool IsTournamentActive()
		{
			throw null;
		}

		public int GetPoints()
		{
			throw null;
		}

		public int GetMaxLevel()
		{
			throw null;
		}

		public int GetLevelPoints()
		{
			throw null;
		}

		public void InvokeExpReceivedEvent(int count, SourceData source, IGameRandom random, out DataBattlePassTournamentUpdateRequest battlePassTournamentUpdateRequest, out DataEventBattlePassXpReceived xpReceivedEvent)
		{
			throw null;
		}

		public int GetLevelRewardIndex(int index)
		{
			throw null;
		}

		public void UpdateTournamentData(int income, SourceData source, out DataBattlePassTournamentUpdateRequest battlePassTournamentUpdateRequest)
		{
			throw null;
		}

		public bool IsTournamentUnlocked()
		{
			throw null;
		}

		public void CreateMissionsDictionary(Dictionary<int, List<IDataModelMission>> missionsByLevel)
		{
			throw null;
		}

		public DataFeatureBattlePass()
		{
			throw null;
		}
	}
	internal class AbilityCard : ResourceItem, IAbilityCard, ICardBase, IResourceItem
	{
		public int Rarity
		{
			get
			{
				throw null;
			}
		}

		public string SpriteName
		{
			get
			{
				throw null;
			}
		}

		public AbilityCard(ConfigEnums.ResourceType resourceType, int rarity, int amount, bool isMergeResource)
		{
			throw null;
		}
	}
	public class CardLevelProgress : ICardLevelProgress
	{
		public int Level
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int Exp
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int PrevLevel
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int PrevExp
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int AddExp
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int Damage
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsKilled
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int PointsFromKill
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public CardLevelProgress()
		{
			throw null;
		}
	}
	internal class DataDeckCardLocal : IDataModelCard
	{
		public IConfigCard ConfigCard
		{
			get
			{
				throw null;
			}
		}

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public string ConfigId
		{
			get
			{
				throw null;
			}
		}

		public int Rank
		{
			get
			{
				throw null;
			}
		}

		public int Level
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int Exp
		{
			get
			{
				throw null;
			}
		}

		public int Ascension
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<int> AbilityLevels
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelEquipment> Equipments
		{
			get
			{
				throw null;
			}
		}

		public bool IsOld
		{
			get
			{
				throw null;
			}
		}

		public string FQTN
		{
			get
			{
				throw null;
			}
		}

		public int FoilLevel
		{
			get
			{
				throw null;
			}
		}

		public DataDeckCardLocal(IDataModelCard dataDeckCard)
		{
			throw null;
		}

		public DataDeckCardLocal(IDataContext context, string configId, int rank = 1, int level = 1, int exp = 0, int ascension = 0, IReadOnlyList<int> abilityLevels = null, IReadOnlyList<IDataModelEquipment> equipments = null, int foilLevel = 0, string cardId = "")
		{
			throw null;
		}
	}
	public class DataFeatureCardAbilityUpgrade : DataFeatureBase
	{
		public IAbilityCard GetAbilityCard(ConfigEnums.ResourceType resourceType, int rarity, int amount, bool isMergeResource)
		{
			throw null;
		}

		public int GetCardAbilityUpgradeCountAvailable(IDeckCard card)
		{
			throw null;
		}

		public int GetCardAbilityUpgradeCountAvailableForSlot(ConfigEnums.AbilitySlot slot, IDeckCard card)
		{
			throw null;
		}

		public int GetAbilityUpgradePrice(IDeckCard card, int sacrificeCount)
		{
			throw null;
		}

		public bool CheckAbilityUpgradePrice(IDeckCard card, int sacrificeCount)
		{
			throw null;
		}

		public List<int> GetAbilityUpgradableSlots(IDeckCard card)
		{
			throw null;
		}

		public ConfigEnums.ResourceType GetAbilityUpgradePriceResourceType()
		{
			throw null;
		}

		public DataFeatureCardAbilityUpgrade()
		{
			throw null;
		}
	}
	public class DataFeatureCardCollection : DataFeatureBase
	{
		private DataFeatureArena _dataFeatureArena;

		public int UnitsPoolCount
		{
			get
			{
				throw null;
			}
		}

		public int HeroesPoolCount
		{
			get
			{
				throw null;
			}
		}

		public int MaxUnitsPoolAmount
		{
			get
			{
				throw null;
			}
		}

		public int MaxHeroesPoolAmount
		{
			get
			{
				throw null;
			}
		}

		public bool IsUnitsMaxPool
		{
			get
			{
				throw null;
			}
		}

		public bool IsHeroesMaxPool
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDeckCard> Cards
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		internal override void OnInitialize(IDataContext context)
		{
			throw null;
		}

		public void SetCards(IReadOnlyList<IDeckCard> cards)
		{
			throw null;
		}

		public IDeckCard GetCard(string cardId)
		{
			throw null;
		}

		public List<IDeckCard> GetCards(IEnumerable<string> cardIds)
		{
			throw null;
		}

		public IExpCard GetResourceCard(ConfigEnums.ResourceType resourceType, int amount, bool isMergeResource = false)
		{
			throw null;
		}

		public IDeckCard CreateDeckCard(IStageCardsConfig inCard)
		{
			throw null;
		}

		public IDeckCard CreateDeckCardGuildBoss(IStageCardsConfig inCard, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Enemy)
		{
			throw null;
		}

		public IDeckCard CreateDeckCardGods(string name, bool isNotCollected, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally)
		{
			throw null;
		}

		public IDeckCard CreateMaxDeckCardGods(string name, bool isNotCollected)
		{
			throw null;
		}

		public IDeckCard CreateDeckCard(string name, int rank = 1, int level = 1, int exp = 0, int ascension = 0, IReadOnlyList<int> abilityLevels = null, IReadOnlyList<IDataModelEquipment> equipments = null, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally, bool inCage = false, int foilLevel = 0, bool isSupportFoil = true, IDataModelArenaPlayer arenaPlayer = null, string cardId = "", int traitLevel = 0, string skinId = null)
		{
			throw null;
		}

		public IDeckCard CreateDeckCardGods(IDeckCard inCard, bool isNotCollected)
		{
			throw null;
		}

		public IDeckCard GetDeckCard(IDataModelCard dataDeckCard, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally, IDataModelArenaPlayer arenaPlayer = null, bool inCage = false, IStageCardsConfig stageCardConfig = null, bool isSupportFoil = true, bool isDead = false, bool isNotCollected = false, int traitLevel = 0, string skinId = null)
		{
			throw null;
		}

		private DataDeckCardLocal GetDeckCardLocal(string configId, int rank = 1, int level = 1, int exp = 0, int ascension = 0, IReadOnlyList<int> abilityLevels = null, IReadOnlyList<IDataModelEquipment> equipments = null, int foilLevel = 0, string cardId = "")
		{
			throw null;
		}

		public IDeckCard CreateDeckCard(IDataModelCard dataDeckCard, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally, IDataModelArenaPlayer arenaPlayer = null, bool isDead = false)
		{
			throw null;
		}

		public IDeckCard CreateDeckCard(IDeckCard inCard)
		{
			throw null;
		}

		public IReadOnlyList<IDeckCard> CreateDeckCards(IReadOnlyList<IDataModelCard> dataDeckCards, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Enemy, IDataModelArenaPlayer arenaPlayer = null)
		{
			throw null;
		}

		public IReadOnlyList<IDeckCard> CreateDeckCardsGods(IReadOnlyList<IDataModelCard> dataDeckCards, bool isNotCollected, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Enemy, IDataModelArenaPlayer arenaPlayer = null)
		{
			throw null;
		}

		public IDeckCard CreateDeckCardGods(IDataModelCard dataDeckCard, bool isNotCollected, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally, IDataModelArenaPlayer arenaPlayer = null)
		{
			throw null;
		}

		public DataFeatureCardCollection()
		{
			throw null;
		}
	}
	public class DataFeatureCardConverter : DataFeatureBase
	{
		private DataFeatureCardCollection _dataFeatureCardCollection;

		internal override void OnInitialize(IDataContext context)
		{
			throw null;
		}

		public IExpCard GetConverterResourceCard(int amount)
		{
			throw null;
		}

		public DataFeatureCardConverter()
		{
			throw null;
		}
	}
	public class DataFeatureCardEvolve : DataFeatureBase
	{
		public bool IsCardReadyToEvolve(IDeckCard card)
		{
			throw null;
		}

		public IEvolveCard GetEvolveCard(ConfigEnums.ResourceType resourceType, int rarity, int amount)
		{
			throw null;
		}

		public ConfigEnums.ResourceType GetEvolvePriceResourceType()
		{
			throw null;
		}

		public int GetSacrificeCountForEvolve(IDeckCard card)
		{
			throw null;
		}

		public bool CheckEvolvePrice(IDeckCard card)
		{
			throw null;
		}

		public int GetEvolvePrice(IDeckCard card)
		{
			throw null;
		}

		public DataFeatureCardEvolve()
		{
			throw null;
		}
	}
	public class DataFeatureCardInfo : DataFeatureBase
	{
		public Dictionary<CardPropertyType, float> GetCardSkillEffects(IDeckCard card)
		{
			throw null;
		}

		public Dictionary<EquipmentAttributeType, float> GetCardEquipmentStats(IDeckCard card)
		{
			throw null;
		}

		public Dictionary<CardPropertyType, float> GetCardEquipmentStatsRaw(IDeckCard card)
		{
			throw null;
		}

		public void ApplyModifier(EquipmentAttributeType attributeType, float value, Dictionary<CardPropertyType, float> stats, IDeckCard card)
		{
			throw null;
		}

		public void ApplyModifier(ConfigEnums.AbilityStatsType attributeType, float value, Dictionary<CardPropertyType, float> stats)
		{
			throw null;
		}

		public DataFeatureCardInfo()
		{
			throw null;
		}
	}
	public class DataFeatureCardLevelCap : DataFeatureBase
	{
		public IConfigTownHallCardLevelCap CurrentCardLevelCapConfig
		{
			get
			{
				throw null;
			}
		}

		public int GetCurrentMaxCardLevel(IDeckCard deckCard)
		{
			throw null;
		}

		public int GetCurrentMaxCardLevel(int rank, ConfigEnums.RarityType rarityType)
		{
			throw null;
		}

		public DataFeatureCardLevelCap()
		{
			throw null;
		}
	}
	public class DataFeatureCardLevelUp : DataFeatureBase
	{
		private DataFeatureCardCollection _featureCardCollection;

		private DataFeatureCardLevelCap _featureCardLevelCap;

		internal override void OnInitialize(IDataContext context)
		{
			throw null;
		}

		public IExpCard GetExpCard(ConfigEnums.ResourceType resource, int amount)
		{
			throw null;
		}

		public int GetExpFromSacrificeCard(IDeckCard upgradeCard, ICardBase sacrificeCard)
		{
			throw null;
		}

		public int GetExpFromSacrificeResource(IDeckCard upgradeCard, ConfigEnums.ResourceType resource)
		{
			throw null;
		}

		public ConfigEnums.ResourceType GetLevelUpPriceResourceType()
		{
			throw null;
		}

		public int GetLevelUpPrice(IDeckCard card, IReadOnlyList<ICardBase> sacrificeCards)
		{
			throw null;
		}

		public Dictionary<string, ICardLevelProgress> GetCardExpForCampaignStage(int level, int difficulty, bool isWin, IReadOnlyList<string> cards, IGameTime gameTime, int countExpBunus = 1)
		{
			throw null;
		}

		public Dictionary<string, ICardLevelProgress> GetCardExpForDungeonStage(string eventId, int level, bool isWin, IReadOnlyList<string> cards, IGameTime gameTime, int countExpBunus = 1)
		{
			throw null;
		}

		public Dictionary<string, ICardLevelProgress> GetCardExpForAfterBattle(IDataCardUpgradeAfterBattleConfig upgradeAfterBattle, IGameTime gameTime, bool isWin, IReadOnlyList<string> cards)
		{
			throw null;
		}

		public ICardLevelProgress GetCardLevelProgress(int totalExp, IDeckCard card)
		{
			throw null;
		}

		public ICardLevelProgress GetCardLevelProgress(IDeckCard card, int craftedExp)
		{
			throw null;
		}

		public int GetCardTotalExp(IDeckCard card)
		{
			throw null;
		}

		private int ExpSum(IDeckCard card, int level)
		{
			throw null;
		}

		private bool IsXpBoost(IGameTime time)
		{
			throw null;
		}

		public DataFeatureCardLevelUp()
		{
			throw null;
		}
	}
	public class DataFeatureCardSkins : DataFeatureBase
	{
		private readonly Dictionary<string, IConfigCardSkin> _cardSkinsBySkinIdConfigsCache;

		private readonly Dictionary<(string, int), IConfigCardSkinStatLevel> _statLevelCache;

		private readonly Dictionary<(string, string, int), IConfigCardSkinUpgradeLevel> _upgradeLevelCache;

		private readonly Dictionary<(string, string), IConfigCardSkin> _skinConfigCache;

		private readonly Dictionary<(string, string), IConfigCardSkinStatLevel> _skinStatsMaxLevelCache;

		private readonly Dictionary<string, IReadOnlyList<IConfigCardSkin>> _cardSkinsByCardIdConfigsCache;

		public IConfigCardSkin GetCardSkinConfig(string skinId)
		{
			throw null;
		}

		public IReadOnlyList<IConfigCardSkin> GetCardSkinsConfigs(string cardId)
		{
			throw null;
		}

		public IConfigCardSkin GetCardSkinConfig(string cardId, string skinId)
		{
			throw null;
		}

		public int GetMaxSkinLevel(string cardId, string skinId)
		{
			throw null;
		}

		public IConfigCardSkin TryGetCardSkinConfig(string skinId)
		{
			throw null;
		}

		public IConfigCardSkinStatLevel GetSkinStatLevelConfig(string skinId, int skinLevel)
		{
			throw null;
		}

		public IReadOnlyDictionary<ConfigEnums.AbilityStatsType, float> GetAttachedSkinsStats(List<NetworkPlayerDeckCardSkin> cardSkins)
		{
			throw null;
		}

		private void UpdateCardSkinStat(Dictionary<ConfigEnums.AbilityStatsType, float> stats, ConfigEnums.AbilityStatsType statType, float value)
		{
			throw null;
		}

		public bool IsCardSupportSkins(IDeckCard card)
		{
			throw null;
		}

		public IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetSkinResetResources(string cardId, string skinId, int level)
		{
			throw null;
		}

		public IConfigCardSkinUpgradeLevel GetCardSkinUpgradeLevelConfig(string cardId, string skinId, int level)
		{
			throw null;
		}

		public bool IsCardSkinsLocked()
		{
			throw null;
		}

		public int GetAvatarSkinUnlockLevel()
		{
			throw null;
		}

		public DataFeatureCardSkins()
		{
			throw null;
		}
	}
	public class DataFeatureCardsStats : DataFeatureBase
	{
		private float ModifiedLevel(IDeckCard card, int level)
		{
			throw null;
		}

		private float MinLevelUpgrade(int configStrength)
		{
			throw null;
		}

		public BigNumber BaseStrength(int configStrength, IDeckCard card, int level)
		{
			throw null;
		}

		public BigNumber GetDeckPower(IEnumerable<IDeckCard> cards, bool includeTransformation = false)
		{
			throw null;
		}

		public BigNumber RecalculateDeckPower(ref List<IDeckCard> cards)
		{
			throw null;
		}

		public DataFeatureCardsStats()
		{
			throw null;
		}
	}
	public class DataFeatureCardTraits : DataFeatureBase
	{
		public bool IsSupportTraits(IConfigCard card)
		{
			throw null;
		}

		public DataFeatureCardTraits()
		{
			throw null;
		}
	}
	internal class DeckCard : IDeckCard, ICardBase
	{
		private static readonly Utf8PreparedFormat<ConfigEnums.CardTypes, string> FormatName;

		private static readonly Utf8PreparedFormat<ConfigEnums.CardTypes, string> FormatDescription;

		private static readonly Utf8PreparedFormat<ConfigEnums.CardTypes, string> FormatStory;

		private readonly IConfig _config;

		private readonly IDataModelCard _dataDeckCard;

		private readonly DataFeatureCardInfo _featureCardInfo;

		private readonly DataFeatureCardLevelCap _featureCardLevelCap;

		private readonly DataFeatureCardTraits _featureCardTraits;

		private readonly DataFeatureCardSkins _featureCardSkins;

		private readonly DataFeatureRank _dataFeatureRank;

		private readonly DataFeatureCardsStats _dataFeatureCardsStats;

		private readonly Dictionary<ConfigEnums.AbilitySlot, List<IConfigAbilityBase>> _abilitiesBySlots;

		private readonly int _traitLevel;

		private readonly string _skinId;

		public IDataModelCard DataDeckCard
		{
			get
			{
				throw null;
			}
		}

		public IConfigCard ConfigCard
		{
			get
			{
				throw null;
			}
		}

		public string Name
		{
			get
			{
				throw null;
			}
		}

		public string CardId
		{
			get
			{
				throw null;
			}
		}

		public int Level
		{
			get
			{
				throw null;
			}
		}

		public int Exp
		{
			get
			{
				throw null;
			}
		}

		public int Rank
		{
			get
			{
				throw null;
			}
		}

		public int Ascension
		{
			get
			{
				throw null;
			}
		}

		public bool IsOld
		{
			get
			{
				throw null;
			}
		}

		public bool IsFoil
		{
			get
			{
				throw null;
			}
		}

		public int FoilLevel
		{
			get
			{
				throw null;
			}
		}

		public bool IsTrait
		{
			get
			{
				throw null;
			}
		}

		public int TraitLevel
		{
			get
			{
				throw null;
			}
		}

		public bool IsMaxTraitLevel
		{
			get
			{
				throw null;
			}
		}

		public string FQTN
		{
			get
			{
				throw null;
			}
		}

		public bool IsLeader
		{
			get
			{
				throw null;
			}
		}

		public bool IsGuildBoss
		{
			get
			{
				throw null;
			}
		}

		public bool InCage
		{
			get
			{
				throw null;
			}
		}

		public bool IsSupportFoil
		{
			get
			{
				throw null;
			}
		}

		public bool IsDead
		{
			get
			{
				throw null;
			}
		}

		public bool IsNotCollected
		{
			get
			{
				throw null;
			}
		}

		public IStageCardsConfig StageCardConfig
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.BattleTeamType TeamType
		{
			get
			{
				throw null;
			}
		}

		public IDataModelArenaPlayer ArenaPlayer
		{
			get
			{
				throw null;
			}
		}

		public BigNumber Strength
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float CriticalChance
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float CriticalDamage
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float AntiCriticalChance
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float AntiCriticalDamage
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public BigNumber Power
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public BigNumber BaseStrength
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float BaseCriticalChance
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float BaseCriticalDamage
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float BaseAntiCriticalChance
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float BaseAntiCriticalDamage
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float TraitsAntiCriticalChance
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float TraitsAntiCriticalDamage
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public BigNumber TraitsStrength
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public BigNumber CardSkinsStrength
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float CardSkinsCriticalChance
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float CardSkinsCriticalDamage
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float CardSkinsAntiCriticalChance
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float CardSkinsAntiCriticalDamage
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float SkillsCriticalChance
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float SkillsCriticalDamage
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public BigNumber ArtifactsStrength
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float ArtifactsCriticalChance
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float ArtifactsCriticalDamage
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public double GlobalStrengthMultiply
		{
			get
			{
				throw null;
			}
		}

		public BigNumber TownHallStrength
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public BigNumber ArenaStrength
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public double NonEquipPower
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public ConfigEnums.RarityType RarityType
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.CardClassType ClassType
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.CardTypes CardType
		{
			get
			{
				throw null;
			}
		}

		public int RankBase
		{
			get
			{
				throw null;
			}
		}

		public string SpriteName
		{
			get
			{
				throw null;
			}
		}

		public bool IsAbilitiesWithoutAscensionCheck
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public ITribe Tribe
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string AttackTypeName
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AttackTypes AttackType
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AttackPattern AttackPattern
		{
			get
			{
				throw null;
			}
		}

		public int AttackTargetCount
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.FractionType FractionType
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigAbilityBase> Abilities
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IConfigAscension AscensionModifiers
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int MaxLevel
		{
			get
			{
				throw null;
			}
		}

		public bool IsMaxLevel
		{
			get
			{
				throw null;
			}
		}

		public bool IsMaxRank
		{
			get
			{
				throw null;
			}
		}

		public bool IsMaxAscension
		{
			get
			{
				throw null;
			}
		}

		public bool IsMaxFoil
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<string> Effects
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string EffectName
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float AbilityPowerPoints
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float ArtifactSetBonus
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsGods
		{
			get
			{
				throw null;
			}
		}

		public DeckCard(IDataContext context, IDataModelCard dataDeckCard, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally, IDataModelArenaPlayer arenaPlayer = null, bool inCage = false, IStageCardsConfig stageCardConfig = null, bool isSupportFoil = true, bool isDead = false, bool isNotCollected = false, int traitLevel = 0, string skinId = null)
		{
			throw null;
		}

		public IReadOnlyList<IConfigAbilityBase> GetAbilitiesBySlot(ConfigEnums.AbilitySlot slot)
		{
			throw null;
		}

		public IReadOnlyList<IAbilitiesObjects> GetAllAbilitiesBySlot(ConfigEnums.AbilitySlot abilitySlot)
		{
			throw null;
		}

		public int GetAbilityLevelBySlot(ConfigEnums.AbilitySlot slot)
		{
			throw null;
		}

		public void SetAbilitiesWithoutAscensionCheck()
		{
			throw null;
		}

		public string GetSelectedSkinId()
		{
			throw null;
		}

		public int GetAttachedCardSkinsCount()
		{
			throw null;
		}

		public IReadOnlyList<NetworkPlayerDeckCardSkin> GetAttachedCardSkins()
		{
			throw null;
		}

		private string GetModifiedSkinId(string selectedSkinId)
		{
			throw null;
		}

		private void CheckAbilities(ConfigEnums.AbilitySlot slot, List<IConfigAbilityBase> passedAbilities)
		{
			throw null;
		}

		public void UpdateStats()
		{
			throw null;
		}

		public bool HasTag(string tag)
		{
			throw null;
		}

		private IReadOnlyList<IConfigAbilityBase> GetAbilities()
		{
			throw null;
		}

		private IConfigAscension GetAscensionModifiers()
		{
			throw null;
		}

		private List<string> GetEffects()
		{
			throw null;
		}

		private string GetEffectName()
		{
			throw null;
		}

		private float GetAbilityPowerPoints()
		{
			throw null;
		}

		private float GetArtifactSetBonus()
		{
			throw null;
		}

		private double GetArenaStrength()
		{
			throw null;
		}

		private double GetTownHallStrength()
		{
			throw null;
		}

		private double GetTownHallFactionsStrength()
		{
			throw null;
		}

		private double GetTownHallCardClassesStrength()
		{
			throw null;
		}

		private IConfigTraitLevel GetTraitsBonusConfig()
		{
			throw null;
		}

		private void SetupCardSkinsStatsBonus()
		{
			throw null;
		}

		private void ResetCardSkinsStats()
		{
			throw null;
		}

		private void ApplyCardSkinsStats()
		{
			throw null;
		}

		static DeckCard()
		{
			throw null;
		}

		private bool <GetArenaStrength>b__261_0(IConfigArenaLeague l)
		{
			throw null;
		}
	}
	internal class EvolveCard : ResourceItem, IEvolveCard, ICardBase, IResourceItem
	{
		public string SpriteName
		{
			get
			{
				throw null;
			}
		}

		public int Rarity
		{
			get
			{
				throw null;
			}
		}

		public EvolveCard(ConfigEnums.ResourceType resourceType, int rarity, int amount, bool isMergeResource)
		{
			throw null;
		}
	}
	internal class ExpCard : ResourceItem, IExpCard, ICardBase, IResourceItem
	{
		public string SpriteName
		{
			get
			{
				throw null;
			}
		}

		public ExpCard(ConfigEnums.ResourceType resourceType, int amount, bool isMergeResource)
		{
			throw null;
		}
	}
	internal class ResourceItem : IResourceItem
	{
		private Action m_OnSelectedChanged;

		public ConfigEnums.ResourceType ResourceType
		{
			get
			{
				throw null;
			}
		}

		public string Name
		{
			get
			{
				throw null;
			}
		}

		public int Amount
		{
			get
			{
				throw null;
			}
		}

		public int Selected
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsMergeResource
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public event Action OnSelectedChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public ResourceItem(ConfigEnums.ResourceType resType, int amount)
		{
			throw null;
		}

		public ResourceItem(ConfigEnums.ResourceType resType, int amount, bool isMergeResource)
		{
			throw null;
		}

		public void AddSelected(int addSelected = 1)
		{
			throw null;
		}

		public void Unselect()
		{
			throw null;
		}
	}
	public class DataFeatureCodex : DataFeatureBase
	{
		public int GetFoundCardsCount(ConfigEnums.FractionType fraction = ConfigEnums.FractionType.None)
		{
			throw null;
		}

		public int GetNewCardsCount(ConfigEnums.FractionType fraction = ConfigEnums.FractionType.None)
		{
			throw null;
		}

		public bool IsCardFound(string cardId)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetCardReward(string cardId)
		{
			throw null;
		}

		public DataFeatureCodex()
		{
			throw null;
		}
	}
	public class DataFeatureRank : DataFeatureBase
	{
		public IReadOnlyList<IRankLock> GetLocks(bool isVisible, int rank, int stage)
		{
			throw null;
		}

		public bool IsLock(ConfigEnums.LockFeature feature, bool isVisible, out IRankLock lockConfig)
		{
			throw null;
		}

		public DataFeatureRank()
		{
			throw null;
		}
	}
	public class DataFeatureResources : DataFeatureBase
	{
		private DataFeatureGuilds _featureGuilds;

		internal override void OnInitialize(IDataContext context)
		{
			throw null;
		}

		public int GetResourceMaxValue(int rank, ConfigEnums.ResourceType resourceType)
		{
			throw null;
		}

		public int GetResourceRegenTime(ConfigEnums.ResourceType resourceType)
		{
			throw null;
		}

		public DataFeatureResources()
		{
			throw null;
		}
	}
	public abstract class DataFeatureBase : IDataFeature
	{
		protected IDataPlayer _player;

		protected IDataContext _context;

		internal virtual void OnInitialize(IDataContext context)
		{
			throw null;
		}

		protected DataFeatureBase()
		{
			throw null;
		}
	}
	public class DataFeatureDecks : DataFeatureBase
	{
		private DataFeatureCardCollection _featureCardCollection;

		public int UnitsPoolCount
		{
			get
			{
				throw null;
			}
		}

		public int HeroesPoolCount
		{
			get
			{
				throw null;
			}
		}

		internal override void OnInitialize(IDataContext context)
		{
			throw null;
		}

		public int GetFreeUnitsSlots()
		{
			throw null;
		}

		public int GetFreeHeroSlots()
		{
			throw null;
		}

		public BigNumber GetDeckPower(string deckId)
		{
			throw null;
		}

		public IReadOnlyList<IDeckCard> GetDeckCards(string deckId, IReadOnlyList<string> availableCardTags = null)
		{
			throw null;
		}

		public IDeckCard GetDeckLeaderCard(string deckId, IReadOnlyList<string> availableCardTags = null)
		{
			throw null;
		}

		public bool IsCardMatchingTag(IDeckCard card, IReadOnlyList<string> tags)
		{
			throw null;
		}

		private List<IDeckCard> GetCardsMatchingTag(IEnumerable<IDeckCard> cards, IReadOnlyList<string> tags)
		{
			throw null;
		}

		public DataFeatureDecks()
		{
			throw null;
		}
	}
	public class DataFeatureFuse : DataFeatureBase
	{
		public IReadOnlyList<IConfigFuseCard> GetAllMainFuses()
		{
			throw null;
		}

		public IReadOnlyList<IConfigFuseCard> GetSubFuses(string id)
		{
			throw null;
		}

		private IReadOnlyList<IConfigFuseCard> GetFusesWithLimit(IEnumerable<IConfigFuseCard> fuses)
		{
			throw null;
		}

		public bool IsLimitedTimeEvent(string mainFuseId)
		{
			throw null;
		}

		public bool IsLimitedTimeEvent(IConfigFuseCard fuseConfig)
		{
			throw null;
		}

		public DataFeatureFuse()
		{
			throw null;
		}
	}
	public class DataFeatureGods : DataFeatureBase
	{
		public IConfigCard GetCardConfigFromShardId(string shardId, bool isGod)
		{
			throw null;
		}

		public DataFeatureGods()
		{
			throw null;
		}
	}
	public class DataFeatureGuilds : DataFeatureBase
	{
		private NetworkGuildInfo _guildInfo;

		private new IDataContext _context;

		private IConfigGuildLevel ConfigGuildLevel
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildInfo GuildInfo
		{
			get
			{
				throw null;
			}
		}

		internal override void OnInitialize(IDataContext context)
		{
			throw null;
		}

		public void SetGuildInfo(NetworkGuildInfo guildInfo)
		{
			throw null;
		}

		public bool IsHaveGuild()
		{
			throw null;
		}

		public int? GetGuildLevel()
		{
			throw null;
		}

		public int? GetCurrentGuildExp()
		{
			throw null;
		}

		public DataFeatureGuilds()
		{
			throw null;
		}
	}
	public class DataFeatureGuildShop : DataFeatureBase
	{
		private Dictionary<string, IReadOnlyList<IDataModelItem>> _slotByLootCache;

		public IReadOnlyList<IDataModelItem> GetSlotLootById(string slotId, IGameRandom random = null)
		{
			throw null;
		}

		public void UpdateSlotLoot(string slotId, IGameRandom random = null)
		{
			throw null;
		}

		public DataFeatureGuildShop()
		{
			throw null;
		}
	}
	public class DataFeatureGuildWar : DataFeatureBase
	{
		public IGuildWarDayliReward GenerateDailyReward(string warId, string guildId, NetworkGuildWars guildWars, NetworkGuildWarMetadataLeaderboard currentLeague, NetworkGuildWarMetadataLeaderboard previousLeague)
		{
			throw null;
		}

		public IEnumerable<NetworkGuildWarChampion> GetActiveChampions(string warId, string guildId, NetworkGuildWars guildWars)
		{
			throw null;
		}

		private List<IDataModelItem> GenerateDailyMvpLoot(ConfigEnums.GuildWarLeague league, bool isAttack, int position)
		{
			throw null;
		}

		private List<IDataModelItem> GenerateDailyLoot(ConfigEnums.GuildWarLeague league, ConfigEnums.GuildWarReward rewardType)
		{
			throw null;
		}

		public Dictionary<string, (NetworkGuildWarChampion, int)> GetGuildWarTopDefenders(string warId, string guildId, NetworkGuildWars guildWars)
		{
			throw null;
		}

		public Dictionary<string, (NetworkGuildWarChampion, int)> GetGuildWarTopAttackers(string warId, string guildId, NetworkGuildWars guildWars)
		{
			throw null;
		}

		public (int, int) GetGuildWarScore(string warId, string guildId, NetworkGuildWars guildWars)
		{
			throw null;
		}

		public IEnumerable<NetworkGuildWarAction> GetGuildWarActions(string warId, NetworkGuildWars guildWars)
		{
			throw null;
		}

		public NetworkGuildWarChampion GetChampion(string warId, string userId, NetworkGuildWars guildWars)
		{
			throw null;
		}

		public DataFeatureGuildWar()
		{
			throw null;
		}
	}
	public class DataFeatureLiveOps : DataFeatureBase
	{
		private sealed class <GetActiveLiveOpsEvents>d__25 : IEnumerable<IConfigLiveOpsEvent>, IEnumerable, IEnumerator<IConfigLiveOpsEvent>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private IConfigLiveOpsEvent <>2__current;

			private int <>l__initialThreadId;

			public DataFeatureLiveOps <>4__this;

			private Func<IConfigLiveOpsEvent, bool> condition;

			public Func<IConfigLiveOpsEvent, bool> <>3__condition;

			private IEnumerator<string> <>7__wrap1;

			IConfigLiveOpsEvent IEnumerator<IConfigLiveOpsEvent>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetActiveLiveOpsEvents>d__25(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<IConfigLiveOpsEvent> IEnumerable<IConfigLiveOpsEvent>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		private sealed class <GetLiveOpsEventsByCondition>d__17 : IEnumerable<IConfigLiveOpsEvent>, IEnumerable, IEnumerator<IConfigLiveOpsEvent>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private IConfigLiveOpsEvent <>2__current;

			private int <>l__initialThreadId;

			public DataFeatureLiveOps <>4__this;

			private Func<IConfigLiveOpsEvent, bool> condition;

			public Func<IConfigLiveOpsEvent, bool> <>3__condition;

			private IEnumerator<string> <>7__wrap1;

			IConfigLiveOpsEvent IEnumerator<IConfigLiveOpsEvent>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetLiveOpsEventsByCondition>d__17(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<IConfigLiveOpsEvent> IEnumerable<IConfigLiveOpsEvent>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		private DataFeatureDecks _featureDecks;

		private DataFeatureArena _featureArena;

		private DataFeatureSeason _featureSeason;

		private DataFeaturePlayer _featurePlayer;

		private DataFeatureCardCollection _featureCardCollection;

		private DataFeatureRank _dataFeatureRank;

		private readonly Dictionary<string, List<IDataModelMission>> _missions;

		private IConfigLiveOps LiveOpsConfig
		{
			get
			{
				throw null;
			}
		}

		public bool IsLocked
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<string, List<IDataModelMission>> LiveOpsMissions
		{
			get
			{
				throw null;
			}
		}

		internal override void OnInitialize(IDataContext context)
		{
			throw null;
		}

		private void UpdateMissionData()
		{
			throw null;
		}

		public IReadOnlyList<IDataModelMission> GetLiveOpsMissionsByType(string id, DataTypes.MissionType missionType)
		{
			throw null;
		}

		public bool IsEventActiveAndAvailable(string eventId)
		{
			throw null;
		}

		public IEnumerable<IConfigLiveOpsEvent> GetLiveOpsEventsByCondition(Func<IConfigLiveOpsEvent, bool> condition)
		{
			throw null;
		}

		public IConfigLiveOpsEvent GetEventConfig(string eventId)
		{
			throw null;
		}

		public bool IsAvailableEvent(string eventId)
		{
			throw null;
		}

		public LiveOpsLockStatus GetLiveOpsLockStatus(string id)
		{
			throw null;
		}

		public IConfigLiveOpsGroup GetEventGroup(string eventId)
		{
			throw null;
		}

		private bool IsLockedByNewbieFeature(IConfigLiveOpsEvent checkConfig)
		{
			throw null;
		}

		public IReadOnlyList<string> GetLiveOpsIdsByGroupId(string groupId)
		{
			throw null;
		}

		public IEnumerable<IConfigLiveOpsEvent> GetActiveLiveOpsEventsByType(ConfigEnums.LiveOpsEventType eventType)
		{
			throw null;
		}

		public IEnumerable<IConfigLiveOpsEvent> GetActiveLiveOpsEvents(Func<IConfigLiveOpsEvent, bool> condition)
		{
			throw null;
		}

		public LiveOpsStatus GetLiveOpsStatus(string id)
		{
			throw null;
		}

		public bool IsEventGroupActiveAndUnlocked(IConfigLiveOpsGroup group)
		{
			throw null;
		}

		public bool IsRegularGroup(IConfigLiveOpsGroup group)
		{
			throw null;
		}

		public bool TryGetLiveOpsCurrency(string groupId, out ConfigEnums.ResourceType currency)
		{
			throw null;
		}

		public string GetActiveSummonLiveOps(string summonType, ConfigEnums.LiveOpsEventType type)
		{
			throw null;
		}

		public int GetPoints(string eventId)
		{
			throw null;
		}

		public DataFeatureLiveOps()
		{
			throw null;
		}
	}
	public class DataFeaturePossibleLoot : DataFeatureBase
	{
		public Dictionary<string, List<IDataModelItem>> CachedLoot;

		public void ClearCache(string lootPackageId)
		{
			throw null;
		}

		public DataFeaturePossibleLoot()
		{
			throw null;
		}
	}
	public class DataFeatureMail : DataFeatureBase
	{
		private DataFeatureTimer _dataFeatureTimer;

		internal override void OnInitialize(IDataContext context)
		{
			throw null;
		}

		public bool IsLetterValid(IDataModelLetter dataLetter, DateTime? time = null)
		{
			throw null;
		}

		public DataFeatureMail()
		{
			throw null;
		}
	}
	public class DataFeatureMissions : DataFeatureBase
	{
		private DataFeatureGuilds _dataFeatureGuilds;

		private DataFeaturePlayer _dataFeaturePlayer;

		private DataFeatureLiveOps _dataFeatureLiveOps;

		private DataFeatureRank _dataFeatureRank;

		private HashSet<string> effectTags;

		internal override void OnInitialize(IDataContext context)
		{
			throw null;
		}

		public bool IsValidTags(IReadOnlyList<string> tag)
		{
			throw null;
		}

		private IEnumerable<string> GetMissionTag(IConfigMission mission)
		{
			throw null;
		}

		public IDataModelMission GetMission(Func<IDataModelMission, bool> predicate)
		{
			throw null;
		}

		public IEnumerable<IDataModelMission> GetMissions(Func<IDataModelMission, bool> predicate)
		{
			throw null;
		}

		public bool IsMissionLock(DataTypes.MissionType type)
		{
			throw null;
		}

		public DataFeatureMissions()
		{
			throw null;
		}
	}
	public class DataFeatureOffers : DataFeatureBase
	{
		private DataFeatureTimer _dataFeatureTimer;

		public IReadOnlyList<IDataOfferActive> AllOffers
		{
			get
			{
				throw null;
			}
		}

		internal override void OnInitialize(IDataContext context)
		{
			throw null;
		}

		public List<IDataOfferActive> GetOtherGroupOffers(IDataOfferActive offer, bool isIncludeSelf = false)
		{
			throw null;
		}

		public List<IDataOfferInactive> GetOtherGroupOffers(IDataOfferInactive offer, bool isIncludeSelf = false)
		{
			throw null;
		}

		public IReadOnlyList<IOfferConfig> GetOtherGroupOfferConfigs(IOfferConfig offerConfig)
		{
			throw null;
		}

		public static List<IDataOfferActive> GetOtherGroupOffers(IEnumerable<IDataOfferActive> activeOffers, IDataOfferActive offer, bool isIncludeSelf = false)
		{
			throw null;
		}

		private static int SortComparison(IDataOfferActive offer1, IDataOfferActive offer2)
		{
			throw null;
		}

		public bool IsActiveOffer(IOfferConfig config, IDataOfferActive active)
		{
			throw null;
		}

		public DataFeatureOffers()
		{
			throw null;
		}
	}
	public class DataFeaturePlayer : DataFeatureBase
	{
		private int _lastRank;

		private NetworkPlayerSettings _settings;

		public int LastRank
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsArenaBan
		{
			get
			{
				throw null;
			}
		}

		public bool IsGuildsBan
		{
			get
			{
				throw null;
			}
		}

		public bool IsLiveopsBan
		{
			get
			{
				throw null;
			}
		}

		public List<string> UniqueIds
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public void SetSettings(NetworkPlayerSettings data, out DataEventPlayerBanStatusChanged banStatusChangedEvent)
		{
			throw null;
		}

		public string GetUniqueId(bool temp)
		{
			throw null;
		}

		public DataFeaturePlayer()
		{
			throw null;
		}
	}
	public class DataFeatureSeason : DataFeatureBase
	{
		public readonly int DefaultWeek;

		private DataFeatureLiveOps _dataFeatureLiveOps;

		private DataFeatureTimer _dataFeatureTimer;

		public Dictionary<string, int> ShownNewWeekPopUps;

		internal override void OnInitialize(IDataContext context)
		{
			throw null;
		}

		public bool IsSeasonActiveAndUnlocked(string eventId)
		{
			throw null;
		}

		public List<string> GetAvailableSeasonSummonWeekPopUpIds()
		{
			throw null;
		}

		public bool IsNewWeekPopUpAvailable(string seasonId)
		{
			throw null;
		}

		public int? GetCurrentWeek(string seasonId)
		{
			throw null;
		}

		public DataFeatureSeason()
		{
			throw null;
		}
	}
	public class DataFeatureSparringPit : DataFeatureBase
	{
		private DataFeatureTimer _dataFeatureTimer;

		internal override void OnInitialize(IDataContext context)
		{
			throw null;
		}

		public int GetSlotExp(int slotIndex, IDeckCard card)
		{
			throw null;
		}

		public TimeSpan GetSlotLeftTimeForLevelUp(int slotIndex, IDeckCard card)
		{
			throw null;
		}

		public IDataModelSparringPitSlot GetSlot(int slotIndex)
		{
			throw null;
		}

		public DataFeatureSparringPit()
		{
			throw null;
		}
	}
	public class DataFeatureFragmentSummon : DataFeatureBase
	{
		public string GetCardId(string gameItemId)
		{
			throw null;
		}

		public List<string> GetAvailableShardsIdsPool(ConfigEnums.RarityType rarityType)
		{
			throw null;
		}

		public DataFeatureFragmentSummon()
		{
			throw null;
		}
	}
	public class DataFeatureSummon : DataFeatureBase
	{
		private DataFeatureLiveOps _featureLiveOps;

		internal override void OnInitialize(IDataContext context)
		{
			throw null;
		}

		public ConfigEnums.RarityType GetRarityType(ConfigEnums.SummonRarityType summonRarityType)
		{
			throw null;
		}

		public string GetSummonChipCurrency(string summonType)
		{
			throw null;
		}

		public int GetChipPrice(string summonType)
		{
			throw null;
		}

		public int GetSummonPrice(string summonType)
		{
			throw null;
		}

		public int GetSummonPrice10(string summonType)
		{
			throw null;
		}

		public int GetSummonPriceCustom(string summonType, int summonCount)
		{
			throw null;
		}

		public IDataSummonItem GetSummonItem(string summonType, ConfigEnums.SummonRarityType rarity)
		{
			throw null;
		}

		public IDataSummonPanelConfig GetSummonPanelConfig(string summonType)
		{
			throw null;
		}

		public IDataSummonPanel GetSummonPanel(string summonType)
		{
			throw null;
		}

		public DataFeatureSummon()
		{
			throw null;
		}
	}
	public class DataFeatureTimer : DataFeatureBase
	{
		public DateTime GetTime()
		{
			throw null;
		}

		public DateTime GetTime(IDataPlayer dataPlayer)
		{
			throw null;
		}

		public TimeSpan GetPassedTime(DateTime dataTime)
		{
			throw null;
		}

		public DateTime GetUtcTime()
		{
			throw null;
		}

		public DateTime GetServerTime()
		{
			throw null;
		}

		public DataFeatureTimer()
		{
			throw null;
		}
	}
	public class DataFeatureTownHall : DataFeatureBase
	{
		public int GetCurrentBonus(ConfigEnums.FractionType fractionType)
		{
			throw null;
		}

		public int GetCurrentLevel(ConfigEnums.FractionType fractionType)
		{
			throw null;
		}

		public DataFeatureTownHall()
		{
			throw null;
		}
	}
	public class DataFeatureTrophyRoad : DataFeatureBase
	{
		private readonly Dictionary<string, IConfigLiveOpsEvent> _progressCurrencyToConfigMap;

		public Dictionary<string, IConfigLiveOpsEvent> ProgressCurrencyToConfigMap
		{
			get
			{
				throw null;
			}
		}

		public string GetTrophyRoadBySoftCurrency(string softCurrencyId)
		{
			throw null;
		}

		public DataFeatureTrophyRoad()
		{
			throw null;
		}
	}
	internal class DataHandlerAdReward : DataHandlerBase<DataRequestAdReward, DataResultAdReward>
	{
		protected override bool HandleRequest(DataRequestAdReward request, IDataRequestContext context)
		{
			throw null;
		}

		private void AddConsecutiveCount(ref DataModelAdRewardsPlaceCategory placeCategory)
		{
			throw null;
		}

		private void AddDayCount(ref DataModelAdRewardsPlaceCategory placeCategory)
		{
			throw null;
		}

		public DataHandlerAdReward()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerAdRewardBattleRewardShowed : DataHandlerBase<DataRequestAdRewardBattleRewardShowed, DataResultAdRewardBattleRewardShowed>
	{
		protected override bool HandleRequest(DataRequestAdRewardBattleRewardShowed request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerAdRewardBattleRewardShowed()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerAdRewardBattleRewardSkip : DataHandlerBase<DataRequestAdRewardBattleRewardSkip, DataResultAdRewardBattleRewardSkip>
	{
		protected override bool HandleRequest(DataRequestAdRewardBattleRewardSkip request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerAdRewardBattleRewardSkip()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerAdRewardNotEnoughShowed : DataHandlerBase<DataRequestAdRewardNotEnoughShowed, DataResultAdRewardNotEnoughShowed>
	{
		protected override bool HandleRequest(DataRequestAdRewardNotEnoughShowed request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerAdRewardNotEnoughShowed()
		{
			throw null;
		}
	}
	internal class DataHandlerAdRewardShowed : DataHandlerBase<DataRequestAdRewardShowed, DataResultAdRewardShowed>
	{
		protected override bool HandleRequest(DataRequestAdRewardShowed request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerAdRewardShowed()
		{
			throw null;
		}
	}
	internal class DataHandlerAdRewardsResetConsecutive : DataHandlerBase<DataRequestAdRewardsResetConsecutive, DataResultAdRewardsResetConsecutive>
	{
		protected override bool HandleRequest(DataRequestAdRewardsResetConsecutive request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerAdRewardsResetConsecutive()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerAdRewardSummonShowed : DataHandlerBase<DataRequestAdRewardSummonShowed, DataResultAdRewardSummonShowed>
	{
		protected override bool HandleRequest(DataRequestAdRewardSummonShowed request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerAdRewardSummonShowed()
		{
			throw null;
		}
	}
	internal class DataHandlerSetAlertCounter : DataHandlerBase<DataRequestSetAlertCounter, DataResultSetAlertCounter>
	{
		protected override bool HandleRequest(DataRequestSetAlertCounter request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetAlertCounter()
		{
			throw null;
		}
	}
	internal class DataHandlerSetShowArenaAlertFreeRefresh : DataHandlerBase<DataRequestSetShowArenaAlertFreeRefresh, DataResultSetShowArenaAlertFreeRefresh>
	{
		protected override bool HandleRequest(DataRequestSetShowArenaAlertFreeRefresh request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetShowArenaAlertFreeRefresh()
		{
			throw null;
		}
	}
	internal sealed class AddPurchaseRequestHandler : DataHandlerBase<AddPurchaseRequest, AddPurchaseRequestResult>
	{
		protected override bool HandleRequest(AddPurchaseRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public AddPurchaseRequestHandler()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerArenaBattleBegan : DataHandlerBase<DataRequestArenaBattleBegan, DataResultArenaBattleBegan>
	{
		protected override bool HandleRequest(DataRequestArenaBattleBegan request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerArenaBattleBegan()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerArenaBattleComplete : DataHandlerBase<DataRequestArenaBattleComplete, DataResultArenaBattleComplete>
	{
		protected override bool HandleRequest(DataRequestArenaBattleComplete request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerArenaBattleComplete()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerArenaCheats : DataHandlerBase<DataRequestArenaCheats, DataResultArenaCheats>
	{
		protected override bool HandleRequest(DataRequestArenaCheats request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerArenaCheats()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerArenaCheckDefense : DataHandlerBase<DataRequestArenaCheckDefense, DataResultArenaCheckDefense>
	{
		protected override bool HandleRequest(DataRequestArenaCheckDefense request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerArenaCheckDefense()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerArenaCheckMailDefense : DataHandlerBase<DataRequestArenaCheckMailDefense, DataResultArenaCheckMailDefense>
	{
		protected override bool HandleRequest(DataRequestArenaCheckMailDefense request, IDataRequestContext context)
		{
			throw null;
		}

		private bool IsLogContain(List<DataModelArenaLog> logs, DataModelArenaLog log)
		{
			throw null;
		}

		public DataHandlerArenaCheckMailDefense()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerArenaClaimReward : DataHandlerBase<DataRequestArenaClaimReward, DataResultArenaClaimReward>
	{
		protected override bool HandleRequest(DataRequestArenaClaimReward request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerArenaClaimReward()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerArenaClearNewDefense : DataHandlerBase<DataRequestArenaClearNewDefense, DataResultArenaClearNewDefense>
	{
		protected override bool HandleRequest(DataRequestArenaClearNewDefense request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerArenaClearNewDefense()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerArenaGameLoaded : DataHandlerBase<DataRequestArenaGameLoaded, DataResultArenaGameLoaded>
	{
		protected override bool HandleRequest(DataRequestArenaGameLoaded request, IDataRequestContext context)
		{
			throw null;
		}

		private void ResetLeagueAfterMonth(IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerArenaGameLoaded()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerArenaInfo : DataHandlerBase<DataRequestArenaInfo, DataResultArenaInfo>
	{
		protected override bool HandleRequest(DataRequestArenaInfo request, IDataRequestContext context)
		{
			throw null;
		}

		private void UpdateGuildsInfo(DataRequestArenaInfo request, DataRootModelArena playerArena)
		{
			throw null;
		}

		public DataHandlerArenaInfo()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerArenaLeaderboardInfo : DataHandlerBase<DataRequestArenaLeaderboardInfo, DataResultArenaLeaderboardInfo>
	{
		protected override bool HandleRequest(DataRequestArenaLeaderboardInfo request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerArenaLeaderboardInfo()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerArenaLeagueChanged : DataHandlerBase<DataRequestArenaLeagueChanged, DataResultArenaLeagueChanged>
	{
		protected override bool HandleRequest(DataRequestArenaLeagueChanged request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerArenaLeagueChanged()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerArenaMissionsRewardsClaim : DataHandlerBase<DataRequestArenaMissionsRewardsClaim, DataResultArenaMissionsRewardsClaim>
	{
		protected override bool HandleRequest(DataRequestArenaMissionsRewardsClaim request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerArenaMissionsRewardsClaim()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerArenaRefill : DataHandlerBase<DataRequestArenaRefill, DataResultArenaRefill>
	{
		protected override bool HandleRequest(DataRequestArenaRefill request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerArenaRefill()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerArenaRefresh : DataHandlerBase<DataRequestArenaRefresh, DataResultArenaRefresh>
	{
		protected override bool HandleRequest(DataRequestArenaRefresh request, IDataRequestContext context)
		{
			throw null;
		}

		private void UpdateLeaders(DataRequestArenaRefresh request, DataPlayer player, DataRootModelArena playerArena)
		{
			throw null;
		}

		private void UpdateGuildsShortInfo(DataRequestArenaRefresh request, DataRootModelArena playerArena)
		{
			throw null;
		}

		private void UpdatePosition(DataRequestArenaRefresh request, DataRootModelArena playerArena)
		{
			throw null;
		}

		public DataHandlerArenaRefresh()
		{
			throw null;
		}
	}
	internal class DataHandlerArenaRefreshBotPreset : DataHandlerBase<DataRequestArenaRefreshBotPreset, DataResultArenaRefreshBotPreset>
	{
		protected override bool HandleRequest(DataRequestArenaRefreshBotPreset request, IDataRequestContext context)
		{
			throw null;
		}

		private void GeneratePresetEnemies(DataRequestArenaRefreshBotPreset request, IDataRequestContext context, DataRootModelArena playerArena, IGameRandom random)
		{
			throw null;
		}

		public DataHandlerArenaRefreshBotPreset()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerArenaSeasonComplete : DataHandlerBase<DataRequestArenaSeasonComplete, DataResultArenaSeasonComplete>
	{
		protected override bool HandleRequest(DataRequestArenaSeasonComplete request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerArenaSeasonComplete()
		{
			throw null;
		}
	}
	internal class DataHandlerArenaSeasonStart : DataHandlerBase<DataRequestArenaSeasonStart, DataResultArenaSeasonStart>
	{
		protected override bool HandleRequest(DataRequestArenaSeasonStart request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerArenaSeasonStart()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerArenaUpdateGuild : DataHandlerBase<DataRequestArenaUpdateGuild, DataResultArenaUpdateGuild>
	{
		protected override bool HandleRequest(DataRequestArenaUpdateGuild request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerArenaUpdateGuild()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerArenaUpdatePlayer : DataHandlerBase<DataRequestArenaUpdatePlayer, DataResultArenaUpdatePlayer>
	{
		protected override bool HandleRequest(DataRequestArenaUpdatePlayer request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerArenaUpdatePlayer()
		{
			throw null;
		}
	}
	internal class DataBattlePassExpPurchaseRequestHandler : DataHandlerBase<DataBattlePassExpPurchaseRequest, DataBattlePassExpPurchaseRequestResult>
	{
		protected override bool HandleRequest(DataBattlePassExpPurchaseRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public DataBattlePassExpPurchaseRequestHandler()
		{
			throw null;
		}
	}
	internal class DataBattlePassInitRequestHandler : DataHandlerBase<DataBattlePassInitRequest, DataBattlePassInitRequestResult>
	{
		protected override bool HandleRequest(DataBattlePassInitRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public DataBattlePassInitRequestHandler()
		{
			throw null;
		}
	}
	internal class DataBattlePassTournamentAlertRequestHandler : DataHandlerBase<DataBattlePassTournamentAlertRequest, DataBattlePassTournamentAlertRequestResult>
	{
		protected override bool HandleRequest(DataBattlePassTournamentAlertRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public DataBattlePassTournamentAlertRequestHandler()
		{
			throw null;
		}
	}
	internal class DataBattlePassTournamentUpdateRequestHandler : DataHandlerBase<DataBattlePassTournamentUpdateRequest, DataBattlePassTournamentUpdateRequestResult>
	{
		protected override bool HandleRequest(DataBattlePassTournamentUpdateRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public DataBattlePassTournamentUpdateRequestHandler()
		{
			throw null;
		}
	}
	internal class AutoGrindingBattleRequestHandler : DataHandlerBase<AutoGrindingBattleRequest, AutoGrindingBattleResult>
	{
		protected override bool HandleRequest(AutoGrindingBattleRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public AutoGrindingBattleRequestHandler()
		{
			throw null;
		}
	}
	internal class CampaignFinishBattleRequestHandler : DataHandlerBase<CampaignFinishBattleRequest, CampaignFinishBattleResult>
	{
		protected override bool HandleRequest(CampaignFinishBattleRequest request, IDataRequestContext context)
		{
			throw null;
		}

		private static List<IDataEventBase> WinCampaignBattle(CampaignFinishBattleRequest request, IDataRequestContext context, IReadOnlyList<IDataModelItem> loot, ref bool triggerMission, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		private static Dictionary<string, ICardLevelProgress> AddExpToCardsForBattle(CampaignFinishBattleRequest request, List<IDataEventBase> analytics, IDataRequestContext context, ref bool triggerMission, IGameRandom random, IGameTime time, int countExpBonus = 1)
		{
			throw null;
		}

		private bool TriggerMission(CampaignFinishBattleRequest request, IDataRequestContext context, int oldStars, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public CampaignFinishBattleRequestHandler()
		{
			throw null;
		}
	}
	internal class CampaignStartBattleRequestHandler : DataHandlerBase<CampaignStartBattleRequest, CampaignStartBattleResult>
	{
		protected override bool HandleRequest(CampaignStartBattleRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CampaignStartBattleRequestHandler()
		{
			throw null;
		}
	}
	internal class DataHandlerSetLastCampaignEpisodeEntered : DataHandlerBase<DataRequestSetLastCampaignEpisodeEntered, DataResultSetLastCampaignEpisodeEntered>
	{
		protected override bool HandleRequest(DataRequestSetLastCampaignEpisodeEntered request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetLastCampaignEpisodeEntered()
		{
			throw null;
		}
	}
	internal class DataHandlerSetLastCampaignLevelEntered : DataHandlerBase<DataRequestSetLastCampaignLevelEntered, DataResultSetLastCampaignLevelEntered>
	{
		protected override bool HandleRequest(DataRequestSetLastCampaignLevelEntered request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetLastCampaignLevelEntered()
		{
			throw null;
		}
	}
	internal sealed class CardClassUpgradeRequestHandler : DataHandlerBase<CardClassUpgradeRequest, CardClassUpgradeRequestResult>
	{
		protected override bool HandleRequest(CardClassUpgradeRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CardClassUpgradeRequestHandler()
		{
			throw null;
		}
	}
	internal class RemoveNewCardsBadgeRequestHandler : DataHandlerBase<RemoveNewCardsBadgeRequest, RemoveNewCardsRequestResult>
	{
		protected override bool HandleRequest(RemoveNewCardsBadgeRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public RemoveNewCardsBadgeRequestHandler()
		{
			throw null;
		}
	}
	internal sealed class SetFavoriteCardRequestHandler : DataHandlerBase<SetFavoriteCardRequest, SetFavoriteCardRequestResult>
	{
		private static bool Exists(IDataRequestContext context, string cardId)
		{
			throw null;
		}

		protected override bool HandleRequest(SetFavoriteCardRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public SetFavoriteCardRequestHandler()
		{
			throw null;
		}
	}
	internal class CardConverterRequestHandler : DataHandlerBase<CardConverterRequest, CardConverterResult>
	{
		protected override bool HandleRequest(CardConverterRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CardConverterRequestHandler()
		{
			throw null;
		}
	}
	internal class ResourceConverterRequestHandler : DataHandlerBase<ResourceConverterRequest, ResourceConverterResult>
	{
		private const string ResourceConverterSource = "ResourceConverter";

		protected override bool HandleRequest(ResourceConverterRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public ResourceConverterRequestHandler()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerUpgradeCardLevelCap : DataHandlerBase<DataRequestUpgradeCardLevelCap, DataResultUpgradeCardLevelCap>
	{
		protected override bool HandleRequest(DataRequestUpgradeCardLevelCap request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerUpgradeCardLevelCap()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerAssignCardSkin : DataHandlerBase<DataRequestAssignCardSkin, DataRequestAssignCardSkinResult>
	{
		protected override bool HandleRequest(DataRequestAssignCardSkin request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerAssignCardSkin()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerResetCardSkin : DataHandlerAsyncBase<DataRequestResetCardSkin, DataRequestResetCardSkinResult>
	{
		[StructLayout((LayoutKind)3)]
		private struct <HandleRequest>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public IDataRequestContext context;

			public DataRequestResetCardSkin request;

			public CancellationToken token;

			private DataRequestSelectCardSkin <selectCardSkinRequest>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override UniTask<bool> HandleRequest(DataRequestResetCardSkin request, IDataRequestContext context, CancellationToken token)
		{
			throw null;
		}

		public DataHandlerResetCardSkin()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerSelectCardSkin : DataHandlerBase<DataRequestSelectCardSkin, DataRequestSelectCardSkinResult>
	{
		protected override bool HandleRequest(DataRequestSelectCardSkin request, IDataRequestContext context)
		{
			throw null;
		}

		private bool SelectDefaultSkin(DataRequestSelectCardSkin request, IDataRequestContext context)
		{
			throw null;
		}

		private bool SelectSkin(DataRequestSelectCardSkin request, IDataRequestContext context)
		{
			throw null;
		}

		private string UnSelectSkin(DataRequestSelectCardSkin request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSelectCardSkin()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerUpgradeCardSkin : DataHandlerBase<DataRequestUpgradeCardSkin, DataRequestUpgradeCardSkinResult>
	{
		protected override bool HandleRequest(DataRequestUpgradeCardSkin request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerUpgradeCardSkin()
		{
			throw null;
		}
	}
	internal class CardAbilityUpgradeRequestHandler : DataHandlerBase<CardAbilityUpgradeRequest, CardAbilityUpgradeResult>
	{
		protected override bool HandleRequest(CardAbilityUpgradeRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CardAbilityUpgradeRequestHandler()
		{
			throw null;
		}
	}
	internal class CardAscensionRequestHandler : DataHandlerBase<CardAscensionRequest, CardAscensionResult>
	{
		protected override bool HandleRequest(CardAscensionRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CardAscensionRequestHandler()
		{
			throw null;
		}
	}
	internal class CardEvolveRequestHandler : DataHandlerBase<CardEvolveRequest, CardEvolveResult>
	{
		protected override bool HandleRequest(CardEvolveRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CardEvolveRequestHandler()
		{
			throw null;
		}
	}
	internal class CardLevelUpRequestHandler : DataHandlerBase<CardLevelUpRequest, CardLevelUpResult>
	{
		protected override bool HandleRequest(CardLevelUpRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CardLevelUpRequestHandler()
		{
			throw null;
		}
	}
	internal class CheatAddArenaEnemyRequestHandler : DataHandlerBase<CheatAddArenaEnemyRequest, CheatAddArenaEnemyResult>
	{
		protected override bool HandleRequest(CheatAddArenaEnemyRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatAddArenaEnemyRequestHandler()
		{
			throw null;
		}
	}
	internal sealed class CheatAddCardSkinsRequestHandler : DataHandlerBase<CheatAddCardSkinsRequest, CheatAddCardSkinsRequestResult>
	{
		protected override bool HandleRequest(CheatAddCardSkinsRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatAddCardSkinsRequestHandler()
		{
			throw null;
		}
	}
	internal class CheatAddCardsRequestHandler : DataHandlerBase<CheatAddCardsRequest, CheatAddCardsResult>
	{
		protected override bool HandleRequest(CheatAddCardsRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatAddCardsRequestHandler()
		{
			throw null;
		}
	}
	internal class CheatAddLootRequestHandler : DataHandlerBase<CheatAddLootRequest, CheatAddLootResult>
	{
		private class CheatLootConfig : IDataLootConfig
		{
			public int Limit
			{
				get
				{
					throw null;
				}
				set
				{
					throw null;
				}
			}

			public ConfigEnums.LootMode Mode
			{
				get
				{
					throw null;
				}
				set
				{
					throw null;
				}
			}

			public string ParameterA
			{
				get
				{
					throw null;
				}
				set
				{
					throw null;
				}
			}

			public int ParameterB
			{
				get
				{
					throw null;
				}
				set
				{
					throw null;
				}
			}

			public int ParameterC
			{
				get
				{
					throw null;
				}
				set
				{
					throw null;
				}
			}

			public CheatLootConfig()
			{
				throw null;
			}
		}

		protected override bool HandleRequest(CheatAddLootRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatAddLootRequestHandler()
		{
			throw null;
		}
	}
	internal class CheatAddNewEquipmentRequestHandler : DataHandlerBase<CheatAddNewEquipmentRequest, CheatAddNewEquipmentRequestResult>
	{
		protected override bool HandleRequest(CheatAddNewEquipmentRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatAddNewEquipmentRequestHandler()
		{
			throw null;
		}
	}
	internal class CheatAddOffersRequestHandler : DataHandlerBase<CheatAddOffersRequest, CheatAddOffersResult>
	{
		protected override bool HandleRequest(CheatAddOffersRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatAddOffersRequestHandler()
		{
			throw null;
		}
	}
	internal class CheatAddResourceRequestHandler : DataHandlerBase<CheatAddResourceRequest, CheatAddResourceResult>
	{
		protected override bool HandleRequest(CheatAddResourceRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatAddResourceRequestHandler()
		{
			throw null;
		}
	}
	internal class CheatAddShardRequestHandler : DataHandlerBase<CheatAddShardRequest, CheatAddShardResult>
	{
		protected override bool HandleRequest(CheatAddShardRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatAddShardRequestHandler()
		{
			throw null;
		}
	}
	internal class CheatAddTimeShiftRequestHandler : DataHandlerAsyncBase<CheatAddTimeShiftRequest, CheatAddTimeShiftResult>
	{
		[StructLayout((LayoutKind)3)]
		private struct <HandleRequest>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public IDataRequestContext context;

			public CheatAddTimeShiftRequest request;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override UniTask<bool> HandleRequest(CheatAddTimeShiftRequest request, IDataRequestContext context, CancellationToken token)
		{
			throw null;
		}

		public CheatAddTimeShiftRequestHandler()
		{
			throw null;
		}
	}
	internal class CheatArenaUnclaimedRewardHandler : DataHandlerAsyncBase<CheatArenaUnclaimedRewardRequest, CheatArenaUnclaimedRewardResult>
	{
		protected override UniTask<bool> HandleRequest(CheatArenaUnclaimedRewardRequest request, IDataRequestContext context, CancellationToken token)
		{
			throw null;
		}

		public CheatArenaUnclaimedRewardHandler()
		{
			throw null;
		}
	}
	internal sealed class CheatBossUsedCardsResetHandler : DataHandlerBase<CheatBossUsedCardsResetRequest, CheatBossUsedCardsResetResult>
	{
		protected override bool HandleRequest(CheatBossUsedCardsResetRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatBossUsedCardsResetHandler()
		{
			throw null;
		}
	}
	internal class CheatCardClassesUpgradeHandler : DataHandlerBase<CheatCardClassesUpgradeRequest, CheatCardClassesUpgradeResult>
	{
		protected override bool HandleRequest(CheatCardClassesUpgradeRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatCardClassesUpgradeHandler()
		{
			throw null;
		}
	}
	internal class CheatCardLevelCapHandler : DataHandlerBase<CheatCardLevelCapRequest, CheatCardLevelCapResult>
	{
		protected override bool HandleRequest(CheatCardLevelCapRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatCardLevelCapHandler()
		{
			throw null;
		}
	}
	internal sealed class CheatChangeGuildWarJoinDateHandler : DataHandlerBase<CheatChangeGuildWarJoinDateRequest, CheatChangeGuildWarJoinDateResult>
	{
		protected override bool HandleRequest(CheatChangeGuildWarJoinDateRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatChangeGuildWarJoinDateHandler()
		{
			throw null;
		}
	}
	internal class CheatCompleteDungeonRequestHandler : DataHandlerBase<CheatCompleteDungeonRequest, CheatCompleteDungeonResult>
	{
		protected override bool HandleRequest(CheatCompleteDungeonRequest request, IDataRequestContext context)
		{
			throw null;
		}

		private DataModelProgressDungeonStage GetStage(ConfigEnums.CampaignStatus status, int wins)
		{
			throw null;
		}

		public CheatCompleteDungeonRequestHandler()
		{
			throw null;
		}
	}
	internal class CheatCompleteLevelsRequestHandler : DataHandlerBase<CheatCompleteLevelsRequest, CheatCompleteLevelsResult>
	{
		protected override bool HandleRequest(CheatCompleteLevelsRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatCompleteLevelsRequestHandler()
		{
			throw null;
		}
	}
	internal class CheatAddGodsShardsRequestHandler : DataHandlerBase<CheatAddGodsShardsRequest, CheatAddGodsShardsResult>
	{
		protected override bool HandleRequest(CheatAddGodsShardsRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatAddGodsShardsRequestHandler()
		{
			throw null;
		}
	}
	internal class CheatRemoveAllEquipmentsRequestHandler : DataHandlerBase<CheatRemoveAllEquipmentsRequest, CheatRemoveAllEquipmentsRequestResult>
	{
		protected override bool HandleRequest(CheatRemoveAllEquipmentsRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatRemoveAllEquipmentsRequestHandler()
		{
			throw null;
		}
	}
	internal class CheatRemoveAllOffersRequestHandler : DataHandlerBase<CheatRemoveAllOffersRequest, CheatRemoveAllOffersResult>
	{
		protected override bool HandleRequest(CheatRemoveAllOffersRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatRemoveAllOffersRequestHandler()
		{
			throw null;
		}
	}
	internal class CheatResetTowerRequestHandler : DataHandlerBase<CheatResetTowerRequest, CheatResetTowerResult>
	{
		protected override bool HandleRequest(CheatResetTowerRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatResetTowerRequestHandler()
		{
			throw null;
		}
	}
	internal class CheatSetRankRequestHandler : DataHandlerBase<CheatSetRankRequest, CheatSetRankResult>
	{
		protected override bool HandleRequest(CheatSetRankRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatSetRankRequestHandler()
		{
			throw null;
		}
	}
	internal class CheatSetStatisticRequestHandler : DataHandlerBase<CheatSetStatisticRequest, CheatSetStatisticResult>
	{
		protected override bool HandleRequest(CheatSetStatisticRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatSetStatisticRequestHandler()
		{
			throw null;
		}
	}
	internal class CheatSetTowerCheckpointRequestHandler : DataHandlerBase<CheatSetTowerCheckpointRequest, CheatSetTowerCheckpointResult>
	{
		protected override bool HandleRequest(CheatSetTowerCheckpointRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatSetTowerCheckpointRequestHandler()
		{
			throw null;
		}
	}
	internal sealed class CheatSimulationLootGenerateHandler : DataHandlerBase<CheatSimulationLootGenerateRequest, CheatSimulationLootGenerateResult>
	{
		private sealed class <GetLoot>d__2 : IEnumerable<IDataModelItem>, IEnumerable, IEnumerator<IDataModelItem>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private IDataModelItem <>2__current;

			private int <>l__initialThreadId;

			private IEnumerable<IDataModelItem> loot;

			public IEnumerable<IDataModelItem> <>3__loot;

			private IEnumerator<IDataModelItem> <>7__wrap1;

			private IEnumerator<IDataModelItem> <>7__wrap2;

			IDataModelItem IEnumerator<IDataModelItem>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetLoot>d__2(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			private void <>m__Finally2()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<IDataModelItem> IEnumerable<IDataModelItem>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		protected override bool HandleRequest(CheatSimulationLootGenerateRequest request, IDataRequestContext context)
		{
			throw null;
		}

		private Dictionary<string, int> GenerateLoot(IGameItemGroup group, int amount, int rank, IGameRandom random)
		{
			throw null;
		}

		private IEnumerable<IDataModelItem> GetLoot(IEnumerable<IDataModelItem> loot)
		{
			throw null;
		}

		private string DataModelItemToString(IDataModelItem item)
		{
			throw null;
		}

		public CheatSimulationLootGenerateHandler()
		{
			throw null;
		}
	}
	internal sealed class CheatSimulationSummonHandler : DataHandlerBase<CheatSimulationSummonRequest, CheatSimulationSummonResult>
	{
		protected override bool HandleRequest(CheatSimulationSummonRequest request, IDataRequestContext context)
		{
			throw null;
		}

		private void AddCount(Dictionary<string, int> counters, string key)
		{
			throw null;
		}

		public CheatSimulationSummonHandler()
		{
			throw null;
		}
	}
	internal class CheatUnlockDungeonRequestHandler : DataHandlerBase<CheatUnlockDungeonRequest, CheatUnlockDungeonResult>
	{
		protected override bool HandleRequest(CheatUnlockDungeonRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CheatUnlockDungeonRequestHandler()
		{
			throw null;
		}
	}
	internal class ClaimRewardCardRequestHandler : DataHandlerBase<ClaimRewardCardRequest, ClaimRewardCardRequestResult>
	{
		protected override bool HandleRequest(ClaimRewardCardRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public ClaimRewardCardRequestHandler()
		{
			throw null;
		}
	}
	internal class RefreshFoundCardsRequestHandler : DataHandlerBase<RefreshFoundCardsRequest, RefreshFoundCardsRequestResult>
	{
		protected override bool HandleRequest(RefreshFoundCardsRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public RefreshFoundCardsRequestHandler()
		{
			throw null;
		}
	}
	internal class RemoveNewFoundCardBadgeRequestHandler : DataHandlerBase<RemoveNewFoundCardBadgeRequest, RemoveNewFoundCardRequestResult>
	{
		protected override bool HandleRequest(RemoveNewFoundCardBadgeRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public RemoveNewFoundCardBadgeRequestHandler()
		{
			throw null;
		}
	}
	internal abstract class DataHandlerAsyncBase<TRequest, TResult> : IDataRequestHandler where TRequest : IDataRequest<TRequest, TResult> where TResult : IDataRequestResult, new()
	{
		[StructLayout((LayoutKind)3)]
		private struct <HandleRequest>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public IDataRequest request;

			public DataHandlerAsyncBase<TRequest, TResult> <>4__this;

			public IDataRequestContext context;

			public CancellationToken token;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected static readonly ILogger Logger;

		public UniTask<bool> HandleRequest(IDataRequest request, IDataRequestContext context, CancellationToken token)
		{
			throw null;
		}

		private void PreProcess(TRequest request, IDataRequestContext context)
		{
			throw null;
		}

		protected abstract UniTask<bool> HandleRequest(TRequest request, IDataRequestContext context, CancellationToken token);

		protected DataHandlerAsyncBase()
		{
			throw null;
		}

		static DataHandlerAsyncBase()
		{
			throw null;
		}
	}
	internal abstract class DataHandlerBase<TRequest, TResult> : IDataRequestHandler where TRequest : IDataRequest<TRequest, TResult> where TResult : IDataRequestResult, new()
	{
		[StructLayout((LayoutKind)3)]
		private struct <HandleRequest>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public IDataRequest request;

			public DataHandlerBase<TRequest, TResult> <>4__this;

			public IDataRequestContext context;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public UniTask<bool> HandleRequest(IDataRequest request, IDataRequestContext context, CancellationToken token)
		{
			throw null;
		}

		private void PreProcess(TRequest request, IDataRequestContext context)
		{
			throw null;
		}

		protected abstract bool HandleRequest(TRequest request, IDataRequestContext context);

		protected DataHandlerBase()
		{
			throw null;
		}
	}
	internal class ChangeDefendDeckHandler : DataHandlerBase<ChangeDefendDeckRequest, ChangeDefendDeckRequestResult>
	{
		protected override bool HandleRequest(ChangeDefendDeckRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public ChangeDefendDeckHandler()
		{
			throw null;
		}
	}
	internal class ChangeSelectedDeckHandler : DataHandlerBase<ChangeSelectedDeckRequest, ChangeSelectedDeckRequestResult>
	{
		protected override bool HandleRequest(ChangeSelectedDeckRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public ChangeSelectedDeckHandler()
		{
			throw null;
		}
	}
	internal class CopyDeckHandler : DataHandlerBase<CopyDeckRequest, CopyDeckRequestResult>
	{
		protected override bool HandleRequest(CopyDeckRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CopyDeckHandler()
		{
			throw null;
		}
	}
	internal class DataHandlerUpdateDecks : DataHandlerBase<DataRequestUpdateDecks, DataResultUpdateDecks>
	{
		protected override bool HandleRequest(DataRequestUpdateDecks requestUpdateDecks, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerUpdateDecks()
		{
			throw null;
		}
	}
	internal class DeckEquipUnEquipCardsRequestHandler : DataHandlerBase<DeckEquipUnEquipRequest, DeckEquipUnEquipRequestResult>
	{
		protected override bool HandleRequest(DeckEquipUnEquipRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public DeckEquipUnEquipCardsRequestHandler()
		{
			throw null;
		}
	}
	internal class UnEquipCardAllHandler : DataHandlerAsyncBase<UnEquipCardAllRequest, UnEquipCardAllResult>
	{
		[StructLayout((LayoutKind)3)]
		private struct <HandleRequest>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public IDataRequestContext context;

			public UnEquipCardAllRequest request;

			public UnEquipCardAllHandler <>4__this;

			public CancellationToken token;

			private DataPlayer <player>5__2;

			private Dictionary<string, DataModelDeck>.Enumerator <>7__wrap2;

			private UniTask.Awaiter <>u__1;

			private EquipUnEquipSlotSparringPitRequest <updateRequest>5__4;

			private int <i>5__5;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UnEquipInDeck>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public DataModelDeck deck;

			public UnEquipCardAllRequest request;

			public string deckSId;

			public bool isFrozenDeck;

			public IDataRequestContext context;

			public CancellationToken token;

			private List<string>.Enumerator <>7__wrap1;

			private DeckEquipUnEquipRequest <updateRequest>5__3;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UnEquipInDeckGods>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public DataModelDeck deck;

			public UnEquipCardAllRequest request;

			public string deckSId;

			public IDataRequestContext context;

			public CancellationToken token;

			private GodsDeckEquipUnEquipRequest <updateRequest>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override UniTask<bool> HandleRequest(UnEquipCardAllRequest request, IDataRequestContext context, CancellationToken token)
		{
			throw null;
		}

		private UniTask UnEquipInDeck(string deckSId, DataModelDeck deck, UnEquipCardAllRequest request, bool isFrozenDeck, IDataRequestContext context, CancellationToken token)
		{
			throw null;
		}

		private UniTask UnEquipInDeckGods(string deckSId, DataModelDeck deck, UnEquipCardAllRequest request, IDataRequestContext context, CancellationToken token)
		{
			throw null;
		}

		public UnEquipCardAllHandler()
		{
			throw null;
		}
	}
	internal class DataHandlerDungeonDisableAlert : DataHandlerBase<DataRequestDungeonDisableAlert, DataResultDungeonDisableAlert>
	{
		protected override bool HandleRequest(DataRequestDungeonDisableAlert request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerDungeonDisableAlert()
		{
			throw null;
		}
	}
	internal class DataHandlerSetLastDungeonsEpisodeEntered : DataHandlerBase<DataRequestSetLastDungeonsEpisodeEntered, DataResultSetLastDungeonsEpisodeEntered>
	{
		protected override bool HandleRequest(DataRequestSetLastDungeonsEpisodeEntered request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetLastDungeonsEpisodeEntered()
		{
			throw null;
		}
	}
	internal class DataHandlerSetLastDungeonsLevelEntered : DataHandlerBase<DataRequestSetLastDungeonsLevelEntered, DataResultSetLastDungeonsLevelEntered>
	{
		protected override bool HandleRequest(DataRequestSetLastDungeonsLevelEntered request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetLastDungeonsLevelEntered()
		{
			throw null;
		}
	}
	internal class DungeonCheckStateRequestHandler : DataHandlerBase<DungeonsCheckStateRequest, DungeonsCheckStateResult>
	{
		protected override bool HandleRequest(DungeonsCheckStateRequest request, IDataRequestContext context)
		{
			throw null;
		}

		private static (DateTime, DateTime) GetStartEndTime(IDungeonConfig config, DateTime now)
		{
			throw null;
		}

		private static bool UpdateDungeonTimers(string id, IDataRequestContext context, DateTime now)
		{
			throw null;
		}

		public DungeonCheckStateRequestHandler()
		{
			throw null;
		}
	}
	internal class DungeonsFinishBattleRequestHandler : DataHandlerBase<DungeonsFinishBattleRequest, DungeonsFinishBattleResult>
	{
		protected override bool HandleRequest(DungeonsFinishBattleRequest request, IDataRequestContext context)
		{
			throw null;
		}

		internal static Dictionary<string, ICardLevelProgress> AddExpToCardsForBattle(DungeonsFinishBattleRequest request, IDataRequestContext context, ref bool missionTrigger, bool isNoExp, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		private bool TriggerMission(DungeonsFinishBattleRequest request, IDataRequestContext context, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public DungeonsFinishBattleRequestHandler()
		{
			throw null;
		}
	}
	internal class DungeonsStartBattleRequestHandler : DataHandlerBase<DungeonsStartBattleRequest, DungeonsStartBattleResult>
	{
		protected override bool HandleRequest(DungeonsStartBattleRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public DungeonsStartBattleRequestHandler()
		{
			throw null;
		}
	}
	internal class EquipOrUnEquipEquipmentRequestHandler : DataHandlerBase<EquipOrUnEquipEquipmentRequest, EquipOrUnEquipEquipmentRequestResult>
	{
		protected override bool HandleRequest(EquipOrUnEquipEquipmentRequest request, IDataRequestContext context)
		{
			throw null;
		}

		private static List<DataModelCard> GetCards(IDataRequestContext context, IEnumerable<string> cardsIds)
		{
			throw null;
		}

		private DataModelDeck GetDeckByCardId(string cardId, IDataRequestContext context)
		{
			throw null;
		}

		public EquipOrUnEquipEquipmentRequestHandler()
		{
			throw null;
		}
	}
	internal class EquipOrUnEquipEquipmentsRequestHandler : DataHandlerBase<EquipOrUnEquipEquipmentsRequest, EquipOrUnEquipEquipmentsRequestResult>
	{
		protected override bool HandleRequest(EquipOrUnEquipEquipmentsRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public EquipOrUnEquipEquipmentsRequestHandler()
		{
			throw null;
		}
	}
	internal class LevelUpEquipmentRequestHandler : DataHandlerBase<LevelUpEquipmentRequest, LevelUpEquipmentRequestResult>
	{
		protected override bool HandleRequest(LevelUpEquipmentRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public LevelUpEquipmentRequestHandler()
		{
			throw null;
		}
	}
	internal class RemoveNewBadgeEquipmentRequestHandler : DataHandlerBase<RemoveNewBadgeEquipmentRequest, RemoveNewBadgeEquipmentRequestResult>
	{
		protected override bool HandleRequest(RemoveNewBadgeEquipmentRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public RemoveNewBadgeEquipmentRequestHandler()
		{
			throw null;
		}
	}
	internal class SellEquipmentsHandler : DataHandlerBase<SellEquipmentsRequest, DataSellEquipmentsRequestResult>
	{
		protected override bool HandleRequest(SellEquipmentsRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public SellEquipmentsHandler()
		{
			throw null;
		}
	}
	internal class DataHandlerSetNewFeatureState : DataHandlerBase<DataRequestSetNewFeatureState, DataResultSetNewFeatureState>
	{
		protected override bool HandleRequest(DataRequestSetNewFeatureState request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetNewFeatureState()
		{
			throw null;
		}
	}
	internal class FeatureNewWindowShownRequestHandler : DataHandlerBase<FeatureNewWindowShownRequest, FeatureNewWindowShownRequestResult>
	{
		protected override bool HandleRequest(FeatureNewWindowShownRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public FeatureNewWindowShownRequestHandler()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerResetCardFoil : DataHandlerBase<DataRequestResetCardFoil, DataResultResetCardFoil>
	{
		protected override bool HandleRequest(DataRequestResetCardFoil request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerResetCardFoil()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerUpgradeCardFoil : DataHandlerBase<DataRequestUpgradeCardFoil, DataResultUpgradeCardFoil>
	{
		protected override bool HandleRequest(DataRequestUpgradeCardFoil request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerUpgradeCardFoil()
		{
			throw null;
		}
	}
	internal class FragmentSummonRequestHandler : DataHandlerBase<FragmentSummonRequest, FragmentSummonRequestResult>
	{
		protected override bool HandleRequest(FragmentSummonRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public FragmentSummonRequestHandler()
		{
			throw null;
		}
	}
	internal class FuseAlertsShowedRequestHandler : DataHandlerBase<FuseAlertsShowedRequest, FuseAlertsShowedRequestResult>
	{
		protected override bool HandleRequest(FuseAlertsShowedRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public FuseAlertsShowedRequestHandler()
		{
			throw null;
		}
	}
	internal class FuseCardRemoveRequestHandler : DataHandlerBase<FuseCardRemoveRequest, FuseCardRemoveRequestResult>
	{
		protected override bool HandleRequest(FuseCardRemoveRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public FuseCardRemoveRequestHandler()
		{
			throw null;
		}
	}
	internal sealed class FuseCardRequestHandler : DataHandlerBase<FuseCardRequest, FuseCardRequestResult>
	{
		protected override bool HandleRequest(FuseCardRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public FuseCardRequestHandler()
		{
			throw null;
		}
	}
	internal class FuseRefreshRequestHandler : DataHandlerBase<FuseRefreshRequest, FuseRefreshResult>
	{
		protected override bool HandleRequest(FuseRefreshRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public FuseRefreshRequestHandler()
		{
			throw null;
		}
	}
	internal class FuseSelectCardRequestHandler : DataHandlerBase<FuseSelectCardRequest, SelectCardRequestResult>
	{
		protected override bool HandleRequest(FuseSelectCardRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public FuseSelectCardRequestHandler()
		{
			throw null;
		}
	}
	internal class DataHandlerCopyGodsDeck : DataHandlerBase<DataRequestCopyGodsDeck, DataResultCopyGodsDeck>
	{
		protected override bool HandleRequest(DataRequestCopyGodsDeck request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerCopyGodsDeck()
		{
			throw null;
		}
	}
	internal class DataHandlerGodPromote : DataHandlerBase<DataRequestGodPromote, DataRequestResultGodPromote>
	{
		protected override bool HandleRequest(DataRequestGodPromote request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGodPromote()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGodsFoundCardChanged : DataHandlerBase<DataRequestGodsFoundCardChanged, DataResultGodsFoundCardChanged>
	{
		protected override bool HandleRequest(DataRequestGodsFoundCardChanged request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGodsFoundCardChanged()
		{
			throw null;
		}
	}
	internal class DataHandlerGodsLevelUp : DataHandlerBase<DataRequestGodsLevelUp, DataResultGodsLevelUp>
	{
		protected override bool HandleRequest(DataRequestGodsLevelUp request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGodsLevelUp()
		{
			throw null;
		}
	}
	internal class GodsDeckEquipUnEquipCardsRequestHandler : DataHandlerBase<GodsDeckEquipUnEquipRequest, GodsDeckEquipUnEquipRequestResult>
	{
		protected override bool HandleRequest(GodsDeckEquipUnEquipRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public GodsDeckEquipUnEquipCardsRequestHandler()
		{
			throw null;
		}
	}
	internal class DataHandlerGodsSummon : DataHandlerBase<DataRequestGodsSummon, DataResultGodsSummon>
	{
		protected override bool HandleRequest(DataRequestGodsSummon request, IDataRequestContext context)
		{
			throw null;
		}

		private void SetupTutorial(DataRequestGodsSummon request, IDataRequestContext context, List<DataModelItem> rewards, List<ISummonItem> summonItems, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		private void AddItemTutorial(List<IConfigCard> cards, int count, List<DataModelItem> rewards, List<ISummonItem> summonItems, IDataRequestContext context, IGameRandom random)
		{
			throw null;
		}

		private ISummonItem GetNextSummonShards(IDataRequestContext context, IReadOnlyList<string> topPowerIds, IReadOnlyList<ISummonItem> previousItems, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		private SummonGodShardItem GenerateGodShardItem(IDataRequestContext context, IConfigCard configCard, int receivedAmount, IReadOnlyList<ISummonItem> previousItems)
		{
			throw null;
		}

		private bool IsMaxPromote(IDataRequestContext context, DataModelCard card, IReadOnlyList<ISummonItem> items)
		{
			throw null;
		}

		private int GetRandomAmountFromItem(IDataRequestContext context, IConfigGodsSummonItem randomItem, int allShardAmount, IGameRandom random)
		{
			throw null;
		}

		private int GetShardAmount(IDataRequestContext context, string itemId, IReadOnlyList<ISummonItem> items)
		{
			throw null;
		}

		public int GetUnlockPrice(IConfig config, string cardName)
		{
			throw null;
		}

		private int GetUpgradePrice(IConfig config, ConfigEnums.CardTypes cardType, int rank)
		{
			throw null;
		}

		private int GetAllUpgradePrice(IDataRequestContext context, ConfigEnums.CardTypes cardType, int rank)
		{
			throw null;
		}

		public DataHandlerGodsSummon()
		{
			throw null;
		}
	}
	internal class DataHandlerChangeGuildName : DataHandlerBase<DataRequestChangeGuildName, DataResultChangeGuildName>
	{
		protected override bool HandleRequest(DataRequestChangeGuildName request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerChangeGuildName()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildBuyShopItem : DataHandlerBase<DataRequestGuildBuyShopItem, DataResultGuildBuyShopItem>
	{
		protected override bool HandleRequest(DataRequestGuildBuyShopItem request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildBuyShopItem()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildCreate : DataHandlerBase<DataRequestGuildCreate, DataResultGuildCreate>
	{
		protected override bool HandleRequest(DataRequestGuildCreate request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildCreate()
		{
			throw null;
		}
	}
	internal class DataHandlerGuildFragmentsHelp : DataHandlerBase<DataRequestGuildFragmentsHelp, DataResultGuildFragmentsHelp>
	{
		protected override bool HandleRequest(DataRequestGuildFragmentsHelp request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildFragmentsHelp()
		{
			throw null;
		}
	}
	internal class DataHandlerGuildFragmentsHelpClear : DataHandlerBase<DataRequestGuildFragmentsHelpClear, DataResultGuildFragmentsHelpClear>
	{
		protected override bool HandleRequest(DataRequestGuildFragmentsHelpClear request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildFragmentsHelpClear()
		{
			throw null;
		}
	}
	internal class DataHandlerGuildFragmentsHelpReceive : DataHandlerBase<DataRequestGuildFragmentsHelpReceive, DataResultGuildFragmentsHelpReceive>
	{
		protected override bool HandleRequest(DataRequestGuildFragmentsHelpReceive request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildFragmentsHelpReceive()
		{
			throw null;
		}
	}
	internal class DataHandlerGuildFragmentsHelpSpeedUp : DataHandlerBase<DataRequestGuildFragmentsHelpSpeedUp, DataResultGuildFragmentsHelpSpeedUp>
	{
		protected override bool HandleRequest(DataRequestGuildFragmentsHelpSpeedUp request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildFragmentsHelpSpeedUp()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildFragmentsOfflineHelpClear : DataHandlerBase<DataRequestGuildFragmentsOfflineHelpClear, DataResultGuildFragmentsOfflineHelpClear>
	{
		protected override bool HandleRequest(DataRequestGuildFragmentsOfflineHelpClear request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildFragmentsOfflineHelpClear()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildFragmentsOfflineHelpReceive : DataHandlerBase<DataRequestGuildFragmentsOfflineHelpReceive, DataResultGuildFragmentsOfflineHelpReceive>
	{
		protected override bool HandleRequest(DataRequestGuildFragmentsOfflineHelpReceive request, IDataRequestContext context)
		{
			throw null;
		}

		private bool HandleActiveRequest(DataRequestGuildFragmentsOfflineHelpReceive request, IDataRequestContext context)
		{
			throw null;
		}

		private bool HandleExpiredRequest(DataRequestGuildFragmentsOfflineHelpReceive request, IDataRequestContext context)
		{
			throw null;
		}

		private void ApplyLoot(DataRequestGuildFragmentsOfflineHelpReceive request, IDataRequestContext context, List<DataModelItem> loot, IConfigCard cardConfig)
		{
			throw null;
		}

		public DataHandlerGuildFragmentsOfflineHelpReceive()
		{
			throw null;
		}
	}
	internal class DataHandlerGuildFragmentsSend : DataHandlerBase<DataRequestGuildFragmentsSend, DataResultGuildFragmentsSend>
	{
		protected override bool HandleRequest(DataRequestGuildFragmentsSend request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildFragmentsSend()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildJoin : DataHandlerBase<DataRequestGuildJoin, DataResultGuildJoin>
	{
		protected override bool HandleRequest(DataRequestGuildJoin request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildJoin()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildJoinedPopUpShowed : DataHandlerBase<DataRequestGuildJoinedPopUpShowed, DataResultGuildJoinedPopUpShowed>
	{
		protected override bool HandleRequest(DataRequestGuildJoinedPopUpShowed request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildJoinedPopUpShowed()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildKickedPopUpShowed : DataHandlerBase<DataRequestGuildKickedPopUpShowed, DataResultGuildKickedPopUpShowed>
	{
		protected override bool HandleRequest(DataRequestGuildKickedPopUpShowed request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildKickedPopUpShowed()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildLeave : DataHandlerBase<DataRequestGuildLeave, DataResultGuildLeave>
	{
		protected override bool HandleRequest(DataRequestGuildLeave request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildLeave()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildLegendarySunday : DataHandlerBase<DataRequestGuildLegendarySunday, DataResultGuildLegendarySunday>
	{
		protected override bool HandleRequest(DataRequestGuildLegendarySunday request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildLegendarySunday()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildLevelUp : DataHandlerBase<DataRequestGuildLevelUp, DataResultGuildLevelUp>
	{
		protected override bool HandleRequest(DataRequestGuildLevelUp request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildLevelUp()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildQuestsDisableNewAlert : DataHandlerBase<DataRequestGuildQuestDisableNewAlert, DataResultGuildQuestDisableNewAlert>
	{
		protected override bool HandleRequest(DataRequestGuildQuestDisableNewAlert request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildQuestsDisableNewAlert()
		{
			throw null;
		}
	}
	internal class DataHandlerGuildSaveRoleInPlayer : DataHandlerBase<DataRequestGuildSaveRoleInPlayer, DataResultGuildSaveRoleInPlayer>
	{
		protected override bool HandleRequest(DataRequestGuildSaveRoleInPlayer request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildSaveRoleInPlayer()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildShopUpdate : DataHandlerBase<DataRequestGuildShopUpdate, DataResultGuildShopUpdate>
	{
		protected override bool HandleRequest(DataRequestGuildShopUpdate request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildShopUpdate()
		{
			throw null;
		}
	}
	internal class DataHandlerGuildBossChestClaim : DataHandlerBase<DataRequestGuildBossChestClaim, DataResultGuildBossChestClaim>
	{
		protected override bool HandleRequest(DataRequestGuildBossChestClaim request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildBossChestClaim()
		{
			throw null;
		}
	}
	internal class DataHandlerGuildBossDisableAlert : DataHandlerBase<DataRequestGuildBossDisableAlert, DataResultGuildBossDisableAlert>
	{
		protected override bool HandleRequest(DataRequestGuildBossDisableAlert request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildBossDisableAlert()
		{
			throw null;
		}
	}
	internal class DataHandlerGuildBossesStateChanged : DataHandlerBase<DataRequestGuildBossesStateChanged, DataResultGuildBossesStateChanged>
	{
		protected override bool HandleRequest(DataRequestGuildBossesStateChanged request, IDataRequestContext context)
		{
			throw null;
		}

		private void ConvertDamageToChest(DataModelGuildBossDifficulty modelGuildBossDifficulty, bool isKilled, IConfigGuildBossDifficulty configGuildBossDifficulty)
		{
			throw null;
		}

		public DataHandlerGuildBossesStateChanged()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildBossFinishBattle : DataHandlerBase<DataRequestGuildBossFinishBattle, DataResultGuildBossFinishBattle>
	{
		protected override bool HandleRequest(DataRequestGuildBossFinishBattle request, IDataRequestContext context)
		{
			throw null;
		}

		private static Dictionary<string, ICardLevelProgress> AddExpToCardsForBattle(DataRequestGuildBossFinishBattle request, IConfigGuildBossDifficulty bossDifficultyConfig, IDataRequestContext context, ref bool missionTrigger, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public DataHandlerGuildBossFinishBattle()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildBossOpenDifficultyChanged : DataHandlerBase<DataRequestGuildBossOpenDifficultyChanged, DataResultGuildBossOpenDifficultyChanged>
	{
		protected override bool HandleRequest(DataRequestGuildBossOpenDifficultyChanged request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildBossOpenDifficultyChanged()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildBossSpendEnergy : DataHandlerBase<DataRequestGuildBossSpendEnergy, DataResultGuildBossSpendEnergy>
	{
		protected override bool HandleRequest(DataRequestGuildBossSpendEnergy request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildBossSpendEnergy()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildBossStartBattle : DataHandlerBase<DataRequestGuildBossStartBattle, DataResultGuildBossStartBattle>
	{
		protected override bool HandleRequest(DataRequestGuildBossStartBattle request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildBossStartBattle()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildBossUnlockedShow : DataHandlerBase<DataRequestGuildBossUnlockedShow, DataResultGuildBossUnlockedShow>
	{
		protected override bool HandleRequest(DataRequestGuildBossUnlockedShow request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildBossUnlockedShow()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildBossValidateDamages : DataHandlerBase<DataRequestGuildBossValidateDamages, DataResultGuildBossValidateDamages>
	{
		protected override bool HandleRequest(DataRequestGuildBossValidateDamages request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildBossValidateDamages()
		{
			throw null;
		}
	}
	internal class DataHandlerGuildChatClear : DataHandlerBase<DataRequestGuildChatClear, DataResultGuildChatClear>
	{
		protected override bool HandleRequest(DataRequestGuildChatClear request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildChatClear()
		{
			throw null;
		}
	}
	internal class DataHandlerGuildChatSetCloseAnnouncementRevision : DataHandlerBase<DataRequestGuildChatSetCloseAnnouncementRevision, DataResultGuildChatSetCloseAnnouncementRevision>
	{
		protected override bool HandleRequest(DataRequestGuildChatSetCloseAnnouncementRevision request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildChatSetCloseAnnouncementRevision()
		{
			throw null;
		}
	}
	internal class DataHandlerGuildChatSetCursor : DataHandlerBase<DataRequestGuildChatSetCursor, DataResultGuildChatSetCursor>
	{
		protected override bool HandleRequest(DataRequestGuildChatSetCursor request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildChatSetCursor()
		{
			throw null;
		}
	}
	internal class DataHandlerGuildChatSetGuildLastEditTicks : DataHandlerBase<DataRequestGuildChatSetGuildLastEditTicks, DataResultGuildChatSetGuildLastEditTicks>
	{
		protected override bool HandleRequest(DataRequestGuildChatSetGuildLastEditTicks request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildChatSetGuildLastEditTicks()
		{
			throw null;
		}
	}
	internal class DataHandlerGuildChatSetLastReadMessage : DataHandlerBase<DataRequestGuildChatSetLastReadMessage, DataResultGuildChatSetLastReadMessage>
	{
		protected override bool HandleRequest(DataRequestGuildChatSetLastReadMessage request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildChatSetLastReadMessage()
		{
			throw null;
		}
	}
	internal class DataHandlerGuildChatSetReadAnnouncementRevision : DataHandlerBase<DataRequestGuildChatSetReadAnnouncementRevision, DataResultGuildChatSetReadAnnouncementRevision>
	{
		protected override bool HandleRequest(DataRequestGuildChatSetReadAnnouncementRevision request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildChatSetReadAnnouncementRevision()
		{
			throw null;
		}
	}
	internal class DataHandlerGuildChatSetSentMessagesCount : DataHandlerBase<DataRequestGuildChatSetSentMessagesCount, DataResultGuildChatSetSentMessagesCount>
	{
		protected override bool HandleRequest(DataRequestGuildChatSetSentMessagesCount request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildChatSetSentMessagesCount()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildWarChanged : DataHandlerBase<DataRequestGuildWarChanged, DataResultGuildWarChanged>
	{
		protected override bool HandleRequest(DataRequestGuildWarChanged request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildWarChanged()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildWarClaimDailyRewards : DataHandlerBase<DataRequestGuildWarClaimDailyRewards, DataResultGuildWarClaimDailyRewards>
	{
		protected override bool HandleRequest(DataRequestGuildWarClaimDailyRewards request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildWarClaimDailyRewards()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildWarClaimWeeklyRewards : DataHandlerBase<DataRequestGuildWarClaimWeeklyRewards, DataResultGuildWarClaimWeeklyRewards>
	{
		protected override bool HandleRequest(DataRequestGuildWarClaimWeeklyRewards request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildWarClaimWeeklyRewards()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildWarDisableNewWarAlert : DataHandlerBase<DataRequestGuildWarDisableNewWarAlert, DataResultGuildWarDisableNewWarAlert>
	{
		protected override bool HandleRequest(DataRequestGuildWarDisableNewWarAlert request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildWarDisableNewWarAlert()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildWarGodStartBattle : DataHandlerBase<DataRequestGuildWarGodStartBattle, DataResultGuildWarGodStartBattle>
	{
		protected override bool HandleRequest(DataRequestGuildWarGodStartBattle request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildWarGodStartBattle()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildWarStartBattle : DataHandlerBase<DataRequestGuildWarStartBattle, DataResultGuildWarStartBattle>
	{
		protected override bool HandleRequest(DataRequestGuildWarStartBattle request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildWarStartBattle()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildWarUpdateDailyRewards : DataHandlerBase<DataRequestGuildWarUpdateDailyRewards, DataResultGuildWarUpdateDailyRewards>
	{
		protected override bool HandleRequest(DataRequestGuildWarUpdateDailyRewards request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildWarUpdateDailyRewards()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerGuildWarUpdateWeeklyRewards : DataHandlerBase<DataRequestGuildWarUpdateWeeklyRewards, DataResultGuildWarUpdateWeeklyRewards>
	{
		protected override bool HandleRequest(DataRequestGuildWarUpdateWeeklyRewards request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerGuildWarUpdateWeeklyRewards()
		{
			throw null;
		}
	}
	internal class DataHandlerIAPAddPurchase : DataHandlerBase<DataRequestIAPAddPurchase, DataResultIAPAddPurchase>
	{
		protected override bool HandleRequest(DataRequestIAPAddPurchase request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerIAPAddPurchase()
		{
			throw null;
		}
	}
	internal class DataHandlerIAPClearPurchase : DataHandlerBase<DataRequestIAPClearPurchase, DataResultIAPClearPurchase>
	{
		protected override bool HandleRequest(DataRequestIAPClearPurchase request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerIAPClearPurchase()
		{
			throw null;
		}
	}
	public interface IDataContext
	{
		string PlayerId { get; }

		long PlayerTimeCreate { get; }

		DataPlayer PlayerData { get; }

		IConfig Config { get; }

		IDataAnalytics Analytics { get; }

		T GetFeature<T>() where T : IDataFeature;
	}
	public interface IDataRequestContext : IDataContext
	{
		UniTask ProcessHandler<T>(T request, IDataRequest parent, CancellationToken token) where T : class, IDataRequest;
	}
	public interface IDataRequestHandler
	{
		UniTask<bool> HandleRequest(IDataRequest request, IDataRequestContext context, CancellationToken token);
	}
	internal class DataHandlerLiveOpsDisableNewAlert : DataHandlerBase<DataRequestLiveOpsDisableNewAlert, DataResultLiveOpsDisableNewAlert>
	{
		protected override bool HandleRequest(DataRequestLiveOpsDisableNewAlert request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerLiveOpsDisableNewAlert()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerLiveOpsEnd : DataHandlerBase<DataRequestLiveOpsEnd, DataResultLiveOpsEnd>
	{
		protected override bool HandleRequest(DataRequestLiveOpsEnd request, IDataRequestContext context)
		{
			throw null;
		}

		private List<DataModelItem> ExchangeExpiredRewards(IDataRequestContext context, IGameTime time, List<DataModelItem> rewards)
		{
			throw null;
		}

		private bool ExchangeSoftCurrency(IConfigLiveOpsEvent liveOpsConfig, IDataRequestContext context, DataRequestLiveOpsEnd request, out List<DataModelItem> loot)
		{
			throw null;
		}

		private List<DataModelItem> AddMissionsLoot(IConfigLiveOpsEvent liveOpsConfig, IDataRequestContext context, DataPlayer playerData, IGameRandom random)
		{
			throw null;
		}

		public DataHandlerLiveOpsEnd()
		{
			throw null;
		}
	}
	internal class DataHandlerLiveOpsEndedEmptyPopup : DataHandlerAsyncBase<DataRequestLiveOpsEndedEmptyPopup, DataResultLiveOpsEndedEmptyPopup>
	{
		[StructLayout((LayoutKind)3)]
		private struct <HandleRequest>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public IDataRequestContext context;

			public DataRequestLiveOpsEndedEmptyPopup request;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override UniTask<bool> HandleRequest(DataRequestLiveOpsEndedEmptyPopup request, IDataRequestContext context, CancellationToken token)
		{
			throw null;
		}

		public DataHandlerLiveOpsEndedEmptyPopup()
		{
			throw null;
		}
	}
	internal class DataHandlerLiveOpsEndedPopup : DataHandlerAsyncBase<DataRequestLiveOpsEndedPopup, DataResultLiveOpsEndedPopup>
	{
		[StructLayout((LayoutKind)3)]
		private struct <HandleRequest>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public IDataRequestContext context;

			public DataRequestLiveOpsEndedPopup request;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override UniTask<bool> HandleRequest(DataRequestLiveOpsEndedPopup request, IDataRequestContext context, CancellationToken token)
		{
			throw null;
		}

		public DataHandlerLiveOpsEndedPopup()
		{
			throw null;
		}
	}
	internal class DataHandlerLiveOpsRefresh : DataHandlerBase<DataRequestLiveOpsRefresh, DataResultLiveOpsRefresh>
	{
		[StructLayout((LayoutKind)3)]
		private struct <>c__DisplayClass0_0
		{
			public DateTime time;

			public bool isRefresh;

			public DataHandlerLiveOpsRefresh <>4__this;

			public DataPlayer playerData;

			public IDataRequestContext context;

			public DataRequestLiveOpsRefresh request;
		}

		[StructLayout((LayoutKind)3)]
		private struct <>c__DisplayClass0_1
		{
			public KeyValuePair<string, DataModelLiveOps> liveOpsPair;
		}

		[StructLayout((LayoutKind)3)]
		private struct <>c__DisplayClass0_2
		{
			public IConfigLiveOpsEvent liveOpsConfig;

			public bool isChangedState;
		}

		[StructLayout((LayoutKind)3)]
		private struct <>c__DisplayClass0_3
		{
			public DateTime announcementTime;

			public DateTime startTime;

			public LiveOpsStatus status;

			public bool isActiveStatus;

			public DateTime calculatingResultsTime;

			public DateTime endTime;

			public DateTime postLeaderboardTime;
		}

		protected override bool HandleRequest(DataRequestLiveOpsRefresh request, IDataRequestContext context)
		{
			throw null;
		}

		private static bool AllRelatedEventsEnded(IConfigLiveOpsEvent liveOpsConfig, IDataRequestContext context)
		{
			throw null;
		}

		private bool StartEvent(IConfig config, IConfigLiveOpsEvent liveOpsConfig, DataModelLiveOps liveOps)
		{
			throw null;
		}

		private bool ResetEventMissions(DataPlayer playerData, IConfigLiveOpsEvent liveOpsConfig)
		{
			throw null;
		}

		private bool TryTriggerNewbieEvent(IDataContext context, IConfigLiveOpsEvent config, DataModelLiveOps model, Dictionary<string, DataModelLiveOps> liveops)
		{
			throw null;
		}

		public static void SetStatus(DataModelLiveOps liveOps, LiveOpsStatus newStatus, ref bool isChanged)
		{
			throw null;
		}

		private void UpdateShopPacks(IDataRequestContext context, IConfigShop configShop)
		{
			throw null;
		}

		public DataHandlerLiveOpsRefresh()
		{
			throw null;
		}

		private void <HandleRequest>g__UpdateLiveOps|0_0(ref <>c__DisplayClass0_0 P_0, ref <>c__DisplayClass0_1 P_1, ref <>c__DisplayClass0_2 P_2, ref <>c__DisplayClass0_3 P_3)
		{
			throw null;
		}

		private void <HandleRequest>g__UpdateNewbieLiveOps|0_1(ref <>c__DisplayClass0_0 P_0, ref <>c__DisplayClass0_1 P_1, ref <>c__DisplayClass0_2 P_2, ref <>c__DisplayClass0_3 P_3)
		{
			throw null;
		}
	}
	internal class DataHandlerLiveOpsRequest : DataHandlerBase<DataLiveOpsRequest, DataLiveOpsRequestResult>
	{
		protected override bool HandleRequest(DataLiveOpsRequest request, IDataRequestContext context)
		{
			throw null;
		}

		private int GetRandomPoints(List<int> values, List<int> weights, IGameRandom random)
		{
			throw null;
		}

		public DataHandlerLiveOpsRequest()
		{
			throw null;
		}
	}
	internal class DataHandlerLiveOpsSetSeasonShownNewWeekPopUps : DataHandlerBase<DataRequestLiveOpsSetSeasonShownNewWeekPopUps, DataResultLiveOpsSetSeasonShownNewWeekPopUps>
	{
		protected override bool HandleRequest(DataRequestLiveOpsSetSeasonShownNewWeekPopUps request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerLiveOpsSetSeasonShownNewWeekPopUps()
		{
			throw null;
		}
	}
	internal class DataHandlerLiveOpsStartedPopup : DataHandlerBase<DataRequestLiveOpsStartedPopup, DataResultLiveOpsStartedPopup>
	{
		protected override bool HandleRequest(DataRequestLiveOpsStartedPopup request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerLiveOpsStartedPopup()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerOnLogin : DataHandlerBase<DataRequestOnLogin, DataResultOnLogin>
	{
		protected override bool HandleRequest(DataRequestOnLogin request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerOnLogin()
		{
			throw null;
		}
	}
	internal class DataHandlerLuckyBoardSpin : DataHandlerBase<DataRequestLuckyBoardSpin, DataRequestLuckyBoardSpinResult>
	{
		protected override bool HandleRequest(DataRequestLuckyBoardSpin request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerLuckyBoardSpin()
		{
			throw null;
		}
	}
	internal class ClaimRewardLettersRequestHandler : DataHandlerBase<ClaimRewardLettersRequest, ClaimRewardLettersRequestResult>
	{
		protected override bool HandleRequest(ClaimRewardLettersRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public ClaimRewardLettersRequestHandler()
		{
			throw null;
		}
	}
	internal class CreateDynamicLetterHandler : DataHandlerBase<CreateDynamicLetterRequest, CreteDynamicLetterResult>
	{
		protected override bool HandleRequest(CreateDynamicLetterRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CreateDynamicLetterHandler()
		{
			throw null;
		}
	}
	internal class CreatePackageLetterHandler : DataHandlerBase<CreatePackageLetterRequest, CretePackageLetterResult>
	{
		protected override bool HandleRequest(CreatePackageLetterRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public CreatePackageLetterHandler()
		{
			throw null;
		}
	}
	internal class DeleteLettersRequestHandler : DataHandlerBase<DeleteLettersRequest, DeleteLettersRequestResult>
	{
		protected override bool HandleRequest(DeleteLettersRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public DeleteLettersRequestHandler()
		{
			throw null;
		}
	}
	internal class LoadMailConfigRequestHandler : DataHandlerBase<LoadMailConfigRequest, LoadMailConfigRequestResult>
	{
		protected override bool HandleRequest(LoadMailConfigRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public LoadMailConfigRequestHandler()
		{
			throw null;
		}
	}
	internal class ReadLetterRequestHandler : DataHandlerBase<ReadLetterRequest, ReadLetterRequestResult>
	{
		protected override bool HandleRequest(ReadLetterRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public ReadLetterRequestHandler()
		{
			throw null;
		}
	}
	internal class RemoveNewBadgeLettersRequestHandler : DataHandlerBase<RemoveNewBadgeLettersRequest, RemoveNewBadgeLettersRequestResult>
	{
		protected override bool HandleRequest(RemoveNewBadgeLettersRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public RemoveNewBadgeLettersRequestHandler()
		{
			throw null;
		}
	}
	internal class UpdateLettersRequestHandler : DataHandlerBase<UpdateLettersRequest, UpdateLettersRequestResult>
	{
		protected override bool HandleRequest(UpdateLettersRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public UpdateLettersRequestHandler()
		{
			throw null;
		}
	}
	internal class PurchaseMarketItemRequestHandler : DataHandlerBase<PurchaseMarketItemRequest, PurchaseMarketItemRequestResult>
	{
		protected override bool HandleRequest(PurchaseMarketItemRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public PurchaseMarketItemRequestHandler()
		{
			throw null;
		}
	}
	internal class PurchaseMarketSlotRequestHandler : DataHandlerBase<PurchaseMarketSlotRequest, PurchaseMarketSlotRequestResult>
	{
		protected override bool HandleRequest(PurchaseMarketSlotRequest request, IDataRequestContext context)
		{
			throw null;
		}

		private int GetFirstLockSlotId(IDataRequestContext context)
		{
			throw null;
		}

		public PurchaseMarketSlotRequestHandler()
		{
			throw null;
		}
	}
	internal class RefreshMarketLootRequestHandler : DataHandlerBase<RefreshMarketLootRequest, RefreshMarketLootRequestResult>
	{
		protected override bool HandleRequest(RefreshMarketLootRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public RefreshMarketLootRequestHandler()
		{
			throw null;
		}
	}
	internal class RefreshMarketOpenRequestHandler : DataHandlerBase<RefreshMarketOpenRequest, RefreshMarketRequestResult>
	{
		protected override bool HandleRequest(RefreshMarketOpenRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public RefreshMarketOpenRequestHandler()
		{
			throw null;
		}
	}
	internal class DataHandlerCompleteBattlePuzzle : DataHandlerBase<DataRequestCompleteBattlePuzzle, DataResultCompleteBattlePuzzle>
	{
		protected override bool HandleRequest(DataRequestCompleteBattlePuzzle request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerCompleteBattlePuzzle()
		{
			throw null;
		}
	}
	internal class DataHandlerCompleteStartMiniGame : DataHandlerBase<DataRequestCompleteStartMiniGame, DataResultCompleteStartMiniGame>
	{
		protected override bool HandleRequest(DataRequestCompleteStartMiniGame request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerCompleteStartMiniGame()
		{
			throw null;
		}
	}
	internal class DataHandlerMissionUpdate : DataHandlerBase<DataRequestMissionUpdate, DataResultMissionUpdate>
	{
		protected override bool HandleRequest(DataRequestMissionUpdate request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerMissionUpdate()
		{
			throw null;
		}
	}
	internal class MissionCheatCompleteRequestHandler : DataHandlerBase<MissionCheatCompleteRequest, MissionCheatCompleteResult>
	{
		private static DataModelMission GetMission(IEnumerable<DataModelMission> missions, string id)
		{
			throw null;
		}

		protected override bool HandleRequest(MissionCheatCompleteRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public MissionCheatCompleteRequestHandler()
		{
			throw null;
		}
	}
	internal class MissionClaimRequestHandler : DataHandlerBase<MissionClaimRequest, MissionClaimResult>
	{
		private static DataModelMission GetMission(IEnumerable<DataModelMission> missions, string id)
		{
			throw null;
		}

		private static IReadOnlyList<DataModelMission> GetMissions(IEnumerable<DataModelMission> missions, Predicate<DataModelMission> predicate)
		{
			throw null;
		}

		private static bool IsAll(IEnumerable<DataModelMission> missions, Predicate<DataModelMission> predicate)
		{
			throw null;
		}

		private void CheckQuests(IDataRequestContext context, MissionClaimRequest request, DataTypes.MissionType missionType, MissionTrigger resultTrigger, MissionTrigger currentMissionTrigger, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		private void CheckGuildQuests(IDataRequestContext context, MissionClaimRequest request, DataTypes.MissionType missionType, MissionTrigger resultTrigger, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		private void CheckChallenges(IDataRequestContext context, MissionClaimRequest request, DataTypes.MissionType missionType, MissionTrigger resultTrigger, MissionTrigger currentMissionTrigger, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		private void CheckMissions(IDataRequestContext context, MissionClaimRequest request, MissionTrigger resultTrigger, MissionTrigger currentMissionTrigger, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		protected override bool HandleRequest(MissionClaimRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public MissionClaimRequestHandler()
		{
			throw null;
		}
	}
	internal class DataHandlerNotificationsSetIsDisable : DataHandlerBase<DataRequestNotificationsSetIsDisable, DataResultNotificationsSetIsDisable>
	{
		protected override bool HandleRequest(DataRequestNotificationsSetIsDisable requestNotifications, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerNotificationsSetIsDisable()
		{
			throw null;
		}
	}
	internal class DataHandlerNotificationsSetLanguage : DataHandlerBase<DataRequestNotificationsSetLanguage, DataResultNotificationsSetLanguage>
	{
		protected override bool HandleRequest(DataRequestNotificationsSetLanguage requestNotifications, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerNotificationsSetLanguage()
		{
			throw null;
		}
	}
	internal class DataHandlerNotificationsSetPushToken : DataHandlerBase<DataRequestNotificationsSetPushToken, DataResultNotificationsSetPushToken>
	{
		protected override bool HandleRequest(DataRequestNotificationsSetPushToken requestNotifications, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerNotificationsSetPushToken()
		{
			throw null;
		}
	}
	internal class DataHandlerNotificationsUpdateSettings : DataHandlerBase<DataRequestNotificationsUpdateSettings, DataResultNotificationsUpdateSettings>
	{
		protected override bool HandleRequest(DataRequestNotificationsUpdateSettings requestNotifications, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerNotificationsUpdateSettings()
		{
			throw null;
		}
	}
	internal sealed class AddOfferHandler : DataHandlerBase<AddOfferRequest, AddOfferResult>
	{
		protected override bool HandleRequest(AddOfferRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public AddOfferHandler()
		{
			throw null;
		}
	}
	internal class ChangeMultiSelectIndexHandler : DataHandlerBase<ChangeMultiSelectIndexRequest, ChangeMultiSelectIndexRequestResult>
	{
		protected override bool HandleRequest(ChangeMultiSelectIndexRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public ChangeMultiSelectIndexHandler()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerUpdateOffers : DataHandlerBase<DataRequestUpdateOffers, DataResultUpdateOffers>
	{
		protected override bool HandleRequest(DataRequestUpdateOffers request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerUpdateOffers()
		{
			throw null;
		}
	}
	internal class OfferDisableAlertRequestHandler : DataHandlerBase<OfferDisableAlertRequest, OfferDisableAlertRequestResult>
	{
		protected override bool HandleRequest(OfferDisableAlertRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public OfferDisableAlertRequestHandler()
		{
			throw null;
		}
	}
	internal sealed class RemoveOfferHandler : DataHandlerBase<RemoveOfferRequest, RemoveOfferResult>
	{
		protected override bool HandleRequest(RemoveOfferRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public RemoveOfferHandler()
		{
			throw null;
		}
	}
	internal class ShowOffersHandler : DataHandlerBase<ShowOffersRequest, ShowOffersResult>
	{
		private readonly HashSet<string> _displayedOffersIds;

		private readonly HashSet<string> _displayedOffersGroups;

		private readonly List<(IDataOfferActive, bool)> _showQueue;

		private DataPlayer _player;

		private IConfig _config;

		protected override bool HandleRequest(ShowOffersRequest request, IDataRequestContext context)
		{
			throw null;
		}

		private List<string> GetAvailableSeasonSummonWeekPopUpIds(IDataRequestContext context)
		{
			throw null;
		}

		private bool ShouldShowGuildFragmentsPopUp(ShowOffersRequest request)
		{
			throw null;
		}

		private bool ShowShowDailyRewardsPopUp(ShowOffersRequest request)
		{
			throw null;
		}

		private (IReadOnlyList<string>, IReadOnlyList<string>) GetFeatureLiveOpsWindows(IDataRequestContext context, DataTypes.OfferDisplayArea requestDisplayArea)
		{
			throw null;
		}

		private void AddQueue(IDataOfferActive progress, bool isFirstShow)
		{
			throw null;
		}

		private bool IsFirstShow(IDataOfferActive progress)
		{
			throw null;
		}

		private bool IsShowCooldown(IDataOfferActive progress, DateTime serverTime)
		{
			throw null;
		}

		private void SetShowCooldown(IDataOfferActive progress, DateTime serverTime)
		{
			throw null;
		}

		private bool IsShowGrowthFundOffer(IDataOfferActive offerProgress, IDataRequestContext context)
		{
			throw null;
		}

		private bool CheckDisplayArea(DataTypes.OfferDisplayArea configPlace, DataTypes.OfferDisplayArea triggerPlace)
		{
			throw null;
		}

		public ShowOffersHandler()
		{
			throw null;
		}
	}
	internal class DataHandlerSetLastOpenPopupTime : DataHandlerBase<DataRequestSetLastOpenPopupTime, DataResultSetLastOpenPopupTime>
	{
		protected override bool HandleRequest(DataRequestSetLastOpenPopupTime request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetLastOpenPopupTime()
		{
			throw null;
		}
	}
	internal class ClaimGemMineHandler : DataHandlerBase<ClaimGemMineRequest, ClaimGemMineResult>
	{
		protected override bool HandleRequest(ClaimGemMineRequest request, IDataRequestContext context)
		{
			throw null;
		}

		private void ResetTimer(IConfig config, DataPlayer playerData, int addResourceCount, TimeSpan passedTime, DateTime timeNow)
		{
			throw null;
		}

		public ClaimGemMineHandler()
		{
			throw null;
		}
	}
	internal class UpgradeGemMineHandler : DataHandlerBase<UpgradeGemMineRequest, UpgradeGemMineResult>
	{
		protected override bool HandleRequest(UpgradeGemMineRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public UpgradeGemMineHandler()
		{
			throw null;
		}
	}
	internal class EquipUnEquipSlotSparringPitHandler : DataHandlerBase<EquipUnEquipSlotSparringPitRequest, EquipUnEquipSlotSparringPitResult>
	{
		protected override bool HandleRequest(EquipUnEquipSlotSparringPitRequest request, IDataRequestContext context)
		{
			throw null;
		}

		private void TriggerCardGainExp(IDataRequestContext context, EquipUnEquipSlotSparringPitRequest request, IDeckCard card, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		private int GetPitChangedXpCardTimeFromPrevious(DataPlayer dataPlayer, int slotIndex, long nowTicks)
		{
			throw null;
		}

		private int GetPitCardMoveTimeFromPrevious(DataPlayer dataPlayer, int slotIndex, bool isEquip, long nowTicks)
		{
			throw null;
		}

		public EquipUnEquipSlotSparringPitHandler()
		{
			throw null;
		}
	}
	internal class LevelUpCardInSparringPitHandler : DataHandlerBase<LevelUpCardInSparringPitRequest, LevelUpCardInSparringPitResult>
	{
		protected override bool HandleRequest(LevelUpCardInSparringPitRequest request, IDataRequestContext context)
		{
			throw null;
		}

		private int GetPitChangedXpCardTimeFromPrevious(DataPlayer dataPlayer, int slotIndex, long nowTicks)
		{
			throw null;
		}

		public LevelUpCardInSparringPitHandler()
		{
			throw null;
		}
	}
	internal class UpgradeSlotSparringPitHandler : DataHandlerBase<UpgradeSlotSparringPitRequest, UpgradeSlotSparringPitResult>
	{
		protected override bool HandleRequest(UpgradeSlotSparringPitRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public UpgradeSlotSparringPitHandler()
		{
			throw null;
		}
	}
	internal class DataHandlerChangeAvatarIndex : DataHandlerBase<DataRequestChangeAvatarIndex, DataResultChangeAvatarIndex>
	{
		protected override bool HandleRequest(DataRequestChangeAvatarIndex request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerChangeAvatarIndex()
		{
			throw null;
		}
	}
	internal class DataHandlerChangePlayerName : DataHandlerBase<DataRequestChangePlayerName, DataResultChangePlayerName>
	{
		protected override bool HandleRequest(DataRequestChangePlayerName request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerChangePlayerName()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerDisableNewAvatarAlert : DataHandlerBase<DataRequestDisableNewAvatarAlert, DataResultDisableNewAvatarAlert>
	{
		protected override bool HandleRequest(DataRequestDisableNewAvatarAlert request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerDisableNewAvatarAlert()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerPartialProfileLoad : DataHandlerAsyncBase<PartialLoadProfileRequest, PartialLoadProfileResult>
	{
		[StructLayout((LayoutKind)3)]
		private struct <HandleRequest>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public IDataRequestContext context;

			public PartialLoadProfileRequest request;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override UniTask<bool> HandleRequest(PartialLoadProfileRequest request, IDataRequestContext context, CancellationToken token)
		{
			throw null;
		}

		public DataHandlerPartialProfileLoad()
		{
			throw null;
		}
	}
	internal class UpdateProfileRequestHandler : DataHandlerAsyncBase<UpdateProfileRequest, UpdateProfileResult>
	{
		[StructLayout((LayoutKind)3)]
		private struct <HandleRequest>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public IDataRequestContext context;

			public UpdateProfileRequest request;

			public CancellationToken token;

			public UpdateProfileRequestHandler <>4__this;

			private DataPlayer <player>5__2;

			private DungeonsCheckStateRequest <dungeonRequest>5__3;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override UniTask<bool> HandleRequest(UpdateProfileRequest request, IDataRequestContext context, CancellationToken token)
		{
			throw null;
		}

		private void CheckFoilMigration(DataPlayer player, UpdateProfileRequest request)
		{
			throw null;
		}

		public UpdateProfileRequestHandler()
		{
			throw null;
		}
	}
	internal class ValidateProfileRequestHandler : DataHandlerBase<ValidateProfileRequest, ValidateProfileResult>
	{
		protected override bool HandleRequest(ValidateProfileRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public ValidateProfileRequestHandler()
		{
			throw null;
		}
	}
	internal class DataPurchaseRequestOfferHandler : DataPurchaseRequestHandler
	{
		protected override IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetPrice(PurchaseRequestBase inRequest, IDataRequestContext context)
		{
			throw null;
		}

		protected override List<IDataEventBase> ApplyBoughtItems(PurchaseRequestBase inRequest, IDataRequestContext context, IGameTime time)
		{
			throw null;
		}

		private List<IDataEventBase> ApplyItems(PurchaseRequestBase inRequest, IDataRequestContext context, IGameTime time, IGameRandom random)
		{
			throw null;
		}

		protected override IReadOnlyList<IDataModelItem> GetItems(PurchaseRequestBase inRequest, IDataRequestContext context)
		{
			throw null;
		}

		public DataPurchaseRequestOfferHandler()
		{
			throw null;
		}
	}
	internal class DataPurchaseTowerStaminaRequestHandler : DataHandlerBase<DataPurchaseTowerStaminaRequest, DataPurchaseTowerStaminaRequestResult>
	{
		protected override bool HandleRequest(DataPurchaseTowerStaminaRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public DataPurchaseTowerStaminaRequestHandler()
		{
			throw null;
		}
	}
	internal class PurchaseDungeonOpenRequestHandler : DataPurchaseRequestHandler
	{
		protected override IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetPrice(PurchaseRequestBase inRequest, IDataRequestContext context)
		{
			throw null;
		}

		protected override List<IDataEventBase> ApplyBoughtItems(PurchaseRequestBase inRequest, IDataRequestContext context, IGameTime time1)
		{
			throw null;
		}

		public PurchaseDungeonOpenRequestHandler()
		{
			throw null;
		}
	}
	internal abstract class DataPurchaseRequestHandler : DataHandlerBase<PurchaseRequestBase, PurchaseRequestResult>
	{
		protected override bool HandleRequest(PurchaseRequestBase request, IDataRequestContext context)
		{
			throw null;
		}

		protected virtual IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetPrice(PurchaseRequestBase inRequest, IDataRequestContext context)
		{
			throw null;
		}

		protected virtual IReadOnlyList<IDataModelItem> GetItems(PurchaseRequestBase inRequest, IDataRequestContext context)
		{
			throw null;
		}

		protected virtual List<IDataEventBase> ApplyBoughtItems(PurchaseRequestBase inRequest, IDataRequestContext context, IGameTime time)
		{
			throw null;
		}

		protected virtual List<IDataEventBase> ApplyBoughtItemsWithLimits(PurchaseRequestBase inRequest, IDataRequestContext context, IGameRandom random)
		{
			throw null;
		}

		protected DataPurchaseRequestHandler()
		{
			throw null;
		}
	}
	internal class DataHandlerSetRateUsStatus : DataHandlerBase<DataRequestSetRateUsStatus, DataResultSetRateUsStatus>
	{
		protected override bool HandleRequest(DataRequestSetRateUsStatus request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetRateUsStatus()
		{
			throw null;
		}
	}
	internal class DataSubscriptionDailyBoostRequestHandler : DataHandlerBase<DataSubscriptionDailyBoostRequest, DataSubscriptionDailyBoostRequestResult>
	{
		protected override bool HandleRequest(DataSubscriptionDailyBoostRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public DataSubscriptionDailyBoostRequestHandler()
		{
			throw null;
		}
	}
	internal class MixSoulsRequestHandler : DataHandlerBase<MixSoulsRequest, MixSoulsResult>
	{
		protected override bool HandleRequest(MixSoulsRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public MixSoulsRequestHandler()
		{
			throw null;
		}
	}
	internal class UseTemporaryResourceHandler : DataHandlerBase<UseTemporaryResourceRequest, UseTemporaryResourceResult>
	{
		protected override bool HandleRequest(UseTemporaryResourceRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public UseTemporaryResourceHandler()
		{
			throw null;
		}
	}
	internal class ClaimActivityRewardRequestHandler : DataHandlerBase<ClaimActivityRewardRequest, ClaimActivityRewardResult>
	{
		protected override bool HandleRequest(ClaimActivityRewardRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public ClaimActivityRewardRequestHandler()
		{
			throw null;
		}
	}
	internal class ClaimDailyRewardRequestHandler : DataHandlerBase<ClaimDailyRewardRequest, ClaimDailyRewardResult>
	{
		protected override bool HandleRequest(ClaimDailyRewardRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public ClaimDailyRewardRequestHandler()
		{
			throw null;
		}
	}
	internal class DataHandlerSetDontShowPossibleUseCardInFuse : DataHandlerBase<DataRequestSetDontShowPossibleUseCardInFuse, DataResultSetDontShowPossibleUseCardInFuse>
	{
		protected override bool HandleRequest(DataRequestSetDontShowPossibleUseCardInFuse request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetDontShowPossibleUseCardInFuse()
		{
			throw null;
		}
	}
	internal class DataHandlerSetDontShowSacrificeCard3Stars : DataHandlerBase<DataRequestSetDontShowSacrificeCard3Stars, DataResultSetDontShowSacrificeCard3Stars>
	{
		protected override bool HandleRequest(DataRequestSetDontShowSacrificeCard3Stars request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetDontShowSacrificeCard3Stars()
		{
			throw null;
		}
	}
	internal class DataHandlerSetDontShowSacrificeCardSkins : DataHandlerBase<DataRequestSetDontShowSacrificeCardSkins, DataResultSetDontShowSacrificeCardSkins>
	{
		protected override bool HandleRequest(DataRequestSetDontShowSacrificeCardSkins request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetDontShowSacrificeCardSkins()
		{
			throw null;
		}
	}
	internal class DataHandlerSetDontShowSacrificeCardTrait : DataHandlerBase<DataRequestSetDontShowSacrificeCardTrait, DataResultSetDontShowSacrificeCardTrait>
	{
		protected override bool HandleRequest(DataRequestSetDontShowSacrificeCardTrait request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetDontShowSacrificeCardTrait()
		{
			throw null;
		}
	}
	internal class DataHandlerSetDontShowSacrificeCardWithEquipments : DataHandlerBase<DataRequestSetDontShowSacrificeCardWithEquipments, DataResultSetDontShowSacrificeCardWithEquipments>
	{
		protected override bool HandleRequest(DataRequestSetDontShowSacrificeCardWithEquipments request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetDontShowSacrificeCardWithEquipments()
		{
			throw null;
		}
	}
	internal class DataHandlerSetDontShowSacrificeCardWithFoil : DataHandlerBase<DataRequestSetDontShowSacrificeCardWithFoil, DataResultSetDontShowSacrificeCardWithFoil>
	{
		protected override bool HandleRequest(DataRequestSetDontShowSacrificeCardWithFoil request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetDontShowSacrificeCardWithFoil()
		{
			throw null;
		}
	}
	internal class DataHandlerSetEquipmentUpgradeOption : DataHandlerBase<DataRequestSetEquipmentUpgradeOption, DataResultSetEquipmentUpgradeOption>
	{
		protected override bool HandleRequest(DataRequestSetEquipmentUpgradeOption request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetEquipmentUpgradeOption()
		{
			throw null;
		}
	}
	internal class DataHandlerSetIsPriorityFastSacrificeBrews : DataHandlerBase<DataRequestSetIsPriorityFastSacrificeBrews, DataResultSetIsPriorityFastSacrificeBrews>
	{
		protected override bool HandleRequest(DataRequestSetIsPriorityFastSacrificeBrews request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetIsPriorityFastSacrificeBrews()
		{
			throw null;
		}
	}
	internal class DataHandlerSetIsUsingFastSacrificeEpicCards : DataHandlerBase<DataRequestSetIsUsingFastSacrificeEpicCards, DataResultSetIsUsingFastSacrificeEpicCards>
	{
		protected override bool HandleRequest(DataRequestSetIsUsingFastSacrificeEpicCards request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetIsUsingFastSacrificeEpicCards()
		{
			throw null;
		}
	}
	internal class DataHandlerSetIsUsingFastSacrificeRareCards : DataHandlerBase<DataRequestSetIsUsingFastSacrificeRareCards, DataResultSetIsUsingFastSacrificeRareCards>
	{
		protected override bool HandleRequest(DataRequestSetIsUsingFastSacrificeRareCards request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetIsUsingFastSacrificeRareCards()
		{
			throw null;
		}
	}
	internal class DataHandlerUpdateShopPacks : DataHandlerBase<DataRequestUpdateShopPacks, DataResultUpdateShopPacks>
	{
		protected override bool HandleRequest(DataRequestUpdateShopPacks request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerUpdateShopPacks()
		{
			throw null;
		}
	}
	internal class DisableShopAlertsRequestHandler : DataHandlerBase<DisableShopAlertsRequest, DisableShopAlertsRequestResult>
	{
		protected override bool HandleRequest(DisableShopAlertsRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public DisableShopAlertsRequestHandler()
		{
			throw null;
		}
	}
	internal class PurchaseShopRewardRequestHandler : DataHandlerBase<PurchaseShopRewardRequest, PurchaseShopRewardRequestResult>
	{
		protected override bool HandleRequest(PurchaseShopRewardRequest request, IDataRequestContext context)
		{
			throw null;
		}

		private void CheckPacksStock(IConfigShopPack config, PurchaseShopRewardRequest request, IDataRequestContext context)
		{
			throw null;
		}

		private static DateTime DateTimeFindNextDay(DayOfWeek value, DateTime startTime)
		{
			throw null;
		}

		private static DateTime GetNextMonthly(DateTime startTime)
		{
			throw null;
		}

		private bool IsStamina(IDataModelItem dataModelItem)
		{
			throw null;
		}

		private IEnumerable<IDataModelItem> GetLoot(PurchaseShopRewardRequest request, IDataRequestContext context, IConfigShopPack config)
		{
			throw null;
		}

		private IEnumerable<DataModelItem> GenerateLoot(IGameItemGroup gameItemGroup, IConfig config, int amount, int rank, IGameRandom random)
		{
			throw null;
		}

		public PurchaseShopRewardRequestHandler()
		{
			throw null;
		}
	}
	internal class SetStatisticsValueHandler : DataHandlerBase<SetStatisticsValueRequest, SetStatisticsValueResult>
	{
		protected override bool HandleRequest(SetStatisticsValueRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public SetStatisticsValueHandler()
		{
			throw null;
		}
	}
	internal class SummonCardRequestHandler : DataHandlerBase<SummonCardRequest, SummonCardResult>
	{
		protected override bool HandleRequest(SummonCardRequest request, IDataRequestContext context)
		{
			throw null;
		}

		private bool SpendChipsAndGems(DataFeatureSummon featureSummon, SummonCardRequest request, IDataRequestContext context, int summonAmount, SourceData source)
		{
			throw null;
		}

		private bool SpendGems(DataFeatureSummon featureSummon, SummonCardRequest request, IDataRequestContext context, int summonAmount, SourceData source)
		{
			throw null;
		}

		private List<DataModelItem> SummonTutorial(SummonCardRequest request, IDataRequestContext context, List<SummonCardItem> summonItems, List<string> badConfigs, IReadOnlyList<IDataLootConfig> tutorialStageResultLoot, ref bool triggerMission, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		private List<DataModelItem> SummonSimple(DataFeatureLiveOps featureLiveOps, SummonCardRequest request, IDataRequestContext context, List<SummonCardItem> summonItems, List<string> badConfigs, ref bool triggerMission, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public SummonCardRequestHandler()
		{
			throw null;
		}
	}
	internal class SummonLiveOpsClaimRewardRequestHandler : DataHandlerBase<SummonLiveOpsClaimRewardRequest, SummonLiveOpsClaimRewardRequestResult>
	{
		protected override bool HandleRequest(SummonLiveOpsClaimRewardRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public SummonLiveOpsClaimRewardRequestHandler()
		{
			throw null;
		}
	}
	internal class DataHandlerTempleRaidingDestroyCell : DataHandlerBase<DataRequestTempleRaidingDestroyCell, DataResultTempleRaidingDestroyCell>
	{
		protected override bool HandleRequest(DataRequestTempleRaidingDestroyCell request, IDataRequestContext context)
		{
			throw null;
		}

		private void SendEvent(IDataEventTempleRaiding.EventType type, IDataEventTempleRaiding.TileContent content, DataRequestTempleRaidingDestroyCell request, IDataModelTempleRaiding data, IConfigTempleRaiding templeConfig)
		{
			throw null;
		}

		private void GenerateRandomLoot(DataRequestTempleRaidingDestroyCell request, IDataRequestContext context, IConfigTempleRaiding templeConfig, IGameRandom random, IGameTime time, SourceData source)
		{
			throw null;
		}

		public DataHandlerTempleRaidingDestroyCell()
		{
			throw null;
		}
	}
	internal class DataHandlerTempleRaidingInitState : DataHandlerBase<DataRequestTempleRaidingInitState, DataResultTempleRaidingInitState>
	{
		private sealed class <GetItems>d__3 : IEnumerable<RectInt>, IEnumerable, IEnumerator<RectInt>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private RectInt <>2__current;

			private int <>l__initialThreadId;

			private Vector2Int[] positions;

			public Vector2Int[] <>3__positions;

			private Vector2Int[] size;

			public Vector2Int[] <>3__size;

			private int <length>5__2;

			private int <i>5__3;

			RectInt IEnumerator<RectInt>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetItems>d__3(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<RectInt> IEnumerable<RectInt>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		protected override bool HandleRequest(DataRequestTempleRaidingInitState request, IDataRequestContext context)
		{
			throw null;
		}

		private void ApplyReward(DataRequestTempleRaidingInitState request, IDataRequestContext context, IConfigTempleRaiding templeConfig, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		private void GenerateNextStage(DataRequestTempleRaidingInitState request, IDataRequestContext context, IConfigTempleRaiding templeConfig, IGameRandom random)
		{
			throw null;
		}

		private IEnumerable<RectInt> GetItems(Vector2Int[] positions, Vector2Int[] size)
		{
			throw null;
		}

		public DataHandlerTempleRaidingInitState()
		{
			throw null;
		}
	}
	internal class RectPlacement
	{
		private readonly int _limit;

		private readonly Vector2Int _size;

		private readonly Vector2Int[] _items;

		private readonly Vector2Int _step;

		private readonly IReadOnlyList<bool> _field;

		private int _counter;

		public RectPlacement(Vector2Int size, Vector2Int[] items, int limit, IGameRandom random, IReadOnlyList<bool> field = null)
		{
			throw null;
		}

		public Vector2Int[] GetRandomPlacement(IGameRandom random)
		{
			throw null;
		}

		public Vector2Int[] ShufflePlacement(IEnumerable<Vector2Int> positions, IGameRandom random)
		{
			throw null;
		}

		private Vector2Int[] FindPlacements()
		{
			throw null;
		}

		private bool TryPlaceRectangles(int[] field, int index, ref Vector2Int[] currentPlacement)
		{
			throw null;
		}

		private bool CanPlace(int[] field, Vector2Int item, int startX, int startY)
		{
			throw null;
		}

		private void Place(int[] field, Vector2Int item, int startX, int startY, bool set)
		{
			throw null;
		}

		private bool CheckField(Vector2Int position, Vector2Int size)
		{
			throw null;
		}
	}
	internal class DataHandlerTempleRaidingReshuffle : DataHandlerBase<DataRequestTempleRaidingReshuffle, DataResultTempleRaidingReshuffle>
	{
		protected override bool HandleRequest(DataRequestTempleRaidingReshuffle request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerTempleRaidingReshuffle()
		{
			throw null;
		}
	}
	internal class TempleRaidingAdRewardRequestHandler : DataHandlerBase<TempleRaidingAdRewardRequest, TempleRaidingAdRewardResult>
	{
		protected override bool HandleRequest(TempleRaidingAdRewardRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public TempleRaidingAdRewardRequestHandler()
		{
			throw null;
		}
	}
	internal class DataHandlerTestSaveCollections : DataHandlerAsyncBase<DataRequestTestSaveCollections, DataResultTestSaveCollections>
	{
		[StructLayout((LayoutKind)3)]
		private struct <HandleRequest>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public IDataRequestContext context;

			public DataRequestTestSaveCollections request;

			public CancellationToken token;

			public DataHandlerTestSaveCollections <>4__this;

			private DataPlayer <playerData>5__2;

			private List<(IDataRequest, Dictionary<string, string>)>.Enumerator <>7__wrap2;

			private (IDataRequest, Dictionary<string, string>) <requestData>5__4;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override UniTask<bool> HandleRequest(DataRequestTestSaveCollections request, IDataRequestContext context, CancellationToken token)
		{
			throw null;
		}

		private void DispatchEvents(IDataRequest request)
		{
			throw null;
		}

		private void CompareResources(IReadOnlyDictionary<string, Collection> inputCollections, IReadOnlyDictionary<string, Collection> playerCollections, string requestId)
		{
			throw null;
		}

		private void CompareStatistics(IReadOnlyDictionary<string, Collection> inputCollections, IReadOnlyDictionary<string, Collection> playerCollections, string requestId)
		{
			throw null;
		}

		private void CompareTimers(IReadOnlyDictionary<string, Collection> inputCollections, IReadOnlyDictionary<string, Collection> playerCollections, string requestId)
		{
			throw null;
		}

		private void CompareCards(IReadOnlyDictionary<string, Collection> inputCollections, IReadOnlyDictionary<string, Collection> playerCollections, string requestId)
		{
			throw null;
		}

		private void CompareEquipments(IReadOnlyDictionary<string, Collection> inputCollections, IReadOnlyDictionary<string, Collection> playerCollections, string requestId)
		{
			throw null;
		}

		private void CompareGods(IReadOnlyDictionary<string, Collection> inputCollections, IReadOnlyDictionary<string, Collection> playerCollections, string requestId)
		{
			throw null;
		}

		private void CompareArena(IReadOnlyDictionary<string, Collection> inputCollections, IReadOnlyDictionary<string, Collection> playerCollections, string requestId)
		{
			throw null;
		}

		private void CompareTraits(IReadOnlyDictionary<string, Collection> inputCollections, IReadOnlyDictionary<string, Collection> playerCollections, string requestId)
		{
			throw null;
		}

		private void CompareMissions(IReadOnlyDictionary<string, Collection> inputCollections, IReadOnlyDictionary<string, Collection> playerCollections, string requestId)
		{
			throw null;
		}

		private T GetData<T>(Collection collection, string key)
		{
			throw null;
		}

		public DataHandlerTestSaveCollections()
		{
			throw null;
		}
	}
	internal class DataHandlerSetTimer : DataHandlerBase<DataRequestSetTimer, DataResultSetTimer>
	{
		protected override bool HandleRequest(DataRequestSetTimer request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetTimer()
		{
			throw null;
		}
	}
	internal class DataHandlerUpdateCircleTimer : DataHandlerBase<DataRequestUpdateCircleTimer, DataResultUpdateCircleTimer>
	{
		protected override bool HandleRequest(DataRequestUpdateCircleTimer request, IDataRequestContext context)
		{
			throw null;
		}

		private void UpdateGodsTopStatistics(IDataRequestContext context, DataPlayer player, IGameRandom random)
		{
			throw null;
		}

		public DataHandlerUpdateCircleTimer()
		{
			throw null;
		}
	}
	internal class DataHandlerUpdateResourceTimers : DataHandlerBase<DataRequestUpdateResourceTimer, DataResultUpdateResourceTimer>
	{
		protected override bool HandleRequest(DataRequestUpdateResourceTimer request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerUpdateResourceTimers()
		{
			throw null;
		}
	}
	internal class UpdateServerCheatTimeShiftHandler : DataHandlerAsyncBase<UpdateServerCheatTimeShiftRequest, UpdateServerCheatTimeShiftResult>
	{
		[StructLayout((LayoutKind)3)]
		private struct <HandleRequest>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public IDataRequestContext context;

			public UpdateServerCheatTimeShiftRequest request;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override UniTask<bool> HandleRequest(UpdateServerCheatTimeShiftRequest request, IDataRequestContext context, CancellationToken token)
		{
			throw null;
		}

		public UpdateServerCheatTimeShiftHandler()
		{
			throw null;
		}
	}
	internal class DataHandlerTowerSetShownOpenPopupState : DataHandlerBase<DataRequestTowerSetShownOpenPopupState, DataResulTowerSetShownOpenPopupState>
	{
		protected override bool HandleRequest(DataRequestTowerSetShownOpenPopupState request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerTowerSetShownOpenPopupState()
		{
			throw null;
		}
	}
	internal class TowerEventCheckpointClearedRequestHandler : DataHandlerBase<TowerCheckpointClearedRequest, TowerCheckpointClearedResult>
	{
		protected override bool HandleRequest(TowerCheckpointClearedRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public TowerEventCheckpointClearedRequestHandler()
		{
			throw null;
		}
	}
	internal class TowerFinishBattleRequestHandler : DataHandlerBase<TowerFinishBattleRequest, TowerFinishBattleResult>
	{
		protected override bool HandleRequest(TowerFinishBattleRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public TowerFinishBattleRequestHandler()
		{
			throw null;
		}
	}
	internal class TowerStartBattleRequestHandler : DataHandlerBase<TowerStartBattleRequest, TowerStartBattleResult>
	{
		protected override bool HandleRequest(TowerStartBattleRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public TowerStartBattleRequestHandler()
		{
			throw null;
		}
	}
	internal class TownHallUpgradeRequestHandler : DataHandlerBase<TownHallUpgradeRequest, TownHallUpgradeResult>
	{
		protected override bool HandleRequest(TownHallUpgradeRequest upgradeRequest, IDataRequestContext context)
		{
			throw null;
		}

		public TownHallUpgradeRequestHandler()
		{
			throw null;
		}
	}
	internal class DataHandlerTraitLevelUp : DataHandlerBase<DataRequestTraitLevelUp, DataResultTraitLevelUp>
	{
		protected override bool HandleRequest(DataRequestTraitLevelUp request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerTraitLevelUp()
		{
			throw null;
		}
	}
	internal class DataTrophyRoadClaimBonusRequestHandler : DataHandlerBase<DataTrophyRoadClaimBonusRequest, DataTrophyRoadClaimBonusRequestResult>
	{
		protected override bool HandleRequest(DataTrophyRoadClaimBonusRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public DataTrophyRoadClaimBonusRequestHandler()
		{
			throw null;
		}
	}
	internal sealed class DataTrophyRoadUpdateRequestHandler : DataHandlerBase<DataTrophyRoadUpdateRequest, DataTrophyRoadUpdateRequestResult>
	{
		protected override bool HandleRequest(DataTrophyRoadUpdateRequest request, IDataRequestContext context)
		{
			throw null;
		}

		public DataTrophyRoadUpdateRequestHandler()
		{
			throw null;
		}
	}
	internal class DataHandlerTutorialCheatComplete : DataHandlerBase<DataRequestTutorialCheatComplete, DataResultTutorialCheatComplete>
	{
		protected override bool HandleRequest(DataRequestTutorialCheatComplete request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerTutorialCheatComplete()
		{
			throw null;
		}
	}
	internal class DataHandlerTutorialReceiveResources : DataHandlerBase<DataRequestTutorialReceiveResources, DataResultTutorialReceiveResources>
	{
		protected override bool HandleRequest(DataRequestTutorialReceiveResources request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerTutorialReceiveResources()
		{
			throw null;
		}
	}
	internal class DataHandlerTutorialSet : DataHandlerBase<DataRequestTutorialSet, DataResultTutorialSet>
	{
		protected override bool HandleRequest(DataRequestTutorialSet request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerTutorialSet()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerTutorialStage20 : DataHandlerBase<DataRequestTutorialStage20, DataResultTutorialReceiveLoot>
	{
		protected override bool HandleRequest(DataRequestTutorialStage20 request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerTutorialStage20()
		{
			throw null;
		}
	}
	internal sealed class DataHandlerSetUnlockFeatureState : DataHandlerBase<DataRequestSetUnlockFeatureState, DataResultSetUnlockFeatureState>
	{
		protected override bool HandleRequest(DataRequestSetUnlockFeatureState request, IDataRequestContext context)
		{
			throw null;
		}

		public DataHandlerSetUnlockFeatureState()
		{
			throw null;
		}
	}
	internal class DataHandlerWheelOfFortuneSpin : DataHandlerBase<DataRequestWheelOfFortuneSpin, WheelOfFortuneSpinResult>
	{
		protected override bool HandleRequest(DataRequestWheelOfFortuneSpin request, IDataRequestContext context)
		{
			throw null;
		}

		private int GetRandomReward(IReadOnlyList<IConfigWheelOfFortuneItem> rewardsConfig, IGameRandom random)
		{
			throw null;
		}

		public DataHandlerWheelOfFortuneSpin()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataModelAdRewards : DataModelBase, IDataModelAdRewards
	{
		public Dictionary<string, int> rewardCategories;

		public Dictionary<string, DataModelAdRewardsPlaceCategory> PlaceCategories
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredInt Counter
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredInt TowerCounter
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<string, int> RewardCategories
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, IDataModelAdRewardsPlaceCategory> IDataModelAdRewards.Places
		{
			get
			{
				throw null;
			}
		}

		int IDataModelAdRewards.Counter
		{
			get
			{
				throw null;
			}
		}

		int IDataModelAdRewards.TowerCounter
		{
			get
			{
				throw null;
			}
		}

		public IDictionary<string, int> RewardCategoriesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<string, DataModelAdRewardsPlaceCategory> PlaceCategoriesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int CounterProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int TowerCounterProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelAdRewards()
		{
			throw null;
		}

		public void ResetDay()
		{
			throw null;
		}

		public void ResetConsecutive()
		{
			throw null;
		}

		public void ResetTowerCounter()
		{
			throw null;
		}

		public void CooldownTowerCounter()
		{
			throw null;
		}
	}
	public class DataModelAdRewardsPlaceCategory : DataModelBase, IDataModelAdRewardsPlaceCategory
	{
		public ObscuredInt DayCount
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredInt ConsecutiveCount
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredInt TotalCount
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredLong CooldownTime
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		int IDataModelAdRewardsPlaceCategory.DayCount
		{
			get
			{
				throw null;
			}
		}

		int IDataModelAdRewardsPlaceCategory.ConsecutiveCount
		{
			get
			{
				throw null;
			}
		}

		int IDataModelAdRewardsPlaceCategory.TotalCount
		{
			get
			{
				throw null;
			}
		}

		long IDataModelAdRewardsPlaceCategory.CooldownTime
		{
			get
			{
				throw null;
			}
		}

		public int DayCountProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int ConsecutiveCountProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int TotalCountProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long CooldownTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelAdRewardsPlaceCategory()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataModelArenaGuildInfo : DataModelBase, IDataModelArenaGuildInfo
	{
		internal string id;

		internal string name;

		internal string avatarUrl;

		string IDataModelArenaGuildInfo.Id
		{
			get
			{
				throw null;
			}
		}

		string IDataModelArenaGuildInfo.Name
		{
			get
			{
				throw null;
			}
		}

		string IDataModelArenaGuildInfo.AvatarUrl
		{
			get
			{
				throw null;
			}
		}

		public string idProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string nameProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string avatarUrlProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelArenaGuildInfo()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelArenaLog : DataModelBase, IDataModelArenaLog
	{
		internal DataArenaLogType type;

		internal ObscuredBool isWin;

		internal ObscuredInt cupsDelta;

		internal DataModelArenaPlayer enemy;

		internal DataModelArenaGuildInfo guildInfo;

		internal ObscuredLong time;

		private NetworkGuildInfo _guildInfo;

		private DataModelArenaGuildInfo _oldGuildInfo;

		bool IDataModelArenaLog.IsWin
		{
			get
			{
				throw null;
			}
		}

		DateTime IDataModelArenaLog.Time
		{
			get
			{
				throw null;
			}
		}

		DataArenaLogType IDataModelArenaLog.Type
		{
			get
			{
				throw null;
			}
		}

		int IDataModelArenaLog.CupsDelta
		{
			get
			{
				throw null;
			}
		}

		IDataModelArenaPlayer IDataModelArenaLog.Enemy
		{
			get
			{
				throw null;
			}
		}

		NetworkGuildInfo IDataModelArenaLog.GuildInfo
		{
			get
			{
				throw null;
			}
		}

		public int typeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isWinProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int cupsDeltaProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelArenaPlayer enemyProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelArenaGuildInfo guildInfoProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long timeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public override string ToString()
		{
			throw null;
		}

		public void UpdateGuildInfo(NetworkGuildInfo newGuildInfo)
		{
			throw null;
		}

		public bool IsEquals(DataModelArenaLog other)
		{
			throw null;
		}

		public DataModelArenaLog()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelArenaPlayer : DataModelBase, IDataModelArenaPlayer
	{
		internal string id;

		internal string name;

		internal string avatar;

		internal ObscuredInt rank;

		internal ObscuredInt position;

		internal ObscuredBool bot;

		public ObscuredInt cups;

		internal DataTypes.Leagues league;

		internal Dictionary<ConfigEnums.FractionType, ObscuredInt> faction;

		internal List<DataModelCard> cardsAttackData;

		internal List<DataModelCard> cardsDefendData;

		public ObscuredInt deckPowerDefend;

		public ObscuredInt historicalDeckPower;

		public ObscuredBool isDefendTime;

		public DataTypes.PlayerDifficulty difficulty;

		private ObscuredLong lastSyncTime;

		private ObscuredBool subscription;

		private List<DataModelCardClass> cardClasses;

		private List<DataModelTrait> traits;

		private Dictionary<string, List<NetworkPlayerDeckCardSkin>> cardSkins;

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public int Cups
		{
			get
			{
				throw null;
			}
		}

		public int Rank
		{
			get
			{
				throw null;
			}
		}

		public string Name
		{
			get
			{
				throw null;
			}
		}

		public string Avatar
		{
			get
			{
				throw null;
			}
		}

		public bool IsDefendTime
		{
			get
			{
				throw null;
			}
		}

		public int Position
		{
			get
			{
				throw null;
			}
		}

		public DataTypes.Leagues League
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<ConfigEnums.FractionType, int> Faction
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<ConfigEnums.CardClassType, int> CardClasses
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<string, int> Traits
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<string, List<NetworkPlayerDeckCardSkin>> CardSkins
		{
			get
			{
				throw null;
			}
		}

		public long LastSyncTime
		{
			get
			{
				throw null;
			}
		}

		public long TimeServer
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> Cards0
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> Cards1
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> Cards2
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> CardsGods0
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> CardsGods1
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> CardsGods2
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		private float[] AltarsMultipliers
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsSubscription
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> CardsAttackData
		{
			get
			{
				throw null;
			}
		}

		public int DeckPowerDefend
		{
			get
			{
				throw null;
			}
		}

		public int HistoricalDeckPower
		{
			get
			{
				throw null;
			}
		}

		public bool Bot
		{
			get
			{
				throw null;
			}
		}

		public DataTypes.PlayerDifficulty Difficulty
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> CardsDefendData
		{
			get
			{
				throw null;
			}
		}

		public string idProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string nameProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string avatarProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int rankProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int positionProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool botProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int cupsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int leagueProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<int, int> factionProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelCard> cardsAttackDataProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelCard> cardsDefendDataProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int deckPowerDefendProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int historicalDeckPowerProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isDefendTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int difficultyProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long lastSyncTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool subscriptionProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelCardClass> cardClassesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelTrait> traitsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, List<NetworkPlayerDeckCardSkin>> cardSkinsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		internal void Update(DataModelArenaPlayer enemyInfo, bool setAttack, bool setDefend)
		{
			throw null;
		}

		public void LoadDecks(IReadOnlyList<string> deckIds, IReadOnlyList<NetworkPlayerDeck> decks)
		{
			throw null;
		}

		private void LoadTraits(List<NetworkPlayerDeck> decks)
		{
			throw null;
		}

		private void LoadCardSkins(List<NetworkPlayerDeck> decks)
		{
			throw null;
		}

		public float GetAltarsMultiplier(DataTypes.CardPropertyMultiplierType multiplierType)
		{
			throw null;
		}

		public int GetTraitLevel(IConfigCard card, string cardId)
		{
			throw null;
		}

		public bool Equals(IDataModelArenaPlayer other)
		{
			throw null;
		}

		public void OnDeserializingMethod(StreamingContext context)
		{
			throw null;
		}

		public DataModelArenaPlayer()
		{
			throw null;
		}
	}
	public class BattleDataCardEffect : IBattleDataCardEffect
	{
		public string TargetCardId
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsTargetCardEnemy
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string SourceCardId
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public List<string> Tags
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public BattleDataCardEffect(string targetCardId, bool isTargetCardEnemy, string sourceCardId, List<string> tags)
		{
			throw null;
		}
	}
	public class BattleDataDeadResult : IBattleDataDeadResult
	{
		public string CardConfigId
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<string> LastAttackingCardTags
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int TurnWhenDied
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public BattleDataDeadResult(string cardConfigId, IReadOnlyList<string> lastAttackingCardTags, int turnWhenDied)
		{
			throw null;
		}
	}
	[Serializable]
	public class DataModelCardClass : DataModelBase, IDataModelCardClass
	{
		internal ObscuredInt classId;

		internal ObscuredInt level;

		public int ClassId
		{
			get
			{
				throw null;
			}
		}

		public int Level
		{
			get
			{
				throw null;
			}
		}

		public int classIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int levelProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelCardClass()
		{
			throw null;
		}

		public DataModelCardClass(int classId, int level)
		{
			throw null;
		}
	}
	[Serializable]
	public class DataRootModelCardClasses : DataRootModelBase, IDataModelCardClasses
	{
		internal List<DataModelCardClass> cardClasses;

		public IReadOnlyList<IDataModelCardClass> CardClasses
		{
			get
			{
				throw null;
			}
		}

		public List<DataModelCardClass> cardClassesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int GetCardClassLevel(ConfigEnums.CardClassType classType)
		{
			throw null;
		}

		public DataRootModelCardClasses()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelCardSkin : DataModelBase, IDataModelCardSkin
	{
		private ObscuredString skinId;

		private ObscuredInt level;

		private ObscuredString attachedCardId;

		private bool isSelected;

		public string SkinId
		{
			get
			{
				throw null;
			}
		}

		public int Level
		{
			get
			{
				throw null;
			}
		}

		public string AttachedCardId
		{
			get
			{
				throw null;
			}
		}

		public bool IsSelected
		{
			get
			{
				throw null;
			}
		}

		public string SkinIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int LevelProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string AttachedCardIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsSelectedProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelCardSkin()
		{
			throw null;
		}

		public DataModelCardSkin(string skinId)
		{
			throw null;
		}

		internal void UpgradeLevel()
		{
			throw null;
		}

		internal void SetLevel(int newLevel)
		{
			throw null;
		}

		internal void ResetSkin()
		{
			throw null;
		}

		internal void AttachCard(string cardId)
		{
			throw null;
		}

		internal void Select(bool state)
		{
			throw null;
		}
	}
	[Serializable]
	public abstract class DataModelBase
	{
		public virtual bool Validate()
		{
			throw null;
		}

		protected DataModelBase()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelCard : DataModelBase, IDataModelCard
	{
		private IConfigCard _configCard;

		string IDataModelCard.Id
		{
			get
			{
				throw null;
			}
		}

		string IDataModelCard.ConfigId
		{
			get
			{
				throw null;
			}
		}

		int IDataModelCard.Exp
		{
			get
			{
				throw null;
			}
		}

		int IDataModelCard.Rank
		{
			get
			{
				throw null;
			}
		}

		int IDataModelCard.Level
		{
			get
			{
				throw null;
			}
		}

		int IDataModelCard.Ascension
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<int> IDataModelCard.AbilityLevels
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelEquipment> IDataModelCard.Equipments
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelCard.IsOld
		{
			get
			{
				throw null;
			}
		}

		int IDataModelCard.FoilLevel
		{
			get
			{
				throw null;
			}
		}

		string IDataModelCard.FQTN
		{
			get
			{
				throw null;
			}
		}

		public string id
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string configId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ObscuredInt foilLevel
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ObscuredString fqtn
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ObscuredBool isOld
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ObscuredInt exp
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ObscuredInt level
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ObscuredInt rank
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ObscuredInt ascension
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<ObscuredInt> abilities
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelEquipment> equipments
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IConfigCard ConfigCard
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string idProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string configIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isFoilProtoObsolete
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string fqtnProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isOldProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int expProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int levelProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int rankProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int ascensionProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IList<int> abilitiesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelEquipment> equipmentsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int foilLevelProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelCard()
		{
			throw null;
		}

		public DataModelCard(string configId, string id, bool isSetRank = true)
		{
			throw null;
		}

		public DataModelCard(IConfigCard configCard, string configId, string id, bool isSetRank = true)
		{
			throw null;
		}

		public DataModelCard(IDataModelCard model)
		{
			throw null;
		}

		public DataModelCard(string id, string configId, bool isOld, int exp, int level, int rank, int ascension, string fqtn, int foilLevel, List<ObscuredInt> abilities, List<DataModelEquipment> equipments)
		{
			throw null;
		}

		public override bool Equals(object obj)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelIndexEquipmentLevelUpLevel : DataModelBase
	{
		public List<ObscuredInt> values;

		public IList<int> valuesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelIndexEquipmentLevelUpLevel()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelIndexEquipmentLevelUp : DataModelBase
	{
		public List<DataModelIndexEquipmentLevelUpLevel> indexes
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public List<DataModelIndexEquipmentLevelUpLevel> indexesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelIndexEquipmentLevelUp()
		{
			throw null;
		}

		public DataModelIndexEquipmentLevelUp(List<DataModelIndexEquipmentLevelUpLevel> indexes)
		{
			throw null;
		}

		public int Get(IDataModelEquipment equipment)
		{
			throw null;
		}

		public void Set(IDataModelEquipment equipment, int value)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelIndexSummon : DataModelBase
	{
		internal string summonType;

		internal List<ObscuredInt> indexes;

		public string summonTypeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IList<int> indexesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelIndexSummon()
		{
			throw null;
		}

		internal DataModelIndexSummon(string newSummonType, ObscuredInt[] newIndexes)
		{
			throw null;
		}

		internal void SetSummonIndex(ConfigEnums.SummonRarityType rarity, int value)
		{
			throw null;
		}

		internal int GetSummonIndex(ConfigEnums.SummonRarityType rarity)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelItem : DataModelBase, IDataModelItem
	{
		public ConfigEnums.GameItemType ItemType;

		public ConfigEnums.ResourceType ResourceType;

		public string ItemID;

		public ObscuredInt Amount;

		public DataModelEquipment Equipment;

		public PackageGenerateLoot PackageGenerateLoot;

		private int calculateItemOrder;

		ConfigEnums.GameItemType IDataModelItem.GetItemType
		{
			get
			{
				throw null;
			}
		}

		ConfigEnums.ResourceType IDataModelItem.GetResourceType
		{
			get
			{
				throw null;
			}
		}

		string IDataModelItem.GetItemID
		{
			get
			{
				throw null;
			}
		}

		int IDataModelItem.GetAmount
		{
			get
			{
				throw null;
			}
		}

		IDataModelEquipment IDataModelItem.Equipment
		{
			get
			{
				throw null;
			}
		}

		IPackageGenerateLoot IDataModelItem.PackageGenerateLoot
		{
			get
			{
				throw null;
			}
		}

		public bool IsLimited
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int ItemOrder
		{
			get
			{
				throw null;
			}
		}

		public bool HasHero
		{
			get
			{
				throw null;
			}
		}

		public bool HasUnits
		{
			get
			{
				throw null;
			}
		}

		public bool HasEquipments
		{
			get
			{
				throw null;
			}
		}

		public int ItemTypeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int ResourceTypeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string ItemIDProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int AmountProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelEquipment EquipmentProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public PackageGenerateLoot PackageGenerateLootProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelItem()
		{
			throw null;
		}

		public void SetAmount(int newAmount)
		{
			throw null;
		}

		public DataModelItem(ConfigEnums.GameItemType itemType, ConfigEnums.ResourceType resourceType, string itemID, int amount)
		{
			throw null;
		}

		public DataModelItem(ConfigEnums.GameItemType itemType, ConfigEnums.ResourceType resourceType, string itemID, int amount, DataModelEquipment equipment, PackageGenerateLoot packageGenerateLoot)
		{
			throw null;
		}

		public DataModelItem(IDataModelItem other)
		{
			throw null;
		}

		public DataModelItem(IDataModelEquipment equipment, int amount)
		{
			throw null;
		}

		public DataModelItem(ILootPackage lootPackage, int count, IEnumerable<IDataModelItem> loot)
		{
			throw null;
		}

		public DataModelItem Clone()
		{
			throw null;
		}

		public bool TryMerge(IDataModelItem item)
		{
			throw null;
		}

		public bool CanMerge(IDataModelItem item)
		{
			throw null;
		}

		private bool CanMergeType(IDataModelItem item)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelLetter : DataModelBase, IDataModelLetter
	{
		public ObscuredString id;

		public ObscuredString dynamicId;

		public ObscuredULong uniqId;

		public LetterType type;

		public int ltv;

		public DateTime startTime;

		public float duration;

		public List<DataModelItem> loot;

		public LetterState state;

		public bool isNew;

		public string picture;

		public string title;

		public string titleEn;

		public string titleRu;

		public string titleDe;

		public string titleFr;

		public string titleEs;

		public string titleIt;

		public string titlePt;

		public string titleJa;

		public string titleZh;

		public string titleKo;

		public string titleUk;

		public string text;

		public string textEn;

		public string textRu;

		public string textDe;

		public string textFr;

		public string textEs;

		public string textIt;

		public string textPt;

		public string textJa;

		public string textZh;

		public string textKo;

		public string textUk;

		public bool hasDiscordInvite;

		public string button;

		public string buttonEn;

		public string buttonRu;

		public string buttonDe;

		public string buttonFr;

		public string buttonEs;

		public string buttonIt;

		public string buttonPt;

		public string buttonJa;

		public string buttonZh;

		public string buttonKo;

		public string buttonUk;

		public string action;

		string IDataModelLetter.DynamicId
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.Id
		{
			get
			{
				throw null;
			}
		}

		ulong IDataModelLetter.UniqId
		{
			get
			{
				throw null;
			}
		}

		LetterType IDataModelLetter.Type
		{
			get
			{
				throw null;
			}
		}

		int IDataModelLetter.LTV
		{
			get
			{
				throw null;
			}
		}

		DateTime IDataModelLetter.StartTime
		{
			get
			{
				throw null;
			}
		}

		public DateTime EndTime
		{
			get
			{
				throw null;
			}
		}

		float IDataModelLetter.Duration
		{
			get
			{
				throw null;
			}
		}

		LetterState IDataModelLetter.State
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelLetter.IsNew
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.Picture
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.Title
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TitleEn
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TitleRu
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TitleDe
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TitleFr
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TitleEs
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TitleIt
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TitlePt
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TitleJa
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TitleZh
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TitleKo
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TitleUk
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.Text
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TextEn
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TextRu
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TextDe
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TextFr
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TextEs
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TextIt
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TextPt
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TextJa
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TextZh
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TextKo
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.TextUk
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelLetter.HasDiscordInvite
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelItem> IDataModelLetter.Loot
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.Button
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.ButtonEn
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.ButtonRu
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.ButtonDe
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.ButtonFr
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.ButtonEs
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.ButtonIt
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.ButtonPt
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.ButtonJa
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.ButtonZh
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.ButtonKo
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.ButtonUk
		{
			get
			{
				throw null;
			}
		}

		string IDataModelLetter.Action
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelLetter.HasLoot
		{
			get
			{
				throw null;
			}
		}

		public string idProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string dynamicIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int typeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int ltvProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long startTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public float durationProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelItem> lootProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int stateProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isNewProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ulong UniqIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelLetter()
		{
			throw null;
		}

		public DataModelLetter(string dynamicId, string id, ulong uniqId, LetterType type, LetterState state, DateTime startTime, float duration, int ltv, List<DataModelItem> loot = null)
		{
			throw null;
		}

		public DataModelLetter(string id, ulong uniqId, LetterType type, LetterState state, DateTime startTime, float duration, int ltv, List<DataModelItem> loot = null)
		{
			throw null;
		}

		public DataModelLetter(IDataModelLetter sourceLetter, ulong uniqId, LetterState state, DateTime startTime, List<DataModelItem> loot)
		{
			throw null;
		}

		public void FillFromLetterConfig(MailLetterConfig letterConfig)
		{
			throw null;
		}

		public void UpdateLoot(List<DataModelItem> updateLoot)
		{
			throw null;
		}

		public IEventTime GetEventTime()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelMission : DataModelBase, IDataModelMission
	{
		private IConfigMission _cachedConfig;

		private IDataModelMission _cachedPrevMission;

		private IDataModelMission _cachedBlockerMission;

		private IReadOnlyList<IDataModelItem> _cachedReward;

		private bool _cachedIsAvailable;

		private string id;

		string IDataModelMission.Id
		{
			get
			{
				throw null;
			}
		}

		int IDataModelMission.Tier
		{
			get
			{
				throw null;
			}
		}

		MissionTrigger IDataModelMission.Trigger
		{
			get
			{
				throw null;
			}
		}

		IConfigMission IDataModelMission.Config
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelMission.IsAvailable
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelMission.IsComplete
		{
			get
			{
				throw null;
			}
		}

		int IDataModelMission.ValueCurrent
		{
			get
			{
				throw null;
			}
		}

		int IDataModelMission.TargetValue
		{
			get
			{
				throw null;
			}
		}

		IDataModelMission IDataModelMission.PrevMission
		{
			get
			{
				throw null;
			}
		}

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public int Index
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredBool Collected
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredInt ValueCurrent
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public IConfigMission Config
		{
			get
			{
				throw null;
			}
		}

		internal bool IsAvailable
		{
			get
			{
				throw null;
			}
		}

		public DataTypes.MissionType Type
		{
			get
			{
				throw null;
			}
		}

		public bool IsCollected
		{
			get
			{
				throw null;
			}
		}

		internal bool IsComplete
		{
			get
			{
				throw null;
			}
		}

		public bool IsLocked
		{
			get
			{
				throw null;
			}
		}

		public IDataModelMission BlockerMission
		{
			get
			{
				throw null;
			}
		}

		public int IndexProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool CollectedProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int ValueCurrentProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelItem> GetReward(IGameRandom random)
		{
			throw null;
		}

		public void CheckIsAvailable(IDataRootModelMissions missions)
		{
			throw null;
		}

		public void ClearRewardCache()
		{
			throw null;
		}

		public void ReloadConfig()
		{
			throw null;
		}

		private bool GetIsAvailable(IDataRootModelMissions missions)
		{
			throw null;
		}

		public DataModelMission()
		{
			throw null;
		}

		public DataModelMission(int index, bool collected, int value)
		{
			throw null;
		}

		internal bool GetIsLocked(int playerRank)
		{
			throw null;
		}

		public override bool Equals(object obj)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelProgressCampaign : DataModelBase, IDataModelProgressCampaign
	{
		public int Status
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int Starts
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<ObscuredInt> Wins
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<ObscuredInt> Stars
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		int IDataModelProgressCampaign.Status
		{
			get
			{
				throw null;
			}
		}

		int IDataModelProgressCampaign.Starts
		{
			get
			{
				throw null;
			}
		}

		public int StatusProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int StartsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IList<int> WinsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IList<int> StarsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelProgressCampaign()
		{
			throw null;
		}

		public DataModelProgressCampaign(int status, int starts)
		{
			throw null;
		}

		public void AddStart()
		{
			throw null;
		}

		public void SetCompleted(ConfigEnums.Difficult difficult)
		{
			throw null;
		}

		public void AddWins(int difficult, int count)
		{
			throw null;
		}

		public int GetWins(int difficult)
		{
			throw null;
		}

		public int GetStars(int difficult)
		{
			throw null;
		}

		public void SetStars(int difficult, int stars)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelActivityReward : DataModelBase, IDataModelRewardActivity
	{
		public List<DataModelItem> Rewards;

		public ObscuredBool IsClaim;

		IReadOnlyList<IDataModelItem> IDataModelRewardActivity.Rewards
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelRewardActivity.IsClaim
		{
			get
			{
				throw null;
			}
		}

		public List<DataModelItem> RewardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsClaimProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelActivityReward()
		{
			throw null;
		}

		internal DataModelActivityReward(IReadOnlyList<DataModelItem> rewards, bool isClaim)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelRewardsDaily : DataModelBase, IDataModelRewardDaily
	{
		public ObscuredInt Day
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public List<DataModelItem> Rewards
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelItem> IDataModelRewardDaily.Rewards
		{
			get
			{
				throw null;
			}
		}

		int IDataModelRewardDaily.Day
		{
			get
			{
				throw null;
			}
		}

		public int DayProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelItem> RewardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelRewardsDaily()
		{
			throw null;
		}

		public DataModelRewardsDaily(int day, IEnumerable<DataModelItem> rewards)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelShopPack : DataModelBase, IDataModelShopPack
	{
		private IConfigShopPack _config;

		internal IConfigShopPack Config
		{
			get
			{
				throw null;
			}
		}

		public bool IsCanShow
		{
			get
			{
				throw null;
			}
		}

		public bool InCoolDown
		{
			get
			{
				throw null;
			}
		}

		string IDataModelShopPack.Id
		{
			get
			{
				throw null;
			}
		}

		int IDataModelShopPack.CountBuys
		{
			get
			{
				throw null;
			}
		}

		public DateTime GetUpdateTime
		{
			get
			{
				throw null;
			}
		}

		public string Id
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ObscuredLong UpdateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ObscuredInt CountBuys
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ObscuredBool IsShowAlert
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string IdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long UpdateTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int CountBuysProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsShowAlertProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsNeedShowAlert()
		{
			throw null;
		}

		public DataModelShopPack()
		{
			throw null;
		}

		public DataModelShopPack(string id)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelSparringPitSlot : DataModelBase, IDataModelSparringPitSlot
	{
		DateTime IDataModelSparringPitSlot.Timer
		{
			get
			{
				throw null;
			}
		}

		string IDataModelSparringPitSlot.CardId
		{
			get
			{
				throw null;
			}
		}

		int IDataModelSparringPitSlot.Level
		{
			get
			{
				throw null;
			}
		}

		int IDataModelSparringPitSlot.TimeToLevelUp
		{
			get
			{
				throw null;
			}
		}

		public string cardId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ObscuredInt level
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ObscuredLong timer
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ObscuredInt timeToLevelUp
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string cardIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int levelProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long timerProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int timeToLevelUpProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelSparringPitSlot()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelDeck : DataModelBase, IDataModelDeck
	{
		private sealed class <GetAllCardsIds>d__22 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private string <>2__current;

			private int <>l__initialThreadId;

			public DataModelDeck <>4__this;

			private List<string>.Enumerator <>7__wrap1;

			string IEnumerator<string>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetAllCardsIds>d__22(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<string> IEnumerable<string>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		string IDataModelDeck.GetLeaderID
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<string> IDataModelDeck.CardsIds
		{
			get
			{
				throw null;
			}
		}

		string IDataModelDeck.DeckID
		{
			get
			{
				throw null;
			}
		}

		public string LeaderID
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public List<string> CardsIds
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public string DeckID
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string LeaderIDProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<string> CardsIdsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string DeckIDProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelDeck()
		{
			throw null;
		}

		public DataModelDeck(IDataModelDeck other)
		{
			throw null;
		}

		public DataModelDeck(string leaderId, IReadOnlyList<string> cardsIDs, string deckID = null)
		{
			throw null;
		}

		public void UpdateModelDeck(string leaderId, IReadOnlyList<string> cardsIDs, string deckID = null)
		{
			throw null;
		}

		public IEnumerable<string> GetAllCardsIds()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelProgressDungeon : DataModelBase, IDataModelProgressDungeon
	{
		DateTime IDataModelProgressDungeon.Start
		{
			get
			{
				throw null;
			}
		}

		DateTime IDataModelProgressDungeon.End
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelProgressDungeonStage> IDataModelProgressDungeon.Stages
		{
			get
			{
				throw null;
			}
		}

		public ObscuredLong Start
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredLong End
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredLong StartOverride
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredLong EndOverride
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public List<DataModelProgressDungeonStage> Stages
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public long StartProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long EndProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long StartOverrideProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long EndOverrideProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelProgressDungeonStage> StagesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelProgressDungeon()
		{
			throw null;
		}

		public DataModelProgressDungeon(DateTime start, DateTime end)
		{
			throw null;
		}

		public DataModelProgressDungeon(long start, long end, long startOverride, long endOverride, IEnumerable<DataModelProgressDungeonStage> stages)
		{
			throw null;
		}

		private DateTime GetStartTime()
		{
			throw null;
		}

		private DateTime GetEndTime()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelProgressDungeonStage : DataModelBase, IDataModelProgressDungeonStage
	{
		int IDataModelProgressDungeonStage.Status
		{
			get
			{
				throw null;
			}
		}

		int IDataModelProgressDungeonStage.Starts
		{
			get
			{
				throw null;
			}
		}

		public ObscuredInt Status
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredInt Starts
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public List<ObscuredInt> Wins
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public int StatusProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int StartsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IList<int> WinsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		int IDataModelProgressDungeonStage.GetWins(int difficult)
		{
			throw null;
		}

		public DataModelProgressDungeonStage()
		{
			throw null;
		}

		public DataModelProgressDungeonStage(int status)
		{
			throw null;
		}

		public DataModelProgressDungeonStage(int status, int starts, IEnumerable<ObscuredInt> wins)
		{
			throw null;
		}
	}
	[Serializable]
	public class DataModelEquipment : DataModelBase, IDataModelEquipment
	{
		public string SetId;

		public EquipmentSlot Slot;

		public EquipmentRarity Rarity;

		public ObscuredInt Rank;

		public ObscuredInt Level;

		public bool IsOld;

		public ObscuredString IdAttributeConfig;

		public List<EquipmentAttributeType> AttributeTypes;

		public ObscuredULong Id;

		private IConfigEquipmentElement _equipmentElementConfig;

		private IConfigSetEquipment _setConfig;

		private List<DataModelEquipmentAttribute> _attributes;

		private bool _multiSelectAttributes;

		private bool _randomSecondaryAttributes;

		ulong IDataModelEquipment.Id
		{
			get
			{
				throw null;
			}
		}

		EquipmentSlot IDataModelEquipment.EquipmentSlot
		{
			get
			{
				throw null;
			}
		}

		EquipmentRarity IDataModelEquipment.Rarity
		{
			get
			{
				throw null;
			}
		}

		int IDataModelEquipment.Rank
		{
			get
			{
				throw null;
			}
		}

		int IDataModelEquipment.Level
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelEquipment.IsOld
		{
			get
			{
				throw null;
			}
		}

		string IDataModelEquipment.IdAttributeConfig
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelEquipmentAttribute> IDataModelEquipment.Attributes
		{
			get
			{
				throw null;
			}
		}

		string IDataModelEquipment.SetId
		{
			get
			{
				throw null;
			}
		}

		ConfigEnums.FractionType IDataModelEquipment.FractionType
		{
			get
			{
				throw null;
			}
		}

		string IDataModelEquipment.IconName
		{
			get
			{
				throw null;
			}
		}

		string IDataModelEquipment.NameKey
		{
			get
			{
				throw null;
			}
		}

		string IDataModelEquipment.SetIcon
		{
			get
			{
				throw null;
			}
		}

		Color IDataModelEquipment.SetIconColor
		{
			get
			{
				throw null;
			}
		}

		string IDataModelEquipment.SetNameLocKey
		{
			get
			{
				throw null;
			}
		}

		string IDataModelEquipment.SetDescriptionLocKey
		{
			get
			{
				throw null;
			}
		}

		int IDataModelEquipment.SetCountToBonus
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<DataModelEquipmentAttribute> Attributes
		{
			get
			{
				throw null;
			}
		}

		public IConfigEquipmentElement EquipmentElementConfig
		{
			get
			{
				throw null;
			}
		}

		public IConfigSetEquipment SetConfig
		{
			get
			{
				throw null;
			}
		}

		public bool MultiSelectAttributes
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool RandomSecondaryAttributes
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public EquipmentViewEnum EquipmentView
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string SetIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int SlotProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int RarityProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int RankProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int LevelProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsOldProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string IdAttributeConfigProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IList<int> AttributeTypesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ulong IdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		float IDataModelEquipment.GetScore(IDeckCard card)
		{
			throw null;
		}

		public void SetupId(ulong id)
		{
			throw null;
		}

		public float GetScore(IDeckCard card)
		{
			throw null;
		}

		public void FindConfig()
		{
			throw null;
		}

		public DataModelEquipment()
		{
			throw null;
		}

		public DataModelEquipment(IDataModelEquipment otherEquipment, bool copyAttributes)
		{
			throw null;
		}

		public DataModelEquipment(string setId, EquipmentSlot slot, EquipmentRarity rarity, int rank, int level, List<(EquipmentAttributeType, int, float)> attributes, string idAttributeConfig)
		{
			throw null;
		}

		public DataModelEquipment(string setId, EquipmentSlot slot, EquipmentRarity rarity, int rank, int level, List<EquipmentAttributeType> attributeTypes, string attributesConfigId, bool isOld)
		{
			throw null;
		}

		public DataModelEquipment(ulong id, string setId, EquipmentSlot slot, EquipmentRarity rarity, int rank, int level, List<EquipmentAttributeType> attributeTypes, string attributesConfigId, bool isOld)
		{
			throw null;
		}

		public override bool Equals(object obj)
		{
			throw null;
		}

		public bool IsSame(object obj)
		{
			throw null;
		}

		public bool IsAttackTypes(out ConfigEnums.AttackTypes attackTypes)
		{
			throw null;
		}

		public bool IsFractionType(out ConfigEnums.FractionType fractionType)
		{
			throw null;
		}

		public bool IsValid()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataModelEquipmentAttribute : DataModelBase, IDataModelEquipmentAttribute
	{
		internal EquipmentAttributeType Type;

		internal ObscuredFloat Value;

		internal ObscuredInt Level;

		EquipmentAttributeType IDataModelEquipmentAttribute.Type
		{
			get
			{
				throw null;
			}
		}

		float IDataModelEquipmentAttribute.Value
		{
			get
			{
				throw null;
			}
		}

		int IDataModelEquipmentAttribute.Level
		{
			get
			{
				throw null;
			}
		}

		public string NameLoc
		{
			get
			{
				throw null;
			}
		}

		public string NameShortLoc
		{
			get
			{
				throw null;
			}
		}

		public bool IsPercent
		{
			get
			{
				throw null;
			}
		}

		public void SetValue(float value, string description)
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public DataModelEquipmentAttribute(IDataModelEquipmentAttribute otherAttribute)
		{
			throw null;
		}

		public DataModelEquipmentAttribute(EquipmentAttributeType type, int level, double value)
		{
			throw null;
		}
	}
	[Serializable]
	public class DataModelGuildBoss : DataModelBase, IDataModelGuildBoss
	{
		internal ObscuredInt revision;

		internal ObscuredBool isActive;

		internal Dictionary<ConfigEnums.GuildBossDifficulty, DataModelGuildBossDifficulty> difficulties;

		internal ConfigEnums.GuildBossDifficulty openDifficulty;

		int IDataModelGuildBoss.Revision
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelGuildBoss.IsActive
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<ConfigEnums.GuildBossDifficulty, IDataModelGuildBossDifficulty> IDataModelGuildBoss.Difficulties
		{
			get
			{
				throw null;
			}
		}

		ConfigEnums.GuildBossDifficulty IDataModelGuildBoss.OpenDifficulty
		{
			get
			{
				throw null;
			}
		}

		public int revisionProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isActiveProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<int, DataModelGuildBossDifficulty> difficultiesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int openDifficultyProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelGuildBoss()
		{
			throw null;
		}

		internal DataModelGuildBoss(int revision, bool isActive)
		{
			throw null;
		}
	}
	[Serializable]
	public class DataModelGuildBossChest : DataModelBase, IDataModelGuildBossChest
	{
		internal ObscuredString chest;

		internal ObscuredInt damage;

		internal GuildBossChestRewardType rewardType;

		string IDataModelGuildBossChest.Chest
		{
			get
			{
				throw null;
			}
		}

		int IDataModelGuildBossChest.Damage
		{
			get
			{
				throw null;
			}
		}

		GuildBossChestRewardType IDataModelGuildBossChest.RewardType
		{
			get
			{
				throw null;
			}
		}

		public string chestProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int damageProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int rewardTypeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelGuildBossChest()
		{
			throw null;
		}

		internal DataModelGuildBossChest(string chest, int damage, GuildBossChestRewardType rewardType)
		{
			throw null;
		}
	}
	[Serializable]
	public class DataModelGuildBossDifficulty : DataModelBase, IDataModelGuildBossDifficulty
	{
		internal ObscuredLong damage;

		internal List<DataModelGuildBossChest> chests;

		long IDataModelGuildBossDifficulty.Damage
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelGuildBossChest> IDataModelGuildBossDifficulty.Chests
		{
			get
			{
				throw null;
			}
		}

		public long damageProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelGuildBossChest> chestsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelGuildBossDifficulty()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataModelGuildDonation : DataModelBase, IDataModelGuildsDonation
	{
		internal string userName;

		internal int count;

		string IDataModelGuildsDonation.UserName
		{
			get
			{
				throw null;
			}
		}

		int IDataModelGuildsDonation.Count
		{
			get
			{
				throw null;
			}
		}

		public string UserNameProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int CountProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelGuildDonation()
		{
			throw null;
		}

		public DataModelGuildDonation(string name, int count)
		{
			throw null;
		}
	}
	[Serializable]
	public class DataModelGuildWarDailyReward : DataModelBase, IDataModelGuildWarDailyReward
	{
		internal ObscuredString warId;

		internal ObscuredBool isClaimed;

		internal ObscuredString guildId;

		internal ObscuredLong startTimeTicks;

		string IDataModelGuildWarDailyReward.WarId
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelGuildWarDailyReward.IsClaimed
		{
			get
			{
				throw null;
			}
		}

		string IDataModelGuildWarDailyReward.GuildId
		{
			get
			{
				throw null;
			}
		}

		long IDataModelGuildWarDailyReward.StartTimeTicks
		{
			get
			{
				throw null;
			}
		}

		public string warIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isClaimedProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string guildIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long startTimeTicksProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelGuildWarDailyReward()
		{
			throw null;
		}

		internal DataModelGuildWarDailyReward(string warId, string guildId, long startTimeTicks)
		{
			throw null;
		}
	}
	[Serializable]
	public class DataModelGuildWarSeasonReward : DataModelBase, IDataModelGuildWarSeasonReward
	{
		internal ObscuredInt week;

		internal ObscuredInt year;

		internal ObscuredBool isClaimed;

		int IDataModelGuildWarSeasonReward.Week
		{
			get
			{
				throw null;
			}
		}

		int IDataModelGuildWarSeasonReward.Year
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelGuildWarSeasonReward.IsClaimed
		{
			get
			{
				throw null;
			}
		}

		public int weekProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int yearProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isClaimedProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelGuildWarSeasonReward()
		{
			throw null;
		}

		internal DataModelGuildWarSeasonReward(int week, int year)
		{
			throw null;
		}
	}
	public class GuildWarDayliReward : IGuildWarDayliReward
	{
		public string WarId
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelItem> MvpDefenseLoot
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelItem> MvpAttackLoot
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelItem> Loot
		{
			get
			{
				throw null;
			}
		}

		public GuildWarDayliReward()
		{
			throw null;
		}

		public GuildWarDayliReward(string warId, IReadOnlyList<IDataModelItem> mvpDefenseLoot, IReadOnlyList<IDataModelItem> mvpAttackLoot, IReadOnlyList<IDataModelItem> loot)
		{
			throw null;
		}
	}
	[Serializable]
	public class DataModelBattlePass : DataModelBase, IDataModelBattlePass
	{
		public string Id
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredLong AdWatchedTime
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public bool IsTournamentAlert
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		string IDataModelBattlePass.Id
		{
			get
			{
				throw null;
			}
		}

		long IDataModelBattlePass.AdWatchedTime
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelBattlePass.IsTournamentAlert
		{
			get
			{
				throw null;
			}
		}

		public string IdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long AdWatchedTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsTournamentAlertProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelBattlePass()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataModelBotsState : DataModelBase, IDataModelBotsState
	{
		public ObscuredLong CalculatedTime
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredInt LastScreenOpenedPoints
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public List<DataModelLiveOpsBot> Bots
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		long IDataModelBotsState.CalculatedTime
		{
			get
			{
				throw null;
			}
		}

		int IDataModelBotsState.LastScreenOpenedPoints
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<ILiveOpsEntity> IDataModelBotsState.Bots
		{
			get
			{
				throw null;
			}
		}

		public long CalculatedTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int LastScreenOpenedPointsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelLiveOpsBot> BotsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelBotsState()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataModelLiveOps : DataModelBase, IDataModelLiveOps
	{
		public List<DataModelItem> Rewards;

		public DataModelIndexSummon SummonIndex;

		private IConfigLiveOpsEvent _config;

		public LiveOpsStatus Status
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredInt Points
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredBool IsNew
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredBool IsAnnounced
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredBool IsClaimed
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredInt Position
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredBool IsNeedStartedPopup
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredBool IsNeedEndedPopup
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredLong UpdateTime
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredLong TriggeredTime
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredLong ShopRefreshTime
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		LiveOpsStatus IDataModelLiveOps.Status
		{
			get
			{
				throw null;
			}
		}

		public bool IsActiveStatus
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelItem> IDataModelLiveOps.Rewards
		{
			get
			{
				throw null;
			}
		}

		int IDataModelLiveOps.Points
		{
			get
			{
				throw null;
			}
		}

		int IDataModelLiveOps.Position
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelLiveOps.IsNew
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelLiveOps.IsAnnounced
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelLiveOps.IsNeedStartedPopup
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelLiveOps.IsNeedEndedPopup
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelLiveOps.IsClaimed
		{
			get
			{
				throw null;
			}
		}

		long IDataModelLiveOps.UpdateTime
		{
			get
			{
				throw null;
			}
		}

		long IDataModelLiveOps.TriggeredTime
		{
			get
			{
				throw null;
			}
		}

		long IDataModelLiveOps.ShopRefreshTime
		{
			get
			{
				throw null;
			}
		}

		public List<DataModelItem> RewardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelIndexSummon SummonIndexProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int StatusProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int PointsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsNewProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsAnnouncedProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsClaimedProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int PositionProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsNeedStartedPopupProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsNeedEndedPopupProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long UpdateTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long TriggeredTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long ShopRefreshTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelLiveOps()
		{
			throw null;
		}

		public DataModelLiveOps(DataModelIndexSummon summonIndex)
		{
			throw null;
		}

		public IConfigLiveOpsEvent GetConfig(string liveOpsId)
		{
			throw null;
		}
	}
	[Serializable]
	public class DataModelLiveOpsBot : DataModelBase, ILiveOpsEntity
	{
		public string Id
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public string Name
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public string Avatar
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public int Rank
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public int Points
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		string ILiveOpsEntity.Id
		{
			get
			{
				throw null;
			}
		}

		string ILiveOpsEntity.Name
		{
			get
			{
				throw null;
			}
		}

		string ILiveOpsEntity.Avatar
		{
			get
			{
				throw null;
			}
		}

		int ILiveOpsEntity.Score
		{
			get
			{
				throw null;
			}
		}

		int ILiveOpsEntity.Rank
		{
			get
			{
				throw null;
			}
		}

		int ILiveOpsEntity.Position
		{
			get
			{
				throw null;
			}
		}

		bool ILiveOpsEntity.Subscription
		{
			get
			{
				throw null;
			}
		}

		long ILiveOpsEntity.UpdateTime
		{
			get
			{
				throw null;
			}
		}

		public string IdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string NameProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string AvatarProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int RankProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int ScoreProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelLiveOpsBot()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelTempleRaiding : DataModelBase, IDataModelTempleRaiding
	{
		public string Id
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public int Level
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public List<bool> Field
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public List<DataModelTempleRaidingItem> Items
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public int ClosedTilesCounter
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public int EmptyTilesCounter
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public int StoneTilesCounter
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public int RewardTilesCounter
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		IReadOnlyCollection<bool> IDataModelTempleRaiding.Field
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelTempleRaidingItem> IDataModelTempleRaiding.Items
		{
			get
			{
				throw null;
			}
		}

		public string IdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int LevelProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<bool> FieldProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelTempleRaidingItem> ItemsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int EmptyTilesCounterProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int ClosedTilesCounterProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int StoneTilesCounterProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int RewardTilesCounterProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelTempleRaiding()
		{
			throw null;
		}
	}
	public class DataModelTempleRaidingItem : DataModelBase, IDataModelTempleRaidingItem
	{
		public int X
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public int Y
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public Vector2Int Position
		{
			get
			{
				throw null;
			}
		}

		public int XProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int YProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelTempleRaidingItem()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelMarketLootItem : DataModelBase, IDataModelMarketLootItem
	{
		public DataModelItem Item;

		public string Id;

		public int Price;

		public ObscuredBool IsPurchase;

		string IDataModelMarketLootItem.Id
		{
			get
			{
				throw null;
			}
		}

		IDataModelItem IDataModelMarketLootItem.Item
		{
			get
			{
				throw null;
			}
		}

		int IDataModelMarketLootItem.Price
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelMarketLootItem.IsPurchase
		{
			get
			{
				throw null;
			}
		}

		public DataModelItem ItemProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string IdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int PriceProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsPurchaseProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelMarketLootItem()
		{
			throw null;
		}

		public DataModelMarketLootItem(string id, int price)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelMarketSlot : DataModelBase, IDataModelMarketSlot
	{
		public ObscuredBool IsLock;

		public DataModelMarketLootItem LootItem;

		bool IDataModelMarketSlot.IsLock
		{
			get
			{
				throw null;
			}
		}

		IDataModelMarketLootItem IDataModelMarketSlot.Item
		{
			get
			{
				throw null;
			}
		}

		public bool IsLockProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelMarketLootItem LootItemProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelMarketSlot()
		{
			throw null;
		}

		public DataModelMarketSlot(bool isLock, DataModelMarketLootItem item)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelOfferActive : DataModelOfferBase, IDataOfferActive, IDataOfferBase
	{
		int IDataOfferActive.BoughtCount
		{
			get
			{
				throw null;
			}
		}

		bool IDataOfferActive.IsBought
		{
			get
			{
				throw null;
			}
		}

		public bool IsActive
		{
			get
			{
				throw null;
			}
		}

		float IDataOfferActive.Weight
		{
			get
			{
				throw null;
			}
		}

		DateTime IDataOfferActive.StartTime
		{
			get
			{
				throw null;
			}
		}

		DateTime IDataOfferActive.EndTime
		{
			get
			{
				throw null;
			}
		}

		bool IDataOfferActive.IsShowPopUp
		{
			get
			{
				throw null;
			}
		}

		bool IDataOfferActive.IsCalendarAvailable
		{
			get
			{
				throw null;
			}
		}

		bool IDataOfferActive.IsAlerts
		{
			get
			{
				throw null;
			}
		}

		bool IDataOfferActive.IsMultiSelected
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsTimeLimited
		{
			get
			{
				throw null;
			}
		}

		public ObscuredInt boughtCount
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredFloat weight
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredLong startTime
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredLong endTime
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredBool isShowPopUp
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredBool isBought
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredBool isExpired
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredBool isCalendarAvailable
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredBool isAlerts
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public int boughtCountProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public float weightProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long startTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long endTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isShowPopUpProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isBoughtProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isExpiredProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isCalendarAvailableProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isAlertsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string idProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelOfferActive()
		{
			throw null;
		}

		public DataModelOfferActive(string id, int boughtCount, float weight, long startTime, long endTime, bool isShowPopUp, bool isBought, bool isExpired, bool isCalendarAvailable, bool isAlerts, List<DataModelItem> items = null)
		{
			throw null;
		}
	}
	[Serializable]
	public abstract class DataModelOfferBase : DataModelBase, IDataOfferBase
	{
		private IOfferConfig _config;

		public string id
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		string IDataOfferBase.Id
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelItem> Items
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		protected DataModelOfferBase()
		{
			throw null;
		}

		protected DataModelOfferBase(string id, List<DataModelItem> items)
		{
			throw null;
		}

		public void SetItems(List<DataModelItem> newItems)
		{
			throw null;
		}

		public IOfferConfig GetConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelOfferInactive : DataModelOfferBase, IDataOfferInactive, IDataOfferBase
	{
		int IDataOfferInactive.DaysInactive
		{
			get
			{
				throw null;
			}
		}

		public ObscuredInt daysInactive
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public int daysInactiveProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string idProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelOfferInactive()
		{
			throw null;
		}

		public DataModelOfferInactive(string id, List<DataModelItem> item, int dayInactive)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelOffersCooldown : DataModelBase, IDataOffersStateCooldown
	{
		public ObscuredLong unlocks
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		DateTime IDataOffersStateCooldown.Unlocks
		{
			get
			{
				throw null;
			}
		}

		public long unlocksProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelOffersCooldown()
		{
			throw null;
		}

		public DataModelOffersCooldown(long rawTicks)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelOffersStarterState : DataModelBase, IDataStarterState
	{
		int IDataStarterState.Starter
		{
			get
			{
				throw null;
			}
		}

		int IDataStarterState.StarterAlt
		{
			get
			{
				throw null;
			}
		}

		int IDataStarterState.AddSmall
		{
			get
			{
				throw null;
			}
		}

		int IDataStarterState.AddBig
		{
			get
			{
				throw null;
			}
		}

		int IDataStarterState.MainCycle
		{
			get
			{
				throw null;
			}
		}

		public ObscuredInt starter
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredInt starter_alt
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredInt add_small
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredInt add_big
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public ObscuredInt mainCycle
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public int starterProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int starter_altProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int add_smallProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int add_bigProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int mainCycleProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelOffersStarterState()
		{
			throw null;
		}

		public DataModelOffersStarterState(int starter, int starter_alt, int add_small, int add_big, int mainCycle)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelOffersStatistics : DataModelBase
	{
		public ObscuredLong time
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public ObscuredInt value
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public long timeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int valueProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelOffersStatistics()
		{
			throw null;
		}

		public DataModelOffersStatistics(long rawTicks, int value)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelOffersStats : DataModelBase, IDataOffersStateStats
	{
		public ObscuredInt missed
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public ObscuredInt bought
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		int IDataOffersStateStats.Missed
		{
			get
			{
				throw null;
			}
		}

		int IDataOffersStateStats.Bought
		{
			get
			{
				throw null;
			}
		}

		public int missedProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int boughtProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelOffersStats()
		{
			throw null;
		}

		public DataModelOffersStats(int bought, int missed)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelOfferTrigger : DataModelBase, IDataOffersStateTriggers
	{
		string IDataOffersStateTriggers.Id
		{
			get
			{
				throw null;
			}
		}

		DateTime IDataOffersStateTriggers.Trigger
		{
			get
			{
				throw null;
			}
		}

		public string id
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public ObscuredLong trigger
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string idProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long triggerProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelOfferTrigger()
		{
			throw null;
		}

		public DataModelOfferTrigger(string id, long ticks)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataOffersStateWeight : DataModelBase, IDataOffersStateWeight
	{
		float IDataOffersStateWeight.Weight
		{
			get
			{
				throw null;
			}
		}

		DateTime IDataOffersStateWeight.TriggerDate
		{
			get
			{
				throw null;
			}
		}

		public ObscuredFloat weight
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public ObscuredLong triggerDate
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float weightProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long triggerDateProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataOffersStateWeight()
		{
			throw null;
		}

		public DataOffersStateWeight(float weight, long triggerTicks)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class PackageGenerateLoot : DataModelBase, IPackageGenerateLoot
	{
		public List<DataModelItem> Loot;

		IReadOnlyList<IDataModelItem> IPackageGenerateLoot.Loot
		{
			get
			{
				throw null;
			}
		}

		public List<DataModelItem> LootProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public PackageGenerateLoot()
		{
			throw null;
		}

		public PackageGenerateLoot(List<DataModelItem> loot)
		{
			throw null;
		}

		public PackageGenerateLoot(PackageGenerateLoot packageGenerate)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelTowerLoot : DataModelBase, IDataModelTowerLoot
	{
		IReadOnlyList<IDataModelItem> IDataModelTowerLoot.GetGoldReward
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelItem> IDataModelTowerLoot.GetChestReward
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelItem> IDataModelTowerLoot.GetChestFinalReward
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelItem> IDataModelTowerLoot.GetCheckPointReward
		{
			get
			{
				throw null;
			}
		}

		public List<DataModelItem> GoldReward
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public List<DataModelItem> ChestReward
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public List<DataModelItem> ChestFinalReward
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public List<DataModelItem> CheckPointReward
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public List<DataModelItem> GoldRewardProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelItem> ChestRewardProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelItem> ChestFinalRewardProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelItem> CheckPointRewardProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelTowerLoot()
		{
			throw null;
		}

		public DataModelTowerLoot(IReadOnlyList<DataModelItem> goldRewards, IReadOnlyList<DataModelItem> chestRewards, IReadOnlyList<DataModelItem> chestFinalRewards, IReadOnlyList<DataModelItem> chestPointRewards)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class TowerCheckpointProgress : ITowerCheckpointProgress
	{
		public int GoldCollected
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int DefeatedEnemies
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int StartFloor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int ChestCollected
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int MaxProgress
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public TowerCheckpointProgress()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelTrait : DataModelBase, IDataModelTrait
	{
		internal ObscuredString cardId;

		internal ObscuredInt level;

		public string CardId
		{
			get
			{
				throw null;
			}
		}

		public int Level
		{
			get
			{
				throw null;
			}
		}

		public string CardIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int LevelProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelTrait()
		{
			throw null;
		}

		public DataModelTrait(string cardId)
		{
			throw null;
		}

		public DataModelTrait(string cardId, int level)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelDecksBefore : DataModelBase
	{
		public Dictionary<string, DataModelDeck> Decks;

		public Dictionary<string, DataModelDeck> FrozenDecks;

		internal Dictionary<ConfigEnums.DeckType, ObscuredInt> selectedDecks;

		public IDictionary<int, int> selectedDecksProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<string, DataModelDeck> DecksProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<string, DataModelDeck> FrozenDecksProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelDecksBefore()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelFragmentSummonBefore : DataModelBase
	{
		public Dictionary<string, ObscuredInt> shards;

		public Dictionary<string, ObscuredInt> limit;

		public IDictionary<string, int> shardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<string, int> limitProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelFragmentSummonBefore()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataModelFuseBefore : DataModelBase
	{
		public List<string> idShowedAlerts;

		public Dictionary<string, ObscuredInt> FuseLimit;

		public Dictionary<string, DataModelFuseElement> Fuses;

		public List<string> ActiveFuses;

		public List<string> idShowedAlertsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<string, int> FuseLimitProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<string, DataModelFuseElement> FusesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<string> ActiveFusesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelFuseBefore()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataModelGodsBefore : DataModelBase
	{
		public List<DataModelCard> Cards;

		public Dictionary<string, int> Shards;

		public Dictionary<string, DataModelDeck> Decks;

		public float[] AltarsMultipliers;

		public Dictionary<string, bool> NewFoundedCards;

		public List<DataModelCard> CardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, int> ShardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, DataModelDeck> DecksProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public float[] AltarsMultipliersProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, bool> NewFoundedCardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelGodsBefore()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataModelGuildBossesBefore : DataModelBase
	{
		internal Dictionary<ConfigEnums.GuildBossType, DataModelGuildBoss> bosses;

		internal List<ObscuredString> usedCards;

		internal ObscuredBool isUnlockedShow;

		internal ObscuredBool isAlert;

		public IDictionary<int, DataModelGuildBoss> bossesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IList<string> usedCardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isUnlockedShowProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isAlertProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelGuildBossesBefore()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataModelGuildsBefore : DataModelBase
	{
		internal ObscuredBool isFirstGuild;

		internal ObscuredString guildId;

		internal GuildRole guildRole;

		internal ObscuredBool isLegendarySundayActive;

		internal ObscuredBool isShowJoinedPopUp;

		internal ObscuredBool isShowKickedPopUp;

		internal ObscuredString fragmentHelpMessageId;

		internal ObscuredString fragmentHelpCardId;

		internal ObscuredLong fragmentDonateTime;

		internal ObscuredLong fragmentHelpTime;

		internal ObscuredLong fragmentHelpTimeOut;

		internal Dictionary<string, int> fragmentHelpDonation;

		internal Dictionary<string, DataModelGuildDonation> fragmentOfflineHelpDonation;

		internal Dictionary<string, int> guildShopLimits;

		internal Dictionary<string, long> guildShopTimerSlots;

		internal ObscuredInt guildShopTimerSlotsAlert;

		internal ObscuredBool isGuildShopAlert;

		internal ObscuredInt guildLevel;

		internal ObscuredInt joinGuildLevel;

		internal DataModelGuildBossesBefore guildBosses;

		internal DataModelGuildWarsBefore guildWars;

		internal ObscuredBool isQuestsNewAlert;

		public bool isFirstGuildProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string guildIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int guildRoleProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isLegendarySundayActiveProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isShowJoinedPopUpProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isShowKickedPopUpProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string fragmentHelpMessageIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string fragmentHelpCardIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long fragmentDonateTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long fragmentHelpTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long fragmentHelpTimeOutProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, int> fragmentHelpDonationProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, DataModelGuildDonation> fragmentOfflineHelpDonationProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, int> guildShopLimitsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, long> guildShopTimerSlotsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int guildShopTimerSlotsAlertProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isGuildShopAlertProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int guildLevelProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int joinGuildLevelProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelGuildBossesBefore guildBossesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelGuildWarsBefore guildWarsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isQuestsNewAlertProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelGuildsBefore()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataModelGuildWarsBefore : DataModelBase
	{
		internal ObscuredString currentWarId;

		internal List<ObscuredString> usedCards;

		internal List<DataModelGuildWarDailyReward> dailyRewards;

		internal ObscuredLong joinDateTicks;

		internal List<DataModelGuildWarSeasonReward> seasonRewards;

		internal ObscuredBool isNewWarAlert;

		internal ObscuredLong warEnergyRefreshTimeTicks;

		public string currentWarIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IList<string> usedCardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelGuildWarDailyReward> dailyRewardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long joinDateTicksProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelGuildWarSeasonReward> seasonRewardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isNewWarAlertProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long warEnergyRefreshTimeTicksProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelGuildWarsBefore()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelMarketBefore : DataModelBase
	{
		public ObscuredLong RefreshTime;

		public List<DataModelMarketSlot> Slots;

		public Dictionary<string, int> BuyCap;

		public ObscuredBool Refreshed;

		public long RefreshTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelMarketSlot> SlotsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, int> BuyCapProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool RefreshedProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelMarketBefore()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelOffersStateBefore : DataModelBase
	{
		public List<DataModelOfferActive> activeOffers
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public List<DataModelOfferTrigger> scheduledTriggers
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public Dictionary<string, DataOffersStateWeight> weightModifiers
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public Dictionary<string, DataModelOffersCooldown> cooldown
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public Dictionary<string, DataModelOffersCooldown> showPopupCooldown
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public DataModelOffersStats offersStats
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public DataModelOffersStarterState starterState
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public Dictionary<string, DateTime> statisticResets
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public Dictionary<string, DateTime> startTimeCooldown
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public Dictionary<string, DataModelOffersStatistics> statisticSet
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public Dictionary<string, DataModelOffersStatistics> statisticAdd
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public List<DataModelOfferInactive> removedOffers
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public List<ConfigEnums.ResourceType> essenseOfferGeneration
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public List<string> blockOfferGroup
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public List<DataModelOfferActive> activeOffersProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelOfferTrigger> scheduledTriggersProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, DataOffersStateWeight> weightModifiersProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, DataModelOffersCooldown> cooldownProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, DataModelOffersCooldown> showPopupCooldownProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelOffersStats offersStatsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelOffersStarterState starterStateProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<string, long> statisticResetsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<string, long> startTimeCooldownProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, DataModelOffersStatistics> statisticSetProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, DataModelOffersStatistics> statisticAddProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelOfferInactive> removedOffersProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IList<int> essenseOfferGenerationProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<string> blockOfferGroupProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelOffersStateBefore()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelTimersBefore : DataModelBase
	{
		public Dictionary<TimersType, ObscuredLong> Timers;

		public Dictionary<ConfigEnums.ResourceType, ObscuredLong> Resources;

		public Dictionary<ConfigEnums.ResourceType, ObscuredLong> TemporaryResources;

		public IDictionary<int, long> TimersProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<int, long> ResourcesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<int, long> TemporaryResourcesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelTimersBefore()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelTowerBefore : DataModelBase
	{
		public ObscuredBool IsActive;

		public ObscuredInt MaxProgress;

		public ObscuredInt LastProgress;

		public ObscuredInt MaxFloor;

		public ObscuredInt CheckpointRewardTaken;

		public Dictionary<int, DataModelTowerLoot> Loot
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsActiveProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int MaxProgressProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int LastProgressProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int MaxFloorProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int CheckpointRewardTakenProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<int, DataModelTowerLoot> LootProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelTowerBefore()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelInfoBefore : DataRootModelBase
	{
		public string PlayerID;

		public string PlayerName;

		public bool IsNameChanged;

		public bool IsAvatarChanged;

		public ObscuredInt AvatarIndex;

		public ObscuredBool IsBetaTest;

		public Dictionary<int, int> BuildNumber;

		public ObscuredInt HistoricalDeckPower;

		public DataModelDecksBefore Decks;

		public Dictionary<string, bool> Stages;

		public List<string> FavoritesCards;

		public Dictionary<ConfigEnums.LockFeature, bool> NeedShowWindow;

		public DataModelGuildsBefore Guilds;

		public Dictionary<int, bool> GuildsLevelRewards;

		public List<ObscuredInt> AvailableAvatars;

		public ObscuredString SubscriptionId;

		public ObscuredLong SubscriptionRewardTime;

		public DataModelGodsBefore Gods;

		public string JoinVersion;

		public List<string> PlayerIdHistory;

		public string PlayerIDProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string PlayerNameProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsNameChangedProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsAvatarChangedProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int AvatarIndexProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsBetaTestProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<int, int> BuildNumberProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int HistoricalDeckPowerProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelDecksBefore DecksProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, bool> StagesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<string> FavoritesCardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<int, bool> NeedShowWindowProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelGuildsBefore GuildsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<int, bool> GuildsLevelRewardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IList<int> AvailableAvatarsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string SubscriptionIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long SubscriptionRewardTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string JoinVersionProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelGodsBefore GodsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<string> PlayerIdHistoryProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelInfoBefore()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataRootModelLevelsBefore : DataRootModelBase
	{
		public List<DataModelProgressCampaign> CampaignLevels;

		public Dictionary<string, DataModelProgressDungeon> DungeonModeProgress;

		public List<DataModelProgressCampaign> CampaignLevelsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, DataModelProgressDungeon> DungeonModeProgressProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelLevelsBefore()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelMainBefore : DataRootModelBase
	{
		public ObscuredInt Rank;

		public ObscuredInt UnitsPoolCount;

		public ObscuredInt HeroesPoolCount;

		public ObscuredInt CurrentDailyRewardDay;

		public ObscuredInt purchasesCount;

		public ObscuredInt gemMineLevel;

		public ObscuredLong TimeShift;

		public ObscuredLong CheatTimeShift;

		public ObscuredLong ServerCheatTimeShift;

		public Dictionary<ConfigEnums.ResourceType, ObscuredInt> Resources;

		public Dictionary<string, ObscuredInt> Statistics;

		public Dictionary<string, ObscuredInt> PricesShiftIndex;

		public Dictionary<ConfigEnums.FractionType, ObscuredInt> TownHall;

		public List<DataModelActivityReward> ActivityRewards;

		public DataModelTimersBefore Timers;

		public DataModelMarketBefore Market;

		public DataModelFragmentSummonBefore fragmentSummon;

		public DataModelFuseBefore Fuse;

		public List<DataModelLetter> letters;

		public DataModelTowerBefore TowerEvent;

		public List<DataModelShopPack> ShopPacks;

		public List<DataModelSparringPitSlot> slots;

		public ObscuredInt CompletedBattlePuzzles;

		public Dictionary<int, ObscuredLong> ActiveDays;

		public List<string> Compensations;

		public ObscuredInt CardLevelCapLevel;

		public Dictionary<ConfigEnums.UnlockFeature, ObscuredBool> UnlockFeatures;

		public ObscuredULong CardUniqCounter;

		public ObscuredULong EquipmentUniqCounter;

		public ObscuredULong LetterUniqCounter;

		public int RankProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int UnitsPoolCountProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int HeroesPoolCountProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int CurrentDailyRewardDayProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int purchasesCountProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int gemMineLevelProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long TimeShiftProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long CheatTimeShiftProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<int, int> ResourcesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<string, int> StatisticsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<string, int> PricesShiftIndexProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<int, int> TownHallProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelActivityReward> ActivityRewardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelTimersBefore TimersProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelMarketBefore MarketProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelFragmentSummonBefore fragmentSummonProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelFuseBefore FuseProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelLetter> lettersProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelTowerBefore TowerEventProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelShopPack> ShopPacksProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelSparringPitSlot> slotsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int CompletedBattlePuzzlesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<int, long> ActiveDaysProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<string> CompensationsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long ServerCheatTimeShiftProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int CardLevelCapLevelProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<int, bool> UnlockFeaturesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ulong CardUniqCounterProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ulong EquipmentUniqCounterProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ulong LetterUniqCounterProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelMainBefore()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelOffersBefore : DataRootModelBase
	{
		public List<string> Segments
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public DataModelOffersStateBefore OffersState
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public int MultiSelectAttackTypeIndex
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public int MultiSelectFactionIndex
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public List<string> SegmentsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelOffersStateBefore OffersStateProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int MultiSelectAttackTypeIndexProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int MultiSelectFactionIndexProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelOffersBefore()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataModelFuseElement : DataModelBase
	{
		private Dictionary<string, string> _slots;

		internal Dictionary<int, ObscuredString> SlotsState;

		public IDictionary<string, string> SlotsProtoObsolete
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<int, string> SlotsStateProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelFuseElement()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelActivityRewards : DataRootModelBase
	{
		public List<DataModelActivityReward> Rewards;

		public List<DataModelActivityReward> RewardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelActivityRewards()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelArena : DataRootModelBase, IDataModelArena
	{
		internal ObscuredInt cups;

		internal DataTypes.Leagues league;

		internal ObscuredInt position;

		internal ObscuredBool isLeaguesChanged;

		internal ObscuredInt rankingLeague;

		internal DataModelArenaPlayer activeEnemy;

		internal ObscuredInt startsCount;

		internal List<string> winHistory;

		internal List<DataTypes.Leagues> unclaimedRewards;

		internal ObscuredInt crystalLeagueRewardPosition;

		internal ObscuredLong lastBattleTimestamp;

		internal ObscuredString listId;

		internal ObscuredString leagueSeasonChestId;

		internal Dictionary<int, ObscuredInt> completedMissionsLeagues;

		internal Dictionary<int, ObscuredInt> unclaimedMissionsRewards;

		internal ObscuredString version;

		internal List<DataModelArenaPlayer> Leaderboard;

		internal Dictionary<string, NetworkGuildInfo> GuildsInfo;

		private DataModelArenaPlayer _oldActiveEnemy;

		public int cupsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int leagueProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int positionProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isLeaguesChangedProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int rankingLeagueProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelArenaPlayer activeEnemyProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int startsCountProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<string> winHistoryProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IList<int> unclaimedRewardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int crystalLeagueRewardPositionProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long lastBattleTimestampProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string listIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string leagueSeasonChestIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<int, int> completedMissionsLeaguesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<int, int> unclaimedMissionsRewardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string versionProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		int IDataModelArena.Cups
		{
			get
			{
				throw null;
			}
		}

		DataTypes.Leagues IDataModelArena.League
		{
			get
			{
				throw null;
			}
		}

		int IDataModelArena.Position
		{
			get
			{
				throw null;
			}
		}

		IDataModelArenaPlayer IDataModelArena.ActiveEnemy
		{
			get
			{
				throw null;
			}
		}

		int IDataModelArena.StartsCount
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelArena.IsLeaguesChanged
		{
			get
			{
				throw null;
			}
		}

		int IDataModelArena.RankingLeague
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelArenaPlayer> IDataModelArena.Leaderboard
		{
			get
			{
				throw null;
			}
		}

		Dictionary<string, NetworkGuildInfo> IDataModelArena.GuildsShortInfo
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<string> IDataModelArena.WinHistory
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<DataTypes.Leagues> IDataModelArena.UnclaimedRewards
		{
			get
			{
				throw null;
			}
		}

		int IDataModelArena.CrystalLeagueRewardPosition
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<int, DataTypes.Leagues> IDataModelArena.CompletedMissionsLeagues
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<int, DataTypes.Leagues> IDataModelArena.UnclaimedMissionsRewards
		{
			get
			{
				throw null;
			}
		}

		long IDataModelArena.LastBattleTimestamp
		{
			get
			{
				throw null;
			}
		}

		string IDataModelArena.ListId
		{
			get
			{
				throw null;
			}
		}

		string IDataModelArena.LeagueSeasonChestId
		{
			get
			{
				throw null;
			}
		}

		public bool IsValidDeckCards(IReadOnlyList<IDataModelCard> cards)
		{
			throw null;
		}

		public void UpdateActiveEnemy(DataModelArenaPlayer newActiveEnemy)
		{
			throw null;
		}

		public DataRootModelArena()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataRootModelArenaInfo : DataRootModelBase, IDataModelArenaInfo
	{
		public List<DataModelArenaLog> logs;

		public List<DataModelArenaPlayer> enemies;

		public int alertCount;

		public List<DataModelArenaLog> logsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelArenaPlayer> enemiesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int alertCountProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelArenaPlayer> IDataModelArenaInfo.Enemies
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelArenaLog> IDataModelArenaInfo.Logs
		{
			get
			{
				throw null;
			}
		}

		public void UpdateLogGuildInfo(string playerId, NetworkGuildInfo guildInfo)
		{
			throw null;
		}

		public bool IsLogContains(DataModelArenaLog log)
		{
			throw null;
		}

		public void AddLog(DataModelArenaLog logAdd, Dictionary<string, NetworkGuildInfo> guildsInfo)
		{
			throw null;
		}

		public void RemoveLogs(Func<IDataModelArenaLog, bool> predicate)
		{
			throw null;
		}

		public void RemoveLogsAll(Predicate<IDataModelArenaLog> predicate)
		{
			throw null;
		}

		public DataRootModelArenaInfo()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelBaseDecks : DataRootModelBase, IDataModelDecks
	{
		public Dictionary<string, DataModelDeck> Decks;

		public Dictionary<string, DataModelDeck> FrozenDecks;

		internal Dictionary<ConfigEnums.DeckType, ObscuredInt> selectedDecks;

		public IDictionary<int, int> selectedDecksProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<string, DataModelDeck> DecksProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<string, DataModelDeck> FrozenDecksProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, IDataModelDeck> IDataModelDecks.Decks
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, IDataModelDeck> IDataModelDecks.FrozenDecks
		{
			get
			{
				throw null;
			}
		}

		public string SelectedDeck
		{
			get
			{
				throw null;
			}
		}

		public string DefendDeck
		{
			get
			{
				throw null;
			}
		}

		public string SelectedGuildBossDeck
		{
			get
			{
				throw null;
			}
		}

		public string SelectedGuildWarAttackDeck
		{
			get
			{
				throw null;
			}
		}

		public string SelectedGuildWarDefendDeck
		{
			get
			{
				throw null;
			}
		}

		public string SelectedGuildWarGodsAttackDeck
		{
			get
			{
				throw null;
			}
		}

		public DataRootModelBaseDecks()
		{
			throw null;
		}

		public DataRootModelBaseDecks(Dictionary<string, DataModelDeck> decks)
		{
			throw null;
		}

		public DataRootModelBaseDecks(Dictionary<string, DataModelDeck> decks, int selectedDeckIndex, int defendDeckIndex)
		{
			throw null;
		}

		public bool HasDeck(string deckName)
		{
			throw null;
		}

		public IDataModelDeck GetDeck(string deckName)
		{
			throw null;
		}

		public IDataModelDeck GetFrozenDeck(string deckName)
		{
			throw null;
		}

		public int GetSelectedDeckIndex(ConfigEnums.DeckType deckType)
		{
			throw null;
		}

		public string GetSelectedDeck(ConfigEnums.DeckType deckType)
		{
			throw null;
		}

		public void CopyDeck(string deckId, IDataModelDeck deck)
		{
			throw null;
		}

		public void SetupStartDecks(Dictionary<string, DataModelDeck> decks)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelBattlePuzzle : DataRootModelBase
	{
		public ObscuredInt CompletedLevel;

		public ObscuredBool IsStartMiniGameComplete;

		public ObscuredInt LastUnlockedBattlePuzzle;

		public int CompletedLevelProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsStartMiniGameCompleteProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int LastUnlockedBattlePuzzleProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelBattlePuzzle()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelCampaign : DataRootModelBase, IDataModelCampaign
	{
		public List<DataModelProgressCampaign> Progress;

		public int LastCampaignEpisodeEntered;

		public int LastCampaignLevelEntered;

		public List<DataModelProgressCampaign> ProgressProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int LastCampaignEpisodeEnteredProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int LastCampaignLevelEnteredProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelProgressCampaign> IDataModelCampaign.Progress
		{
			get
			{
				throw null;
			}
		}

		int IDataModelCampaign.LastCampaignEpisodeEntered
		{
			get
			{
				throw null;
			}
		}

		int IDataModelCampaign.LastCampaignLevelEntered
		{
			get
			{
				throw null;
			}
		}

		public DataRootModelCampaign()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelCards : DataRootModelBase
	{
		public List<DataModelCard> Cards;

		public List<ObscuredString> FoundCards;

		public List<ObscuredString> NewFoundCards;

		public List<ObscuredString> ClaimRewardCards;

		public List<DataModelIndexSummon> SummonIndices;

		public List<DataModelCard> CardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IList<string> FoundCardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IList<string> NewFoundCardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IList<string> ClaimRewardCardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelIndexSummon> SummonIndicesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelCards()
		{
			throw null;
		}

		internal DataRootModelCards(List<DataModelCard> cards)
		{
			throw null;
		}

		internal DataRootModelCards(List<DataModelCard> cards, List<DataModelIndexSummon> indexes)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelCardSkins : DataRootModelBase, IDataModelCardSkins
	{
		internal List<DataModelCardSkin> skins;

		public List<DataModelCardSkin> SkinsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelCardSkin> IDataModelCardSkins.CardSkins
		{
			get
			{
				throw null;
			}
		}

		IEnumerable<IDataModelCardSkin> IDataModelCardSkins.GetAttachedSkins(string cardId)
		{
			throw null;
		}

		IDataModelCardSkin IDataModelCardSkins.GetAttachedSkin(string cardId, string skinId)
		{
			throw null;
		}

		IDataModelCardSkin IDataModelCardSkins.GetSelectedSkinOnCard(string cardId)
		{
			throw null;
		}

		IDataModelCardSkin IDataModelCardSkins.FindSkin(Func<IDataModelCardSkin, bool> predicate)
		{
			throw null;
		}

		int IDataModelCardSkins.GetAvailableCountBySkinId(string skinId)
		{
			throw null;
		}

		public DataRootModelCardSkins()
		{
			throw null;
		}

		internal IEnumerable<DataModelCardSkin> GetAttachedSkins(string cardId)
		{
			throw null;
		}

		internal DataModelCardSkin GetSkin(string skinId)
		{
			throw null;
		}

		internal DataModelCardSkin GetAttachedSkin(string cardId, string skinId)
		{
			throw null;
		}

		internal DataModelCardSkin GetSelectedSkinOnCard(string cardId)
		{
			throw null;
		}

		internal IEnumerable<DataModelCardSkin> FindSkins(Func<DataModelCardSkin, bool> predicate)
		{
			throw null;
		}

		internal DataModelCardSkin FindSkin(Func<DataModelCardSkin, bool> predicate)
		{
			throw null;
		}

		internal int GetAvailableCountBySkinId(string skinId)
		{
			throw null;
		}

		internal void AddSkin(string skinId)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelDeckInfo : DataRootModelBase
	{
		public ObscuredInt UnitsPoolCount;

		public ObscuredInt HeroesPoolCount;

		public ObscuredInt CardLevelCapLevel;

		public List<string> FavoritesCards;

		public ObscuredInt HistoricalDeckPower;

		public int UnitsPoolCountProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int HeroesPoolCountProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int CardLevelCapLevelProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<string> FavoritesCardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int HistoricalDeckPowerProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelDeckInfo()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelDungeons : DataRootModelBase, IDataModelDungeons
	{
		public Dictionary<string, DataModelProgressDungeon> Progress;

		public int LastDungeonsEpisodeEntered;

		public int LastDungeonsLevelEntered;

		public bool IsAlertDungeonsAllEnergy;

		public bool IsAlertDungeonsFactionEnergy;

		public Dictionary<string, DataModelProgressDungeon> ProgressProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int LastDungeonsEpisodeEnteredProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int LastDungeonsLevelEnteredProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsAlertDungeonsAllEnergyProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsAlertDungeonsFactionEnergyProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		int IDataModelDungeons.LastDungeonsEpisodeEntered
		{
			get
			{
				throw null;
			}
		}

		int IDataModelDungeons.LastDungeonsLevelEntered
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelDungeons.IsAlertDungeonsAllEnergy
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelDungeons.IsAlertDungeonsFactionEnergy
		{
			get
			{
				throw null;
			}
		}

		IDataModelProgressDungeon IDataModelDungeons.GetProgress(string id)
		{
			throw null;
		}

		public DataRootModelDungeons()
		{
			throw null;
		}

		public DataRootModelDungeons(bool isAlertDungeonsAllEnergy, bool isAlertDungeonsFactionEnergy)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelEquipments : DataRootModelBase
	{
		public List<DataModelEquipment> Equipments;

		internal DataModelIndexEquipmentLevelUp EquipmentsLevelUpIndexes;

		public List<DataModelEquipment> EquipmentsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelIndexEquipmentLevelUp EquipmentsLevelUpIndexesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelEquipments()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelFeature : DataRootModelBase
	{
		public Dictionary<ConfigEnums.LockFeature, bool> NeedShowWindow;

		public Dictionary<ConfigEnums.UnlockFeature, ObscuredBool> UnlockFeatures;

		public Dictionary<ConfigEnums.LockFeature, ObscuredBool> NewFeature;

		public IDictionary<int, bool> NeedShowWindowProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<int, bool> UnlockFeaturesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<int, bool> NewFeatureProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		internal void FeatureOpenAddRange(List<ConfigEnums.LockFeature> features)
		{
			throw null;
		}

		public bool IsNewFeature(ConfigEnums.LockFeature lockFeature)
		{
			throw null;
		}

		public void SetNewFeature(ConfigEnums.LockFeature lockFeature, bool newValue)
		{
			throw null;
		}

		public DataRootModelFeature()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelFragmentSummon : DataRootModelBase, IDataModelFragmentSummon
	{
		public Dictionary<string, ObscuredInt> shards;

		public Dictionary<string, ObscuredInt> limit;

		public IDictionary<string, int> shardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<string, int> limitProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, int> IDataModelFragmentSummon.Shards
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, int> IDataModelFragmentSummon.Limit
		{
			get
			{
				throw null;
			}
		}

		public DataRootModelFragmentSummon()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataRootModelFuse : DataRootModelBase, IDataModelFuse
	{
		public List<string> idShowedAlerts;

		public Dictionary<string, ObscuredInt> FuseLimit;

		public Dictionary<string, DataModelFuseElement> Fuses;

		public List<string> ActiveFuses;

		public List<string> idShowedAlertsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<string, int> FuseLimitProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<string, DataModelFuseElement> FusesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<string> ActiveFusesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IReadOnlyList<string> IDataModelFuse.IdShowedAlerts
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<string> IDataModelFuse.ActiveFuses
		{
			get
			{
				throw null;
			}
		}

		public int GetLimit(string fuseId)
		{
			throw null;
		}

		public string GetSelectedCardId(string fuseId, int slotIndex)
		{
			throw null;
		}

		public bool IsCardIdSelected(string fuseId, string cardId)
		{
			throw null;
		}

		public bool IsCardsInFuse(string cardId)
		{
			throw null;
		}

		public bool IsAlertShowed(string id)
		{
			throw null;
		}

		public DataRootModelFuse()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelGemMine : DataRootModelBase
	{
		public ObscuredInt Level;

		public int LevelProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelGemMine()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataRootModelGods : DataRootModelBase, IDataModelGods
	{
		public List<DataModelCard> Cards;

		public Dictionary<string, int> Shards;

		public float[] AltarsMultipliers;

		public Dictionary<string, bool> NewFoundedCards;

		public List<DataModelCard> CardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, int> ShardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public float[] AltarsMultipliersProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, bool> NewFoundedCardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelCard> IDataModelGods.Cards
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, int> IDataModelGods.Shards
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, bool> IDataModelGods.NewFoundedCards
		{
			get
			{
				throw null;
			}
		}

		public DataModelCard GetCard(string cardId)
		{
			throw null;
		}

		public bool HasShard(string cardId, int amount)
		{
			throw null;
		}

		public float GetAltarsMultiplier(DataTypes.CardPropertyMultiplierType multiplierType)
		{
			throw null;
		}

		public bool IsNewCard(string cardId)
		{
			throw null;
		}

		public bool IsAnyNewCardByType(ConfigEnums.CardTypes cardType)
		{
			throw null;
		}

		public int NewCardsCount()
		{
			throw null;
		}

		public bool TrySpendShard(string cardId, ConfigEnums.CardTypes cardType, int amount, List<IDataEventBase> analytics, SourceData source)
		{
			throw null;
		}

		public DataRootModelGods()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelGodsDecks : DataRootModelBase, IDataModelGodsDecks
	{
		public Dictionary<string, DataModelDeck> Decks;

		public Dictionary<string, DataModelDeck> DecksProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, IDataModelDeck> IDataModelGodsDecks.Decks
		{
			get
			{
				throw null;
			}
		}

		public bool HasDeck(string deckName)
		{
			throw null;
		}

		public IDataModelDeck GetDeck(string deckName)
		{
			throw null;
		}

		public void CopyDeck(string deckId, IDataModelDeck deck)
		{
			throw null;
		}

		public DataRootModelGodsDecks()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataRootModelGuildBosses : DataRootModelBase, IDataModelGuildBosses
	{
		internal Dictionary<ConfigEnums.GuildBossType, DataModelGuildBoss> bosses;

		internal List<ObscuredString> usedCards;

		internal ObscuredBool isUnlockedShow;

		internal ObscuredBool isAlert;

		public IDictionary<int, DataModelGuildBoss> bossesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IList<string> usedCardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isUnlockedShowProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isAlertProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IReadOnlyDictionary<ConfigEnums.GuildBossType, IDataModelGuildBoss> IDataModelGuildBosses.Bosses
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<string> IDataModelGuildBosses.UsedCards
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelGuildBosses.IsUnlockedShow
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelGuildBosses.IsAlert
		{
			get
			{
				throw null;
			}
		}

		public DataRootModelGuildBosses()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataRootModelGuildChat : DataRootModelBase, IDataModelGuildChat
	{
		public ObscuredInt ReadAnnouncementRevision;

		public ObscuredInt CloseAnnouncementRevision;

		public string Cursor;

		public string LastReadMessageId;

		public ObscuredLong LastReadMessageCreateTime;

		public ObscuredInt SentMessagesCount;

		public ObscuredLong GuildLastEditTicks;

		public int ReadAnnouncementRevisionProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int CloseAnnouncementRevisionProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string CursorProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string LastReadMessageIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long LastReadMessageCreateTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int SentMessagesCountProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long GuildLastEditTicksProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		int IDataModelGuildChat.ReadAnnouncementRevision
		{
			get
			{
				throw null;
			}
		}

		int IDataModelGuildChat.CloseAnnouncementRevision
		{
			get
			{
				throw null;
			}
		}

		string IDataModelGuildChat.Cursor
		{
			get
			{
				throw null;
			}
		}

		string IDataModelGuildChat.LastReadMessageId
		{
			get
			{
				throw null;
			}
		}

		long IDataModelGuildChat.LastReadMessageCreateTime
		{
			get
			{
				throw null;
			}
		}

		int IDataModelGuildChat.SentMessagesCount
		{
			get
			{
				throw null;
			}
		}

		long IDataModelGuildChat.GuildLastEditTicks
		{
			get
			{
				throw null;
			}
		}

		public DataRootModelGuildChat()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelGuildFragments : DataRootModelBase, IDataModelGuildFragments
	{
		internal ObscuredString helpMessageId;

		internal ObscuredString helpCardId;

		internal ObscuredLong donateTime;

		internal ObscuredLong helpTime;

		internal ObscuredLong helpTimeOut;

		internal Dictionary<string, int> helpDonation;

		internal Dictionary<string, DataModelGuildDonation> offlineHelpDonation;

		public string helpMessageIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string helpCardIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long donateTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long helpTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long helpTimeOutProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, int> helpDonationProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, DataModelGuildDonation> offlineHelpDonationProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		bool IDataModelGuildFragments.IsHelpRequestCooldown
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelGuildFragments.IsFragmentDonateCooldown
		{
			get
			{
				throw null;
			}
		}

		string IDataModelGuildFragments.FragmentHelpMessageId
		{
			get
			{
				throw null;
			}
		}

		string IDataModelGuildFragments.FragmentHelpCardId
		{
			get
			{
				throw null;
			}
		}

		long IDataModelGuildFragments.FragmentHelpTime
		{
			get
			{
				throw null;
			}
		}

		long IDataModelGuildFragments.FragmentHelpTimeout
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, int> IDataModelGuildFragments.FragmentHelpDonation
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, IDataModelGuildsDonation> IDataModelGuildFragments.FragmentOfflineHelpDonation
		{
			get
			{
				throw null;
			}
		}

		public DataRootModelGuildFragments()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataRootModelGuilds : DataRootModelBase, IDataModelGuilds
	{
		internal ObscuredBool isFirstGuild;

		internal ObscuredString guildId;

		internal GuildRole guildRole;

		internal ObscuredBool isLegendarySundayActive;

		internal ObscuredBool isShowJoinedPopUp;

		internal ObscuredBool isShowKickedPopUp;

		internal ObscuredInt guildLevel;

		internal ObscuredInt joinGuildLevel;

		internal ObscuredBool isQuestsNewAlert;

		public Dictionary<int, bool> levelRewards;

		public bool isFirstGuildProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string guildIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int guildRoleProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isLegendarySundayActiveProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isShowJoinedPopUpProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isShowKickedPopUpProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int guildLevelProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int joinGuildLevelProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isQuestsNewAlertProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<int, bool> levelRewardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		string IDataModelGuilds.GuildId
		{
			get
			{
				throw null;
			}
		}

		GuildRole IDataModelGuilds.GuildRole
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelGuilds.IsLegendarySundayActive
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelGuilds.IsShowJoinedPopUp
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelGuilds.IsShowKickedPopUp
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelGuilds.IsQuestsNewAlert
		{
			get
			{
				throw null;
			}
		}

		int IDataModelGuilds.GuildLevel
		{
			get
			{
				throw null;
			}
		}

		int IDataModelGuilds.JoinGuildLevel
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<int, bool> IDataModelGuilds.LevelRewards
		{
			get
			{
				throw null;
			}
		}

		public DataRootModelGuilds()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelGuildShop : DataRootModelBase, IDataModelGuildShop
	{
		internal Dictionary<string, int> limits;

		internal Dictionary<string, long> timerSlots;

		internal ObscuredInt timerSlotsAlert;

		internal ObscuredBool isAlert;

		public Dictionary<string, int> limitsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, long> timerSlotsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int timerSlotsAlertProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isAlertProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, int> IDataModelGuildShop.Limits
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, long> IDataModelGuildShop.TimerSlots
		{
			get
			{
				throw null;
			}
		}

		int IDataModelGuildShop.TimerSlotsAlert
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelGuildShop.IsAlert
		{
			get
			{
				throw null;
			}
		}

		public DataRootModelGuildShop()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataRootModelGuildWars : DataRootModelBase, IDataModelGuildWars
	{
		internal ObscuredString currentWarId;

		internal List<ObscuredString> usedCards;

		internal List<DataModelGuildWarDailyReward> dailyRewards;

		internal ObscuredLong joinDateTicks;

		internal List<DataModelGuildWarSeasonReward> seasonRewards;

		internal ObscuredBool isNewWarAlert;

		internal ObscuredLong warEnergyRefreshTimeTicks;

		public string currentWarIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IList<string> usedCardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelGuildWarDailyReward> dailyRewardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long joinDateTicksProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelGuildWarSeasonReward> seasonRewardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isNewWarAlertProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long warEnergyRefreshTimeTicksProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		string IDataModelGuildWars.CurrentWarId
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<string> IDataModelGuildWars.UsedCards
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelGuildWarDailyReward> IDataModelGuildWars.DailyReward
		{
			get
			{
				throw null;
			}
		}

		long IDataModelGuildWars.JoinDateTicks
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelGuildWarSeasonReward> IDataModelGuildWars.SeasonRewards
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelGuildWars.IsNewWarAlert
		{
			get
			{
				throw null;
			}
		}

		long IDataModelGuildWars.WarEnergyRefreshTimeTicks
		{
			get
			{
				throw null;
			}
		}

		public DataRootModelGuildWars()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataRootModelIAP : DataRootModelBase, IDataModelIAP
	{
		public List<DataPurchase> Purchases;

		public List<DataPurchase> PurchasesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDataPurchase GetLastPurchase(string productId)
		{
			throw null;
		}

		internal void ClearPurchaseLoot(string productId)
		{
			throw null;
		}

		public DataRootModelIAP()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelInfo : DataRootModelBase, IDataModelInfo
	{
		public Dictionary<int, int> BuildNumber;

		public List<ObscuredInt> AvailableAvatars;

		public Dictionary<AlertType, ObscuredInt> AlertsCounter;

		public int RateStatus;

		public bool IsShowArenaAlertFreeRefresh;

		public BackendType LastEnvironment;

		public Dictionary<int, int> BuildNumberProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IList<int> AvailableAvatarsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<int, int> AlertsCounterProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int RateStatusProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsShowArenaAlertFreeRefreshProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int LastEnvironmentProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		int IDataModelInfo.RateStatus
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelInfo.IsShowArenaAlertFreeRefresh
		{
			get
			{
				throw null;
			}
		}

		int IDataModelInfo.GetAlertCounter(AlertType alertType)
		{
			throw null;
		}

		public DataRootModelInfo()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelLevels : DataRootModelBase
	{
		public DataRootModelLevels()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataRootModelLiveOps : DataRootModelBase, IDataRootModelLiveOps
	{
		public Dictionary<string, DataModelLiveOps> LiveOpsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelTempleRaiding TempleRaidingProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, DataModelBotsState> BotsStateProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelBattlePass BattlePassProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, int> SeasonShownNewWeekPopUpsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, IDataModelLiveOps> IDataRootModelLiveOps.LiveOps
		{
			get
			{
				throw null;
			}
		}

		IDataModelTempleRaiding IDataRootModelLiveOps.TempleRaiding
		{
			get
			{
				throw null;
			}
		}

		IDataModelBattlePass IDataRootModelLiveOps.BattlePass
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, int> IDataRootModelLiveOps.SeasonShownNewWeekPopUps
		{
			get
			{
				throw null;
			}
		}

		public Dictionary<string, DataModelLiveOps> LiveOps
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public DataModelTempleRaiding TempleRaiding
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public DataModelBattlePass BattlePass
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public Dictionary<string, DataModelBotsState> BotsState
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public Dictionary<string, int> SeasonShownNewWeekPopUps
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public DataRootModelLiveOps()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelMail : DataRootModelBase
	{
		internal List<DataModelLetter> Letters;

		public List<DataModelLetter> LettersProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelMail()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelMain : DataRootModelBase
	{
		public List<string> Compensations;

		public ObscuredULong CardUniqCounter;

		public ObscuredULong EquipmentUniqCounter;

		public ObscuredULong LetterUniqCounter;

		public List<string> CompensationsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ulong CardUniqCounterProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ulong EquipmentUniqCounterProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ulong LetterUniqCounterProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelMain()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelMarket : DataRootModelBase, IDataModelMarket
	{
		public ObscuredLong RefreshTime;

		public List<DataModelMarketSlot> Slots;

		public Dictionary<string, int> BuyCap;

		public ObscuredBool Refreshed;

		public long RefreshTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelMarketSlot> SlotsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, int> BuyCapProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool RefreshedProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		DateTime IDataModelMarket.GetRefreshTime
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelMarketSlot> IDataModelMarket.Slots
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, int> IDataModelMarket.GetBuyCap
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelMarket.Refreshed
		{
			get
			{
				throw null;
			}
		}

		public DataRootModelMarket()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelMissions : DataRootModelBase, IDataRootModelMissions
	{
		public List<DataModelMission> MissionsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<int, int> TiersProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelMission> IDataRootModelMissions.Missions
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<DataTypes.MissionType, int> IDataRootModelMissions.Tiers
		{
			get
			{
				throw null;
			}
		}

		public List<DataModelMission> Missions
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<DataTypes.MissionType, int> Tiers
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IDataModelMission IDataRootModelMissions.GetMission(Func<IDataModelMission, bool> predicate)
		{
			throw null;
		}

		IEnumerable<IDataModelMission> IDataRootModelMissions.GetMissions(Func<IDataModelMission, bool> predicate)
		{
			throw null;
		}

		public DataRootModelMissions()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataRootModelNotifications : DataRootModelBase, IDataModelNotifications
	{
		public bool IsDisable;

		public bool DisabledSent;

		public int Timezone;

		public string Language;

		public string PushToken;

		public bool IsDisableProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool DisabledSentProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int TimezoneProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string LanguageProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string PushTokenProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		bool IDataModelNotifications.IsDisable
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelNotifications.DisabledSent
		{
			get
			{
				throw null;
			}
		}

		int IDataModelNotifications.Timezone
		{
			get
			{
				throw null;
			}
		}

		string IDataModelNotifications.Language
		{
			get
			{
				throw null;
			}
		}

		string IDataModelNotifications.PushToken
		{
			get
			{
				throw null;
			}
		}

		public DataRootModelNotifications()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelOffers : DataRootModelBase, IDataModelOffers
	{
		public int MultiSelectAttackTypeIndexProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int MultiSelectFactionIndexProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int ShowOffersCountProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		int IDataModelOffers.MultiSelectAttackTypeIndex
		{
			get
			{
				throw null;
			}
		}

		int IDataModelOffers.MultiSelectFactionIndex
		{
			get
			{
				throw null;
			}
		}

		public int MultiSelectAttackTypeIndex
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public int MultiSelectFactionIndex
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public int ShowOffersCount
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public DataRootModelOffers()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelOffersSegments : DataRootModelBase, IDataModelOffersSegments
	{
		public List<string> Segments;

		public List<string> SegmentsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IReadOnlyCollection<string> IDataModelOffersSegments.Segments
		{
			get
			{
				throw null;
			}
		}

		public DataRootModelOffersSegments()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelOffersState : DataRootModelBase, IDataModelOffersState
	{
		public List<DataModelOfferActive> activeOffers;

		public List<DataModelOfferTrigger> scheduledTriggers;

		public Dictionary<string, DataOffersStateWeight> weightModifiers;

		public Dictionary<string, DataModelOffersCooldown> cooldown;

		public Dictionary<string, DataModelOffersCooldown> showPopupCooldown;

		public DataModelOffersStats offersStats;

		public DataModelOffersStarterState starterState;

		public Dictionary<string, DateTime> statisticResets;

		public Dictionary<string, DateTime> startTimeCooldown;

		public Dictionary<string, DataModelOffersStatistics> statisticSet;

		public Dictionary<string, DataModelOffersStatistics> statisticAdd;

		public List<DataModelOfferInactive> removedOffers;

		public List<ConfigEnums.ResourceType> essenseOfferGeneration;

		public List<string> blockOfferGroup;

		public List<DataModelOfferTrigger> scheduledAllTriggers;

		public List<DataModelOfferActive> activeOffersProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelOfferTrigger> scheduledTriggersProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, DataOffersStateWeight> weightModifiersProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, DataModelOffersCooldown> cooldownProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, DataModelOffersCooldown> showPopupCooldownProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelOffersStats offersStatsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelOffersStarterState starterStateProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<string, long> statisticResetsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<string, long> startTimeCooldownProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, DataModelOffersStatistics> statisticSetProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, DataModelOffersStatistics> statisticAddProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelOfferInactive> removedOffersProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IList<int> essenseOfferGenerationProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<string> blockOfferGroupProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelOfferTrigger> scheduledAllTriggersProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IReadOnlyList<IDataOfferActive> IDataModelOffersState.ActiveOffers
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataOffersStateTriggers> IDataModelOffersState.ScheduledTriggers
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataOffersStateTriggers> IDataModelOffersState.ScheduledAllTriggers
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, IDataOffersStateWeight> IDataModelOffersState.WeightModifiers
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, IDataOffersStateCooldown> IDataModelOffersState.Cooldown
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, IDataOffersStateCooldown> IDataModelOffersState.ShowPopupCooldown
		{
			get
			{
				throw null;
			}
		}

		IDataOffersStateStats IDataModelOffersState.OffersStats
		{
			get
			{
				throw null;
			}
		}

		IDataStarterState IDataModelOffersState.StarterState
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, DateTime> IDataModelOffersState.StatisticResets
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, DateTime> IDataModelOffersState.StartTimeCooldown
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataOfferInactive> IDataModelOffersState.RemovedOffers
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataOfferBase> IDataModelOffersState.AllOffers
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<ConfigEnums.ResourceType> IDataModelOffersState.EssenseOfferGeneration
		{
			get
			{
				throw null;
			}
		}

		public DataRootModelOffersState()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataRootModelOfferwall : DataRootModelBase, IDataModelOfferwall
	{
		public string LastOpenPopupTime;

		public string LastOpenPopupTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		string IDataModelOfferwall.LastOpenPopupTime
		{
			get
			{
				throw null;
			}
		}

		public DataRootModelOfferwall()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelPlayer : DataRootModelBase
	{
		public ObscuredInt Rank;

		public string PlayerID;

		public string PlayerName;

		public bool IsNameChanged;

		public bool IsAvatarChanged;

		public ObscuredInt AvatarIndex;

		public ObscuredBool IsBetaTest;

		public string JoinVersion;

		public List<string> PlayerIdHistory;

		public bool IsNewAvatar;

		public int RankProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string PlayerIDProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string PlayerNameProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsNameChangedProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsAvatarChangedProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int AvatarIndexProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsBetaTestProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<string> PlayerIdHistoryProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string JoinVersionProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsNewAvatarProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelPlayer()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelResources : DataRootModelBase
	{
		public Dictionary<ConfigEnums.ResourceType, ObscuredInt> Resources;

		public IDictionary<int, int> ResourcesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelResources()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelRewards : DataRootModelBase
	{
		public ObscuredInt CurrentDailyRewardDay;

		public List<DataModelRewardsDaily> DailyRewardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataModelAdRewards AdRewardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int CurrentDailyRewardDayProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<DataModelRewardsDaily> DailyRewards
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public DataModelAdRewards AdRewards
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public DataRootModelRewards()
		{
			throw null;
		}

		public DataRootModelRewards(IEnumerable<DataModelRewardsDaily> generateDailyRewards)
		{
			throw null;
		}

		internal void Update(IReadOnlyList<DataModelRewardsDaily> rewardsDailies)
		{
			throw null;
		}
	}
	[Serializable]
	public class DataRootModelSeeds : DataRootModelBase, IDataModelSeeds
	{
		public int BaseSeed;

		public Dictionary<string, int> Seeds;

		public int BaseSeedProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, int> SeedsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelSeeds()
		{
			throw null;
		}

		public DataRootModelSeeds(string playerId)
		{
			throw null;
		}

		internal int GenerateSeed<T>() where T : IDataRequest
		{
			throw null;
		}

		public int GetSeed<T>() where T : IDataRequest
		{
			throw null;
		}
	}
	[Serializable]
	public class DataRootModelSettings : DataRootModelBase, IDataModelSettings
	{
		public bool DontShowSacrificeCard3Stars;

		public bool DontShowSacrificeCardWithEquipments;

		public bool DontShowPossibleUseCardInFuse;

		public bool DontShowSacrificeCardWithFoil;

		public bool IsUsingFastSacrificeRareCards;

		public bool IsUsingFastSacrificeEpicCards;

		public bool IsPriorityFastSacrificeBrews;

		public bool DontShowSacrificeCardTrait;

		public bool DontShowSacrificeCardSkins;

		public int EquipmentUpgradeOption;

		public bool DontShowSacrificeCard3StarsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool DontShowSacrificeCardWithEquipmentsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool DontShowPossibleUseCardInFuseProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool DontShowSacrificeCardWithFoilProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsUsingFastSacrificeRareCardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsUsingFastSacrificeEpicCardsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsPriorityFastSacrificeBrewsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool DontShowSacrificeCardTraitProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int EquipmentUpgradeOptionProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool DontShowSacrificeCardSkinsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		bool IDataModelSettings.DontShowSacrificeCard3Stars
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelSettings.DontShowSacrificeCardWithEquipments
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelSettings.DontShowPossibleUseCardInFuse
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelSettings.DontShowSacrificeCardWithFoil
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelSettings.IsUsingFastSacrificeRareCards
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelSettings.IsUsingFastSacrificeEpicCards
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelSettings.IsPriorityFastSacrificeBrews
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelSettings.DontShowSacrificeCardTrait
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelSettings.DontShowSacrificeCardSkins
		{
			get
			{
				throw null;
			}
		}

		int IDataModelSettings.EquipmentUpgradeOption
		{
			get
			{
				throw null;
			}
		}

		public DataRootModelSettings()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelShop : DataRootModelBase
	{
		public List<DataModelShopPack> Packs;

		public List<DataModelShopPack> PacksProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelShop()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelSparringPit : DataRootModelBase
	{
		public List<DataModelSparringPitSlot> Slots;

		public List<DataModelSparringPitSlot> SlotsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelSparringPit()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelStatistics : DataRootModelBase
	{
		public Dictionary<string, ObscuredInt> Statistics;

		public Dictionary<int, ObscuredLong> ActiveDays;

		public ObscuredInt PurchasesCount;

		public Dictionary<string, ObscuredLong> EventToTimeMap;

		public IDictionary<string, int> StatisticsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<int, long> ActiveDaysProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int PurchasesCountProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<string, long> EventToTimeMapProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelStatistics()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelSubscription : DataRootModelBase
	{
		public ObscuredString SubscriptionId;

		public ObscuredLong SubscriptionRewardTime;

		public string SubscriptionIdProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long SubscriptionRewardTimeProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelSubscription()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelTimers : DataRootModelBase, IDataModelTimers
	{
		public Dictionary<TimersType, ObscuredLong> Timers;

		public Dictionary<ConfigEnums.ResourceType, ObscuredLong> Resources;

		public Dictionary<ConfigEnums.ResourceType, ObscuredLong> TemporaryResources;

		public ObscuredLong TimeShift;

		public ObscuredLong CheatTimeShift;

		public ObscuredLong ServerCheatTimeShift;

		public IDictionary<int, long> TimersProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<int, long> ResourcesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<int, long> TemporaryResourcesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long TimeShiftProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long CheatTimeShiftProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long ServerCheatTimeShiftProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DateTime GetTimer(TimersType key)
		{
			throw null;
		}

		public void SetTimer(TimersType key, DateTime value)
		{
			throw null;
		}

		public DateTime GetResource(ConfigEnums.ResourceType key)
		{
			throw null;
		}

		public DateTime GetTempResource(ConfigEnums.ResourceType key)
		{
			throw null;
		}

		public IEnumerable<ResourceTimerData> GetAllResourceTimers()
		{
			throw null;
		}

		public DataRootModelTimers()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelTower : DataRootModelBase, IDataModelTower
	{
		public ObscuredBool IsActive;

		public ObscuredInt MaxProgress;

		public ObscuredInt LastProgress;

		public ObscuredInt MaxFloor;

		public ObscuredInt CheckpointRewardTaken;

		public Dictionary<string, ObscuredInt> PricesShiftIndex;

		public bool WasShownOpenPopup;

		public bool IsActiveProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int MaxProgressProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int LastProgressProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int MaxFloorProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int CheckpointRewardTakenProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<int, DataModelTowerLoot> LootProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDictionary<string, int> PricesShiftIndexProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool WasShownOpenPopupProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		bool IDataModelTower.IsActive
		{
			get
			{
				throw null;
			}
		}

		int IDataModelTower.MaxProgress
		{
			get
			{
				throw null;
			}
		}

		int IDataModelTower.LastProgress
		{
			get
			{
				throw null;
			}
		}

		int IDataModelTower.MaxFloor
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyDictionary<string, int> IDataModelTower.PricesShiftIndex
		{
			get
			{
				throw null;
			}
		}

		bool IDataModelTower.WasShownOpenPopup
		{
			get
			{
				throw null;
			}
		}

		public Dictionary<int, DataModelTowerLoot> Loot
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelTower()
		{
			throw null;
		}

		public void ResetTower()
		{
			throw null;
		}

		public bool UpdateTowerEvents()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelTownHall : DataRootModelBase
	{
		public Dictionary<ConfigEnums.FractionType, ObscuredInt> FractionsLevel;

		public IDictionary<int, int> FractionsLevelProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelTownHall()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelTraits : DataRootModelBase, IDataModelTraits
	{
		private Dictionary<string, int> _traits;

		internal List<DataModelTrait> traits;

		public List<DataModelTrait> TraitsProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelTrait> Traits
		{
			get
			{
				throw null;
			}
		}

		public int GetTraitLevel(string cardId)
		{
			throw null;
		}

		public DataRootModelTraits()
		{
			throw null;
		}

		public DataRootModelTraits(List<DataModelTrait> traits)
		{
			throw null;
		}

		public void UpdateTraitLevel(string cardId, int level)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class DataRootModelTutorial : DataRootModelBase
	{
		public Dictionary<string, bool> Stages;

		public Dictionary<string, bool> StagesProto
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRootModelTutorial()
		{
			throw null;
		}
	}
	[Serializable]
	public abstract class DataRootModelBase : DataModelBase
	{
		protected DataRootModelBase()
		{
			throw null;
		}
	}
	public static class DataLogicUtils
	{
		private struct GenerationOffer
		{
			public readonly IOfferConfig Config;

			public readonly float Weight;

			public GenerationOffer(IOfferConfig inConfig, float inWeight)
			{
				throw null;
			}
		}

		internal enum StarterOffersStatus
		{
			None,
			Shown,
			Declined,
			Missed,
			Bought
		}

		private sealed class <>c__DisplayClass60_0
		{
			public string indexType;

			public <>c__DisplayClass60_0()
			{
				throw null;
			}

			internal bool <SummonCards>b__0(DataModelIndexSummon item)
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <>c__DisplayClass61_0
		{
			public DataFeatureLiveOps featureLiveOps;

			public string summonType;
		}

		private sealed class <GenerateLootByGroup>d__17 : IEnumerable<DataModelItem>, IEnumerable, IEnumerator<DataModelItem>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private DataModelItem <>2__current;

			private int <>l__initialThreadId;

			private string groupId;

			public string <>3__groupId;

			private IGameRandom random;

			public IGameRandom <>3__random;

			private List<string> usedGroupItems;

			public List<string> <>3__usedGroupItems;

			private int rank;

			public int <>3__rank;

			private int limit;

			public int <>3__limit;

			private bool isLimited;

			public bool <>3__isLimited;

			private List<DataModelItem> <groupGameItems>5__2;

			private int <gi>5__3;

			DataModelItem IEnumerator<DataModelItem>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GenerateLootByGroup>d__17(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<DataModelItem> IEnumerable<DataModelItem>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		private sealed class <SummonCards>d__60 : IEnumerable<IConfigCard>, IEnumerable, IEnumerator<IConfigCard>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private IConfigCard <>2__current;

			private int <>l__initialThreadId;

			private string summonType;

			public string <>3__summonType;

			private IDataRequestContext context;

			public IDataRequestContext <>3__context;

			private IGameRandom random;

			public IGameRandom <>3__random;

			private int summonAmount;

			public int <>3__summonAmount;

			private <>c__DisplayClass60_0 <>8__1;

			private int eventMultiplier;

			public int <>3__eventMultiplier;

			private Dictionary<string, int> summonIndexHistory;

			public Dictionary<string, int> <>3__summonIndexHistory;

			private IGameTime time;

			public IGameTime <>3__time;

			private List<string> badConfigs;

			public List<string> <>3__badConfigs;

			private DataModelIndexSummon <indexes>5__2;

			private int <maxTry>5__3;

			private DataFeatureSummon <dataFeatureSummon>5__4;

			private IDataSummonPanel <summonPanel>5__5;

			private ConfigEnums.SummonRarityType[] <rares>5__6;

			private int <summonItemsCounter>5__7;

			IConfigCard IEnumerator<IConfigCard>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <SummonCards>d__60(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<IConfigCard> IEnumerable<IConfigCard>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		internal const string NothingKey = "Nothing";

		private static IDataContext _context;

		private const string AddBigTrigger = "add_big";

		private const string AddSmallTrigger = "add_small";

		private const string StarterTrigger = "starter";

		private const string StatisticRandomPrefix = "random_";

		private static readonly int starterOffersLevel;

		private static readonly DateTime _ZeroTime;

		private static Dictionary<string, ConfigEnums.TimeStatisticKeys> timeStatKeys;

		private static HashSet<string> timeNames;

		private static readonly string _StatisticsDataTimeKey;

		private static readonly Dictionary<IDataSegmentCondition, int> _CachedSegmentValues;

		private static readonly Dictionary<ConfigEnums.CountryCode, int> _CachedCountryValues;

		internal static object CreateData(string collectionId, IGameRandom random, IGameTime gameTime)
		{
			throw null;
		}

		internal static List<DataModelIndexSummon> GenerateSummonIndexes(IConfig config, IGameRandom random)
		{
			throw null;
		}

		internal static DataModelIndexSummon GenerateSummonIndex(string summonType, IConfig config, IGameRandom random, float modification = 1f)
		{
			throw null;
		}

		internal static List<DataModelItem> ApplySubscriptionBonus(List<DataModelItem> loot, IDataRequestContext context)
		{
			throw null;
		}

		internal static Dictionary<ConfigEnums.FractionType, ObscuredInt> GenerateTownHallBaseValues()
		{
			throw null;
		}

		internal static void ValidateSparringPit(List<DataModelSparringPitSlot> slots)
		{
			throw null;
		}

		internal static List<DataModelMarketLootItem> GenerateMarketLoot(int rank, IGameRandom random, int limit = -1, bool withChanceLoot = true)
		{
			throw null;
		}

		internal static bool TryCreateGameItem(string itemID, int amount, IConfig config, out DataModelItem item, string eventId = "")
		{
			throw null;
		}

		private static DataModelItem CreateGameItem(string itemID, int amount, IConfig config, string eventId = "")
		{
			throw null;
		}

		public static void SetContext(IDataContext context)
		{
			throw null;
		}

		public static List<DataModelItem> GenerateLoot(IEnumerable<IDataLootConfig> lootEntries, int rank, IGameRandom random = null, int limit = -1, bool withChanceLoot = true, string eventId = "")
		{
			throw null;
		}

		public static IReadOnlyList<IDataModelItem> MergeRewards(IReadOnlyList<IDataModelItem> rawRewards)
		{
			throw null;
		}

		private static bool TryMergeLuckyBoard(IDataModelItem a, IDataModelItem b)
		{
			throw null;
		}

		private static int LootSortFunc(IDataModelItem a, IDataModelItem b)
		{
			throw null;
		}

		private static IEnumerable<IDataLootConfig> GetLootEntriesFromGroup(IGameItemGroup group, IGameRandom random, List<string> usedGroupItems = null)
		{
			throw null;
		}

		private static IEnumerable<DataModelItem> GenerateLootByGroup(string groupId, List<string> usedGroupItems, int rank, bool isLimited, int limit, IGameRandom random)
		{
			throw null;
		}

		internal static List<DataModelRewardsDaily> GenerateDailyRewards(int rank, IGameRandom random)
		{
			throw null;
		}

		internal static List<DataModelActivityReward> GenerateActivityRewards(IDataContext context, int rank, IGameRandom random)
		{
			throw null;
		}

		internal static List<DataModelCard> GenerateStartCards(IReadOnlyList<string> cardIds, IModuleConfigCards cardConfig)
		{
			throw null;
		}

		private static void RestoreStamina(ConfigEnums.ResourceType resourceType, int rank, IDataRequestContext context, List<IDataEventBase> events)
		{
			throw null;
		}

		private static void RestoreStamina(ConfigEnums.ResourceType resourceType, int rank, IDataRequestContext context, int amount, ref int staminaCount, List<IDataEventBase> events)
		{
			throw null;
		}

		internal static List<IDataEventBase> ApplyLoot(IReadOnlyList<IDataModelItem> loot, IDataRequestContext context, SourceData source, bool isPayment, ref bool missionTrigger, IGameRandom random, IGameTime time, List<IDataModelCard> addedCards = null)
		{
			throw null;
		}

		public static void TryAddAvatar(DataPlayer playerData, int avatarId, List<IDataEventBase> events)
		{
			throw null;
		}

		private static void ApplyEquipmentLootEvents(DataModelEquipment newEquipment, List<IDataEventBase> events, IDataRequestContext context, SourceData source, ref bool missionTrigger, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		public static List<IDataEventBase> ApplyLootWithLimits(IEnumerable<IDataModelItem> loot, List<IDataModelItem> applyLoot, IDataRequestContext context, SourceData source, bool isPayment, ref bool missionTrigger, DataModelLetter letterLootOverflow, out bool isLootOverflow, IGameRandom random, IGameTime time, List<IDataModelCard> addedCards = null, bool isWaitReactLootOverflow = true, bool ignoreCardsOverflow = false)
		{
			throw null;
		}

		private static void AddLootWithLimits(IEnumerable<IDataModelItem> loot, List<IDataModelItem> lootWithLimits, List<IDataModelItem> lootToMail, ref bool isUnitCards, ref int freeUnitsSlots, ref bool isOverflowUnitsSlots, ref int overflowCardCount, ref bool isHeroCards, ref int freeHeroSlots, ref bool isOverflowHeroSlots, ref int freeEquipmentSlots, ref bool isOverflowEquipmentSlots, bool ignoreCardsOverflow)
		{
			throw null;
		}

		internal static bool UpdateTutorial(Dictionary<string, bool> tutorial, DataPlayer player)
		{
			throw null;
		}

		internal static List<IDataEventBase> LevelUp(int fromRank, int toRank, IDataRequestContext context, ref bool triggerMission, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		internal static List<IConfigCard> GetSummonCards(IReadOnlyList<IDataSummonCard> summonCards, ConfigEnums.SummonRarityType rarity, IDataRequestContext context, IGameTime time)
		{
			throw null;
		}

		internal static void SetCardsSlotsStats(IDataRequestContext context)
		{
			throw null;
		}

		internal static void SetCardsStats(IDataRequestContext context)
		{
			throw null;
		}

		internal static void TryStartResourceTimer(DataPlayer player, ConfigEnums.ResourceType resource, IGameTime gameTime, DateTime? startTime = null)
		{
			throw null;
		}

		internal static List<DataModelItem> AutoSellEquipment(IReadOnlyList<DataModelItem> loot, List<IDataEventBase> events, IDataRequestContext context, IReadOnlyList<int> itemRanks, SourceData source, ref bool missionTrigger, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		internal static List<IDataEventBase> UpdateResourceTimers(IDataRequestContext context, IGameTime time)
		{
			throw null;
		}

		public static Dictionary<string, DataModelDeck> GenerateStartDeck(IReadOnlyList<IDataDeckDefault> startDeck, List<DataModelCard> cardsCards)
		{
			throw null;
		}

		internal static Dictionary<ConfigEnums.ResourceType, ObscuredInt> GenerateResources(IConfig config)
		{
			throw null;
		}

		internal static List<DataModelProgressCampaign> GenerateLevelOpen(int count)
		{
			throw null;
		}

		internal static Dictionary<string, bool> GenerateTutorial()
		{
			throw null;
		}

		internal static List<DataModelIndexEquipmentLevelUpLevel> RegenerateEquipmentUpdateIndexes(IGameRandom random)
		{
			throw null;
		}

		internal static Dictionary<TimersType, ObscuredLong> GenerateTimers(long timeShift, IGameTime gameTime)
		{
			throw null;
		}

		internal static Dictionary<string, ObscuredInt> GenerateStatistics()
		{
			throw null;
		}

		internal static long GenerateTimeShift()
		{
			throw null;
		}

		internal static DateTime GetNextTimeFromNow(DateTime now, TimeSpan duration)
		{
			throw null;
		}

		internal static DateTime GetNextDailyTimeFromNow(DateTime now, TimersType dailyUpdateTime)
		{
			throw null;
		}

		internal static DateTime GetNextWeeklyTimeFromNow(DateTime now)
		{
			throw null;
		}

		internal static DateTime GetNextMonthlyTimeFromNow(DateTime now)
		{
			throw null;
		}

		internal static DateTime GetNextArenaUpdateTimeFromNow(DateTime now, TimeSpan timeShift)
		{
			throw null;
		}

		internal static DateTime GetNextDailyUtcTime6FromNow(DateTime now, TimeSpan timeShift)
		{
			throw null;
		}

		internal static DateTime GetNextWeeklyUtcTime6FromNow(DateTime now, TimeSpan timeShift)
		{
			throw null;
		}

		internal static string GetLeagueSeasonChestId(DateTime dateTime)
		{
			throw null;
		}

		internal static List<DataModelShopPack> GenerateShopPacks()
		{
			throw null;
		}

		internal static DataRootModelArena GenerateArena(IConfig config)
		{
			throw null;
		}

		internal static DataRootModelArena GenerateArena(int cups, DataTypes.Leagues league, int startCount, List<DataTypes.Leagues> reward)
		{
			throw null;
		}

		internal static List<ConfigEnums.LockFeature> RankUpOrStageCompleteCheckFeature(int rank, int stage)
		{
			throw null;
		}

		public static float GetGemMineCountFloat(IDataPlayer dataPlayer, IConfig config, IGameTime gameTime)
		{
			throw null;
		}

		internal static void ResetArenaMilestones(IDataRequestContext context)
		{
			throw null;
		}

		internal static void ResetGuildQuestsDaily(IDataRequestContext context)
		{
			throw null;
		}

		internal static void AddCustomMail(string letterId, IReadOnlyList<DataModelItem> items, DataPlayer playerData, int ltv, IGameTime gameTime)
		{
			throw null;
		}

		internal static IEnumerable<IConfigCard> SummonCards(IDataRequestContext context, string summonType, int summonAmount, int eventMultiplier, IGameRandom random, IGameTime time, List<string> badConfigs = null, Dictionary<string, int> summonIndexHistory = null)
		{
			throw null;
		}

		public static string GetIndexType(string summonType)
		{
			throw null;
		}

		internal static bool UpdateGlobalStrengthMultipl(DataRootModelGods dataModelGods, IConfigGodsUpgrade config)
		{
			throw null;
		}

		internal static int GetDailyActivityDay(IDataRequestContext context)
		{
			throw null;
		}

		internal static IEnumerable<IDataEventBase> RestoreSkipTickets(IDataRequestContext context)
		{
			throw null;
		}

		private static void UpdateProgressSummonStatistics(DataPlayer player, string summonIndexType, int eventMultiplier, ConfigEnums.SummonRarityType summonRarity, bool isReset)
		{
			throw null;
		}

		private static bool IsNextGuaranteedSummon(IDataRequestContext context, string summonType, string summonIndexType, ConfigEnums.SummonRarityType rarity, int eventMultiplier)
		{
			throw null;
		}

		private static int GetSubscriptionBoost(ConfigEnums.ResourceType resourceType, int amount)
		{
			throw null;
		}

		public static void UpdateUniversalShop(IDataRequestContext context, string shopId)
		{
			throw null;
		}

		public static bool IsValidDeckCards(IReadOnlyList<IDataModelCard> cards)
		{
			throw null;
		}

		public static List<IDataEventBase> BoostLevel(DataModelCard dataDeckCard, int level, IGameRandom random)
		{
			throw null;
		}

		public static List<IDataEventBase> FakeEquip(DataModelCard dataDeckCard, int level, IGameRandom random)
		{
			throw null;
		}

		public static List<IDataModelCard> GetSelectedDeckCards(IDataRequestContext context)
		{
			throw null;
		}

		public static void ResetCardSkins(IDataRequestContext context, IDataModelCard card, SourceData source, List<IDataEventBase> events)
		{
			throw null;
		}

		public static void AddResource(DataPlayer playerData, ConfigEnums.ResourceType resourceType, int value, SourceData source, List<IDataEventBase> events)
		{
			throw null;
		}

		public static int GetEquipmentFreeSlots(IDataRequestContext context)
		{
			throw null;
		}

		public static int GetEquipmentFreeSlots(IDataPlayer dataPlayer, IConfigEquipment configEquipment)
		{
			throw null;
		}

		public static IReadOnlyList<IConfigSetEquipment> GetAllSetsInCard(IDeckCard card)
		{
			throw null;
		}

		internal static IConfigItemGenerationWeight FindFilter(IReadOnlyList<IConfigItemGenerationWeight> configItemGenerationWeights, DataModelEquipment equipment)
		{
			throw null;
		}

		public static IDataModelEquipment GenerateEquipment(IConfigItemGenerationDefinition itemGenerationDefinition, EquipmentSlot equipmentSlot, string equipmentSetId, EquipmentRarity equipmentRarity, int equipmentRank, int equipmentLevel, ConfigEnums.FractionType equipmentFaction, EquipmentType equipmentType, IConfig config, bool isFake = false)
		{
			throw null;
		}

		public static IDataModelEquipment GenerateEquipment(IDataLootConfig loot, IConfig config, bool isFake = false)
		{
			throw null;
		}

		public static IDataModelEquipment GenerateEquipment(IConfigItemGenerationDefinition itemGenerationDefinition, IConfig config, bool isFake)
		{
			throw null;
		}

		public static List<IDataModelEquipmentAttribute> GenerateAttributes(EquipmentSlot equipmentSlot, string equipmentSetId, EquipmentRarity equipmentRarity, int equipmentRank, int equipmentLevel, string idAttributeConfig, IReadOnlyList<EquipmentAttributeType> attributeTypes)
		{
			throw null;
		}

		public static List<IDataModelEquipmentAttribute> GenerateRandomAttributes(EquipmentSlot equipmentSlot, string equipmentSetId, EquipmentRarity equipmentRarity, int equipmentRank, int equipmentLevel, string idAttributeConfig)
		{
			throw null;
		}

		public static IDataModelEquipment GetEquipmentToLevel(IDataModelEquipment equipment, int toLevel)
		{
			throw null;
		}

		public static int GetSecondaryStatCount(IDataModelEquipment equipment, int secondaryAttributeIndex, IConfig config)
		{
			throw null;
		}

		public static int GetSetFactionCount(IDataModelEquipment equipment, IConfig config)
		{
			throw null;
		}

		private static string GenerateValue(string id, ConfigEnums.WeightItemType type, IConfig config, EquipmentSlot equipmentSlot, string equipmentSetId, EquipmentRarity equipmentRarity, int equipmentRank, EquipmentAttributeType equipmentPrimaryAttributeType, List<string> ignoreList)
		{
			throw null;
		}

		public static IConfigItemGenerationWeight FindFilter(IReadOnlyList<IConfigItemGenerationWeight> generationWeights, EquipmentSlot equipmentSlot, string equipmentSetId, EquipmentRarity equipmentRarity, int equipmentRank, EquipmentAttributeType equipmentPrimaryAttributeType)
		{
			throw null;
		}

		internal static void DayChanged(IDataRequestContext context)
		{
			throw null;
		}

		internal static void DayCircleChanged(IDataRequestContext context)
		{
			throw null;
		}

		internal static bool CheckOffers(IDataRequestContext context, List<IDataEventBase> events, IGameTime time, IGameRandom random)
		{
			throw null;
		}

		internal static bool CheckOffers(int stageNum, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		internal static bool UpdateOffers(IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc)
		{
			throw null;
		}

		private static bool TryGenerateOfferByStartTime(IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc)
		{
			throw null;
		}

		private static bool HasOffer(IOfferConfig offer, IDataRequestContext context)
		{
			throw null;
		}

		private static void TryGenerateOfferByTriggerAndStartTime(string triggerId, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc)
		{
			throw null;
		}

		private static void TryGenerateAllOffersByTriggerAndStartTime(string triggerId, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc)
		{
			throw null;
		}

		private static bool TryGenerateOfferByTrigger(string triggerId, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc)
		{
			throw null;
		}

		private static void TryGenerateAllOffersByTrigger(string triggerId, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc)
		{
			throw null;
		}

		private static bool CheckOfferStartTime(DateTime serverTime, IOfferConfig config, IDataRequestContext context)
		{
			throw null;
		}

		private static bool CheckOfferSegment(string offerSegment, IDataRequestContext context)
		{
			throw null;
		}

		internal static void CheckStartOffers(int level, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc)
		{
			throw null;
		}

		internal static void OfferBought(string offerId, IDataRequestContext context, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		internal static void TriggerOfferByID(string id, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		internal static DataModelOfferActive TriggerOffer(IOfferConfig offer, float inWeight, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc)
		{
			throw null;
		}

		private static DataModelOfferActive AddActiveOffer(DataModelOfferActive activeModelOffer, IOfferConfig offer, IDataRequestContext context, List<IDataEventBase> events)
		{
			throw null;
		}

		private static int SortComparison(IConfig config, IDataOfferActive offer1, IDataOfferActive offer2)
		{
			throw null;
		}

		internal static void ReGenerateLootFromConfig(DataModelOfferActive offer, DataRootModelOffersState offersSate, int rank, IDataRequestContext context, IGameRandom random)
		{
			throw null;
		}

		public static IReadOnlyList<IDataModelItem> GetOfferLoot(string offerId, IGameTime time = null, IGameRandom random = null)
		{
			throw null;
		}

		internal static IReadOnlyList<IDataModelItem> GetMultiOfferRewards(IReadOnlyList<IDataModelItem> items)
		{
			throw null;
		}

		internal static DataModelOfferActive CreateOfferFromConfig(IOfferConfig offer, float inWeight, DataPlayer playerData, IConfig config, DataRootModelOffersState offersSate, DateTime time, DateTime timeUtc, int rank, IGameRandom random)
		{
			throw null;
		}

		internal static void SetOfferTimer(DataModelOfferActive activeOffer, IOfferConfig offer, DataPlayer playerData, DateTime time)
		{
			throw null;
		}

		internal static void AddCooldownForGroup(DataRootModelOffersState offerState, IOfferConfig config, DateTime now)
		{
			throw null;
		}

		private static TimeSpan GetLeftTime(DataPlayer player, TimersType timerType, DateTime time)
		{
			throw null;
		}

		private static ConfigEnums.ResourceType GenerateNextEssense(DataRootModelOffersState offers, IGameRandom random)
		{
			throw null;
		}

		internal static int GetStatistic(DataPlayer player, string key, int defaultValue = 0)
		{
			throw null;
		}

		private static int GenerateSeedFromString(string input)
		{
			throw null;
		}

		private static int GetRandomStatistic(string key)
		{
			throw null;
		}

		internal static void SetStatistic(DataPlayer player, string key, int value, IGameTime gameTime, bool executeSegmentsActions = true)
		{
			throw null;
		}

		private static int GetTimeStatistic(DataPlayer player, string key, IGameTime gameTime)
		{
			throw null;
		}

		internal static void UpdateSegments(DataPlayer player, IGameTime time, IDataAnalytics analytics, bool executeSegmentsActions = true)
		{
			throw null;
		}

		internal static int GetCountryValue(string rawCountryCode)
		{
			throw null;
		}

		internal static IDataEventBase[] TryAddToMoneyBox(IDataRequestContext context, ConfigEnums.ResourceType resource, int value, IGameTime gameTime)
		{
			throw null;
		}

		private static void SetOffersAdditionalParams(DataPlayer player, IEnumerable<ISegmentAction> parameters, IGameTime time)
		{
			throw null;
		}

		internal static void TryRemoveActiveOffer(DataRootModelOffersState offers, DataModelOfferActive activeModelOffer, bool isBought)
		{
			throw null;
		}

		private static void RemoveActiveOffer(DataRootModelOffersState offers, IDataOfferActive active)
		{
			throw null;
		}

		internal static void TryClearRemovedOffer(DataRootModelOffersState offers, DataModelOfferInactive removeModelOffer)
		{
			throw null;
		}

		private static void ClearRemovedOffer(DataRootModelOffersState offers, IDataOfferInactive offer)
		{
			throw null;
		}

		internal static bool IsAvailableOffer(IOfferConfig config, IDataOfferActive active, DateTime serverTime)
		{
			throw null;
		}

		internal static void ValidateDecks(Dictionary<string, DataModelDeck> decks)
		{
			throw null;
		}

		internal static void ValidateTimers(Dictionary<TimersType, ObscuredLong> dataTimers, DataPlayer player, IGameTime gameTime)
		{
			throw null;
		}

		internal static void ValidateTutorial(Dictionary<string, bool> tutorials)
		{
			throw null;
		}

		internal static List<DataModelSparringPitSlot> ValidatePit(DataRootModelSparringPit sparringPit, IDataRequestContext context)
		{
			throw null;
		}

		internal static int ValidatePassiveIncomeBuildings(DataRootModelGemMine gemMine, IDataRequestContext context, IGameTime gameTime)
		{
			throw null;
		}

		internal static void ValidateOffersState(DataRootModelOffersState offersState, DateTime timeUtc, IDataRequestContext context)
		{
			throw null;
		}

		internal static void ValidateCards(DataRootModelCards cards, DataRootModelCards cards0, DataRootModelCards cards1, DataRootModelCards cards2, DataRootModelCards cards3, IDataRequestContext context, IGameRandom random, IGameTime gameTime)
		{
			throw null;
		}

		private static void ValidateCards(DataRootModelCards cards, List<DataModelItem> items, IDataRequestContext context, ref int ltvFromCompensation, IGameRandom random)
		{
			throw null;
		}

		internal static void ValidateTraits(IList<DataModelCard> allCards, DataRootModelTraits traits)
		{
			throw null;
		}

		internal static void ValidateEquipments(DataPlayer player)
		{
			throw null;
		}

		internal static void ValidateCardSkins(IDataRequestContext context)
		{
			throw null;
		}

		internal static void ValidateCompensations(IList<DataModelCard> allCards, IList<DataModelEquipment> allEquipments, IDataRequestContext context, IGameRandom random, IGameTime gameTime)
		{
			throw null;
		}

		private static int GetAbilityMaxLevel(IDeckCard card, ConfigEnums.AbilitySlot slot, IDataRequestContext context)
		{
			throw null;
		}

		internal static void ValidateShopPacks(List<DataModelShopPack> shopPacks, DataPlayer player)
		{
			throw null;
		}

		internal static void ValidateTowerEvent(DataRootModelTower towerEvent, List<IDataEventBase> events, IDataRequestContext context, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		internal static List<DataModelLetter> ValidateMail(List<DataModelLetter> dataMail, MailConfig remoteMailConfig, Version migrateVersion, List<MailLetterConfig> backendMail, IDataRequestContext context, IGameRandom random, IGameTime gameTime)
		{
			throw null;
		}

		public static bool CheckLetterConditions(MailLetterConfig letterConfig)
		{
			throw null;
		}

		private static void ValidateLetter(List<DataModelLetter> dataMail, DataModelLetter dataLetter, MailLetterConfig letterConfig, Version migrateVersion, IDataRequestContext context, IGameRandom random, IGameTime gameTime)
		{
			throw null;
		}

		internal static void ValidateMissions(DataRootModelMissions dataMissions, IDataRequestContext context, List<IDataEventBase> events, bool isCreated, ref bool wasTriggered, IGameRandom random, IGameTime time)
		{
			throw null;
		}

		internal static void ValidateLiveOps(DataRootModelLiveOps dataLiveOps, IDataRequestContext context, IGameRandom random)
		{
			throw null;
		}

		internal static void ValidateHistoricalDeckPower(DataPlayer player, DataRootModelCards cards, DataRootModelCards cards0, DataRootModelCards cards1, DataRootModelCards cards2, DataRootModelCards cards3, IDataRequestContext context)
		{
			throw null;
		}

		internal static void ValidatePlayer(DataRootModelPlayer player, IDataRequestContext context)
		{
			throw null;
		}

		internal static List<DataModelCard> ValidateGods(DataPlayer player, IDataRequestContext context, SourceData source, List<IDataEventBase> events, IGameRandom random)
		{
			throw null;
		}

		private static void AddGodCard(DataPlayer player, IDataRequestContext context, SourceData source, List<IDataEventBase> events, List<DataModelCard> cards, IFragmentSummonCardConfig shardConfig)
		{
			throw null;
		}

		internal static void ValidateGuildShop(IDataRequestContext context)
		{
			throw null;
		}

		public static void ValidateGuilds(DataRootModelGuilds playerGuilds)
		{
			throw null;
		}

		static DataLogicUtils()
		{
			throw null;
		}

		internal static bool <GetIndexType>g__IsSeasonSummon|61_0(string eventId, out string seasonIndexType, ref <>c__DisplayClass61_0 P_2)
		{
			throw null;
		}

		internal static bool <GetIndexType>g__IsSeasonGroup|61_1(string eventGroupGroupId, ref <>c__DisplayClass61_0 P_1)
		{
			throw null;
		}
	}
}

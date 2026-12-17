namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public static class DataLogicUtils
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IPassiveIncomeBuilding, Boolean> <>9__7_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataEventBase, Boolean> <>9__23_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<DataModelLetter, Boolean> <>9__26_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDataModelItem, DataModelItem> <>9__26_1; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IRankLock, Boolean> <>9__55_0; //Field offset: 0x28
		[Nullable(0)]
		public static Func<DataModelMission, Boolean> <>9__57_0; //Field offset: 0x30
		[Nullable(0)]
		public static Func<DataModelMission, Boolean> <>9__58_0; //Field offset: 0x38
		[Nullable(0)]
		public static Func<IDataSummonCard, SummonRarityType> <>9__60_1; //Field offset: 0x40
		[Nullable(0)]
		public static Comparison<SummonRarityType> <>9__60_2; //Field offset: 0x48
		[Nullable(0)]
		public static Func<IConfigItemGenerationDefinition, Boolean> <>9__71_1; //Field offset: 0x50
		[Nullable(0)]
		public static Func<IDataOfferActive, Boolean> <>9__97_0; //Field offset: 0x58
		[Nullable(0)]
		public static Comparison<GenerationOffer> <>9__103_0; //Field offset: 0x60
		[Nullable(0)]
		public static Comparison<GenerationOffer> <>9__105_0; //Field offset: 0x68
		[Nullable(0)]
		public static Func<IOfferConfig, Boolean> <>9__110_2; //Field offset: 0x70
		[Nullable(0)]
		public static Func<IDataEventBase, Boolean> <>9__113_2; //Field offset: 0x78
		[Nullable(0)]
		public static Func<IDataOfferActive, Boolean> <>9__138_0; //Field offset: 0x80
		[Nullable(0)]
		public static Func<IPassiveIncomeBuilding, Boolean> <>9__146_0; //Field offset: 0x88
		[Nullable(0)]
		public static Func<IConfigCardSkinStatLevel, Int32> <>9__153_1; //Field offset: 0x90
		[Nullable(0)]
		public static Func<DataModelCard, IEnumerable`1<DataModelEquipment>> <>9__154_2; //Field offset: 0x98
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IDataEventBase> <>9__157_0; //Field offset: 0xA0
		[Nullable(0)]
		public static Func<String, Version> <>9__160_2; //Field offset: 0xA8
		[Nullable(0)]
		public static Func<DataModelMission, String> <>9__161_0; //Field offset: 0xB0
		[Nullable(0)]
		public static Func<IGrouping`2<String, DataModelMission>, Boolean> <>9__161_1; //Field offset: 0xB8
		[Nullable(0)]
		public static Func<DataModelMission, String> <>9__161_5; //Field offset: 0xC0
		[Nullable(0)]
		public static Func<IGrouping`2<String, DataModelMission>, DataModelMission> <>9__161_6; //Field offset: 0xC8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<DataModelMission> <>9__161_2; //Field offset: 0xD0
		[Nullable(0)]
		public static Func<DataModelCard, String> <>9__163_0; //Field offset: 0xD8
		[Nullable(0)]
		public static Func<DataModelCard, Boolean> <>9__165_2; //Field offset: 0xE0
		[Nullable(0)]
		public static Func<DataModelCard, Boolean> <>9__165_3; //Field offset: 0xE8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <AddActiveOffer>b__113_2(IDataEventBase e) { }

		[NullableContext(0)]
		internal bool <ApplyLoot>b__23_0(IDataEventBase e) { }

		[NullableContext(0)]
		internal bool <ApplyLootWithLimits>b__26_0(DataModelLetter l) { }

		[NullableContext(0)]
		internal DataModelItem <ApplyLootWithLimits>b__26_1(IDataModelItem gameItem) { }

		[NullableContext(0)]
		internal bool <DayCircleChanged>b__97_0(IDataOfferActive o) { }

		[NullableContext(0)]
		internal bool <FakeEquip>b__71_1(IConfigItemGenerationDefinition item) { }

		[NullableContext(0)]
		internal bool <OfferBought>b__110_2(IOfferConfig o) { }

		[NullableContext(0)]
		internal bool <RankUpOrStageCompleteCheckFeature>b__55_0(IRankLock l) { }

		[NullableContext(0)]
		internal bool <ResetArenaMilestones>b__57_0(DataModelMission m) { }

		[NullableContext(0)]
		internal bool <ResetGuildQuestsDaily>b__58_0(DataModelMission m) { }

		[NullableContext(0)]
		internal SummonRarityType <SummonCards>b__60_1(IDataSummonCard i) { }

		internal int <SummonCards>b__60_2(SummonRarityType a, SummonRarityType b) { }

		internal int <TryGenerateOfferByTrigger>b__105_0(GenerationOffer x, GenerationOffer y) { }

		internal int <TryGenerateOfferByTriggerAndStartTime>b__103_0(GenerationOffer x, GenerationOffer y) { }

		[NullableContext(0)]
		internal bool <TryRemoveActiveOffer>b__138_0(IDataOfferActive o) { }

		[NullableContext(0)]
		internal int <ValidateCardSkins>b__153_1(IConfigCardSkinStatLevel st) { }

		[NullableContext(0)]
		internal IEnumerable<DataModelEquipment> <ValidateCompensations>b__154_2(DataModelCard c) { }

		[NullableContext(0)]
		internal bool <ValidateGods>b__165_2(DataModelCard c) { }

		[NullableContext(0)]
		internal bool <ValidateGods>b__165_3(DataModelCard c) { }

		[NullableContext(0)]
		internal string <ValidateHistoricalDeckPower>b__163_0(DataModelCard x) { }

		[NullableContext(0)]
		internal Version <ValidateLetter>b__160_2(string x) { }

		[NullableContext(0)]
		internal string <ValidateMissions>b__161_0(DataModelMission m) { }

		[NullableContext(0)]
		internal bool <ValidateMissions>b__161_1(IGrouping<String, DataModelMission> g) { }

		internal int <ValidateMissions>b__161_2(DataModelMission m1, DataModelMission m2) { }

		[NullableContext(0)]
		internal string <ValidateMissions>b__161_5(DataModelMission m) { }

		[NullableContext(0)]
		internal DataModelMission <ValidateMissions>b__161_6(IGrouping<String, DataModelMission> g) { }

		[NullableContext(0)]
		internal bool <ValidatePit>b__146_0(IPassiveIncomeBuilding b) { }

		[NullableContext(0)]
		internal bool <ValidateSparringPit>b__7_0(IPassiveIncomeBuilding b) { }

		internal bool <ValidateTowerEvent>b__157_0(IDataEventBase e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass100_0
	{
		[Nullable(0)]
		public DataModelOfferActive activeOffer; //Field offset: 0x10

		public <>c__DisplayClass100_0() { }

		[NullableContext(0)]
		internal bool <UpdateOffers>b__0(DataModelOfferActive o) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass110_0
	{
		[Nullable(0)]
		public string offerId; //Field offset: 0x10

		public <>c__DisplayClass110_0() { }

		[NullableContext(0)]
		internal bool <OfferBought>b__0(DataModelOfferActive x) { }

		[NullableContext(0)]
		internal bool <OfferBought>b__1(DataModelOfferInactive x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass113_0
	{
		[Nullable(0)]
		public DataModelOfferActive activeModelOffer; //Field offset: 0x10
		[Nullable(0)]
		public IDataRequestContext context; //Field offset: 0x18

		public <>c__DisplayClass113_0() { }

		internal bool <AddActiveOffer>b__0(DataModelOfferActive x) { }

		internal int <AddActiveOffer>b__1(DataModelOfferActive o1, DataModelOfferActive o2) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass116_0
	{
		[Nullable(0)]
		public string offerId; //Field offset: 0x10

		public <>c__DisplayClass116_0() { }

		[NullableContext(0)]
		internal bool <GetOfferLoot>b__0(DataModelOfferActive x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass117_0
	{
		public FractionType newFaction; //Field offset: 0x10

		public <>c__DisplayClass117_0() { }

		[NullableContext(0)]
		internal bool <GetMultiOfferRewards>b__0(IConfigSetEquipment s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass137_0
	{
		[Nullable(0)]
		public ISegmentAction action; //Field offset: 0x10

		public <>c__DisplayClass137_0() { }

		internal bool <SetOffersAdditionalParams>b__0(DataModelOfferTrigger x) { }

		internal bool <SetOffersAdditionalParams>b__1(DataModelOfferTrigger x) { }

		[NullableContext(0)]
		internal bool <SetOffersAdditionalParams>b__2(DataModelOfferActive x) { }

		[NullableContext(0)]
		internal bool <SetOffersAdditionalParams>b__3(DataModelOfferInactive x) { }

		internal bool <SetOffersAdditionalParams>b__4(DataModelOfferTrigger x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass148_0
	{
		[Nullable(0)]
		public string id; //Field offset: 0x10

		public <>c__DisplayClass148_0() { }

		[NullableContext(0)]
		internal bool <ValidateOffersState>b__0(IOfferConfig o) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass151_0
	{
		[Nullable(0)]
		public IDataModelTrait trait; //Field offset: 0x10

		public <>c__DisplayClass151_0() { }

		[NullableContext(0)]
		internal bool <ValidateTraits>b__0(DataModelCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass153_0
	{
		[Nullable(0)]
		public DataModelCardSkin cardSkin; //Field offset: 0x10

		public <>c__DisplayClass153_0() { }

		[NullableContext(0)]
		internal bool <ValidateCardSkins>b__0(IConfigCardSkin s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass154_0
	{
		[Nullable(0)]
		public IConfigCompensationCard cardCompensation; //Field offset: 0x10
		[Nullable(0)]
		public Func<DataModelCard, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass154_0() { }

		[NullableContext(0)]
		internal bool <ValidateCompensations>b__0(DataModelCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass154_1
	{
		[Nullable(0)]
		public IConfigCompensationSetBonus setBonusCompensation; //Field offset: 0x10
		[Nullable(0)]
		public Func<IConfigSetEquipment, Boolean> <>9__1; //Field offset: 0x18

		public <>c__DisplayClass154_1() { }

		[NullableContext(0)]
		internal bool <ValidateCompensations>b__1(IConfigSetEquipment s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass156_0
	{
		[Nullable(0)]
		public IConfigShopPack pack; //Field offset: 0x10

		public <>c__DisplayClass156_0() { }

		[NullableContext(0)]
		internal bool <ValidateShopPacks>b__0(DataModelShopPack s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass158_0
	{
		[Nullable(0)]
		public DataModelLetter letter; //Field offset: 0x10

		public <>c__DisplayClass158_0() { }

		[NullableContext(0)]
		internal bool <ValidateMail>b__0(MailLetterConfig l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass158_1
	{
		[Nullable(0)]
		public MailLetterConfig letter; //Field offset: 0x10

		public <>c__DisplayClass158_1() { }

		[NullableContext(0)]
		internal bool <ValidateMail>b__1(DataModelLetter l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		[Nullable(0)]
		public IGameItemGroup group; //Field offset: 0x10
		public int i; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Predicate<String> <>9__0; //Field offset: 0x20

		public <>c__DisplayClass16_0() { }

		internal bool <GetLootEntriesFromGroup>b__0(string it) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass160_0
	{
		[Nullable(0)]
		public MailLetterConfig letterConfig; //Field offset: 0x10

		public <>c__DisplayClass160_0() { }

		[NullableContext(0)]
		internal bool <ValidateLetter>b__0(string s) { }

		internal bool <ValidateLetter>b__1(DataModelLetter m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass161_0
	{
		[Nullable(0)]
		public IConfigMission missionConfig; //Field offset: 0x10

		public <>c__DisplayClass161_0() { }

		[NullableContext(0)]
		internal bool <ValidateMissions>b__3(DataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass161_1
	{
		[Nullable(0)]
		public IConfigMission missionConfig; //Field offset: 0x10

		public <>c__DisplayClass161_1() { }

		[NullableContext(0)]
		internal bool <ValidateMissions>b__4(DataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass162_0
	{
		[Nullable(0)]
		public KeyValuePair<String, DataModelLiveOps> liveOpsPair; //Field offset: 0x10

		public <>c__DisplayClass162_0() { }

		[NullableContext(0)]
		internal bool <ValidateLiveOps>b__0(IConfigLiveOpsEvent l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass162_1
	{
		[Nullable(0)]
		public IConfigLiveOpsEvent liveOpsConfig; //Field offset: 0x10

		public <>c__DisplayClass162_1() { }

		[NullableContext(0)]
		internal bool <ValidateLiveOps>b__1(KeyValuePair<String, DataModelLiveOps> pair) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass163_0
	{
		[Nullable(0)]
		public IEnumerable<String> ids; //Field offset: 0x10

		public <>c__DisplayClass163_0() { }

		[NullableContext(0)]
		internal bool <ValidateHistoricalDeckPower>b__1(DataModelCard card) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass165_0
	{
		[Nullable(0)]
		public IDataRequestContext context; //Field offset: 0x10
		[Nullable(0)]
		public DataRootModelGods godsData; //Field offset: 0x18

		public <>c__DisplayClass165_0() { }

		[NullableContext(0)]
		internal bool <ValidateGods>b__4(IFragmentSummonCardConfig f) { }

		[NullableContext(0)]
		internal bool <ValidateGods>b__5(IFragmentSummonCardConfig f) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass165_1
	{
		[Nullable(0)]
		public KeyValuePair<String, Int32> shardPair; //Field offset: 0x10

		public <>c__DisplayClass165_1() { }

		[NullableContext(0)]
		internal bool <ValidateGods>b__0(DataModelCard c) { }

		[NullableContext(0)]
		internal bool <ValidateGods>b__1(IFragmentSummonCardConfig f) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass165_2
	{
		[Nullable(0)]
		public IFragmentSummonCardConfig f; //Field offset: 0x10

		public <>c__DisplayClass165_2() { }

		[NullableContext(0)]
		internal bool <ValidateGods>b__6(DataModelCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass167_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public KeyValuePair<String, Int64> slot; //Field offset: 0x10

		public <>c__DisplayClass167_0() { }

		[NullableContext(0)]
		internal bool <ValidateGuildShop>b__0(IConfigGuildShopSlot s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass167_1
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public KeyValuePair<String, Int32> slot; //Field offset: 0x10

		public <>c__DisplayClass167_1() { }

		[NullableContext(0)]
		internal bool <ValidateGuildShop>b__1(IConfigGuildShopSlot s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		public SummonRarityType rarity; //Field offset: 0x10
		public RarityType rarityType; //Field offset: 0x14
		public CardTypes cardType; //Field offset: 0x18
		public DateTime currentTime; //Field offset: 0x20

		public <>c__DisplayClass30_0() { }

		[NullableContext(0)]
		internal bool <GetSummonCards>b__0(IDataSummonCard dataSummonCard) { }

		[NullableContext(0)]
		internal bool <GetSummonCards>b__1(IConfigCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_0
	{
		[Nullable(0)]
		public IDataDeckDefault deck; //Field offset: 0x10

		public <>c__DisplayClass36_0() { }

		[NullableContext(0)]
		internal bool <GenerateStartDeck>b__0(DataModelCard card) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_1
	{
		[Nullable(0)]
		public string configId; //Field offset: 0x10

		public <>c__DisplayClass36_1() { }

		[NullableContext(0)]
		internal bool <GenerateStartDeck>b__1(DataModelCard card) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass60_0
	{
		[Nullable(0)]
		public string indexType; //Field offset: 0x10

		public <>c__DisplayClass60_0() { }

		[NullableContext(0)]
		internal bool <SummonCards>b__0(DataModelIndexSummon item) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass61_0
	{
		[Nullable(0)]
		public DataFeatureLiveOps featureLiveOps; //Field offset: 0x0
		[Nullable(0)]
		public string summonType; //Field offset: 0x8

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass61_1
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<IConfigLiveOpsEvent> seasonEvents; //Field offset: 0x10

		public <>c__DisplayClass61_1() { }

		[NullableContext(0)]
		internal bool <GetIndexType>b__2(string id) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass61_2
	{
		[Nullable(0)]
		public string id; //Field offset: 0x10

		public <>c__DisplayClass61_2() { }

		[NullableContext(0)]
		internal bool <GetIndexType>b__3(IConfigLiveOpsEvent seasonEvent) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass68_0
	{
		[Nullable(0)]
		public DataModelShopPack shopPack; //Field offset: 0x10

		public <>c__DisplayClass68_0() { }

		[NullableContext(0)]
		internal bool <UpdateUniversalShop>b__0(IConfigShopPack pack) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass71_0
	{
		[Nullable(0)]
		public List<String> fakeSets; //Field offset: 0x10

		public <>c__DisplayClass71_0() { }

		[NullableContext(0)]
		internal bool <FakeEquip>b__0(IConfigSetEquipment s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass72_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass72_0() { }

		[NullableContext(0)]
		internal bool <GetSelectedDeckCards>b__0(DataModelCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass77_0
	{
		public EquipmentSlot slot; //Field offset: 0x10

		public <>c__DisplayClass77_0() { }

		[NullableContext(0)]
		internal bool <GetAllSetsInCard>b__0(IDataModelEquipment e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass82_0
	{
		[Nullable(0)]
		public string idAttributeConfig; //Field offset: 0x10
		public EquipmentSlot equipmentSlot; //Field offset: 0x18

		public <>c__DisplayClass82_0() { }

		[NullableContext(0)]
		internal bool <GenerateAttributes>b__0(IConfigItemGenerationDefinition item) { }

		[NullableContext(0)]
		internal bool <GenerateAttributes>b__1(IConfigItemGenerationDefinition item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass83_0
	{
		[Nullable(0)]
		public string idAttributeConfig; //Field offset: 0x10
		public EquipmentSlot equipmentSlot; //Field offset: 0x18

		public <>c__DisplayClass83_0() { }

		[NullableContext(0)]
		internal bool <GenerateRandomAttributes>b__0(IConfigItemGenerationDefinition item) { }

		[NullableContext(0)]
		internal bool <GenerateRandomAttributes>b__1(IConfigItemGenerationDefinition item) { }

	}

	[CompilerGenerated]
	private sealed class <GenerateLootByGroup>d__17 : IEnumerable<DataModelItem>, IEnumerable, IEnumerator<DataModelItem>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private DataModelItem <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		private string groupId; //Field offset: 0x28
		[Nullable(0)]
		public string <>3__groupId; //Field offset: 0x30
		[Nullable(0)]
		private IGameRandom random; //Field offset: 0x38
		[Nullable(0)]
		public IGameRandom <>3__random; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<String> usedGroupItems; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<String> <>3__usedGroupItems; //Field offset: 0x50
		private int rank; //Field offset: 0x58
		public int <>3__rank; //Field offset: 0x5C
		private int limit; //Field offset: 0x60
		public int <>3__limit; //Field offset: 0x64
		private bool isLimited; //Field offset: 0x68
		public bool <>3__isLimited; //Field offset: 0x69
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<DataModelItem> <groupGameItems>5__2; //Field offset: 0x70
		private int <gi>5__3; //Field offset: 0x78

		private override DataModelItem System.Collections.Generic.IEnumerator<BlackDeck.Data.DataModelItem>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <GenerateLootByGroup>d__17(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<DataModelItem> System.Collections.Generic.IEnumerable<BlackDeck.Data.DataModelItem>.GetEnumerator() { }

		[DebuggerHidden]
		private override DataModelItem System.Collections.Generic.IEnumerator<BlackDeck.Data.DataModelItem>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <SummonCards>d__60 : IEnumerable<IConfigCard>, IEnumerable, IEnumerator<IConfigCard>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IConfigCard <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		private string summonType; //Field offset: 0x28
		[Nullable(0)]
		public string <>3__summonType; //Field offset: 0x30
		[Nullable(0)]
		private IDataRequestContext context; //Field offset: 0x38
		[Nullable(0)]
		public IDataRequestContext <>3__context; //Field offset: 0x40
		[Nullable(0)]
		private IGameRandom random; //Field offset: 0x48
		[Nullable(0)]
		public IGameRandom <>3__random; //Field offset: 0x50
		private int summonAmount; //Field offset: 0x58
		public int <>3__summonAmount; //Field offset: 0x5C
		[Nullable(0)]
		private <>c__DisplayClass60_0 <>8__1; //Field offset: 0x60
		private int eventMultiplier; //Field offset: 0x68
		public int <>3__eventMultiplier; //Field offset: 0x6C
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Dictionary<String, Int32> summonIndexHistory; //Field offset: 0x70
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Dictionary<String, Int32> <>3__summonIndexHistory; //Field offset: 0x78
		[Nullable(0)]
		private IGameTime time; //Field offset: 0x80
		[Nullable(0)]
		public IGameTime <>3__time; //Field offset: 0x88
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<String> badConfigs; //Field offset: 0x90
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<String> <>3__badConfigs; //Field offset: 0x98
		[Nullable(0)]
		private DataModelIndexSummon <indexes>5__2; //Field offset: 0xA0
		private int <maxTry>5__3; //Field offset: 0xA8
		[Nullable(0)]
		private DataFeatureSummon <dataFeatureSummon>5__4; //Field offset: 0xB0
		[Nullable(0)]
		private IDataSummonPanel <summonPanel>5__5; //Field offset: 0xB8
		[Nullable(0)]
		private SummonRarityType[] <rares>5__6; //Field offset: 0xC0
		private int <summonItemsCounter>5__7; //Field offset: 0xC8

		private override IConfigCard System.Collections.Generic.IEnumerator<BlackDeck.IConfigCard>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <SummonCards>d__60(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IConfigCard> System.Collections.Generic.IEnumerable<BlackDeck.IConfigCard>.GetEnumerator() { }

		[DebuggerHidden]
		private override IConfigCard System.Collections.Generic.IEnumerator<BlackDeck.IConfigCard>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[IsReadOnly]
	[Nullable(0)]
	private struct GenerationOffer
	{
		public readonly IOfferConfig Config; //Field offset: 0x0
		public readonly float Weight; //Field offset: 0x8

		public GenerationOffer(IOfferConfig inConfig, float inWeight) { }

	}

	[NullableContext(0)]
	public enum StarterOffersStatus
	{
		None = 0,
		Shown = 1,
		Declined = 2,
		Missed = 3,
		Bought = 4,
	}

	internal const string NothingKey = "Nothing"; //Field offset: 0x0
	private static IDataContext _context; //Field offset: 0x0
	private const string AddBigTrigger = "add_big"; //Field offset: 0x0
	private const string AddSmallTrigger = "add_small"; //Field offset: 0x0
	private const string StarterTrigger = "starter"; //Field offset: 0x0
	private const string StatisticRandomPrefix = "random_"; //Field offset: 0x0
	private static readonly int starterOffersLevel; //Field offset: 0x8
	private static readonly DateTime _ZeroTime; //Field offset: 0x10
	private static Dictionary<String, TimeStatisticKeys> timeStatKeys; //Field offset: 0x18
	private static HashSet<String> timeNames; //Field offset: 0x20
	private static readonly string _StatisticsDataTimeKey; //Field offset: 0x28
	private static readonly Dictionary<IDataSegmentCondition, Int32> _CachedSegmentValues; //Field offset: 0x30
	private static readonly Dictionary<CountryCode, Int32> _CachedCountryValues; //Field offset: 0x38

	private static DataLogicUtils() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal static bool <GetIndexType>g__IsSeasonGroup|61_1(string eventGroupGroupId, ref <>c__DisplayClass61_0 unnamed_param_1) { }

	[CompilerGenerated]
	internal static bool <GetIndexType>g__IsSeasonSummon|61_0(string eventId, out string seasonIndexType, ref <>c__DisplayClass61_0 unnamed_param_2) { }

	private static DataModelOfferActive AddActiveOffer(DataModelOfferActive activeModelOffer, IOfferConfig offer, IDataRequestContext context, List<IDataEventBase> events) { }

	internal static void AddCooldownForGroup(DataRootModelOffersState offerState, IOfferConfig config, DateTime now) { }

	internal static void AddCustomMail(string letterId, IReadOnlyList<DataModelItem> items, DataPlayer playerData, int ltv, IGameTime gameTime) { }

	private static void AddGodCard(DataPlayer player, IDataRequestContext context, SourceData source, List<IDataEventBase> events, List<DataModelCard> cards, IFragmentSummonCardConfig shardConfig) { }

	private static void AddLootWithLimits(IEnumerable<IDataModelItem> loot, List<IDataModelItem> lootWithLimits, List<IDataModelItem> lootToMail, ref bool isUnitCards, ref int freeUnitsSlots, ref bool isOverflowUnitsSlots, ref int overflowCardCount, ref bool isHeroCards, ref int freeHeroSlots, ref bool isOverflowHeroSlots, ref int freeEquipmentSlots, ref bool isOverflowEquipmentSlots, bool ignoreCardsOverflow) { }

	public static void AddResource(DataPlayer playerData, ResourceType resourceType, int value, SourceData source, List<IDataEventBase> events) { }

	private static void ApplyEquipmentLootEvents(DataModelEquipment newEquipment, List<IDataEventBase> events, IDataRequestContext context, SourceData source, ref bool missionTrigger, IGameRandom random, IGameTime time) { }

	internal static List<IDataEventBase> ApplyLoot(IReadOnlyList<IDataModelItem> loot, IDataRequestContext context, SourceData source, bool isPayment, ref bool missionTrigger, IGameRandom random, IGameTime time, List<IDataModelCard> addedCards = null) { }

	public static List<IDataEventBase> ApplyLootWithLimits(IEnumerable<IDataModelItem> loot, List<IDataModelItem> applyLoot, IDataRequestContext context, SourceData source, bool isPayment, ref bool missionTrigger, DataModelLetter letterLootOverflow, out bool isLootOverflow, IGameRandom random, IGameTime time, List<IDataModelCard> addedCards = null, bool isWaitReactLootOverflow = true, bool ignoreCardsOverflow = false) { }

	internal static List<DataModelItem> ApplySubscriptionBonus(List<DataModelItem> loot, IDataRequestContext context) { }

	internal static List<DataModelItem> AutoSellEquipment(IReadOnlyList<DataModelItem> loot, List<IDataEventBase> events, IDataRequestContext context, IReadOnlyList<Int32> itemRanks, SourceData source, ref bool missionTrigger, IGameRandom random, IGameTime time) { }

	public static List<IDataEventBase> BoostLevel(DataModelCard dataDeckCard, int level, IGameRandom random) { }

	public static bool CheckLetterConditions(MailLetterConfig letterConfig) { }

	internal static bool CheckOffers(int stageNum, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, IGameTime time) { }

	internal static bool CheckOffers(IDataRequestContext context, List<IDataEventBase> events, IGameTime time, IGameRandom random) { }

	private static bool CheckOfferSegment(string offerSegment, IDataRequestContext context) { }

	private static bool CheckOfferStartTime(DateTime serverTime, IOfferConfig config, IDataRequestContext context) { }

	internal static void CheckStartOffers(int level, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc) { }

	private static void ClearRemovedOffer(DataRootModelOffersState offers, IDataOfferInactive offer) { }

	internal static object CreateData(string collectionId, IGameRandom random, IGameTime gameTime) { }

	private static DataModelItem CreateGameItem(string itemID, int amount, IConfig config, string eventId = "") { }

	internal static DataModelOfferActive CreateOfferFromConfig(IOfferConfig offer, float inWeight, DataPlayer playerData, IConfig config, DataRootModelOffersState offersSate, DateTime time, DateTime timeUtc, int rank, IGameRandom random) { }

	internal static void DayChanged(IDataRequestContext context) { }

	internal static void DayCircleChanged(IDataRequestContext context) { }

	public static List<IDataEventBase> FakeEquip(DataModelCard dataDeckCard, int level, IGameRandom random) { }

	public static IConfigItemGenerationWeight FindFilter(IReadOnlyList<IConfigItemGenerationWeight> generationWeights, EquipmentSlot equipmentSlot, string equipmentSetId, EquipmentRarity equipmentRarity, int equipmentRank, EquipmentAttributeType equipmentPrimaryAttributeType) { }

	internal static IConfigItemGenerationWeight FindFilter(IReadOnlyList<IConfigItemGenerationWeight> configItemGenerationWeights, DataModelEquipment equipment) { }

	internal static List<DataModelActivityReward> GenerateActivityRewards(IDataContext context, int rank, IGameRandom random) { }

	internal static DataRootModelArena GenerateArena(int cups, Leagues league, int startCount, List<Leagues> reward) { }

	internal static DataRootModelArena GenerateArena(IConfig config) { }

	public static List<IDataModelEquipmentAttribute> GenerateAttributes(EquipmentSlot equipmentSlot, string equipmentSetId, EquipmentRarity equipmentRarity, int equipmentRank, int equipmentLevel, string idAttributeConfig, IReadOnlyList<EquipmentAttributeType> attributeTypes) { }

	internal static List<DataModelRewardsDaily> GenerateDailyRewards(int rank, IGameRandom random) { }

	public static IDataModelEquipment GenerateEquipment(IConfigItemGenerationDefinition itemGenerationDefinition, IConfig config, bool isFake) { }

	public static IDataModelEquipment GenerateEquipment(IConfigItemGenerationDefinition itemGenerationDefinition, EquipmentSlot equipmentSlot, string equipmentSetId, EquipmentRarity equipmentRarity, int equipmentRank, int equipmentLevel, FractionType equipmentFaction, EquipmentType equipmentType, IConfig config, bool isFake = false) { }

	public static IDataModelEquipment GenerateEquipment(IDataLootConfig loot, IConfig config, bool isFake = false) { }

	internal static List<DataModelProgressCampaign> GenerateLevelOpen(int count) { }

	public static List<DataModelItem> GenerateLoot(IEnumerable<IDataLootConfig> lootEntries, int rank, IGameRandom random = null, int limit = -1, bool withChanceLoot = true, string eventId = "") { }

	[IteratorStateMachine(typeof(<GenerateLootByGroup>d__17))]
	private static IEnumerable<DataModelItem> GenerateLootByGroup(string groupId, List<String> usedGroupItems, int rank, bool isLimited, int limit, IGameRandom random) { }

	internal static List<DataModelMarketLootItem> GenerateMarketLoot(int rank, IGameRandom random, int limit = -1, bool withChanceLoot = true) { }

	private static ResourceType GenerateNextEssense(DataRootModelOffersState offers, IGameRandom random) { }

	public static List<IDataModelEquipmentAttribute> GenerateRandomAttributes(EquipmentSlot equipmentSlot, string equipmentSetId, EquipmentRarity equipmentRarity, int equipmentRank, int equipmentLevel, string idAttributeConfig) { }

	internal static Dictionary<ResourceType, ObscuredInt> GenerateResources(IConfig config) { }

	private static int GenerateSeedFromString(string input) { }

	internal static List<DataModelShopPack> GenerateShopPacks() { }

	internal static List<DataModelCard> GenerateStartCards(IReadOnlyList<String> cardIds, IModuleConfigCards cardConfig) { }

	public static Dictionary<String, DataModelDeck> GenerateStartDeck(IReadOnlyList<IDataDeckDefault> startDeck, List<DataModelCard> cardsCards) { }

	internal static Dictionary<String, ObscuredInt> GenerateStatistics() { }

	internal static DataModelIndexSummon GenerateSummonIndex(string summonType, IConfig config, IGameRandom random, float modification = 1) { }

	internal static List<DataModelIndexSummon> GenerateSummonIndexes(IConfig config, IGameRandom random) { }

	internal static Dictionary<TimersType, ObscuredLong> GenerateTimers(long timeShift, IGameTime gameTime) { }

	internal static long GenerateTimeShift() { }

	internal static Dictionary<FractionType, ObscuredInt> GenerateTownHallBaseValues() { }

	internal static Dictionary<String, Boolean> GenerateTutorial() { }

	private static string GenerateValue(string id, WeightItemType type, IConfig config, EquipmentSlot equipmentSlot, string equipmentSetId, EquipmentRarity equipmentRarity, int equipmentRank, EquipmentAttributeType equipmentPrimaryAttributeType, List<String> ignoreList) { }

	private static int GetAbilityMaxLevel(IDeckCard card, AbilitySlot slot, IDataRequestContext context) { }

	public static IReadOnlyList<IConfigSetEquipment> GetAllSetsInCard(IDeckCard card) { }

	internal static int GetCountryValue(string rawCountryCode) { }

	internal static int GetDailyActivityDay(IDataRequestContext context) { }

	public static int GetEquipmentFreeSlots(IDataPlayer dataPlayer, IConfigEquipment configEquipment) { }

	public static int GetEquipmentFreeSlots(IDataRequestContext context) { }

	public static IDataModelEquipment GetEquipmentToLevel(IDataModelEquipment equipment, int toLevel) { }

	public static float GetGemMineCountFloat(IDataPlayer dataPlayer, IConfig config, IGameTime gameTime) { }

	public static string GetIndexType(string summonType) { }

	internal static string GetLeagueSeasonChestId(DateTime dateTime) { }

	private static TimeSpan GetLeftTime(DataPlayer player, TimersType timerType, DateTime time) { }

	private static IEnumerable<IDataLootConfig> GetLootEntriesFromGroup(IGameItemGroup group, IGameRandom random, List<String> usedGroupItems = null) { }

	internal static IReadOnlyList<IDataModelItem> GetMultiOfferRewards(IReadOnlyList<IDataModelItem> items) { }

	internal static DateTime GetNextArenaUpdateTimeFromNow(DateTime now, TimeSpan timeShift) { }

	internal static DateTime GetNextDailyTimeFromNow(DateTime now, TimersType dailyUpdateTime) { }

	internal static DateTime GetNextDailyUtcTime6FromNow(DateTime now, TimeSpan timeShift) { }

	internal static DateTime GetNextMonthlyTimeFromNow(DateTime now) { }

	internal static DateTime GetNextTimeFromNow(DateTime now, TimeSpan duration) { }

	internal static DateTime GetNextWeeklyTimeFromNow(DateTime now) { }

	internal static DateTime GetNextWeeklyUtcTime6FromNow(DateTime now, TimeSpan timeShift) { }

	public static IReadOnlyList<IDataModelItem> GetOfferLoot(string offerId, IGameTime time = null, IGameRandom random = null) { }

	private static int GetRandomStatistic(string key) { }

	public static int GetSecondaryStatCount(IDataModelEquipment equipment, int secondaryAttributeIndex, IConfig config) { }

	public static List<IDataModelCard> GetSelectedDeckCards(IDataRequestContext context) { }

	public static int GetSetFactionCount(IDataModelEquipment equipment, IConfig config) { }

	internal static int GetStatistic(DataPlayer player, string key, int defaultValue = 0) { }

	private static int GetSubscriptionBoost(ResourceType resourceType, int amount) { }

	internal static List<IConfigCard> GetSummonCards(IReadOnlyList<IDataSummonCard> summonCards, SummonRarityType rarity, IDataRequestContext context, IGameTime time) { }

	private static int GetTimeStatistic(DataPlayer player, string key, IGameTime gameTime) { }

	private static bool HasOffer(IOfferConfig offer, IDataRequestContext context) { }

	internal static bool IsAvailableOffer(IOfferConfig config, IDataOfferActive active, DateTime serverTime) { }

	private static bool IsNextGuaranteedSummon(IDataRequestContext context, string summonType, string summonIndexType, SummonRarityType rarity, int eventMultiplier) { }

	public static bool IsValidDeckCards(IReadOnlyList<IDataModelCard> cards) { }

	internal static List<IDataEventBase> LevelUp(int fromRank, int toRank, IDataRequestContext context, ref bool triggerMission, IGameRandom random, IGameTime time) { }

	private static int LootSortFunc(IDataModelItem a, IDataModelItem b) { }

	public static IReadOnlyList<IDataModelItem> MergeRewards(IReadOnlyList<IDataModelItem> rawRewards) { }

	internal static void OfferBought(string offerId, IDataRequestContext context, IGameRandom random, IGameTime time) { }

	internal static List<LockFeature> RankUpOrStageCompleteCheckFeature(int rank, int stage) { }

	internal static List<DataModelIndexEquipmentLevelUpLevel> RegenerateEquipmentUpdateIndexes(IGameRandom random) { }

	internal static void ReGenerateLootFromConfig(DataModelOfferActive offer, DataRootModelOffersState offersSate, int rank, IDataRequestContext context, IGameRandom random) { }

	private static void RemoveActiveOffer(DataRootModelOffersState offers, IDataOfferActive active) { }

	internal static void ResetArenaMilestones(IDataRequestContext context) { }

	public static void ResetCardSkins(IDataRequestContext context, IDataModelCard card, SourceData source, List<IDataEventBase> events) { }

	internal static void ResetGuildQuestsDaily(IDataRequestContext context) { }

	internal static IEnumerable<IDataEventBase> RestoreSkipTickets(IDataRequestContext context) { }

	private static void RestoreStamina(ResourceType resourceType, int rank, IDataRequestContext context, int amount, ref int staminaCount, List<IDataEventBase> events) { }

	private static void RestoreStamina(ResourceType resourceType, int rank, IDataRequestContext context, List<IDataEventBase> events) { }

	internal static void SetCardsSlotsStats(IDataRequestContext context) { }

	internal static void SetCardsStats(IDataRequestContext context) { }

	public static void SetContext(IDataContext context) { }

	private static void SetOffersAdditionalParams(DataPlayer player, IEnumerable<ISegmentAction> parameters, IGameTime time) { }

	internal static void SetOfferTimer(DataModelOfferActive activeOffer, IOfferConfig offer, DataPlayer playerData, DateTime time) { }

	internal static void SetStatistic(DataPlayer player, string key, int value, IGameTime gameTime, bool executeSegmentsActions = true) { }

	private static int SortComparison(IConfig config, IDataOfferActive offer1, IDataOfferActive offer2) { }

	[IteratorStateMachine(typeof(<SummonCards>d__60))]
	internal static IEnumerable<IConfigCard> SummonCards(IDataRequestContext context, string summonType, int summonAmount, int eventMultiplier, IGameRandom random, IGameTime time, List<String> badConfigs = null, Dictionary<String, Int32> summonIndexHistory = null) { }

	internal static DataModelOfferActive TriggerOffer(IOfferConfig offer, float inWeight, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc) { }

	internal static void TriggerOfferByID(string id, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, IGameTime time) { }

	public static void TryAddAvatar(DataPlayer playerData, int avatarId, List<IDataEventBase> events) { }

	internal static IDataEventBase[] TryAddToMoneyBox(IDataRequestContext context, ResourceType resource, int value, IGameTime gameTime) { }

	internal static void TryClearRemovedOffer(DataRootModelOffersState offers, DataModelOfferInactive removeModelOffer) { }

	internal static bool TryCreateGameItem(string itemID, int amount, IConfig config, out DataModelItem item, string eventId = "") { }

	private static void TryGenerateAllOffersByTrigger(string triggerId, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc) { }

	private static void TryGenerateAllOffersByTriggerAndStartTime(string triggerId, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc) { }

	private static bool TryGenerateOfferByStartTime(IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc) { }

	private static bool TryGenerateOfferByTrigger(string triggerId, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc) { }

	private static void TryGenerateOfferByTriggerAndStartTime(string triggerId, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc) { }

	private static bool TryMergeLuckyBoard(IDataModelItem a, IDataModelItem b) { }

	internal static void TryRemoveActiveOffer(DataRootModelOffersState offers, DataModelOfferActive activeModelOffer, bool isBought) { }

	internal static void TryStartResourceTimer(DataPlayer player, ResourceType resource, IGameTime gameTime, Nullable<DateTime> startTime = null) { }

	internal static bool UpdateGlobalStrengthMultipl(DataRootModelGods dataModelGods, IConfigGodsUpgrade config) { }

	internal static bool UpdateOffers(IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc) { }

	private static void UpdateProgressSummonStatistics(DataPlayer player, string summonIndexType, int eventMultiplier, SummonRarityType summonRarity, bool isReset) { }

	internal static List<IDataEventBase> UpdateResourceTimers(IDataRequestContext context, IGameTime time) { }

	internal static void UpdateSegments(DataPlayer player, IGameTime time, IDataAnalytics analytics, bool executeSegmentsActions = true) { }

	internal static bool UpdateTutorial(Dictionary<String, Boolean> tutorial, DataPlayer player) { }

	public static void UpdateUniversalShop(IDataRequestContext context, string shopId) { }

	internal static void ValidateCards(DataRootModelCards cards, DataRootModelCards cards0, DataRootModelCards cards1, DataRootModelCards cards2, DataRootModelCards cards3, IDataRequestContext context, IGameRandom random, IGameTime gameTime) { }

	private static void ValidateCards(DataRootModelCards cards, List<DataModelItem> items, IDataRequestContext context, ref int ltvFromCompensation, IGameRandom random) { }

	internal static void ValidateCardSkins(IDataRequestContext context) { }

	internal static void ValidateCompensations(IList<DataModelCard> allCards, IList<DataModelEquipment> allEquipments, IDataRequestContext context, IGameRandom random, IGameTime gameTime) { }

	internal static void ValidateDecks(Dictionary<String, DataModelDeck> decks) { }

	internal static void ValidateEquipments(DataPlayer player) { }

	internal static List<DataModelCard> ValidateGods(DataPlayer player, IDataRequestContext context, SourceData source, List<IDataEventBase> events, IGameRandom random) { }

	public static void ValidateGuilds(DataRootModelGuilds playerGuilds) { }

	internal static void ValidateGuildShop(IDataRequestContext context) { }

	internal static void ValidateHistoricalDeckPower(DataPlayer player, DataRootModelCards cards, DataRootModelCards cards0, DataRootModelCards cards1, DataRootModelCards cards2, DataRootModelCards cards3, IDataRequestContext context) { }

	private static void ValidateLetter(List<DataModelLetter> dataMail, DataModelLetter dataLetter, MailLetterConfig letterConfig, Version migrateVersion, IDataRequestContext context, IGameRandom random, IGameTime gameTime) { }

	internal static void ValidateLiveOps(DataRootModelLiveOps dataLiveOps, IDataRequestContext context, IGameRandom random) { }

	internal static List<DataModelLetter> ValidateMail(List<DataModelLetter> dataMail, MailConfig remoteMailConfig, Version migrateVersion, List<MailLetterConfig> backendMail, IDataRequestContext context, IGameRandom random, IGameTime gameTime) { }

	internal static void ValidateMissions(DataRootModelMissions dataMissions, IDataRequestContext context, List<IDataEventBase> events, bool isCreated, ref bool wasTriggered, IGameRandom random, IGameTime time) { }

	internal static void ValidateOffersState(DataRootModelOffersState offersState, DateTime timeUtc, IDataRequestContext context) { }

	internal static int ValidatePassiveIncomeBuildings(DataRootModelGemMine gemMine, IDataRequestContext context, IGameTime gameTime) { }

	internal static List<DataModelSparringPitSlot> ValidatePit(DataRootModelSparringPit sparringPit, IDataRequestContext context) { }

	internal static void ValidatePlayer(DataRootModelPlayer player, IDataRequestContext context) { }

	internal static void ValidateShopPacks(List<DataModelShopPack> shopPacks, DataPlayer player) { }

	internal static void ValidateSparringPit(List<DataModelSparringPitSlot> slots) { }

	internal static void ValidateTimers(Dictionary<TimersType, ObscuredLong> dataTimers, DataPlayer player, IGameTime gameTime) { }

	internal static void ValidateTowerEvent(DataRootModelTower towerEvent, List<IDataEventBase> events, IDataRequestContext context, IGameRandom random, IGameTime time) { }

	internal static void ValidateTraits(IList<DataModelCard> allCards, DataRootModelTraits traits) { }

	internal static void ValidateTutorial(Dictionary<String, Boolean> tutorials) { }

}


namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class ModuleData : IData, IModule, IDataRequestContext, IDataContext, IModuleInitialize
{
	[CompilerGenerated]
	private struct <<CollectionsMigrateV1203ToV1210>g__ProcessInfo|120_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DataRootModelInfo info; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<CollectionsMigrateV1203ToV1210>g__ProcessMissions|120_1>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DataRootModelMissions missions; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<CollectionsMigrateV1211ToV1220>g__PostProcessCards|121_4>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DataRootModelCards cards; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<CollectionsMigrateV1211ToV1220>g__PostProcessCardsBase|121_5>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DataRootModelCards cards; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<CollectionsMigrateV1211ToV1220>g__PostProcessMain|121_3>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DataRootModelMainBefore main; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<CollectionsMigrateV1211ToV1220>g__ProcessInfo|121_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DataRootModelInfo info; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<CollectionsMigrateV1211ToV1220>g__ProcessRewards|121_2>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DataRootModelRewards rewards; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<CollectionsMigrateV1220ToV1230>g__ProcessMissions|122_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DataRootModelMissions missions; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<CollectionsMigrateV1253ToV1254>g__ProcessInfo|123_1>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DataRootModelInfoBefore info; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<CollectionsMigrateV1253ToV1254>g__ProcessMain|123_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DataRootModelMainBefore main; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<CollectionsMigrateV1262ToV1270>g__ProcessInfo|124_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DataRootModelInfoBefore info; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<CollectionsMigrateV1307ToV1308>g__ProcessLiveOps|127_3>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DataRootModelLiveOps liveOps; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<CollectionsMigrateV1307ToV1308>g__ProcessOffers|127_2>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DataRootModelOffersBefore offers; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<CollectionsMigrateV1347ToV1350>g__PostProcessDeckInfo|132_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DataRootModelDeckInfo deckInfo; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<CollectionsMigrateV1347ToV1350>g__PostProcessResources|132_1>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DataRootModelResources resources; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<TryCollectionsSave>g__SaveCollection|97_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Collection collection; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<UInt64, Boolean> <>9__12_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<FileInfo, String> <>9__12_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, String>, String> <>9__90_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, String>, Boolean> <>9__90_1; //Field offset: 0x20
		[Nullable(0)]
		public static Func<VersionConfig, Boolean> <>9__117_0; //Field offset: 0x28
		[Nullable(0)]
		public static Func<DataModelMission, Boolean> <>9__122_1; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<DataRootModelInfo, UniTask> <>9__129_36; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<DataRootModelOffers, UniTask> <>9__129_37; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<DataRootModelLevels, UniTask> <>9__129_38; //Field offset: 0x48
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"EventId", "Indexes"})]
		public static Func<ValueTuple`2<String, DataModelIndexSummon>, Boolean> <>9__131_4; //Field offset: 0x50
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"EventId", "Indexes"})]
		public static Func<ValueTuple`2<String, DataModelIndexSummon>, String> <>9__131_5; //Field offset: 0x58
		[Nullable(0)]
		public static Func<String, String> <>9__131_7; //Field offset: 0x60

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <CollectionsMigrate>b__117_0(VersionConfig v) { }

		[NullableContext(0)]
		internal bool <CollectionsMigrateV1220ToV1230>b__122_1(DataModelMission m) { }

		internal UniTask <CollectionsMigrateV1334ToV1335>b__129_36(DataRootModelInfo _) { }

		internal UniTask <CollectionsMigrateV1334ToV1335>b__129_37(DataRootModelOffers _) { }

		internal UniTask <CollectionsMigrateV1334ToV1335>b__129_38(DataRootModelLevels _) { }

		[NullableContext(0)]
		internal bool <CollectionsMigrateV1337ToV1340>b__131_4(ValueTuple<String, DataModelIndexSummon> item) { }

		[NullableContext(0)]
		internal string <CollectionsMigrateV1337ToV1340>b__131_5(ValueTuple<String, DataModelIndexSummon> item) { }

		[NullableContext(0)]
		internal string <CollectionsMigrateV1337ToV1340>b__131_7(string e) { }

		internal bool <ReadLocalCollections>b__12_0(ulong x) { }

		[NullableContext(0)]
		internal string <ReadLocalCollections>b__12_1(FileInfo x) { }

		[NullableContext(0)]
		internal string <SyncData>b__90_0(KeyValuePair<String, String> pair) { }

		[NullableContext(0)]
		internal bool <SyncData>b__90_1(KeyValuePair<String, String> _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass117_0
	{
		[Nullable(0)]
		public Collection collectionMain; //Field offset: 0x10

		public <>c__DisplayClass117_0() { }

		[NullableContext(0)]
		internal bool <CollectionsMigrate>b__1(VersionConfig x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass121_0
	{
		private struct <<CollectionsMigrateV1211ToV1220>g__PostProcessRewards|6>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public <>c__DisplayClass121_0 <>4__this; //Field offset: 0x18
			[Nullable(0)]
			public DataRootModelRewards rewards; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1211ToV1220>g__ProcessMain|1>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelMain main; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass121_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public int rank; //Field offset: 0x10

		public <>c__DisplayClass121_0() { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1211ToV1220>g__PostProcessRewards|6>d))]
		internal UniTask <CollectionsMigrateV1211ToV1220>g__PostProcessRewards|6(DataRootModelRewards rewards) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1211ToV1220>g__ProcessMain|1>d))]
		internal UniTask <CollectionsMigrateV1211ToV1220>g__ProcessMain|1(DataRootModelMain main) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass125_0
	{
		private struct <<CollectionsMigrateV1280ToV1281>g__ProcessInfo|1>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public <>c__DisplayClass125_0 <>4__this; //Field offset: 0x18
			[Nullable(0)]
			public DataRootModelInfoBefore info; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1280ToV1281>g__ProcessMain|0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public <>c__DisplayClass125_0 <>4__this; //Field offset: 0x18
			[Nullable(0)]
			public DataRootModelMainBefore main; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public bool needProcessInfo; //Field offset: 0x10

		public <>c__DisplayClass125_0() { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1280ToV1281>g__ProcessInfo|1>d))]
		internal UniTask <CollectionsMigrateV1280ToV1281>g__ProcessInfo|1(DataRootModelInfoBefore info) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1280ToV1281>g__ProcessMain|0>d))]
		internal UniTask <CollectionsMigrateV1280ToV1281>g__ProcessMain|0(DataRootModelMainBefore main) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass126_0
	{
		private struct <<CollectionsMigrateV1306ToV1307>g__ProcessLiveOps|1>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelLiveOps liveOps; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass126_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1306ToV1307>g__ProcessMain|0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelMainBefore main; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass126_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public bool wasPassPurchased; //Field offset: 0x10

		public <>c__DisplayClass126_0() { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1306ToV1307>g__ProcessLiveOps|1>d))]
		internal UniTask <CollectionsMigrateV1306ToV1307>g__ProcessLiveOps|1(DataRootModelLiveOps liveOps) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1306ToV1307>g__ProcessMain|0>d))]
		internal UniTask <CollectionsMigrateV1306ToV1307>g__ProcessMain|0(DataRootModelMainBefore main) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass127_0
	{
		private struct <<CollectionsMigrateV1307ToV1308>g__ProcessMain|0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public <>c__DisplayClass127_0 <>4__this; //Field offset: 0x18
			[Nullable(0)]
			public DataRootModelMainBefore main; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1307ToV1308>g__ProcessRewards|1>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public <>c__DisplayClass127_0 <>4__this; //Field offset: 0x18
			[Nullable(0)]
			public DataRootModelRewards rewards; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public int rank; //Field offset: 0x10

		public <>c__DisplayClass127_0() { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1307ToV1308>g__ProcessMain|0>d))]
		internal UniTask <CollectionsMigrateV1307ToV1308>g__ProcessMain|0(DataRootModelMainBefore main) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1307ToV1308>g__ProcessRewards|1>d))]
		internal UniTask <CollectionsMigrateV1307ToV1308>g__ProcessRewards|1(DataRootModelRewards rewards) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass128_0
	{
		private struct <<CollectionsMigrateV1330ToV1334>g__ProcessCards|5>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelCards cards; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass128_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1330ToV1334>g__ProcessCards0|6>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelCards cards; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass128_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1330ToV1334>g__ProcessCards1|7>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelCards cards; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass128_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1330ToV1334>g__ProcessCards2|8>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelCards cards; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass128_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1330ToV1334>g__ProcessCards3|9>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelCards cards; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass128_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1330ToV1334>g__ProcessEquipments|0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelEquipments equipments; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass128_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1330ToV1334>g__ProcessEquipments0|1>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelEquipments equipments; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass128_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1330ToV1334>g__ProcessEquipments1|2>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelEquipments equipments; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass128_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1330ToV1334>g__ProcessEquipments2|3>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelEquipments equipments; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass128_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1330ToV1334>g__ProcessEquipments3|4>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelEquipments equipments; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass128_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1330ToV1334>g__ProcessMain|10>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelMainBefore main; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass128_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public ulong equipmentCounter; //Field offset: 0x10

		public <>c__DisplayClass128_0() { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1330ToV1334>g__ProcessCards|5>d))]
		internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessCards|5(DataRootModelCards cards) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1330ToV1334>g__ProcessCards0|6>d))]
		internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessCards0|6(DataRootModelCards cards) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1330ToV1334>g__ProcessCards1|7>d))]
		internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessCards1|7(DataRootModelCards cards) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1330ToV1334>g__ProcessCards2|8>d))]
		internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessCards2|8(DataRootModelCards cards) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1330ToV1334>g__ProcessCards3|9>d))]
		internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessCards3|9(DataRootModelCards cards) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1330ToV1334>g__ProcessEquipments|0>d))]
		internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessEquipments|0(DataRootModelEquipments equipments) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1330ToV1334>g__ProcessEquipments0|1>d))]
		internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessEquipments0|1(DataRootModelEquipments equipments) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1330ToV1334>g__ProcessEquipments1|2>d))]
		internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessEquipments1|2(DataRootModelEquipments equipments) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1330ToV1334>g__ProcessEquipments2|3>d))]
		internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessEquipments2|3(DataRootModelEquipments equipments) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1330ToV1334>g__ProcessEquipments3|4>d))]
		internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessEquipments3|4(DataRootModelEquipments equipments) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1330ToV1334>g__ProcessMain|10>d))]
		internal UniTask <CollectionsMigrateV1330ToV1334>g__ProcessMain|10(DataRootModelMainBefore main) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass129_0
	{
		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessActivityRewards|12>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelActivityRewards activityRewards; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessBaseDecks|22>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelBaseDecks baseDecks; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessBattlePuzzle|20>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelBattlePuzzle battlePuzzle; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessCampaign|34>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelCampaign campaign; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessDeckInfo|8>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelDeckInfo deckInfo; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessDungeons|35>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelDungeons dungeons; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessFeature|21>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelFeature feature; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessFragmentSummon|14>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelFragmentSummon fragmentSummon; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessFuse|15>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelFuse fuse; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessGemMine|6>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelGemMine gemMine; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessGods|30>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelGods gods; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessGodsDecks|31>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelGodsDecks godsDecks; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessGuildBosses|28>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelGuildBosses guildBosses; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessGuildFragments|26>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelGuildFragments guildFragments; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessGuilds|25>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelGuilds guilds; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessGuildShop|27>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelGuildShop guildShop; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessGuildWars|29>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelGuildWars guildWars; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessMail|16>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelMail mail; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessMarket|13>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelMarket market; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessOffersSegments|33>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelOffersSegments offersSegments; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessOffersState|32>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelOffersState offersState; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessPlayer|7>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelPlayer player; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessResources|5>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelResources resources; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessShop|18>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelShop shop; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessSparringPit|19>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelSparringPit sparringPit; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessStatistics|9>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelStatistics statistics; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessSubscription|24>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelSubscription subscription; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessTimers|10>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelTimers timers; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessTower|17>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelTower tower; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessTownHall|11>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelTownHall townHall; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__PostProcessTutorial|23>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelTutorial tutorial; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__ProcessInfoBefore|1>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x18
			[Nullable(0)]
			public DataRootModelInfoBefore infoBefore; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__ProcessLevelsBefore|3>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x18
			[Nullable(0)]
			public DataRootModelLevelsBefore levelsBefore; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__ProcessMainBefore|0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x18
			[Nullable(0)]
			public DataRootModelMainBefore mainBefore; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__ProcessOffersBefore|2>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x18
			[Nullable(0)]
			public DataRootModelOffersBefore offersBefore; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1334ToV1335>g__ProcessRewards|4>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelRewards rewards; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass129_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		[Nullable(0)]
		public DataRootModelMainBefore mainModelBefore; //Field offset: 0x10
		[Nullable(0)]
		public DataRootModelInfoBefore infoModelBefore; //Field offset: 0x18
		[Nullable(0)]
		public DataRootModelOffersBefore offersModelBefore; //Field offset: 0x20
		[Nullable(0)]
		public DataRootModelLevelsBefore levelsModelBefore; //Field offset: 0x28

		public <>c__DisplayClass129_0() { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessActivityRewards|12>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessActivityRewards|12(DataRootModelActivityRewards activityRewards) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessBaseDecks|22>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessBaseDecks|22(DataRootModelBaseDecks baseDecks) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessBattlePuzzle|20>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessBattlePuzzle|20(DataRootModelBattlePuzzle battlePuzzle) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessCampaign|34>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessCampaign|34(DataRootModelCampaign campaign) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessDeckInfo|8>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessDeckInfo|8(DataRootModelDeckInfo deckInfo) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessDungeons|35>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessDungeons|35(DataRootModelDungeons dungeons) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessFeature|21>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessFeature|21(DataRootModelFeature feature) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessFragmentSummon|14>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessFragmentSummon|14(DataRootModelFragmentSummon fragmentSummon) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessFuse|15>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessFuse|15(DataRootModelFuse fuse) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessGemMine|6>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessGemMine|6(DataRootModelGemMine gemMine) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessGods|30>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessGods|30(DataRootModelGods gods) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessGodsDecks|31>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessGodsDecks|31(DataRootModelGodsDecks godsDecks) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessGuildBosses|28>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessGuildBosses|28(DataRootModelGuildBosses guildBosses) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessGuildFragments|26>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessGuildFragments|26(DataRootModelGuildFragments guildFragments) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessGuilds|25>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessGuilds|25(DataRootModelGuilds guilds) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessGuildShop|27>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessGuildShop|27(DataRootModelGuildShop guildShop) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessGuildWars|29>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessGuildWars|29(DataRootModelGuildWars guildWars) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessMail|16>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessMail|16(DataRootModelMail mail) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessMarket|13>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessMarket|13(DataRootModelMarket market) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessOffersSegments|33>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessOffersSegments|33(DataRootModelOffersSegments offersSegments) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessOffersState|32>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessOffersState|32(DataRootModelOffersState offersState) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessPlayer|7>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessPlayer|7(DataRootModelPlayer player) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessResources|5>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessResources|5(DataRootModelResources resources) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessShop|18>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessShop|18(DataRootModelShop shop) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessSparringPit|19>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessSparringPit|19(DataRootModelSparringPit sparringPit) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessStatistics|9>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessStatistics|9(DataRootModelStatistics statistics) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessSubscription|24>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessSubscription|24(DataRootModelSubscription subscription) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessTimers|10>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessTimers|10(DataRootModelTimers timers) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessTower|17>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessTower|17(DataRootModelTower tower) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessTownHall|11>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessTownHall|11(DataRootModelTownHall townHall) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__PostProcessTutorial|23>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__PostProcessTutorial|23(DataRootModelTutorial tutorial) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__ProcessInfoBefore|1>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__ProcessInfoBefore|1(DataRootModelInfoBefore infoBefore) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__ProcessLevelsBefore|3>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__ProcessLevelsBefore|3(DataRootModelLevelsBefore levelsBefore) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__ProcessMainBefore|0>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__ProcessMainBefore|0(DataRootModelMainBefore mainBefore) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__ProcessOffersBefore|2>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__ProcessOffersBefore|2(DataRootModelOffersBefore offersBefore) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1334ToV1335>g__ProcessRewards|4>d))]
		internal UniTask <CollectionsMigrateV1334ToV1335>g__ProcessRewards|4(DataRootModelRewards rewards) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass131_0
	{
		private struct <<CollectionsMigrateV1337ToV1340>g__MigrateFirstSeasonPityTimers|0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public <>c__DisplayClass131_0 <>4__this; //Field offset: 0x18
			[Nullable(0)]
			private <>c__DisplayClass131_1 <>8__1; //Field offset: 0x20
			private Awaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, Collection> result; //Field offset: 0x10
		[Nullable(0)]
		public Version versionFrom; //Field offset: 0x18
		[Nullable(0)]
		public Version versionTo; //Field offset: 0x20

		public <>c__DisplayClass131_0() { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1337ToV1340>g__MigrateFirstSeasonPityTimers|0>d))]
		internal UniTask <CollectionsMigrateV1337ToV1340>g__MigrateFirstSeasonPityTimers|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass131_1
	{
		private struct <<CollectionsMigrateV1337ToV1340>g__ProcessSeasonPityTimers|1>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelCards data; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass131_1 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<CollectionsMigrateV1337ToV1340>g__ProcessSeasonPityTimerStatistics|2>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRootModelStatistics main; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass131_1 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<String> seasonSummonEventIds; //Field offset: 0x10
		public int weeksInSeason2; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<String> season2SummonEventIds; //Field offset: 0x20

		public <>c__DisplayClass131_1() { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1337ToV1340>g__ProcessSeasonPityTimers|1>d))]
		internal UniTask <CollectionsMigrateV1337ToV1340>g__ProcessSeasonPityTimers|1(DataRootModelCards data) { }

		[AsyncStateMachine(typeof(<<CollectionsMigrateV1337ToV1340>g__ProcessSeasonPityTimerStatistics|2>d))]
		internal UniTask <CollectionsMigrateV1337ToV1340>g__ProcessSeasonPityTimerStatistics|2(DataRootModelStatistics main) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass131_2
	{
		[Nullable(0)]
		public DataRootModelCards data; //Field offset: 0x10

		public <>c__DisplayClass131_2() { }

		[NullableContext(0)]
		internal ValueTuple<String, DataModelIndexSummon> <CollectionsMigrateV1337ToV1340>b__3(string eventId) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass131_3
	{
		[Nullable(0)]
		public string eventId; //Field offset: 0x10

		public <>c__DisplayClass131_3() { }

		[NullableContext(0)]
		internal bool <CollectionsMigrateV1337ToV1340>b__6(DataModelIndexSummon item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass55_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public HashSet<String> usedFilesHashSet; //Field offset: 0x10

		public <>c__DisplayClass55_0() { }

		[NullableContext(0)]
		internal bool <CleanupCollections>b__0(string x) { }

		[NullableContext(0)]
		internal bool <CleanupCollections>b__1(string x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass59_0
	{
		[Nullable(0)]
		public IConfigFoil foilConfig; //Field offset: 0x10

		public <>c__DisplayClass59_0() { }

		[NullableContext(0)]
		internal int <GetUsedEssence>b__0(DataModelCard card) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass61_0
	{
		public RarityType rarityType; //Field offset: 0x10

		public <>c__DisplayClass61_0() { }

		[NullableContext(0)]
		internal bool <GetCards>b__0(DataModelCard card) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass63_0
	{
		public EquipmentRarity rarityType; //Field offset: 0x10

		public <>c__DisplayClass63_0() { }

		[NullableContext(0)]
		internal bool <GetEquipment>b__0(DataModelEquipment equipment) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass90_0
	{
		[Nullable(0)]
		public ModuleData <>4__this; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<DataOperation> operations; //Field offset: 0x18
		public int antiChatState; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Dictionary<String, UInt64> rawRevisions; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public NetworkRequestBase2<NetworkResultProfileSync> requestCheck; //Field offset: 0x30

		public <>c__DisplayClass90_0() { }

		internal NetworkEventType <SyncData>b__3() { }

		internal void <SyncData>g__OnComplete|2(NetworkRequestBase2<NetworkResultProfileSync> request) { }

	}

	[CompilerGenerated]
	private struct <CleanupCollections>d__55 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<String> usedFiles; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<String> allFiles; //Field offset: 0x20
		[Nullable(0)]
		private <>c__DisplayClass55_0 <>8__1; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30
		private Awaiter <>u__2; //Field offset: 0x34

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CollectionsCreate>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IGameRandom random; //Field offset: 0x18
		[Nullable(0)]
		public IGameTime time; //Field offset: 0x20
		[Nullable(0)]
		public ModuleData <>4__this; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CollectionsFetch>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public IReadOnlyDictionary<String, String> data; //Field offset: 0x20
		[Nullable(0)]
		public ModuleData <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		private IEnumerator<KeyValuePair`2<String, String>> <>7__wrap1; //Field offset: 0x38
		private Awaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CollectionsLoad>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ModuleData <>4__this; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CollectionsMigrate>d__117 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ModuleData <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private List<VersionConfig> <migrateVersions>5__2; //Field offset: 0x30
		private int <index>5__3; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		private Awaiter<Dictionary<String, Collection>> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CollectionsMigrateV1203ToV1210>d__120 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncUniTaskMethodBuilder<Dictionary`2<String, Collection>> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, Collection> source; //Field offset: 0x20
		[Nullable(0)]
		public Version versionTo; //Field offset: 0x28
		[Nullable(0)]
		public Version versionFrom; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Dictionary<String, Collection> <result>5__2; //Field offset: 0x38
		private Awaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CollectionsMigrateV1211ToV1220>d__121 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncUniTaskMethodBuilder<Dictionary`2<String, Collection>> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, Collection> source; //Field offset: 0x20
		[Nullable(0)]
		public Version versionTo; //Field offset: 0x28
		[Nullable(0)]
		public Version versionFrom; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass121_0 <>8__1; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Dictionary<String, Collection> <result>5__2; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CollectionsMigrateV1220ToV1230>d__122 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncUniTaskMethodBuilder<Dictionary`2<String, Collection>> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, Collection> source; //Field offset: 0x20
		[Nullable(0)]
		public Version versionTo; //Field offset: 0x28
		[Nullable(0)]
		public Version versionFrom; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Dictionary<String, Collection> <result>5__2; //Field offset: 0x38
		private Awaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CollectionsMigrateV1253ToV1254>d__123 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncUniTaskMethodBuilder<Dictionary`2<String, Collection>> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, Collection> source; //Field offset: 0x20
		[Nullable(0)]
		public Version versionTo; //Field offset: 0x28
		[Nullable(0)]
		public Version versionFrom; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Dictionary<String, Collection> <result>5__2; //Field offset: 0x38
		private Awaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CollectionsMigrateV1262ToV1270>d__124 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncUniTaskMethodBuilder<Dictionary`2<String, Collection>> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, Collection> source; //Field offset: 0x20
		[Nullable(0)]
		public Version versionTo; //Field offset: 0x28
		[Nullable(0)]
		public Version versionFrom; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Dictionary<String, Collection> <result>5__2; //Field offset: 0x38
		private Awaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CollectionsMigrateV1280ToV1281>d__125 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncUniTaskMethodBuilder<Dictionary`2<String, Collection>> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, Collection> source; //Field offset: 0x20
		[Nullable(0)]
		public Version versionTo; //Field offset: 0x28
		[Nullable(0)]
		public Version versionFrom; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass125_0 <>8__1; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Dictionary<String, Collection> <result>5__2; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CollectionsMigrateV1306ToV1307>d__126 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncUniTaskMethodBuilder<Dictionary`2<String, Collection>> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, Collection> source; //Field offset: 0x20
		[Nullable(0)]
		public Version versionTo; //Field offset: 0x28
		[Nullable(0)]
		public Version versionFrom; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass126_0 <>8__1; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Dictionary<String, Collection> <result>5__2; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CollectionsMigrateV1307ToV1308>d__127 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncUniTaskMethodBuilder<Dictionary`2<String, Collection>> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, Collection> source; //Field offset: 0x20
		[Nullable(0)]
		public Version versionTo; //Field offset: 0x28
		[Nullable(0)]
		public Version versionFrom; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass127_0 <>8__1; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Dictionary<String, Collection> <result>5__2; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CollectionsMigrateV1330ToV1334>d__128 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncUniTaskMethodBuilder<Dictionary`2<String, Collection>> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, Collection> source; //Field offset: 0x20
		[Nullable(0)]
		public Version versionTo; //Field offset: 0x28
		[Nullable(0)]
		public Version versionFrom; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass128_0 <>8__1; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Dictionary<String, Collection> <result>5__2; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CollectionsMigrateV1334ToV1335>d__129 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncUniTaskMethodBuilder<Dictionary`2<String, Collection>> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, Collection> source; //Field offset: 0x20
		[Nullable(0)]
		public Version versionTo; //Field offset: 0x28
		[Nullable(0)]
		public Version versionFrom; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass129_0 <>8__1; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Dictionary<String, Collection> <result>5__2; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CollectionsMigrateV1335ToV1336>d__130 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncUniTaskMethodBuilder<Dictionary`2<String, Collection>> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, Collection> source; //Field offset: 0x20
		[Nullable(0)]
		public Version versionTo; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CollectionsMigrateV1337ToV1340>d__131 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncUniTaskMethodBuilder<Dictionary`2<String, Collection>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Version versionFrom; //Field offset: 0x20
		[Nullable(0)]
		public Version versionTo; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, Collection> source; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass131_0 <>8__1; //Field offset: 0x38
		private Awaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CollectionsMigrateV1347ToV1350>d__132 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncUniTaskMethodBuilder<Dictionary`2<String, Collection>> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, Collection> source; //Field offset: 0x20
		[Nullable(0)]
		public Version versionTo; //Field offset: 0x28
		[Nullable(0)]
		public Version versionFrom; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Dictionary<String, Collection> <result>5__2; //Field offset: 0x38
		private Awaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CollectionsRead>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ModuleData <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string playerId; //Field offset: 0x20
		[Nullable(0)]
		public string sessionId; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <HandleRequest>d__93 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public ModuleData <>4__this; //Field offset: 0x0
		[Nullable(0)]
		public T request; //Field offset: 0x0
		public CancellationToken token; //Field offset: 0x0
		[Nullable(0)]
		private string <operationId>5__2; //Field offset: 0x0
		private Awaiter <>u__1; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Awaiter<HashSet<String>> <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <HandleRequestsLoop>d__92 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ModuleData <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <HandleSyncAvatarAndName>d__86 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ModuleData <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestChangePlayerName> <>u__2; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__3; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestChangeAvatarIndex> <>u__4; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <HandleSyncData>d__89 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ModuleData <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnLoad>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string playerId; //Field offset: 0x18
		[Nullable(0)]
		public ModuleData <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, String> collections; //Field offset: 0x30
		[Nullable(0)]
		public IGameTime gameTime; //Field offset: 0x38
		private bool <isNeedMigrate>5__2; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x48
		[Nullable(0)]
		private Awaiter<Boolean> <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnLoadLocal>d__54 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ModuleData <>4__this; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessCollection>d__118 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, Collection> source; //Field offset: 0x0
		[Nullable(0)]
		public string collectionId; //Field offset: 0x0
		[Nullable(0)]
		public Version versionFrom; //Field offset: 0x0
		[Nullable(0)]
		public Version versionTo; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Func<TDataRoot, UniTask> process; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, Collection> result; //Field offset: 0x0
		[Nullable(0)]
		private Collection <collection>5__2; //Field offset: 0x0
		[Nullable(0)]
		private DataCollectionSerializer <serializer>5__3; //Field offset: 0x0
		[Nullable(0)]
		private TDataRoot <data>5__4; //Field offset: 0x0
		private Awaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessHandler>d__103 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public T request; //Field offset: 0x0
		[Nullable(0)]
		public IDataRequest parent; //Field offset: 0x0
		[Nullable(0)]
		public ModuleData <>4__this; //Field offset: 0x0
		public CancellationToken token; //Field offset: 0x0
		private Awaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadLocalCollections>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string playerId; //Field offset: 0x18
		[Nullable(0)]
		public string sessionId; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		public ModuleData <>4__this; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<String> <files>5__2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Dictionary<String, FileInfo> <infos>5__3; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		private Awaiter<Dictionary<String, Collection>> <>u__2; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Enumerator<String, Collection> <>7__wrap3; //Field offset: 0x70
		private Awaiter <>u__3; //Field offset: 0x98

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Request>d__84 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public T request; //Field offset: 0x0
		[Nullable(0)]
		public ModuleData <>4__this; //Field offset: 0x0
		public CancellationToken token; //Field offset: 0x0
		private Awaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SyncData>d__90 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ModuleData <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private <>c__DisplayClass90_0 <>8__1; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultProfileSync>> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryCollectionsChangesCheck>d__96 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<HashSet`1<String>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ModuleData <>4__this; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryCollectionsSave>d__97 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ModuleData <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28
		private Awaiter <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryInvokeHandler>d__102 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public IDataRequestHandler handler; //Field offset: 0x0
		[Nullable(0)]
		public T request; //Field offset: 0x0
		[Nullable(0)]
		public ModuleData <>4__this; //Field offset: 0x0
		public CancellationToken token; //Field offset: 0x0
		[Nullable(0)]
		public IDataRequest parent; //Field offset: 0x0
		[Nullable(0)]
		private ITransactionTracer <tracer>5__2; //Field offset: 0x0
		[Nullable(0)]
		private T <>7__wrap2; //Field offset: 0x0
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(2)]
	private static readonly ILogger Logger; //Field offset: 0x0
	private const float AVATAR_AND_NAME_SYNC_DELAY = 30; //Field offset: 0x0
	private static readonly EnumStringMap<ResourceType> ResourceTypeHelper; //Field offset: 0x8
	[CompilerGenerated]
	private readonly ICreateManager <CreateManager>k__BackingField; //Field offset: 0x10
	private readonly DataPlayer _playerData; //Field offset: 0x18
	private CollectionManifest _localDataManifest; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsLoadFromCache>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IsLoad>k__BackingField; //Field offset: 0x29
	internal TimeSpan TimeDelta; //Field offset: 0x30
	[Nullable(2)]
	private IFeatureApplication _featureApplication; //Field offset: 0x38
	[Nullable(2)]
	private DataFeaturePlayer _dataFeaturePlayer; //Field offset: 0x40
	[Nullable(2)]
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x48
	[Nullable(2)]
	private IFeatureGuilds _featureGuilds; //Field offset: 0x50
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1, 1, 1, 1, 1, 1, 0, 1, 1, 1})]
	private readonly Dictionary<ValueTuple`2<Version, Version>, Func`5<Dictionary`2<String, Collection>, Version, Version, CancellationToken, UniTask`1<Dictionary`2<String, Collection>>>> _customMigrations; //Field offset: 0x58
	private readonly Dictionary<String, ObscuredLong> _resourcesBefore; //Field offset: 0x60
	private readonly Dictionary<String, ObscuredLong> _resourcesAfter; //Field offset: 0x68
	private readonly List<List`1<DataOperation>> _operations; //Field offset: 0x70
	private readonly Dictionary<Type, IDataFeature> _dataFeatures; //Field offset: 0x78
	private readonly Dictionary<Type, IDataRequestHandler> _requestHandlers; //Field offset: 0x80
	private readonly Queue<IDataRequest> _requestQueue; //Field offset: 0x88
	private readonly HashSet<String> _collectionsToSend; //Field offset: 0x90
	private Dictionary<String, Int32> _previousLiveOps; //Field offset: 0x98
	private DateTime _syncAvatarAndNameNextTime; //Field offset: 0xA0
	private bool _isDataSyncProcess; //Field offset: 0xA8
	private bool _saveEnable; //Field offset: 0xA9
	[Nullable(2)]
	private IDataRequest _activeRequest; //Field offset: 0xB0
	[CompilerGenerated]
	private bool <IsFoilMigration1295>k__BackingField; //Field offset: 0xB8

	[Nullable(2)]
	public private override IDataRequest ActiveRequest
	{
		[NullableContext(2)]
		 get { } //Length: 8
		[NullableContext(2)]
		private set { } //Length: 372
	}

	private override IDataAnalytics BlackDeck.Data.IDataContext.Analytics
	{
		private get { } //Length: 136
	}

	private override IConfig BlackDeck.Data.IDataContext.Config
	{
		private get { } //Length: 476
	}

	private override DataPlayer BlackDeck.Data.IDataContext.PlayerData
	{
		private get { } //Length: 8
	}

	private override IDataPlayer BlackDeck.IData.PlayerData
	{
		private get { } //Length: 8
	}

	private override TimeSpan BlackDeck.IData.TimeDelta
	{
		private get { } //Length: 8
	}

	public override ICreateManager CreateManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override bool IsFoilMigration1295
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private override bool IsLoad
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private override bool IsLoadFromCache
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public override int Order
	{
		 get { } //Length: 8
	}

	public override string PlayerId
	{
		 get { } //Length: 364
	}

	public override long PlayerTimeCreate
	{
		 get { } //Length: 328
	}

	[Nullable(2)]
	public override Version VersionMigrate
	{
		[NullableContext(2)]
		 get { } //Length: 152
		[NullableContext(2)]
		 set { } //Length: 156
	}

	private static ModuleData() { }

	public ModuleData() { }

	[AsyncStateMachine(typeof(<<CollectionsMigrateV1203ToV1210>g__ProcessInfo|120_0>d))]
	[CompilerGenerated]
	internal static UniTask <CollectionsMigrateV1203ToV1210>g__ProcessInfo|120_0(DataRootModelInfo info) { }

	[AsyncStateMachine(typeof(<<CollectionsMigrateV1203ToV1210>g__ProcessMissions|120_1>d))]
	[CompilerGenerated]
	internal static UniTask <CollectionsMigrateV1203ToV1210>g__ProcessMissions|120_1(DataRootModelMissions missions) { }

	[AsyncStateMachine(typeof(<<CollectionsMigrateV1211ToV1220>g__PostProcessCards|121_4>d))]
	[CompilerGenerated]
	internal static UniTask <CollectionsMigrateV1211ToV1220>g__PostProcessCards|121_4(DataRootModelCards cards) { }

	[AsyncStateMachine(typeof(<<CollectionsMigrateV1211ToV1220>g__PostProcessCardsBase|121_5>d))]
	[CompilerGenerated]
	internal static UniTask <CollectionsMigrateV1211ToV1220>g__PostProcessCardsBase|121_5(DataRootModelCards cards) { }

	[AsyncStateMachine(typeof(<<CollectionsMigrateV1211ToV1220>g__PostProcessMain|121_3>d))]
	[CompilerGenerated]
	internal static UniTask <CollectionsMigrateV1211ToV1220>g__PostProcessMain|121_3(DataRootModelMainBefore main) { }

	[AsyncStateMachine(typeof(<<CollectionsMigrateV1211ToV1220>g__ProcessInfo|121_0>d))]
	[CompilerGenerated]
	internal static UniTask <CollectionsMigrateV1211ToV1220>g__ProcessInfo|121_0(DataRootModelInfo info) { }

	[AsyncStateMachine(typeof(<<CollectionsMigrateV1211ToV1220>g__ProcessRewards|121_2>d))]
	[CompilerGenerated]
	internal static UniTask <CollectionsMigrateV1211ToV1220>g__ProcessRewards|121_2(DataRootModelRewards rewards) { }

	[AsyncStateMachine(typeof(<<CollectionsMigrateV1220ToV1230>g__ProcessMissions|122_0>d))]
	[CompilerGenerated]
	internal static UniTask <CollectionsMigrateV1220ToV1230>g__ProcessMissions|122_0(DataRootModelMissions missions) { }

	[AsyncStateMachine(typeof(<<CollectionsMigrateV1253ToV1254>g__ProcessInfo|123_1>d))]
	[CompilerGenerated]
	internal static UniTask <CollectionsMigrateV1253ToV1254>g__ProcessInfo|123_1(DataRootModelInfoBefore info) { }

	[AsyncStateMachine(typeof(<<CollectionsMigrateV1253ToV1254>g__ProcessMain|123_0>d))]
	[CompilerGenerated]
	internal static UniTask <CollectionsMigrateV1253ToV1254>g__ProcessMain|123_0(DataRootModelMainBefore main) { }

	[AsyncStateMachine(typeof(<<CollectionsMigrateV1262ToV1270>g__ProcessInfo|124_0>d))]
	[CompilerGenerated]
	internal static UniTask <CollectionsMigrateV1262ToV1270>g__ProcessInfo|124_0(DataRootModelInfoBefore info) { }

	[CompilerGenerated]
	internal static DataModelItem <CollectionsMigrateV1307ToV1308>g__GetBrewItem|127_5(int amount) { }

	[CompilerGenerated]
	internal static bool <CollectionsMigrateV1307ToV1308>g__IsObsoletedBrew|127_4(IDataModelItem item) { }

	[AsyncStateMachine(typeof(<<CollectionsMigrateV1307ToV1308>g__ProcessLiveOps|127_3>d))]
	[CompilerGenerated]
	internal static UniTask <CollectionsMigrateV1307ToV1308>g__ProcessLiveOps|127_3(DataRootModelLiveOps liveOps) { }

	[AsyncStateMachine(typeof(<<CollectionsMigrateV1307ToV1308>g__ProcessOffers|127_2>d))]
	[CompilerGenerated]
	internal static UniTask <CollectionsMigrateV1307ToV1308>g__ProcessOffers|127_2(DataRootModelOffersBefore offers) { }

	[CompilerGenerated]
	internal static void <CollectionsMigrateV1307ToV1308>g__SwapBrews|127_6(List<DataModelItem> items) { }

	[AsyncStateMachine(typeof(<<CollectionsMigrateV1347ToV1350>g__PostProcessDeckInfo|132_0>d))]
	[CompilerGenerated]
	internal static UniTask <CollectionsMigrateV1347ToV1350>g__PostProcessDeckInfo|132_0(DataRootModelDeckInfo deckInfo) { }

	[AsyncStateMachine(typeof(<<CollectionsMigrateV1347ToV1350>g__PostProcessResources|132_1>d))]
	[CompilerGenerated]
	internal static UniTask <CollectionsMigrateV1347ToV1350>g__PostProcessResources|132_1(DataRootModelResources resources) { }

	[AsyncStateMachine(typeof(<<TryCollectionsSave>g__SaveCollection|97_0>d))]
	[CompilerGenerated]
	internal static UniTask <TryCollectionsSave>g__SaveCollection|97_0(Collection collection, CancellationToken cancellationToken) { }

	private void AddAllCollectionsToSync() { }

	private override IDataAnalytics BlackDeck.Data.IDataContext.get_Analytics() { }

	private override IConfig BlackDeck.Data.IDataContext.get_Config() { }

	private override DataPlayer BlackDeck.Data.IDataContext.get_PlayerData() { }

	private override IDataPlayer BlackDeck.IData.get_PlayerData() { }

	private override TimeSpan BlackDeck.IData.get_TimeDelta() { }

	private override void BlackDeck.IData.UpdateTimeDelta(NetworkBackendResult result) { }

	[AsyncStateMachine(typeof(<CleanupCollections>d__55))]
	private UniTask CleanupCollections(IReadOnlyList<String> allFiles, IEnumerable<String> usedFiles) { }

	[AsyncStateMachine(typeof(<CollectionsCreate>d__15))]
	public override UniTask CollectionsCreate(CancellationToken cancellationToken, IGameTime time, IGameRandom random) { }

	public UniTask CollectionsCreate(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<CollectionsFetch>d__13))]
	[NullableContext(0)]
	public override UniTask<Boolean> CollectionsFetch(IReadOnlyDictionary<String, String> data, CancellationToken cancellationToken) { }

	public override IReadOnlyDictionary<String, String> CollectionsGetJson(CollectionType collectionType) { }

	public override IReadOnlyDictionary<String, UInt64> CollectionsGetRevisions(CollectionType collectionType) { }

	[AsyncStateMachine(typeof(<CollectionsLoad>d__16))]
	public override UniTask CollectionsLoad(CancellationToken cancellationToken) { }

	public IReadOnlyDictionary<String, UInt64> CollectionsLocalRevisions() { }

	public IReadOnlyDictionary<String, String> CollectionsLocalVersions() { }

	[AsyncStateMachine(typeof(<CollectionsMigrate>d__117))]
	[NullableContext(0)]
	public override UniTask<Boolean> CollectionsMigrate(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<CollectionsMigrateV1203ToV1210>d__120))]
	private UniTask<Dictionary`2<String, Collection>> CollectionsMigrateV1203ToV1210(Dictionary<String, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<CollectionsMigrateV1211ToV1220>d__121))]
	private UniTask<Dictionary`2<String, Collection>> CollectionsMigrateV1211ToV1220(Dictionary<String, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<CollectionsMigrateV1220ToV1230>d__122))]
	private UniTask<Dictionary`2<String, Collection>> CollectionsMigrateV1220ToV1230(Dictionary<String, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<CollectionsMigrateV1253ToV1254>d__123))]
	private UniTask<Dictionary`2<String, Collection>> CollectionsMigrateV1253ToV1254(Dictionary<String, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<CollectionsMigrateV1262ToV1270>d__124))]
	private UniTask<Dictionary`2<String, Collection>> CollectionsMigrateV1262ToV1270(Dictionary<String, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<CollectionsMigrateV1280ToV1281>d__125))]
	private UniTask<Dictionary`2<String, Collection>> CollectionsMigrateV1280ToV1281(Dictionary<String, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<CollectionsMigrateV1306ToV1307>d__126))]
	private UniTask<Dictionary`2<String, Collection>> CollectionsMigrateV1306ToV1307(Dictionary<String, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<CollectionsMigrateV1307ToV1308>d__127))]
	private UniTask<Dictionary`2<String, Collection>> CollectionsMigrateV1307ToV1308(Dictionary<String, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<CollectionsMigrateV1330ToV1334>d__128))]
	private UniTask<Dictionary`2<String, Collection>> CollectionsMigrateV1330ToV1334(Dictionary<String, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<CollectionsMigrateV1334ToV1335>d__129))]
	private UniTask<Dictionary`2<String, Collection>> CollectionsMigrateV1334ToV1335(Dictionary<String, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<CollectionsMigrateV1335ToV1336>d__130))]
	private UniTask<Dictionary`2<String, Collection>> CollectionsMigrateV1335ToV1336(Dictionary<String, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<CollectionsMigrateV1337ToV1340>d__131))]
	private UniTask<Dictionary`2<String, Collection>> CollectionsMigrateV1337ToV1340(Dictionary<String, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<CollectionsMigrateV1347ToV1350>d__132))]
	private UniTask<Dictionary`2<String, Collection>> CollectionsMigrateV1347ToV1350(Dictionary<String, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<CollectionsRead>d__11))]
	public override UniTask CollectionsRead(string playerId, string sessionId, CancellationToken cancellationToken) { }

	private static void CollectResources(IConfig config, DataPlayer player, Dictionary<String, ObscuredLong> resources) { }

	private void ConvertToRawJson(Collection collection) { }

	private static Dictionary<String, Collection> CopyData(IReadOnlyDictionary<String, Collection> collectionsSource, Version overrideVersion = null) { }

	private static bool Diff(Byte[] arr0, Byte[] arr1) { }

	private static bool Diff(string dataOld, string dataNew) { }

	private void DispatchEvents(IDataRequest request) { }

	[NullableContext(2)]
	public override IDataRequest get_ActiveRequest() { }

	[CompilerGenerated]
	public override ICreateManager get_CreateManager() { }

	[CompilerGenerated]
	public override bool get_IsFoilMigration1295() { }

	[CompilerGenerated]
	public override bool get_IsLoad() { }

	[CompilerGenerated]
	public override bool get_IsLoadFromCache() { }

	public override int get_Order() { }

	public override string get_PlayerId() { }

	public override long get_PlayerTimeCreate() { }

	[NullableContext(2)]
	public override Version get_VersionMigrate() { }

	private static int GetAllCards(DataPlayer player) { }

	private static int GetAllEquipment(DataPlayer player) { }

	private static int GetCards(DataPlayer player, RarityType rarityType) { }

	private IReadOnlyDictionary<String, Int32> GetChangedLiveOps() { }

	private static int GetEquipment(DataPlayer player, EquipmentRarity rarityType) { }

	public override T GetFeature() { }

	private static int GetGodsShardCount(DataPlayer player, string cardId) { }

	private static int GetShardCount(DataPlayer player, string cardId) { }

	private static int GetUsedEssence(IConfig config, DataPlayer player) { }

	[AsyncStateMachine(typeof(<HandleRequest>d__93`1))]
	private UniTask HandleRequest(T request, CancellationToken token) { }

	[AsyncStateMachine(typeof(<HandleRequestsLoop>d__92))]
	private UniTask HandleRequestsLoop(CancellationToken token) { }

	[AsyncStateMachine(typeof(<HandleSyncAvatarAndName>d__86))]
	private UniTask HandleSyncAvatarAndName(CancellationToken token) { }

	[AsyncStateMachine(typeof(<HandleSyncData>d__89))]
	private UniTask HandleSyncData(CancellationToken token) { }

	private void InitFeatures() { }

	private void InitHandlers() { }

	public override bool IsHasData(CollectionType collectionType) { }

	public override bool IsNeedCreate(CollectionType collectionType) { }

	public override bool IsNeedMigrate(CollectionType collectionType) { }

	private void OnComplete(IDataRequest request) { }

	public override void OnInitialize() { }

	[AsyncStateMachine(typeof(<OnLoad>d__25))]
	public override UniTask OnLoad(string playerId, Dictionary<String, String> collections, IGameTime gameTime, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<OnLoadLocal>d__54))]
	public override UniTask OnLoadLocal(CancellationToken cancellationToken) { }

	private void OperationBegan() { }

	private DataOperation OperationComplete(string operationId) { }

	private void OperationsClear(List<DataOperation> operations) { }

	private List<DataOperation> OperationsGet() { }

	public override void PrepareCollectionsCopyToStage(IGameRandom random, IGameTime time) { }

	[AsyncStateMachine(typeof(<ProcessCollection>d__118`1))]
	private static UniTask ProcessCollection(Dictionary<String, Collection> source, Dictionary<String, Collection> result, string collectionId, Version versionFrom, Version versionTo, Func<TDataRoot, UniTask> process) { }

	[AsyncStateMachine(typeof(<ProcessHandler>d__103`1))]
	public override UniTask ProcessHandler(T request, IDataRequest parent, CancellationToken token) { }

	[AsyncStateMachine(typeof(<ReadLocalCollections>d__12))]
	public UniTask ReadLocalCollections(string playerId, string sessionId, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<Request>d__84`1))]
	public override UniTask<T> Request(T request, CancellationToken token) { }

	public override void Reset() { }

	public override void SaveEnable(bool isEnable) { }

	[NullableContext(2)]
	private void set_ActiveRequest(IDataRequest value) { }

	[CompilerGenerated]
	private void set_IsFoilMigration1295(bool value) { }

	[CompilerGenerated]
	private void set_IsLoad(bool value) { }

	[CompilerGenerated]
	private void set_IsLoadFromCache(bool value) { }

	[NullableContext(2)]
	public override void set_VersionMigrate(Version value) { }

	private void SetSyncAvatarAndNameNextTime() { }

	public override void StartLoops() { }

	[AsyncStateMachine(typeof(<SyncData>d__90))]
	private UniTask SyncData(CancellationToken token) { }

	[AsyncStateMachine(typeof(<TryCollectionsChangesCheck>d__96))]
	public override UniTask<HashSet`1<String>> TryCollectionsChangesCheck() { }

	[AsyncStateMachine(typeof(<TryCollectionsSave>d__97))]
	public override UniTask TryCollectionsSave(CancellationToken token) { }

	private IDataRequestHandler TryGetHandler(T request) { }

	[AsyncStateMachine(typeof(<TryInvokeHandler>d__102`1))]
	private UniTask TryInvokeHandler(T request, IDataRequest parent, IDataRequestHandler handler, CancellationToken token) { }

	private void UpdateRevisionInfoForAnalytics(string collectionId) { }

}


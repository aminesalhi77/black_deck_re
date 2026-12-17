namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureEquipmentCollection : FeatureBase, IFeatureEquipmentCollection, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelEquipment, UInt64> <>9__26_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelEquipment, UInt64> <>9__26_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDataModelEquipment, UInt64> <>9__27_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDataModelEquipment, UInt64> <>9__27_1; //Field offset: 0x20
		[Nullable(0)]
		public static Func<KeyValuePair`2<IDeckCard, IReadOnlyList`1<UInt64>>, String> <>9__27_2; //Field offset: 0x28
		[Nullable(0)]
		public static Func<KeyValuePair`2<IDeckCard, IReadOnlyList`1<UInt64>>, IReadOnlyList`1<UInt64>> <>9__27_3; //Field offset: 0x30
		[Nullable(0)]
		public static Func<KeyValuePair`2<IDeckCard, IReadOnlyList`1<UInt64>>, String> <>9__27_4; //Field offset: 0x38
		[Nullable(0)]
		public static Func<KeyValuePair`2<IDeckCard, IReadOnlyList`1<UInt64>>, IReadOnlyList`1<UInt64>> <>9__27_5; //Field offset: 0x40
		[Nullable(0)]
		public static Func<AutoEquipmentSet, Boolean> <>9__34_0; //Field offset: 0x48
		[Nullable(0)]
		public static Func<AutoEquipmentSet, Boolean> <>9__34_1; //Field offset: 0x50
		[Nullable(0)]
		public static Func<IDataModelEquipment, UInt64> <>9__37_0; //Field offset: 0x58
		[Nullable(0)]
		public static Func<IDataModelEquipment, UInt64> <>9__37_1; //Field offset: 0x60
		[Nullable(0)]
		public static Func<IDataModelEquipment, UInt64> <>9__38_0; //Field offset: 0x68
		[Nullable(0)]
		public static Func<IDataModelEquipment, UInt64> <>9__38_1; //Field offset: 0x70
		[Nullable(0)]
		public static Func<KeyValuePair`2<IDeckCard, IReadOnlyList`1<UInt64>>, String> <>9__38_2; //Field offset: 0x78
		[Nullable(0)]
		public static Func<KeyValuePair`2<IDeckCard, IReadOnlyList`1<UInt64>>, IReadOnlyList`1<UInt64>> <>9__38_3; //Field offset: 0x80
		[Nullable(0)]
		public static Func<KeyValuePair`2<IDeckCard, IReadOnlyList`1<UInt64>>, String> <>9__38_4; //Field offset: 0x88
		[Nullable(0)]
		public static Func<KeyValuePair`2<IDeckCard, IReadOnlyList`1<UInt64>>, IReadOnlyList`1<UInt64>> <>9__38_5; //Field offset: 0x90
		[Nullable(0)]
		public static Func<IDataModelEquipment, UInt64> <>9__48_0; //Field offset: 0x98
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<SellEquipmentsRequest> <>9__48_1; //Field offset: 0xA0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<AutoEquipmentSet> <>9__56_0; //Field offset: 0xA8

		private static <>c() { }

		public <>c() { }

		internal int <.ctor>b__56_0(AutoEquipmentSet set0, AutoEquipmentSet set1) { }

		[NullableContext(0)]
		internal ulong <AutoEquipEquipment>b__37_0(IDataModelEquipment e) { }

		[NullableContext(0)]
		internal ulong <AutoEquipEquipment>b__37_1(IDataModelEquipment e) { }

		[NullableContext(0)]
		internal ulong <AutoEquipEquipments>b__38_0(IDataModelEquipment e) { }

		[NullableContext(0)]
		internal ulong <AutoEquipEquipments>b__38_1(IDataModelEquipment e) { }

		[NullableContext(0)]
		internal string <AutoEquipEquipments>b__38_2(KeyValuePair<IDeckCard, IReadOnlyList`1<UInt64>> x) { }

		[NullableContext(0)]
		internal IReadOnlyList<UInt64> <AutoEquipEquipments>b__38_3(KeyValuePair<IDeckCard, IReadOnlyList`1<UInt64>> y) { }

		[NullableContext(0)]
		internal string <AutoEquipEquipments>b__38_4(KeyValuePair<IDeckCard, IReadOnlyList`1<UInt64>> x) { }

		[NullableContext(0)]
		internal IReadOnlyList<UInt64> <AutoEquipEquipments>b__38_5(KeyValuePair<IDeckCard, IReadOnlyList`1<UInt64>> y) { }

		[NullableContext(0)]
		internal bool <FindAutoEquipCards>b__34_0(AutoEquipmentSet set) { }

		[NullableContext(0)]
		internal bool <FindAutoEquipCards>b__34_1(AutoEquipmentSet set) { }

		[NullableContext(0)]
		internal ulong <SellEquipments>b__48_0(IDataModelEquipment e) { }

		internal void <SellEquipments>b__48_1(SellEquipmentsRequest r) { }

		[NullableContext(0)]
		internal ulong <UndoAutoEquipEquipment>b__26_0(IDataModelEquipment e) { }

		[NullableContext(0)]
		internal ulong <UndoAutoEquipEquipment>b__26_1(IDataModelEquipment e) { }

		[NullableContext(0)]
		internal ulong <UndoAutoEquipEquipments>b__27_0(IDataModelEquipment e) { }

		[NullableContext(0)]
		internal ulong <UndoAutoEquipEquipments>b__27_1(IDataModelEquipment e) { }

		[NullableContext(0)]
		internal string <UndoAutoEquipEquipments>b__27_2(KeyValuePair<IDeckCard, IReadOnlyList`1<UInt64>> x) { }

		[NullableContext(0)]
		internal IReadOnlyList<UInt64> <UndoAutoEquipEquipments>b__27_3(KeyValuePair<IDeckCard, IReadOnlyList`1<UInt64>> y) { }

		[NullableContext(0)]
		internal string <UndoAutoEquipEquipments>b__27_4(KeyValuePair<IDeckCard, IReadOnlyList`1<UInt64>> x) { }

		[NullableContext(0)]
		internal IReadOnlyList<UInt64> <UndoAutoEquipEquipments>b__27_5(KeyValuePair<IDeckCard, IReadOnlyList`1<UInt64>> y) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		[Nullable(0)]
		public IDataModelEquipment equipment; //Field offset: 0x10
		[Nullable(0)]
		public Func<IDataModelEquipment, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass25_0() { }

		[NullableContext(0)]
		internal bool <RemoveExistEquipment>b__0(IDataModelEquipment e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		[Nullable(0)]
		public IDataModelEquipment equipment; //Field offset: 0x10

		public <>c__DisplayClass34_0() { }

		[NullableContext(0)]
		internal bool <FindAutoEquipCards>b__2(IConfigEquipmentLockSlot cardLockedSlot) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		[Nullable(0)]
		public IDeckCard card; //Field offset: 0x10

		public <>c__DisplayClass35_0() { }

		[NullableContext(0)]
		internal float <CanAutoEquipBest>b__0(IDataModelEquipment equipment) { }

		[NullableContext(0)]
		internal float <CanAutoEquipBest>b__1(IDataModelEquipment equipment) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_0
	{
		[Nullable(0)]
		public IDeckCard card; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<IDataModelEquipment> result; //Field offset: 0x18

		public <>c__DisplayClass36_0() { }

		[NullableContext(0)]
		internal float <CanAutoEquipBestInEmptySlots>b__0(IDataModelEquipment equipment) { }

		[NullableContext(0)]
		internal float <CanAutoEquipBestInEmptySlots>b__1(IDataModelEquipment equipment) { }

		[NullableContext(0)]
		internal bool <CanAutoEquipBestInEmptySlots>b__2(IDataModelEquipment x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_1
	{
		[Nullable(0)]
		public IDataModelEquipment equipment; //Field offset: 0x10

		public <>c__DisplayClass36_1() { }

		[NullableContext(0)]
		internal bool <CanAutoEquipBestInEmptySlots>b__3(IDataModelEquipment e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_2
	{
		[Nullable(0)]
		public IDataModelEquipment x; //Field offset: 0x10

		public <>c__DisplayClass36_2() { }

		[NullableContext(0)]
		internal bool <CanAutoEquipBestInEmptySlots>b__4(IDataModelEquipment y) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		public EquipmentSlot slot; //Field offset: 0x10

		public <>c__DisplayClass41_0() { }

		[NullableContext(0)]
		internal bool <GetAllSetsEquipmentsInCard>b__0(IDataModelEquipment e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass49_0
	{
		[Nullable(0)]
		public IDataModelEquipment equipment; //Field offset: 0x10

		public <>c__DisplayClass49_0() { }

		[NullableContext(0)]
		internal bool <IsNotStackSetEffects>b__0(IDataModelEquipment cardEquipment) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass49_1
	{
		[Nullable(0)]
		public string notStackTag; //Field offset: 0x10
		[Nullable(0)]
		public Func<IConfigAbilityBase, Boolean> <>9__1; //Field offset: 0x18
		[Nullable(0)]
		public Func<IConfigAbilityBase, Boolean> <>9__2; //Field offset: 0x20

		public <>c__DisplayClass49_1() { }

		[NullableContext(0)]
		internal bool <IsNotStackSetEffects>b__1(IConfigAbilityBase cardAbility) { }

		[NullableContext(0)]
		internal bool <IsNotStackSetEffects>b__2(IConfigAbilityBase cardAbility) { }

	}

	[CompilerGenerated]
	private struct <AutoEquipEquipment>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string cardId; //Field offset: 0x18
		[Nullable(0)]
		public FeatureEquipmentCollection <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<IDataModelEquipment> autoEquipments; //Field offset: 0x28
		public EquipUnEquipEquipmentEventSource source; //Field offset: 0x30
		public CancellationToken token; //Field offset: 0x38
		[Nullable(0)]
		private IDeckCard <card>5__2; //Field offset: 0x40
		private double <powerBefore>5__3; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<EquipOrUnEquipEquipmentRequest> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AutoEquipEquipments>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public IReadOnlyDictionary<String, IReadOnlyList`1<IDataModelEquipment>> cardsEquipments; //Field offset: 0x18
		[Nullable(0)]
		public FeatureEquipmentCollection <>4__this; //Field offset: 0x20
		public EquipUnEquipEquipmentEventSource source; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Dictionary<IDeckCard, IReadOnlyList`1<UInt64>> <equipEquipments>5__2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<EquipOrUnEquipEquipmentsRequest> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <EquipUnEquipEquipment>d__24 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDataModelEquipment equipID; //Field offset: 0x18
		[Nullable(0)]
		public IDataModelEquipment unEquipID; //Field offset: 0x20
		[Nullable(0)]
		public string cardId; //Field offset: 0x28
		public bool isDestroy; //Field offset: 0x30
		[Nullable(0)]
		public FeatureEquipmentCollection <>4__this; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<EquipOrUnEquipEquipmentRequest> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UndoAutoEquipEquipment>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string cardId; //Field offset: 0x18
		[Nullable(0)]
		public FeatureEquipmentCollection <>4__this; //Field offset: 0x20
		public EquipUnEquipEquipmentEventSource source; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private IDeckCard <card>5__2; //Field offset: 0x38
		private double <powerBefore>5__3; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<EquipOrUnEquipEquipmentRequest> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UndoAutoEquipEquipments>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<String> cardIds; //Field offset: 0x18
		[Nullable(0)]
		public FeatureEquipmentCollection <>4__this; //Field offset: 0x20
		public EquipUnEquipEquipmentEventSource source; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Dictionary<IDeckCard, IReadOnlyList`1<UInt64>> <equipEquipments>5__2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<EquipOrUnEquipEquipmentsRequest> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnEquipAllEquipment>d__46 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDeckCard card; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<EquipOrUnEquipEquipmentRequest> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(0)]
	private sealed class AutoEquipmentSet
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass21_0
		{
			[Nullable(0)]
			public IConfigSetEquipmentAutoEquipTag config; //Field offset: 0x10

			public <>c__DisplayClass21_0() { }

			[NullableContext(0)]
			internal bool <UpdateScore>b__0(IDataModelEquipment equipment) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass22_0
		{
			public int i; //Field offset: 0x10

			public <>c__DisplayClass22_0() { }

			[NullableContext(0)]
			internal bool <SortEquipment>b__0(IDataModelEquipment selectEquipment) { }

		}

		[Nullable(0)]
		private class DataModelEquipmentComparer : IEqualityComparer<IDataModelEquipment>
		{

			public DataModelEquipmentComparer() { }

			public override bool Equals(IDataModelEquipment x, IDataModelEquipment y) { }

			public override int GetHashCode(IDataModelEquipment obj) { }

		}

		private readonly List<IDataModelEquipment>[] _equipments; //Field offset: 0x10
		private readonly List<IDataModelEquipment> _equipmentsBests; //Field offset: 0x18
		private readonly Dictionary<IDataModelEquipment, Single> _scoreCache; //Field offset: 0x20
		[CompilerGenerated]
		private IDeckCard <Card>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private IConfigSetEquipment <ConfigSet>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		private float <Score>k__BackingField; //Field offset: 0x38

		private IDeckCard Card
		{
			[CompilerGenerated]
			private get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public private IConfigSetEquipment ConfigSet
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public IReadOnlyList<IDataModelEquipment> EquipmentsBest
		{
			 get { } //Length: 8
		}

		public private float Score
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public AutoEquipmentSet() { }

		public void AddEquipment(IDataModelEquipment equipment) { }

		public void Clear() { }

		private int ComparisonEquipment(IDataModelEquipment equipment0, IDataModelEquipment equipment1) { }

		[CompilerGenerated]
		private IDeckCard get_Card() { }

		[CompilerGenerated]
		public IConfigSetEquipment get_ConfigSet() { }

		public IReadOnlyList<IDataModelEquipment> get_EquipmentsBest() { }

		[CompilerGenerated]
		public float get_Score() { }

		public void RemoveEquipment(IDataModelEquipment equipment) { }

		[CompilerGenerated]
		private void set_Card(IDeckCard value) { }

		[CompilerGenerated]
		private void set_ConfigSet(IConfigSetEquipment value) { }

		[CompilerGenerated]
		private void set_Score(float value) { }

		public void Setup(IConfigSetEquipment configSet, IDeckCard card) { }

		public void SortEquipment(IReadOnlyList<IDataModelEquipment> selectedEquipments) { }

		public void UpdateScore(bool fullSet, IReadOnlyList<IDataModelEquipment> selectedEquipments) { }

	}

	[CompilerGenerated]
	private Action<IReadOnlyList`1<IDataModelEquipment>, IReadOnlyList`1<IDataModelEquipment>, String, Boolean, EquipUnEquipEquipmentEventSource> OnEquipUnEquipEquipmentChanged; //Field offset: 0x10
	[CompilerGenerated]
	private Action OnSellEquipments; //Field offset: 0x18
	[CompilerGenerated]
	private Action<IDataModelEquipment> OnRemovedNewBadgeChanged; //Field offset: 0x20
	private readonly Dictionary<String, IList`1<IDataModelEquipment>> _previousEquipments; //Field offset: 0x28
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x30
	private bool _isBlockedResetAutoEquipUndo; //Field offset: 0x38
	private readonly Comparison<AutoEquipmentSet> _scoreComparison; //Field offset: 0x40
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private AutoEquipmentSet[] _setsCache; //Field offset: 0x48

	public override event Action<IReadOnlyList`1<IDataModelEquipment>, IReadOnlyList`1<IDataModelEquipment>, String, Boolean, EquipUnEquipEquipmentEventSource> OnEquipUnEquipEquipmentChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action<IDataModelEquipment> OnRemovedNewBadgeChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action OnSellEquipments
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override IReadOnlyCollection<IDataModelEquipment> Equipments
	{
		 get { } //Length: 368
	}

	public override int FreeSlots
	{
		 get { } //Length: 488
	}

	public override bool IsFullSlots
	{
		 get { } //Length: 512
	}

	public FeatureEquipmentCollection() { }

	[CompilerGenerated]
	public override void add_OnEquipUnEquipEquipmentChanged(Action<IReadOnlyList`1<IDataModelEquipment>, IReadOnlyList`1<IDataModelEquipment>, String, Boolean, EquipUnEquipEquipmentEventSource> value) { }

	[CompilerGenerated]
	public override void add_OnRemovedNewBadgeChanged(Action<IDataModelEquipment> value) { }

	[CompilerGenerated]
	public override void add_OnSellEquipments(Action value) { }

	[AsyncStateMachine(typeof(<AutoEquipEquipment>d__37))]
	public override UniTask AutoEquipEquipment(string cardId, IReadOnlyList<IDataModelEquipment> autoEquipments, EquipUnEquipEquipmentEventSource source, CancellationToken token) { }

	[AsyncStateMachine(typeof(<AutoEquipEquipments>d__38))]
	public override UniTask AutoEquipEquipments(IReadOnlyDictionary<String, IReadOnlyList`1<IDataModelEquipment>> cardsEquipments, EquipUnEquipEquipmentEventSource source, CancellationToken token) { }

	public override bool CanAutoEquipBest(string cardId, out IReadOnlyList<IDataModelEquipment>& autoEquipments) { }

	public override bool CanAutoEquipBestInEmptySlots(IReadOnlyList<String> cardIds, out Dictionary<String, IReadOnlyList`1<IDataModelEquipment>>& autoEquipments) { }

	public override bool CanAutoEquipUndo(string cardId) { }

	[AsyncStateMachine(typeof(<EquipUnEquipEquipment>d__24))]
	[NullableContext(2)]
	public override UniTask EquipUnEquipEquipment(IDataModelEquipment equipID, IDataModelEquipment unEquipID, string cardId, bool isDestroy) { }

	private IReadOnlyList<IDataModelEquipment> FindAutoEquipCards(IDeckCard card, IReadOnlyCollection<IDataModelEquipment> equipments) { }

	public override IReadOnlyCollection<IDataModelEquipment> get_Equipments() { }

	public override int get_FreeSlots() { }

	public override bool get_IsFullSlots() { }

	public override IReadOnlyList<ValueTuple`2<String, List`1<IDataModelEquipment>>> GetAllSetsEquipmentsInCard(IDeckCard card) { }

	public override IReadOnlyList<IConfigSetEquipment> GetAllSetsInCard(IDeckCard card) { }

	public override IReadOnlyList<IConfigSetEquipment> GetAllSetsInfo() { }

	public override string GetAttributeShortName(IDataModelEquipment equipment, IDataModelEquipmentAttribute attribute) { }

	public override IReadOnlyList<IConfigEquipmentLockSlot> GetCardLockedSlots(string cardId) { }

	public override IReadOnlyList<IConfigEquipmentLockSlot> GetCardLockedSlots(IDeckCard card) { }

	public override string GetIconName(IDataModelEquipment dataEquipment) { }

	public override int GetSellPriceEquipment(IDataModelEquipment equipment) { }

	public override Color GetSetColor(IDataModelEquipment dataEquipment) { }

	public override IConfigSetEquipment GetSetConfig(string setId) { }

	public override string GetSetIconName(IDataModelEquipment dataEquipment) { }

	public override string GetSetName(IDataModelEquipment dataEquipment) { }

	private void InvokeEquipUnEquipEquipmentChanged(IEventBase eventBase) { }

	private void InvokeOnRemovedNewBadgeChanged(IEventBase eventBase) { }

	private void InvokeSellEquipments() { }

	public override bool IsCardSlotUnLocked(IDeckCard card, EquipmentSlot slot) { }

	public override bool IsNotHeroSetEffects(IDeckCard card, string tag) { }

	public override bool IsNotStackSetEffects(IDeckCard card, IDataModelEquipment equipment, out string tag) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[CompilerGenerated]
	public override void remove_OnEquipUnEquipEquipmentChanged(Action<IReadOnlyList`1<IDataModelEquipment>, IReadOnlyList`1<IDataModelEquipment>, String, Boolean, EquipUnEquipEquipmentEventSource> value) { }

	[CompilerGenerated]
	public override void remove_OnRemovedNewBadgeChanged(Action<IDataModelEquipment> value) { }

	[CompilerGenerated]
	public override void remove_OnSellEquipments(Action value) { }

	[NullableContext(2)]
	private void RemoveExistEquipment(IDataModelEquipment equipment) { }

	public override void RemoveNewEquipmentBadge(IDataModelEquipment equipment) { }

	public override void ResetAutoEquipUndo(string cardId) { }

	public override void ResetAutoEquipUndo() { }

	public override void SellEquipments(List<IDataModelEquipment> equipments) { }

	[AsyncStateMachine(typeof(<UndoAutoEquipEquipment>d__26))]
	public override UniTask UndoAutoEquipEquipment(string cardId, EquipUnEquipEquipmentEventSource source, CancellationToken token) { }

	[AsyncStateMachine(typeof(<UndoAutoEquipEquipments>d__27))]
	public override UniTask UndoAutoEquipEquipments(IReadOnlyList<String> cardIds, EquipUnEquipEquipmentEventSource source, CancellationToken token) { }

	[AsyncStateMachine(typeof(<UnEquipAllEquipment>d__46))]
	public override UniTask UnEquipAllEquipment(IDeckCard card, CancellationToken token) { }

}


namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class GameItemGroup : IGameItemGroup, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<GameItemWeight, Boolean> <>9__13_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<GameItemWeight> <>9__18_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <get_IsFragmentSummonGroup>b__13_0(GameItemWeight i) { }

		internal int <Initialize>b__18_0(GameItemWeight x, GameItemWeight y) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		[Nullable(0)]
		public string cardSkinId; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		[NullableContext(0)]
		internal bool <IsContainsCardSkin>b__0(GameItemWeight i) { }

	}

	[CompilerGenerated]
	private sealed class <GetAllLootItems>d__19 : IEnumerable<IDataLootConfig>, IEnumerable, IEnumerator<IDataLootConfig>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IDataLootConfig <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public GameItemGroup <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<GameItemWeight> <>7__wrap1; //Field offset: 0x30

		private override IDataLootConfig System.Collections.Generic.IEnumerator<BlackDeck.IDataLootConfig>.Current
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
		public <GetAllLootItems>d__19(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IDataLootConfig> System.Collections.Generic.IEnumerable<BlackDeck.IDataLootConfig>.GetEnumerator() { }

		[DebuggerHidden]
		private override IDataLootConfig System.Collections.Generic.IEnumerator<BlackDeck.IDataLootConfig>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private string groupID; //Field offset: 0x10
	[JsonProperty("groupType")]
	[SerializeField]
	private LootGroupType groupType; //Field offset: 0x18
	[JsonProperty("Amount")]
	[SerializeField]
	private int amount; //Field offset: 0x1C
	[JsonProperty("weight")]
	[SerializeField]
	private float weight; //Field offset: 0x20
	[JsonProperty("Items")]
	[SerializeField]
	private List<GameItemWeight> items; //Field offset: 0x28
	[HideInInspector]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[SerializeField]
	internal String[] itemGroupRaw; //Field offset: 0x30

	[JsonProperty("GroupID")]
	public override string GroupID
	{
		 get { } //Length: 8
	}

	public override LootGroupType GroupType
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override bool IsFragmentSummonGroup
	{
		 get { } //Length: 252
	}

	[JsonIgnore]
	public override IReadOnlyList<IGameItemWeight> Items
	{
		 get { } //Length: 8
	}

	public GameItemGroup(String[] inStr, int startIndex, string groupID, string groupType) { }

	public GameItemGroup(String[] inStr, int startIndex, string groupID) { }

	public override string get_GroupID() { }

	public override LootGroupType get_GroupType() { }

	public override bool get_IsFragmentSummonGroup() { }

	public override IReadOnlyList<IGameItemWeight> get_Items() { }

	[IteratorStateMachine(typeof(<GetAllLootItems>d__19))]
	private IEnumerable<IDataLootConfig> GetAllLootItems() { }

	public override IEnumerable<IDataLootConfig> GetLootItems(IGameRandom random, int groupRandValue = -1) { }

	private void Initialize(String[] inStr, int startIndex) { }

	public override bool IsContainsCardSkin(string cardSkinId) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}


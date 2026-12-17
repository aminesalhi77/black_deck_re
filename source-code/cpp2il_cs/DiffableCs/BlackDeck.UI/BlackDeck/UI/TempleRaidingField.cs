namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TempleRaidingField : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<TempleRaidingCell> <>9__32_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<TempleRaidingItem, Boolean> <>9__35_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<TempleRaidingItem, RectInt> <>9__38_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal RectInt <DestroyCell>b__38_0(TempleRaidingItem x) { }

		[NullableContext(0)]
		internal bool <GetUnlockedStonesCount>b__35_0(TempleRaidingItem x) { }

		internal int <Setup>b__32_0(TempleRaidingCell x, TempleRaidingCell y) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass38_0
	{
		public Vector2Int position; //Field offset: 0x10
		[Nullable(0)]
		public TempleRaidingField <>4__this; //Field offset: 0x18

		public <>c__DisplayClass38_0() { }

		internal bool <DestroyCell>b__1() { }

		internal bool <DestroyCell>b__2(TempleRaidingCell x) { }

		internal bool <DestroyCell>b__3() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		[Nullable(0)]
		public TempleRaidingField <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public TempleRaidingPickEffect effect; //Field offset: 0x18

		public <>c__DisplayClass39_0() { }

		internal void <OnCellClick>b__0() { }

	}

	[CompilerGenerated]
	private struct <DestroyCell>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Vector2Int position; //Field offset: 0x18
		[Nullable(0)]
		public TempleRaidingField <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private <>c__DisplayClass38_0 <>8__1; //Field offset: 0x30
		[Nullable(0)]
		private TempleRaidingItem <item>5__2; //Field offset: 0x38
		private ItemState <state>5__3; //Field offset: 0x40
		[Nullable(0)]
		private DataRequestTempleRaidingDestroyCell <request>5__4; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestTempleRaidingDestroyCell> <>u__1; //Field offset: 0x50
		[Nullable(0)]
		private TempleRaidingRandomLoot <randomLootItem>5__5; //Field offset: 0x68
		private Awaiter <>u__2; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <GetCells>d__41 : IEnumerable<Vector2Int>, IEnumerable, IEnumerator<Vector2Int>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Vector2Int <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x1C
		private RectInt rect; //Field offset: 0x20
		public RectInt <>3__rect; //Field offset: 0x30
		private int <i>5__2; //Field offset: 0x40
		private int <j>5__3; //Field offset: 0x44

		private override Vector2Int System.Collections.Generic.IEnumerator<UnityEngine.Vector2Int>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 92
		}

		[DebuggerHidden]
		public <GetCells>d__41(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Vector2Int> System.Collections.Generic.IEnumerable<UnityEngine.Vector2Int>.GetEnumerator() { }

		[DebuggerHidden]
		private override Vector2Int System.Collections.Generic.IEnumerator<UnityEngine.Vector2Int>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private readonly List<TempleRaidingCell> _cellsPool; //Field offset: 0x20
	private readonly Stack<TempleRaidingPickEffect> _pickEffectsPool; //Field offset: 0x28
	private readonly List<TempleRaidingRandomLoot> _randomLoots; //Field offset: 0x30
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<TempleRaidingItem> OnCollect; //Field offset: 0x38
	[SerializeField]
	private TempleRaidingCell cellPrefab; //Field offset: 0x40
	[SerializeField]
	private Vector2 cellSize; //Field offset: 0x48
	[SerializeField]
	private RectTransform cellContainer; //Field offset: 0x50
	[SerializeField]
	private RectTransform itemContainer; //Field offset: 0x58
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x60
	[SerializeField]
	private Image fieldBackground; //Field offset: 0x68
	[SerializeField]
	private RectTransform topLayer; //Field offset: 0x70
	[SerializeField]
	[Space]
	private TempleRaidingRandomLoot randomLoot; //Field offset: 0x78
	[SerializeField]
	private TempleRaidingPickEffect pickEffect; //Field offset: 0x80
	private string _eventId; //Field offset: 0x88
	private TempleRaidingItem[2] _itemsField; //Field offset: 0x90
	private Boolean[2] _field; //Field offset: 0x98
	private RectTransform _rectTransform; //Field offset: 0xA0
	private ResourceType _currency; //Field offset: 0xA8
	private IConfigTempleRaiding _config; //Field offset: 0xB0
	private bool _isDestroyInProgress; //Field offset: 0xB8
	private bool _isRewardEffectInProgress; //Field offset: 0xB9
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private ICollection<TempleRaidingItem> _items; //Field offset: 0xC0
	[CompilerGenerated]
	private int <Stage>k__BackingField; //Field offset: 0xC8

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public event Action<TempleRaidingItem> OnCollect
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public CanvasGroup CanvasGroup
	{
		 get { } //Length: 8
	}

	public RectTransform ItemContainer
	{
		 get { } //Length: 8
	}

	public private int Stage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public TempleRaidingField() { }

	[CompilerGenerated]
	public void add_OnCollect(Action<TempleRaidingItem> value) { }

	[AsyncStateMachine(typeof(<DestroyCell>d__38))]
	private UniTask DestroyCell(Vector2Int position, CancellationToken token) { }

	private void DestroyCell(Vector2Int position) { }

	public CanvasGroup get_CanvasGroup() { }

	public RectTransform get_ItemContainer() { }

	[CompilerGenerated]
	public int get_Stage() { }

	public TempleRaidingCell GetCell(Vector2Int position) { }

	[IteratorStateMachine(typeof(<GetCells>d__41))]
	private IEnumerable<Vector2Int> GetCells(RectInt rect) { }

	private TempleRaidingPickEffect GetPickEffect() { }

	private TempleRaidingRandomLoot GetRandomLootItem() { }

	private ItemState GetState(IEnumerable<Vector2Int> cells) { }

	public int GetUnlockedStonesCount() { }

	public bool IsFinish() { }

	private void OnCellClick(TempleRaidingCell cell) { }

	[CompilerGenerated]
	public void remove_OnCollect(Action<TempleRaidingItem> value) { }

	[CompilerGenerated]
	private void set_Stage(int value) { }

	public void Setup(string eventId, IConfigTempleRaiding config, int stage, IEnumerable<Boolean> field, ICollection<TempleRaidingItem> items) { }

	public void ShowTransitionTooltip() { }

}


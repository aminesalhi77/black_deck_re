namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FlyWindow : BaseWindow, ISubWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<FlyPrefab, Int32>, Boolean> <>9__29_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <FlyDestroy>b__29_1(KeyValuePair<FlyPrefab, Int32> fp) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<FlyElement> obj; //Field offset: 0x10
		[Nullable(0)]
		public FlyWindow <>4__this; //Field offset: 0x18
		public float flyTimedMult; //Field offset: 0x20
		public Vector3 finishPosition; //Field offset: 0x24
		public FlyPrefab flyPrefab; //Field offset: 0x30

		public <>c__DisplayClass28_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_1
	{
		public int target; //Field offset: 0x10
		[Nullable(0)]
		public FlyElement targetObject; //Field offset: 0x18
		[Nullable(0)]
		public <>c__DisplayClass28_0 CS$<>8__locals1; //Field offset: 0x20

		public <>c__DisplayClass28_1() { }

		internal void <TrySpawnFly>g__TargetEndMove|2() { }

		internal void <TrySpawnFly>g__TargetMove1|0() { }

		internal void <TrySpawnFly>g__TargetMove2|1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		[Nullable(0)]
		public FlyElement obj; //Field offset: 0x10
		[Nullable(0)]
		public FlyWindow <>4__this; //Field offset: 0x18
		public FlyPrefab flyPrefab; //Field offset: 0x20

		public <>c__DisplayClass29_0() { }

		internal void <FlyDestroy>b__0() { }

	}

	private int _flyCoinCount; //Field offset: 0x114
	private int _flyGemCount; //Field offset: 0x118
	private int _flyStaminaCount; //Field offset: 0x11C
	private int _flyStaminaArenaCount; //Field offset: 0x120
	private int _flyAdTicketCount; //Field offset: 0x124
	private int _flyEssenceCount; //Field offset: 0x128
	private int _flyClassPointCount; //Field offset: 0x12C
	private int _flyCardLevelPointCount; //Field offset: 0x130
	private int _flyFoodCount; //Field offset: 0x134
	private float _distance; //Field offset: 0x138
	private float _rand; //Field offset: 0x13C
	private readonly List<FlyElement> _coins; //Field offset: 0x140
	private readonly List<FlyElement> _gems; //Field offset: 0x148
	private readonly List<FlyElement> _stamina; //Field offset: 0x150
	private readonly List<FlyElement> _staminaArena; //Field offset: 0x158
	private readonly List<FlyElement> _adTicket; //Field offset: 0x160
	private readonly List<FlyElement> _essence; //Field offset: 0x168
	private readonly List<FlyElement> _classPoint; //Field offset: 0x170
	private readonly List<FlyElement> _cardLevelPoint; //Field offset: 0x178
	private readonly List<FlyElement> _food; //Field offset: 0x180
	private readonly List<Tween> _moveTween; //Field offset: 0x188
	private readonly List<Tween> _scaleTween; //Field offset: 0x190
	private readonly Dictionary<FlyPrefab, Int32> _flyPrefabs; //Field offset: 0x198

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public FlyWindow() { }

	protected virtual void AnimationHide(bool animated = true) { }

	protected virtual void AnimationShow(bool animated = true) { }

	private void FlyDestroy(FlyElement obj, FlyPrefab flyPrefab) { }

	public virtual WindowType get_WindowType() { }

	private bool IsFlyOver() { }

	private Vector2 PixelPosition(Vector3 pos) { }

	public void SpawnFly(int count, Vector3 startPosition, FlyPrefab flyPrefab, float flyTimedMult = 1) { }

	private bool TrySpawnFly(TopPanel topPanel, int count, Vector3 startPosition, FlyPrefab flyPrefab, float flyTimedMult) { }

}


namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MainMenuWindowAnim : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<Tween> <>9__19_1; //Field offset: 0x8
		[Nullable(0)]
		public static Func<Tween, Boolean> <>9__20_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<Tween, Boolean> <>9__23_0; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<Tween> <>9__24_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <ResetElement>b__24_0(Tween item) { }

		[NullableContext(0)]
		internal bool <SkipLoadAnimation>b__20_0(Tween anim) { }

		[NullableContext(0)]
		internal bool <StopAnimations>b__23_0(Tween anim) { }

		internal bool <Update>b__19_1(Tween item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public MainMenuWindowAnim <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public GameObject obj; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		internal void <Update>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		[Nullable(0)]
		public MainMenuWindowAnim <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		internal void <LoadAnimation>b__10(float x) { }

		internal float <LoadAnimation>b__7() { }

		internal void <LoadAnimation>b__8(float x) { }

		internal float <LoadAnimation>b__9() { }

		internal void <LoadAnimation>g__Action1|0() { }

		internal void <LoadAnimation>g__Action2|1() { }

		internal void <LoadAnimation>g__Action3|2() { }

		internal void <LoadAnimation>g__Action4|3() { }

		internal void <LoadAnimation>g__Action5|4() { }

		internal void <LoadAnimation>g__Action6|5() { }

		internal void <LoadAnimation>g__Action7|6() { }

	}

	[SerializeField]
	private GameObject bird; //Field offset: 0x20
	[SerializeField]
	private int maxBirdCount; //Field offset: 0x28
	[SerializeField]
	[Space]
	private RectTransform cache; //Field offset: 0x30
	[SerializeField]
	private RectTransform birdPos1; //Field offset: 0x38
	[SerializeField]
	private RectTransform birdPos2; //Field offset: 0x40
	[SerializeField]
	[Space]
	private RectTransform campaignTransform; //Field offset: 0x48
	[SerializeField]
	[Space]
	private UIDissolve logo; //Field offset: 0x50
	[SerializeField]
	private Graphic logoBackground; //Field offset: 0x58
	[SerializeField]
	[Space]
	private CanvasGroup mainCanvasGroup; //Field offset: 0x60
	[SerializeField]
	private CanvasGroup buttonsCanvasGroup; //Field offset: 0x68
	[SerializeField]
	private CanvasGroup buttonCampaignCanvasGroup; //Field offset: 0x70
	private Tween _campaignTween; //Field offset: 0x78
	private float _loadTimeScale; //Field offset: 0x80
	private readonly List<Tween> _loadAnimations; //Field offset: 0x88
	private readonly List<Tween> _birdTweens; //Field offset: 0x90
	private readonly List<GameObject> _birds; //Field offset: 0x98
	private readonly List<GameObject> _birdsCache; //Field offset: 0xA0
	private float _timer; //Field offset: 0xA8

	public MainMenuWindowAnim() { }

	private void AddAnimation(Tween anim) { }

	public void LoadAnimation(Action onComplete) { }

	public void ResetElement() { }

	public void SkipLoadAnimation() { }

	private void Start() { }

	private void StopAnimations() { }

	private void Update() { }

}


namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CampaignStarsPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Tween, Boolean> <>9__14_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<Tween, Boolean> <>9__15_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<Tween, Boolean> <>9__16_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <ResetTimeScale>b__16_0(Tween anim) { }

		[NullableContext(0)]
		internal bool <SkipAnimation>b__15_0(Tween anim) { }

		[NullableContext(0)]
		internal bool <StopAnimations>b__14_0(Tween anim) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		[Nullable(0)]
		public CampaignStarsPanel <>4__this; //Field offset: 0x10
		public int countCard; //Field offset: 0x18
		public int count; //Field offset: 0x1C
		public int forTwoStar; //Field offset: 0x20
		public int forThreeStar; //Field offset: 0x24
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x28

		public <>c__DisplayClass10_0() { }

		internal void <PlayAnimation>b__3() { }

		internal void <PlayAnimation>g__Action1|0() { }

		internal void <PlayAnimation>g__Action2|1() { }

		internal void <PlayAnimation>g__Action3|2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal void <ShowStar>b__0() { }

	}

	[SerializeField]
	[Space]
	private List<RectTransform> stars; //Field offset: 0x30
	[SerializeField]
	private List<ParticlePlay> starsFX; //Field offset: 0x38
	[SerializeField]
	[Space]
	private CanvasGroup animationCanvasGroup; //Field offset: 0x40
	[SerializeField]
	private CanvasGroup cardCanvasGroup; //Field offset: 0x48
	[SerializeField]
	[Space]
	private RectTransform cardRect; //Field offset: 0x50
	[SerializeField]
	[Space]
	private TMP_Text countCardText; //Field offset: 0x58
	private readonly List<Boolean> _states; //Field offset: 0x60
	private readonly List<Tween> _animations; //Field offset: 0x68
	private float _timeScale; //Field offset: 0x70
	private int _starID; //Field offset: 0x74

	public CampaignStarsPanel() { }

	private void AddAnimation(Tween anim) { }

	public void PlayAnimation(int countCard, int forTwoStar, int forThreeStar, Action onComplete = null) { }

	public void ResetElement() { }

	private void ResetTimeScale() { }

	private void ShowStar(int starID, Action onComplete = null) { }

	public void SkipAnimation() { }

	private void StopAnimations() { }

}


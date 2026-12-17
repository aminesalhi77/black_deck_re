namespace BlackDeck;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class UIExtensions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		internal void <ScrollToCenterAnimation>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		internal void <ScrollFromBottomToTargetAnimation>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		[Nullable(0)]
		public List<RaycastResult> rayCastResults; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		[NullableContext(0)]
		internal bool <IsTapObjects>b__0(GameObject t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<GameObject> targets; //Field offset: 0x10

		public <>c__DisplayClass18_0() { }

		internal bool <IsInsideTap>b__0(RaycastResult item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public bool isVisible; //Field offset: 0x10
		[Nullable(0)]
		public CanvasGroup canvasGroup; //Field offset: 0x18
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x20

		public <>c__DisplayClass3_0() { }

		internal void <SetFade>b__0() { }

	}

	private static readonly Vector3[] Corners; //Field offset: 0x0

	private static UIExtensions() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal static Camera <GetRelativeCorners>g__SourceCanvasWorldCamera|21_0(Canvas canvas) { }

	[Extension]
	public static Vector2 GetPosition(RectTransform target) { }

	[Extension]
	public static Vector3[] GetRelativeCorners(RectTransform sourceRect, Canvas sourceCanvas, Canvas targetCanvas) { }

	[Extension]
	public static void GetWorldCornersIgnoringLocalScale(RectTransform rectTransform, Vector3[] fourCornersArray) { }

	[Extension]
	public static bool IsInsideTap(List<GameObject> targets) { }

	[Extension]
	public static bool IsTapObjects(List<GameObject> targets) { }

	[Extension]
	public static float NormalizeScrollDistance(ScrollRect scrollRect, int axis, float distance) { }

	[Extension]
	public static Tween ScrollFromBottomToTargetAnimation(ScrollRect scrollRect, Vector2 targetPosition, float time = 0.5, Action onComplete = null) { }

	[Extension]
	public static void ScrollShift(ScrollRect scrollRect, float shift) { }

	[Extension]
	public static void ScrollToBottom(ScrollRect scrollRect) { }

	[Extension]
	public static void ScrollToCenter(ScrollRect scrollRect, Vector2 position) { }

	[Extension]
	public static void ScrollToCenter(ScrollRect scrollRect, RectTransform target) { }

	[Extension]
	public static Tween ScrollToCenterAnimation(ScrollRect scrollRect, Vector2 position, float time, Action onComplete = null) { }

	[Extension]
	public static void ScrollToLeft(ScrollRect scrollRect) { }

	[Extension]
	public static void ScrollToRight(ScrollRect scrollRect) { }

	[Extension]
	public static void ScrollToTop(ScrollRect scrollRect) { }

	[Extension]
	public static void SetAlfa(Graphic graphic, float newAlfa) { }

	[Extension]
	public static void SetAlpha(Image targets, float value) { }

	[Extension]
	public static Tween SetFade(CanvasGroup canvasGroup, bool isVisible, float duration, Action onComplete = null) { }

	[Extension]
	public static void SetLayoutText(TMP_Text elementText, string text) { }

	[Extension]
	public static void SetPositionInScreen(RectTransform rect, RectTransform parentButton, float offsetButton = 20, float offsetScreen = 20) { }

	[Extension]
	public static void SetVisible(CanvasGroup canvasGroup, bool isVisible) { }

	[Extension]
	public static Bounds TransformBoundsTo(RectTransform source, Transform target) { }

}


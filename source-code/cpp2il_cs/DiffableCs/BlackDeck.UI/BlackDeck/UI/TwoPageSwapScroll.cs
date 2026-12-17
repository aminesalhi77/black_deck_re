namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TwoPageSwapScroll : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		[Nullable(0)]
		public TwoPageSwapScroll <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x18

		public <>c__DisplayClass39_0() { }

		internal void <ButtonPage1Show>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x10

		public <>c__DisplayClass40_0() { }

		internal void <ButtonPage1Hide>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass43_0
	{
		[Nullable(0)]
		public TwoPageSwapScroll <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x18

		public <>c__DisplayClass43_0() { }

		internal void <ButtonPage2Show>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass44_0
	{
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x10

		public <>c__DisplayClass44_0() { }

		internal void <ButtonPage2Hide>b__0() { }

	}

	[CompilerGenerated]
	private Action<Int32> OnPageChanged; //Field offset: 0x30
	[SerializeField]
	private RectTransform content; //Field offset: 0x38
	[SerializeField]
	private RectTransform page1Pos; //Field offset: 0x40
	[SerializeField]
	private RectTransform page2Pos; //Field offset: 0x48
	[SerializeField]
	private RectTransform buttonPage1Transform; //Field offset: 0x50
	[SerializeField]
	private RectTransform buttonPage2Transform; //Field offset: 0x58
	[SerializeField]
	private CanvasGroup buttonPage1CanvasGroup; //Field offset: 0x60
	[SerializeField]
	private CanvasGroup buttonPage2CanvasGroup; //Field offset: 0x68
	[SerializeField]
	private RectTransform windowRect; //Field offset: 0x70
	[SerializeField]
	[Space]
	private float swipeDeltaThreshold; //Field offset: 0x78
	[SerializeField]
	private float buttonAnimHideTime; //Field offset: 0x7C
	[SerializeField]
	private float buttonAnimBounceTime; //Field offset: 0x80
	[SerializeField]
	private float buttonAnimDelay; //Field offset: 0x84
	private Tween _page1Button; //Field offset: 0x88
	private Tween _buttonPage1Anim; //Field offset: 0x90
	private Tween _page2Button; //Field offset: 0x98
	private Tween _buttonPage2Anim; //Field offset: 0xA0
	private Vector2 _page1Pos; //Field offset: 0xA8
	private Vector2 _page2Pos; //Field offset: 0xB0
	private Vector2 _startContentPosition; //Field offset: 0xB8
	private Vector2 _startTouchPosition; //Field offset: 0xC0
	private int _swipeAvailable; //Field offset: 0xC8
	private readonly Vector2[] _touchPositions; //Field offset: 0xD0
	private readonly Vector3 _closeButtonScale; //Field offset: 0xD8
	private Tween _contentTween; //Field offset: 0xE8
	private bool _isActive; //Field offset: 0xF0

	public event Action<Int32> OnPageChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public RectTransform Content
	{
		 get { } //Length: 8
	}

	public TwoPageSwapScroll() { }

	[CompilerGenerated]
	private void <EndDrag>b__49_2() { }

	[CompilerGenerated]
	private void <EndDrag>b__49_3() { }

	[CompilerGenerated]
	private void <EndDrag>b__49_4() { }

	[CompilerGenerated]
	private void <EndDrag>b__49_5() { }

	[CompilerGenerated]
	private void <EndDrag>g__GoPage1|49_0() { }

	[CompilerGenerated]
	private void <EndDrag>g__GoPage2|49_1() { }

	[CompilerGenerated]
	private void <SetPage1Anim>b__35_2() { }

	[CompilerGenerated]
	private void <SetPage1Anim>g__Action1|35_0() { }

	[CompilerGenerated]
	private void <SetPage1Anim>g__Action2|35_1() { }

	[CompilerGenerated]
	private void <SetPage2Anim>b__36_2() { }

	[CompilerGenerated]
	private void <SetPage2Anim>g__Action1|36_0() { }

	[CompilerGenerated]
	private void <SetPage2Anim>g__Action2|36_1() { }

	[CompilerGenerated]
	private void <StartButtonPage1Anim>g__Action|37_0() { }

	[CompilerGenerated]
	private void <StartButtonPage2Anim>g__Action|41_0() { }

	[CompilerGenerated]
	public void add_OnPageChanged(Action<Int32> value) { }

	public void BeginDrag(BaseEventData data) { }

	public void ButtonPage1Hide(bool anim, Action onComplete) { }

	public void ButtonPage1Show(bool anim, Action onComplete) { }

	public void ButtonPage2Hide(bool anim, Action onComplete) { }

	public void ButtonPage2Show(bool anim, Action onComplete) { }

	public void Drag(BaseEventData data) { }

	public void EndDrag(BaseEventData data) { }

	public RectTransform get_Content() { }

	public void InitializeDrag(BaseEventData data) { }

	[CompilerGenerated]
	public void remove_OnPageChanged(Action<Int32> value) { }

	public void ResetDrag(BaseEventData data) { }

	public virtual void ResetElement() { }

	public void SetActive(bool isActive) { }

	public void SetPage1() { }

	public void SetPage1Anim() { }

	public void SetPage2() { }

	public void SetPage2Anim() { }

	public void Setup() { }

	public void StartButtonPage1Anim() { }

	public void StartButtonPage2Anim() { }

	public void StopButtonPage1Anim() { }

	public void StopButtonPage2Anim() { }

}


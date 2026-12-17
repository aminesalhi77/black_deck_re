namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ScaleElement : PoolElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal void <Show>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		internal void <Hide>b__0() { }

	}

	[SerializeField]
	private RectTransform mainTransform; //Field offset: 0x50
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x58
	private Tween _animTween; //Field offset: 0x60

	public ScaleElement() { }

	public void Hide(Action onComplete, bool fast = false) { }

	public virtual void ResetElement() { }

	public void SetBlock(bool state) { }

	public void Show(Action onComplete, bool fast = false) { }

}


namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialFinger : PoolElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public Action action; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		internal void <Show>b__0() { }

	}

	[SerializeField]
	private Canvas canvas; //Field offset: 0x50
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x58
	[SerializeField]
	private RectTransform fingerRect; //Field offset: 0x60
	private int _order; //Field offset: 0x68
	private Sequence _fingerAnimation; //Field offset: 0x70
	private Tween _tween; //Field offset: 0x78

	public TutorialFinger() { }

	private void SetPosition(Camera mainCamera, RectTransform tutorialRect, RectTransform targetRect, IConfigTutorialItem item) { }

	public void Setup(Camera mainCamera, RectTransform main, RectTransform targetTransform, IConfigTutorialItem item, int order, Vector3 scale) { }

	public void Show(float duration, Action action) { }

	private void StopTween() { }

}


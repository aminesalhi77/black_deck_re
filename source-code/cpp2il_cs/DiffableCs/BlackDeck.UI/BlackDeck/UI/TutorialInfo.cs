namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialInfo : PoolElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		[Nullable(0)]
		public Action action; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		internal void <Show>b__0() { }

	}

	public const int DEFAULT_FONT_SIZE = 56; //Field offset: 0x0
	[SerializeField]
	private TMP_Text label; //Field offset: 0x50
	[SerializeField]
	private Canvas canvas; //Field offset: 0x58
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x60
	private int _order; //Field offset: 0x68
	private Tween _tween; //Field offset: 0x70
	private IConfigTutorialItem _item; //Field offset: 0x78
	private RectTransform _main; //Field offset: 0x80
	private RectTransform _targetTransform; //Field offset: 0x88
	private Vector3 _scale; //Field offset: 0x90

	public TutorialInfo() { }

	private void SetPosition(Camera mainCamera, RectTransform tutorialRect, RectTransform targetRect, IConfigTutorialItem configItem) { }

	public void Setup(Camera activeCamera, RectTransform tutorialRect, IConfigTutorialStep configStep, TutorialItem uiItem, IConfigTutorialItem configItem, int order) { }

	public void Setup(RectTransform tutorialRect, IConfigTutorialStep configStep, int order) { }

	public void Show(float duration, Action action) { }

	private void StopTween() { }

}


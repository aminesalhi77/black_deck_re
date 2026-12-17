namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialTooltip : PoolElement
{
	[SerializeField]
	private TMP_Text label; //Field offset: 0x50
	[SerializeField]
	private Canvas canvas; //Field offset: 0x58
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x60
	private int _order; //Field offset: 0x68
	private Tween _scaleTween; //Field offset: 0x70
	private Tween _tween; //Field offset: 0x78

	public TutorialTooltip() { }

	public void Setup(RectTransform targetTransform, IConfigTutorialStep step, int order, Vector3 scale) { }

	public void Show(float duration) { }

	private void StartScaleAnim() { }

	private void StopScaleAnim() { }

	private void StopTween() { }

}


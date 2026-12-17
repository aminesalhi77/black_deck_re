namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class HighlightAnimation : BaseElement
{
	[SerializeField]
	private Transform startPosition; //Field offset: 0x30
	[SerializeField]
	private Transform endPosition; //Field offset: 0x38
	[SerializeField]
	private Transform highlight; //Field offset: 0x40
	[SerializeField]
	private CanvasGroup highlightCanvasGroup; //Field offset: 0x48
	[SerializeField]
	private float maxPositionFade; //Field offset: 0x50
	[SerializeField]
	private float startFade; //Field offset: 0x54
	[SerializeField]
	private float maxFade; //Field offset: 0x58
	[SerializeField]
	private float endFade; //Field offset: 0x5C
	[SerializeField]
	private float duration; //Field offset: 0x60
	[SerializeField]
	private float delay; //Field offset: 0x64
	private Tween _moveTween; //Field offset: 0x68
	private Tween _fadeTween; //Field offset: 0x70

	public HighlightAnimation() { }

	private void EndFadeAnimation() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void ResetAnimation() { }

	private void StartAnimation() { }

}


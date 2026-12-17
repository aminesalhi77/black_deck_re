namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialFingerMiniGame : PoolElement
{
	private const float DURATION = 0.7; //Field offset: 0x0
	[SerializeField]
	private RectTransform _rootImage; //Field offset: 0x50
	[SerializeField]
	private CanvasGroup _canvasGroupImage; //Field offset: 0x58
	private Tween _animation; //Field offset: 0x60
	private Tween _animationFade; //Field offset: 0x68
	private Vector3 _startRootImageLocalPosition; //Field offset: 0x70
	private float _startGroupImageAlpha; //Field offset: 0x7C

	public TutorialFingerMiniGame() { }

	private void Hide() { }

	public virtual void OnCreate() { }

	private void PlayAnim() { }

	public virtual void ResetElement() { }

	public void Setup(ITutorialDataMiniGame target) { }

	public void Show() { }

}


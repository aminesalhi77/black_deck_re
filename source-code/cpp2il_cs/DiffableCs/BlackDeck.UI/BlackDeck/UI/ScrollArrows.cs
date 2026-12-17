namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(ScrollRect))]
public class ScrollArrows : BaseElement
{
	[SerializeField]
	private CanvasGroup arrowUpState; //Field offset: 0x30
	[SerializeField]
	private CanvasGroup arrowDownState; //Field offset: 0x38
	private ScrollRect _scroll; //Field offset: 0x40
	private bool _isArrowUp; //Field offset: 0x48
	private bool _isArrowDown; //Field offset: 0x49
	private bool _isTargetPosition; //Field offset: 0x4A
	private Vector2 _targetPosition; //Field offset: 0x4C
	private Tween _arrowUpTween; //Field offset: 0x58
	private Tween _arrowDownTween; //Field offset: 0x60
	private readonly Vector3[] _viewportCorners; //Field offset: 0x68
	private Rect _viewportRect; //Field offset: 0x70

	public ScrollArrows() { }

	[CompilerGenerated]
	private void <SetArrowDownState>b__15_0() { }

	[CompilerGenerated]
	private void <SetArrowUpState>b__14_0() { }

	public void OnArrowTap() { }

	public virtual void OnCreate() { }

	private void OnRectTransformDimensionsChange() { }

	public virtual void ResetElement() { }

	private void SetArrowDownState(bool isArrowDownState) { }

	private void SetArrowUpState(bool isArrowUpState) { }

	public void SetTargetPosition(Vector2 targetPosition) { }

	private void Update() { }

}


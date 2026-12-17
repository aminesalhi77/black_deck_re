namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Segmented Control/Segment")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(Selectable))]
public class Segment : UIBehaviour, IPointerClickHandler, IEventSystemHandler, ISubmitHandler, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
{
	[CompilerGenerated]
	private sealed class <DelayedInit>d__14 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public Segment <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <DelayedInit>d__14(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal int index; //Field offset: 0x20
	internal SegmentedControl segmentedControl; //Field offset: 0x28
	internal Sprite cutSprite; //Field offset: 0x30

	internal Selectable button
	{
		internal get { } //Length: 72
	}

	internal bool leftmost
	{
		internal get { } //Length: 16
	}

	internal bool rightmost
	{
		internal get { } //Length: 56
	}

	public bool selected
	{
		 get { } //Length: 124
		 set { } //Length: 8
	}

	protected Segment() { }

	private void ChangeTextColor(Color targetColor) { }

	[IteratorStateMachine(typeof(<DelayedInit>d__14))]
	private IEnumerator DelayedInit() { }

	private void Deselect() { }

	private void DoSpriteSwap(Sprite newSprite) { }

	internal Selectable get_button() { }

	internal bool get_leftmost() { }

	internal bool get_rightmost() { }

	public bool get_selected() { }

	private void MaintainSelection() { }

	public override void OnDeselect(BaseEventData eventData) { }

	protected virtual void OnEnable() { }

	public override void OnPointerClick(PointerEventData eventData) { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	public override void OnSelect(BaseEventData eventData) { }

	public override void OnSubmit(BaseEventData eventData) { }

	public void set_selected(bool value) { }

	private void SetSelected(bool value) { }

	protected virtual void Start() { }

	private void StartColorTween(Color targetColor, bool instant) { }

	internal void TransitionButton() { }

	internal void TransitionButton(bool instant) { }

	private void TriggerAnimation(string triggername) { }

}


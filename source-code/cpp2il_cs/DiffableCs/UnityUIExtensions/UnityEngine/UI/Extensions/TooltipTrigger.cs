namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Tooltip/Tooltip Trigger")]
[RequireComponent(typeof(RectTransform))]
public class TooltipTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
	[CompilerGenerated]
	private sealed class <HoveredMouseFollowingLoop>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TooltipTrigger <>4__this; //Field offset: 0x20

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
		public <HoveredMouseFollowingLoop>d__10(int <>1__state) { }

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

	internal enum TooltipPositioningType
	{
		mousePosition = 0,
		mousePositionAndFollow = 1,
		transformPosition = 2,
	}

	[Nullable(1)]
	[TextArea]
	public string text; //Field offset: 0x20
	[Tooltip("Defines where the tooltip will be placed and how that placement will occur. Transform position will always be used if this element wasn't selected via mouse")]
	public TooltipPositioningType tooltipPositioningType; //Field offset: 0x28
	private bool isChildOfOverlayCanvas; //Field offset: 0x2C
	private bool hovered; //Field offset: 0x2D
	public Vector3 offset; //Field offset: 0x30

	public bool WorldToScreenIsRequired
	{
		 get { } //Length: 92
	}

	public TooltipTrigger() { }

	public bool get_WorldToScreenIsRequired() { }

	[IteratorStateMachine(typeof(<HoveredMouseFollowingLoop>d__10))]
	[NullableContext(1)]
	private IEnumerator HoveredMouseFollowingLoop() { }

	[NullableContext(1)]
	public override void OnDeselect(BaseEventData eventData) { }

	[NullableContext(1)]
	public override void OnPointerEnter(PointerEventData eventData) { }

	[NullableContext(1)]
	public override void OnPointerExit(PointerEventData eventData) { }

	[NullableContext(1)]
	public override void OnSelect(BaseEventData eventData) { }

	private void Start() { }

	private void StartHover(Vector3 position, bool shouldCanvasUpdate = false) { }

	private void StopHover() { }

}


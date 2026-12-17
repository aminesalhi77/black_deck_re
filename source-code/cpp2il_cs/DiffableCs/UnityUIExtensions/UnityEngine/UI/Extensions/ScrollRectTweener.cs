namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/ScrollRectTweener")]
[RequireComponent(typeof(ScrollRect))]
public class ScrollRectTweener : MonoBehaviour, IDragHandler, IEventSystemHandler
{
	[CompilerGenerated]
	private sealed class <DoMove>d__17 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float duration; //Field offset: 0x20
		public ScrollRectTweener <>4__this; //Field offset: 0x28
		private Vector2 <posOffset>5__2; //Field offset: 0x30
		private float <currentTime>5__3; //Field offset: 0x38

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
		public <DoMove>d__17(int <>1__state) { }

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

	[Nullable(1)]
	private ScrollRect scrollRect; //Field offset: 0x20
	private Vector2 startPos; //Field offset: 0x28
	private Vector2 targetPos; //Field offset: 0x30
	private bool wasHorizontal; //Field offset: 0x38
	private bool wasVertical; //Field offset: 0x39
	public float moveSpeed; //Field offset: 0x3C
	public bool disableDragWhileTweening; //Field offset: 0x40

	public ScrollRectTweener() { }

	private void Awake() { }

	private Vector2 DeNormalize(Vector2 normalizedPos) { }

	[IteratorStateMachine(typeof(<DoMove>d__17))]
	[NullableContext(1)]
	private IEnumerator DoMove(float duration) { }

	public Vector2 EaseVector(float currentTime, Vector2 startValue, Vector2 changeInValue, float duration) { }

	private Vector2 GetCurrentPos() { }

	private float GetScrollDuration(Vector2 normalizedPos) { }

	private void LockScrollability() { }

	[NullableContext(1)]
	public override void OnDrag(PointerEventData eventData) { }

	private void RestoreScrollability() { }

	public void Scroll(Vector2 normalizedPos) { }

	public void Scroll(Vector2 normalizedPos, float duration) { }

	public void ScrollHorizontal(float normalizedX, float duration) { }

	public void ScrollHorizontal(float normalizedX) { }

	public void ScrollVertical(float normalizedY) { }

	public void ScrollVertical(float normalizedY, float duration) { }

	private void StopScroll() { }

}


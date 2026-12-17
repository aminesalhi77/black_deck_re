//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(Button))]
public class UISayKitLongPressListener : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	[CompilerGenerated]
	private sealed class <Timer>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public UISayKitLongPressListener <>4__this; //Field offset: 0x20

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
		public <Timer>d__10(int <>1__state) { }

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

	[Range(0.3, 5)]
	public float holdDuration; //Field offset: 0x20
	public UnityEvent onLongPress; //Field offset: 0x28
	private bool _isPointerDown; //Field offset: 0x30
	private bool _isLongPressed; //Field offset: 0x31
	private DateTime pressTime; //Field offset: 0x38
	private Button button; //Field offset: 0x40
	private WaitForSeconds delay; //Field offset: 0x48

	public UISayKitLongPressListener() { }

	private void Awake() { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	[IteratorStateMachine(typeof(<Timer>d__10))]
	private IEnumerator Timer() { }

}


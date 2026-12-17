namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Selectable Scalar")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(Button))]
public class SelectableScaler : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	[CompilerGenerated]
	private sealed class <ScaleIN>d__11 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public SelectableScaler <>4__this; //Field offset: 0x20
		private float <t>5__2; //Field offset: 0x28
		private float <maxT>5__3; //Field offset: 0x2C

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
		public <ScaleIN>d__11(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <ScaleOUT>d__12 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public SelectableScaler <>4__this; //Field offset: 0x20
		private float <t>5__2; //Field offset: 0x28
		private float <maxT>5__3; //Field offset: 0x2C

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
		public <ScaleOUT>d__12(int <>1__state) { }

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

	public AnimationCurve animCurve; //Field offset: 0x20
	[Tooltip("Animation speed multiplier")]
	public float speed; //Field offset: 0x28
	private Vector3 initScale; //Field offset: 0x2C
	public Transform target; //Field offset: 0x38
	private Selectable selectable; //Field offset: 0x40

	public Selectable Target
	{
		 get { } //Length: 168
	}

	public SelectableScaler() { }

	private void Awake() { }

	public Selectable get_Target() { }

	private void OnEnable() { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	[IteratorStateMachine(typeof(<ScaleIN>d__11))]
	private IEnumerator ScaleIN() { }

	[IteratorStateMachine(typeof(<ScaleOUT>d__12))]
	private IEnumerator ScaleOUT() { }

}


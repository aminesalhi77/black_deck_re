namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UI Tween Scale")]
[Nullable(0)]
[NullableContext(1)]
public class UI_TweenScale : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <Tween>d__11 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public UI_TweenScale <>4__this; //Field offset: 0x20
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
		public <Tween>d__11(int <>1__state) { }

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
	[Tooltip("If true animation will loop, for best effect set animation curve to loop on start and end point")]
	public bool isLoop; //Field offset: 0x2C
	[Tooltip("If true animation will start automatically, otherwise you need to call Play() method to start the animation")]
	public bool playAtAwake; //Field offset: 0x2D
	[Header("Non uniform scale")]
	[Space(10)]
	[Tooltip("If true component will scale by the same amount in X and Y axis, otherwise use animCurve for X scale and animCurveY for Y scale")]
	public bool isUniform; //Field offset: 0x2E
	public AnimationCurve animCurveY; //Field offset: 0x30
	private Vector3 initScale; //Field offset: 0x38
	private Transform myTransform; //Field offset: 0x48
	private Vector3 newScale; //Field offset: 0x50

	public UI_TweenScale() { }

	private void Awake() { }

	public void Play() { }

	public void ResetTween() { }

	[IteratorStateMachine(typeof(<Tween>d__11))]
	private IEnumerator Tween() { }

}


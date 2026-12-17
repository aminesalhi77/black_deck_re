namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class UISayKitToast : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <Fade>d__9 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		public float startAlpha; //Field offset: 0x20
		public float fadeDuration; //Field offset: 0x24
		public float endAlpha; //Field offset: 0x28
		[Nullable(0)]
		public CanvasGroup cGroup; //Field offset: 0x30
		private float <startTime>5__2; //Field offset: 0x38
		private float <alpha>5__3; //Field offset: 0x3C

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
		public <Fade>d__9(int <>1__state) { }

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
	private sealed class <FadeInOut>d__8 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public UISayKitToast <>4__this; //Field offset: 0x20
		public float fadeDuration; //Field offset: 0x28
		public float toastDuration; //Field offset: 0x2C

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
		public <FadeInOut>d__8(int <>1__state) { }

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

	private const int MaxTextLength = 300; //Field offset: 0x0
	[SerializeField]
	private CanvasGroup uiCanvasGroup; //Field offset: 0x20
	[SerializeField]
	private VerticalLayoutGroup uiContentVerticalLayoutGroup; //Field offset: 0x28
	[SerializeField]
	private Image uiImage; //Field offset: 0x30
	[SerializeField]
	private Text uiText; //Field offset: 0x38
	[Range(0.1, 0.8)]
	[SerializeField]
	private float fadeDuration; //Field offset: 0x40

	public UISayKitToast() { }

	private void Awake() { }

	public void Dismiss() { }

	[IteratorStateMachine(typeof(<Fade>d__9))]
	private IEnumerator Fade(CanvasGroup cGroup, float startAlpha, float endAlpha, float fadeDuration) { }

	[IteratorStateMachine(typeof(<FadeInOut>d__8))]
	private IEnumerator FadeInOut(float toastDuration, float fadeDuration) { }

	private void OnDestroy() { }

	public void Show(string text, float duration, Color color, ToastPosition position) { }

}


//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class SayPromoPrefab : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <showBox>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public SayPromoPrefab <>4__this; //Field offset: 0x20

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
		public <showBox>d__4(int <>1__state) { }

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

	public GameObject box; //Field offset: 0x20
	private VideoPlayer videoPlayer; //Field offset: 0x28

	public SayPromoPrefab() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private void <init>b__3_0(VideoPlayer source) { }

	private void Awake() { }

	private void Click() { }

	public void Hide() { }

	private void init() { }

	private void OnVideoPlayerError(VideoPlayer source, string message) { }

	public void Show() { }

	[IteratorStateMachine(typeof(<showBox>d__4))]
	private IEnumerator showBox() { }

}


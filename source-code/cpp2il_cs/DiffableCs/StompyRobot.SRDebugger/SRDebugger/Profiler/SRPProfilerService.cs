namespace SRDebugger.Profiler;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class SRPProfilerService : SRServiceBase<IProfilerService>, IProfilerService
{
	[CompilerGenerated]
	private sealed class <EndOfFrameCoroutine>d__19 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public SRPProfilerService <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private WaitForEndOfFrame <endOfFrame>5__2; //Field offset: 0x28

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
		public <EndOfFrameCoroutine>d__19(int <>1__state) { }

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

	private const int FrameBufferSize = 400; //Field offset: 0x0
	[CompilerGenerated]
	private float <AverageFrameTime>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private float <LastFrameTime>k__BackingField; //Field offset: 0x34
	private readonly CircularBuffer<ProfilerFrame> _frameBuffer; //Field offset: 0x38
	private ProfilerLateUpdateListener _lateUpdateListener; //Field offset: 0x40
	private double _updateDuration; //Field offset: 0x48
	private double _renderStartTime; //Field offset: 0x50
	private double _renderDuration; //Field offset: 0x58
	private readonly Stopwatch _stopwatch; //Field offset: 0x60

	public private override float AverageFrameTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override CircularBuffer<ProfilerFrame> FrameBuffer
	{
		 get { } //Length: 8
	}

	public private override float LastFrameTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public SRPProfilerService() { }

	protected virtual void Awake() { }

	private void EndFrame() { }

	[IteratorStateMachine(typeof(<EndOfFrameCoroutine>d__19))]
	private IEnumerator EndOfFrameCoroutine() { }

	[CompilerGenerated]
	public override float get_AverageFrameTime() { }

	public override CircularBuffer<ProfilerFrame> get_FrameBuffer() { }

	[CompilerGenerated]
	public override float get_LastFrameTime() { }

	private void OnLateUpdate() { }

	protected void PushFrame(double totalTime, double updateTime, double renderTime) { }

	private void RenderPipelineOnBeginFrameRendering(ScriptableRenderContext context, Camera[] cameras) { }

	[CompilerGenerated]
	private void set_AverageFrameTime(float value) { }

	[CompilerGenerated]
	private void set_LastFrameTime(float value) { }

	protected virtual void Update() { }

}


namespace SRDebugger.Profiler;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class ProfilerServiceImpl : SRServiceBase<IProfilerService>, IProfilerService
{
	private const int FrameBufferSize = 400; //Field offset: 0x0
	[CompilerGenerated]
	private float <AverageFrameTime>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private float <LastFrameTime>k__BackingField; //Field offset: 0x34
	private readonly CircularBuffer<ProfilerFrame> _frameBuffer; //Field offset: 0x38
	private ProfilerLateUpdateListener _lateUpdateListener; //Field offset: 0x40
	private readonly Stopwatch _stopwatch; //Field offset: 0x48
	private double _updateDuration; //Field offset: 0x50
	private double _renderStartTime; //Field offset: 0x58
	private double _renderDuration; //Field offset: 0x60
	private int _camerasThisFrame; //Field offset: 0x68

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

	public ProfilerServiceImpl() { }

	protected virtual void Awake() { }

	private void EndFrame() { }

	[CompilerGenerated]
	public override float get_AverageFrameTime() { }

	public override CircularBuffer<ProfilerFrame> get_FrameBuffer() { }

	[CompilerGenerated]
	public override float get_LastFrameTime() { }

	private void OnCameraPostRender(Camera cam) { }

	private void OnCameraPreRender(Camera cam) { }

	private void OnLateUpdate() { }

	protected void PushFrame(double totalTime, double updateTime, double renderTime) { }

	[CompilerGenerated]
	private void set_AverageFrameTime(float value) { }

	[CompilerGenerated]
	private void set_LastFrameTime(float value) { }

	protected virtual void Update() { }

}


namespace SRDebugger.Services;

[NullableContext(1)]
public interface IProfilerService
{

	public float AverageFrameTime
	{
		 get { } //Length: 0
	}

	public CircularBuffer<ProfilerFrame> FrameBuffer
	{
		 get { } //Length: 0
	}

	public float LastFrameTime
	{
		 get { } //Length: 0
	}

	public float get_AverageFrameTime() { }

	public CircularBuffer<ProfilerFrame> get_FrameBuffer() { }

	public float get_LastFrameTime() { }

}


namespace SRDebugger.Services.Implementation;

[Nullable(0)]
[NullableContext(1)]
[Service(typeof(IDebugCameraService))]
public class DebugCameraServiceImpl : IDebugCameraService
{
	private Camera _debugCamera; //Field offset: 0x10

	public override Camera Camera
	{
		 get { } //Length: 8
	}

	public DebugCameraServiceImpl() { }

	public override Camera get_Camera() { }

}


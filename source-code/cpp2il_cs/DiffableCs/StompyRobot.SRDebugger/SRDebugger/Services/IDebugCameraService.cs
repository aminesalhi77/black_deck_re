namespace SRDebugger.Services;

[NullableContext(1)]
public interface IDebugCameraService
{

	public Camera Camera
	{
		 get { } //Length: 0
	}

	public Camera get_Camera() { }

}


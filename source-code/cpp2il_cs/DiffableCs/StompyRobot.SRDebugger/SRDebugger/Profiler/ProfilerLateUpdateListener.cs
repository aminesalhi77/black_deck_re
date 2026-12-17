namespace SRDebugger.Profiler;

public class ProfilerLateUpdateListener : MonoBehaviour
{
	[Nullable(1)]
	public Action OnLateUpdate; //Field offset: 0x20

	public ProfilerLateUpdateListener() { }

	private void LateUpdate() { }

}


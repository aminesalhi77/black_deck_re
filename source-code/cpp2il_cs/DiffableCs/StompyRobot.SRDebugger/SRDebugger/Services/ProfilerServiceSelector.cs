namespace SRDebugger.Services;

public static class ProfilerServiceSelector
{

	[NullableContext(1)]
	[ServiceSelector(typeof(IProfilerService))]
	public static Type GetProfilerServiceType() { }

}


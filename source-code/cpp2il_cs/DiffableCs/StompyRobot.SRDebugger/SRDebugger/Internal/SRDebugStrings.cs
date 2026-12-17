namespace SRDebugger.Internal;

[Nullable(0)]
[NullableContext(1)]
public class SRDebugStrings
{
	public static readonly SRDebugStrings Current; //Field offset: 0x0
	public readonly string Console_MessageTruncated; //Field offset: 0x10
	public readonly string Console_NoStackTrace; //Field offset: 0x18
	public readonly string PinEntryPrompt; //Field offset: 0x20
	public readonly string Profiler_DisableProfilerInfo; //Field offset: 0x28
	public readonly string Profiler_EnableProfilerInfo; //Field offset: 0x30
	public readonly string Profiler_NoProInfo; //Field offset: 0x38
	public readonly string Profiler_NotSupported; //Field offset: 0x40
	public readonly string ProfilerCameraListenerHelp; //Field offset: 0x48

	private static SRDebugStrings() { }

	public SRDebugStrings() { }

}


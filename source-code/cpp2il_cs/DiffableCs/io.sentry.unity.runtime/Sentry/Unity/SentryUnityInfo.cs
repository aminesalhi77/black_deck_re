namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
public class SentryUnityInfo : ISentryUnityInfo
{
	private Il2CppMethods _il2CppMethods; //Field offset: 0x10

	public override bool IL2CPP
	{
		 get { } //Length: 8
	}

	public override Il2CppMethods Il2CppMethods
	{
		 get { } //Length: 8
	}

	public SentryUnityInfo() { }

	[CompilerGenerated]
	internal static void <SanitizeDebugId>g__SwapHexByte|5_0(IntPtr buffer, int offset1, int offset2) { }

	public override bool get_IL2CPP() { }

	public override Il2CppMethods get_Il2CppMethods() { }

	public override string GetDebugImageType(RuntimePlatform platform) { }

	private static void il2cpp_free(IntPtr ptr) { }

	private static IntPtr il2cpp_gchandle_get_target(int gchandle) { }

	private static void il2cpp_native_stack_trace(IntPtr exc, out IntPtr addresses, out int numFrames, out IntPtr imageUUID, out IntPtr imageName) { }

	private static IntPtr Il2CppGcHandleGetTargetShim(IntPtr gchandle) { }

	[NullableContext(2)]
	private static void Il2CppNativeStackTraceShim(IntPtr exc, out IntPtr addresses, out int numFrames, out string imageUUID, out string imageName) { }

	public override bool IsKnownPlatform() { }

	public override bool IsLinux() { }

	public override bool IsNativeSupportEnabled(SentryUnityOptions options, RuntimePlatform platform) { }

	public override bool IsSupportedBySentryNative(RuntimePlatform platform) { }

	[NullableContext(2)]
	private static string SanitizeDebugId(IntPtr debugIdPtr) { }

}


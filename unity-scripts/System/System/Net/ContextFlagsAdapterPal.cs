namespace System.Net;

internal static class ContextFlagsAdapterPal
{
	private readonly struct ContextFlagMapping(Interop.NetSecurityNative.GssFlags gssFlag, ContextFlagsPal contextFlag)
	{
		public readonly Interop.NetSecurityNative.GssFlags GssFlags = (Interop.NetSecurityNative.GssFlags)0u;

		public readonly ContextFlagsPal ContextFlag = ContextFlagsPal.None;
	}

	private static readonly ContextFlagMapping[] s_contextFlagMapping;

	internal static ContextFlagsPal GetContextFlagsPalFromInterop(Interop.NetSecurityNative.GssFlags gssFlags, bool isServer)
	{
		return ContextFlagsPal.None;
	}

	internal static Interop.NetSecurityNative.GssFlags GetInteropFromContextFlagsPal(ContextFlagsPal flags, bool isServer)
	{
		return (Interop.NetSecurityNative.GssFlags)0u;
	}
}

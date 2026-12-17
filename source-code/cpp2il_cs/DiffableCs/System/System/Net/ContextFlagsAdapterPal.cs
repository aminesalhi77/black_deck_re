namespace System.Net;

internal static class ContextFlagsAdapterPal
{
	[IsReadOnly]
	private struct ContextFlagMapping
	{
		public readonly GssFlags GssFlags; //Field offset: 0x0
		public readonly ContextFlagsPal ContextFlag; //Field offset: 0x4

		public ContextFlagMapping(GssFlags gssFlag, ContextFlagsPal contextFlag) { }

	}

	private static readonly ContextFlagMapping[] s_contextFlagMapping; //Field offset: 0x0

	private static ContextFlagsAdapterPal() { }

	internal static ContextFlagsPal GetContextFlagsPalFromInterop(GssFlags gssFlags, bool isServer) { }

	internal static GssFlags GetInteropFromContextFlagsPal(ContextFlagsPal flags, bool isServer) { }

}


namespace Grpc.Net.Client.Internal;

internal static class Native
{
	public enum NTSTATUS
	{
		STATUS_SUCCESS = 0,
	}

	public struct OSVERSIONINFOEX
	{
		public int OSVersionInfoSize; //Field offset: 0x0
		public int MajorVersion; //Field offset: 0x4
		public int MinorVersion; //Field offset: 0x8
		public int BuildNumber; //Field offset: 0xC
		public int PlatformId; //Field offset: 0x10
		[Nullable(1)]
		public string CSDVersion; //Field offset: 0x18
		public ushort ServicePackMajor; //Field offset: 0x20
		public ushort ServicePackMinor; //Field offset: 0x22
		public short SuiteMask; //Field offset: 0x24
		public byte ProductType; //Field offset: 0x26
		public byte Reserved; //Field offset: 0x27

	}


	[NullableContext(1)]
	internal static void DetectWindowsVersion(out Version version, out bool isWindowsServer) { }

	[NullableContext(1)]
	private static int GetCurrentApplicationUserModelId(ref uint applicationUserModelIdLength, Byte[] applicationUserModelId) { }

	[NullableContext(1)]
	internal static bool IsUwp(string frameworkDescription, Version version) { }

	internal static NTSTATUS RtlGetVersion(ref OSVERSIONINFOEX versionInfo) { }

}


namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public static class NetworkResultABGroupUtils
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<NetworkResultABGroup> <>9__0_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<NetworkResultABGroup> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <GetABGroup>b__0_0(NetworkResultABGroup group0, NetworkResultABGroup group1) { }

		internal int <GetOriginalDeviceId>b__1_0(NetworkResultABGroup group0, NetworkResultABGroup group1) { }

	}


	public static int GetABGroup(NetworkResultABGroup[] abGroups, Version version) { }

	public static string GetOriginalDeviceId(NetworkResultABGroup[] abGroups, string deviceId) { }

}


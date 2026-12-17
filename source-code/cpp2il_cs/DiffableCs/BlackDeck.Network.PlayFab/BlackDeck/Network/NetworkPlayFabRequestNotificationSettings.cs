namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkPlayFabRequestNotificationSettings : NetworkPlayFabRequest<NetworkResultEmpty>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkError> taskSourceError; //Field offset: 0x18

		public <>c__DisplayClass9_0() { }

		internal void <SendInternal>b__0(UpdateUserDataResult _) { }

		internal void <SendInternal>b__1(PlayFabError error) { }

	}

	[CompilerGenerated]
	private bool <IsNotificationEnable>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private int <TimezoneMinutes>k__BackingField; //Field offset: 0x3C

	public virtual string AnalyticsName
	{
		 get { } //Length: 64
	}

	public private bool IsNotificationEnable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private int TimezoneMinutes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public NetworkPlayFabRequestNotificationSettings(bool isNotificationEnable, int timezoneMinutes, int attempts, NetworkPlayFabContext context) { }

	public virtual string get_AnalyticsName() { }

	[CompilerGenerated]
	public bool get_IsNotificationEnable() { }

	[CompilerGenerated]
	public int get_TimezoneMinutes() { }

	protected virtual void SendInternal(UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError) { }

	[CompilerGenerated]
	private void set_IsNotificationEnable(bool value) { }

	[CompilerGenerated]
	private void set_TimezoneMinutes(int value) { }

}


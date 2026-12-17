namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkPlayFabRequestNotificationSettingsUpdate : NetworkPlayFabRequest<NetworkResultEmpty>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkError> taskSourceError; //Field offset: 0x18

		public <>c__DisplayClass9_0() { }

		internal void <SendInternal>b__0(UpdateUserDataResult result) { }

		internal void <SendInternal>b__1(PlayFabError error) { }

	}

	[CompilerGenerated]
	private int <TimeZoneShiftMinutes>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <DisableNotifications>k__BackingField; //Field offset: 0x3C

	public virtual string AnalyticsName
	{
		 get { } //Length: 64
	}

	private bool DisableNotifications
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	private int TimeZoneShiftMinutes
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public NetworkPlayFabRequestNotificationSettingsUpdate(bool disableNotifications, int timeZoneShiftMinutes, NetworkPlayFabContext context) { }

	public virtual string get_AnalyticsName() { }

	[CompilerGenerated]
	private bool get_DisableNotifications() { }

	[CompilerGenerated]
	private int get_TimeZoneShiftMinutes() { }

	protected virtual void SendInternal(UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError) { }

	[CompilerGenerated]
	private void set_DisableNotifications(bool value) { }

	[CompilerGenerated]
	private void set_TimeZoneShiftMinutes(int value) { }

}


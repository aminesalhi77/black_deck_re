namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureRemoteNotifications : FeatureBase, IFeatureRemoteNotifications, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<NetworkEventType> <>9__12_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<NetworkEventType> <>9__13_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<NetworkEventType> <>9__14_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal NetworkEventType <TellServerAboutNotificationSettings>b__13_0() { }

		internal NetworkEventType <TrySetNotificationsLanguage>b__14_0() { }

		internal NetworkEventType <TrySubscribeToNotifications>b__12_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public FeatureRemoteNotifications <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18

		public <>c__DisplayClass12_0() { }

		[NullableContext(0)]
		internal void <TrySubscribeToNotifications>b__1(NetworkRequestBase2<NetworkResultEmpty> request) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public bool disableNotifications; //Field offset: 0x10
		[Nullable(0)]
		public FeatureRemoteNotifications <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20

		public <>c__DisplayClass13_0() { }

		[NullableContext(0)]
		internal void <TellServerAboutNotificationSettings>b__1(NetworkRequestBase2<NetworkResultEmpty> request) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		[Nullable(0)]
		public string current; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18

		public <>c__DisplayClass14_0() { }

		[NullableContext(0)]
		internal void <TrySetNotificationsLanguage>b__1(NetworkRequestBase2<NetworkResultEmpty> request) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public FeatureRemoteNotifications <>4__this; //Field offset: 0x10
		public bool value; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal void <set_IsDisable>b__0(DataRequestNotificationsSetIsDisable _) { }

	}

	private static readonly ILogger Logger; //Field offset: 0x0

	public override bool IsDisable
	{
		 get { } //Length: 292
		 set { } //Length: 812
	}

	private string PushToken
	{
		private get { } //Length: 8
	}

	public int TimeZoneShiftMinutes
	{
		 get { } //Length: 172
	}

	private static FeatureRemoteNotifications() { }

	public FeatureRemoteNotifications() { }

	public override bool get_IsDisable() { }

	private string get_PushToken() { }

	public int get_TimeZoneShiftMinutes() { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	private void OnTokenReceived(string token) { }

	public override void set_IsDisable(bool value) { }

	public void TellServerAboutNotificationSettings(bool disableNotifications) { }

	private void TrySetNotificationsLanguage() { }

	private void TrySubscribeToNotifications() { }

	public override void UpdateRemoteProperties() { }

}


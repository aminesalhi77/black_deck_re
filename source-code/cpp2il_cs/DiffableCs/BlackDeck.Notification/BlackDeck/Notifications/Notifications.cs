namespace BlackDeck.Notifications;

[Nullable(0)]
[NullableContext(1)]
public class Notifications : INotification, IModule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Boolean> <>9__22_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__30_2; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDataModelShopPack, Boolean> <>9__30_3; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__30_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IDataOfferActive, Boolean> <>9__30_1; //Field offset: 0x28
		[Nullable(0)]
		public static Func<NetworkGuildWarAction, Boolean> <>9__31_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <IsAvailableNotification>b__30_0(IDataModelMission m) { }

		[NullableContext(0)]
		internal bool <IsAvailableNotification>b__30_1(IDataOfferActive o) { }

		[NullableContext(0)]
		internal bool <IsAvailableNotification>b__30_2(IDataModelMission m) { }

		[NullableContext(0)]
		internal bool <IsAvailableNotification>b__30_3(IDataModelShopPack pack) { }

		[NullableContext(0)]
		internal bool <IsAvailableTimerNotification>b__31_0(NetworkGuildWarAction a) { }

		internal bool <WaitDownloadConfigs>b__22_0() { }

	}

	[CompilerGenerated]
	private struct <WaitDownloadConfigs>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public Notifications <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly NotificationService _notificationService; //Field offset: 0x10
	private IFeatureApplication _featureApplication; //Field offset: 0x18
	private IFeatureTutorial _featureTutorial; //Field offset: 0x20
	private IFeatureTimer _featureTimer; //Field offset: 0x28
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x30
	private IFeatureArena _featureArena; //Field offset: 0x38
	private IFeatureGemMine _featureGemMine; //Field offset: 0x40
	private IFeatureGuilds _featureGuilds; //Field offset: 0x48
	private IFeatureSparringPit _featureSparringPit; //Field offset: 0x50
	private IFeaturePlayer _featurePlayer; //Field offset: 0x58
	private IFeatureSubscribe _featureSubscribe; //Field offset: 0x60
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x68
	private IFeatureRemoteNotifications _featureRemoteNotifications; //Field offset: 0x70
	private IFeatureResources _featureResources; //Field offset: 0x78
	private IFeatureRank _featureRank; //Field offset: 0x80
	private IConfigNotifications _configNotifications; //Field offset: 0x88
	[CompilerGenerated]
	private bool <IsReady>k__BackingField; //Field offset: 0x90

	public private bool IsReady
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public override int Order
	{
		 get { } //Length: 8
	}

	public Notifications() { }

	public override void DisableNotifications() { }

	public override void EnableNotifications() { }

	[CompilerGenerated]
	public bool get_IsReady() { }

	public override int get_Order() { }

	private static DateTime GetLocalDeviceTime(DateTime gameTime) { }

	private bool IsAvailableNotification(IConfigNotification configNotification, ref DateTime time, ref DateTime targetTime, out string notificationSuffix) { }

	private bool IsAvailableTimerNotification(IConfigNotification configNotification, ref DateTime time, out DateTime targetTime) { }

	private bool IsNight(ref DateTime time) { }

	public void OnApplicationPause() { }

	public void OnApplicationResume() { }

	private void RegistrationChannel(string localizeKey) { }

	private void RegistrationNotification(IReadOnlyList<IConfigNotification> notifications, ref DateTime time, ref DateTime targetTime) { }

	private void RegistrationNotification(ref DateTime targetTime, string localizeKey, NotificationType type, string notificationSuffix = "") { }

	private void RegistrationNotifications() { }

	private void RegistrationTimerNotification(IConfigNotification configNotification) { }

	[CompilerGenerated]
	private void set_IsReady(bool value) { }

	private void Setup() { }

	[AsyncStateMachine(typeof(<WaitDownloadConfigs>d__22))]
	private UniTaskVoid WaitDownloadConfigs(CancellationToken token) { }

}


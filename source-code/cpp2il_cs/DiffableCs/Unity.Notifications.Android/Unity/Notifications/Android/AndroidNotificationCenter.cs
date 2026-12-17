namespace Unity.Notifications.Android;

[Nullable(0)]
[NullableContext(1)]
public class AndroidNotificationCenter
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__55_0(AndroidNotificationIntentData <p0>) { }

	}

	[NullableContext(0)]
	internal sealed class NotificationReceivedCallback : MulticastDelegate
	{

		public NotificationReceivedCallback(object object, IntPtr method) { }

		[NullableContext(1)]
		public override void Invoke(AndroidNotificationIntentData data) { }

	}

	private static int API_NOTIFICATIONS_CAN_BE_BLOCKED; //Field offset: 0x0
	private static int API_POST_NOTIFICATIONS_PERMISSION_REQUIRED; //Field offset: 0x4
	internal static string PERMISSION_POST_NOTIFICATIONS; //Field offset: 0x8
	public static string SETTING_POST_NOTIFICATIONS_PERMISSION; //Field offset: 0x10
	[CompilerGenerated]
	private static NotificationReceivedCallback OnNotificationReceived; //Field offset: 0x18
	private static AndroidJavaObject s_CurrentActivity; //Field offset: 0x20
	private static JniApi s_Jni; //Field offset: 0x28
	private static int s_DeviceApiLevel; //Field offset: 0x1F8
	private static int s_TargetApiLevel; //Field offset: 0x1FC
	private static bool s_Initialized; //Field offset: 0x200

	public static event NotificationReceivedCallback OnNotificationReceived
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	private static AndroidNotificationCenter() { }

	[CompilerGenerated]
	public static void add_OnNotificationReceived(NotificationReceivedCallback value) { }

	public static void CancelAllDisplayedNotifications() { }

	public static void CancelAllScheduledNotifications() { }

	public static AndroidJavaObject CreateNotificationBuilder(AndroidNotification notification, string channelId) { }

	private static void CreateNotificationBuilder(AndroidNotification notification, string channelId, out AndroidJavaObject notificationBuilder, out AndroidJavaObject extras) { }

	public static AndroidNotificationIntentData GetLastNotificationIntent() { }

	internal static AndroidNotificationIntentData GetNotificationData(AndroidJavaObject notificationObj) { }

	public static bool Initialize() { }

	internal static void ReceivedNotificationCallback(AndroidJavaObject notification) { }

	public static void RegisterNotificationChannel(AndroidNotificationChannel channel) { }

	[CompilerGenerated]
	public static void remove_OnNotificationReceived(NotificationReceivedCallback value) { }

	private static int ScheduleNotification(AndroidJavaObject notificationBuilder, bool customized) { }

	public static int SendNotification(AndroidNotification notification, string channelId) { }

}


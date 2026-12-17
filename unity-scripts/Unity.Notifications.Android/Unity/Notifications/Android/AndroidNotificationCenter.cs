using System.Runtime.CompilerServices;
using UnityEngine;

namespace Unity.Notifications.Android;

public class AndroidNotificationCenter
{
	public delegate void NotificationReceivedCallback(AndroidNotificationIntentData data);

	private static int API_NOTIFICATIONS_CAN_BE_BLOCKED;

	private static int API_POST_NOTIFICATIONS_PERMISSION_REQUIRED;

	internal static string PERMISSION_POST_NOTIFICATIONS;

	public static string SETTING_POST_NOTIFICATIONS_PERMISSION;

	[CompilerGenerated]
	private static NotificationReceivedCallback m_OnNotificationReceived;

	private static AndroidJavaObject s_CurrentActivity;

	private static JniApi s_Jni;

	private static int s_DeviceApiLevel;

	private static int s_TargetApiLevel;

	private static bool s_Initialized;

	public static event NotificationReceivedCallback OnNotificationReceived
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static bool Initialize()
	{
		return false;
	}

	public static void RegisterNotificationChannel(AndroidNotificationChannel channel)
	{
	}

	public static int SendNotification(AndroidNotification notification, string channelId)
	{
		return 0;
	}

	private static int ScheduleNotification(AndroidJavaObject notificationBuilder, bool customized)
	{
		return 0;
	}

	public static void CancelAllScheduledNotifications()
	{
	}

	public static void CancelAllDisplayedNotifications()
	{
	}

	public static AndroidNotificationIntentData GetLastNotificationIntent()
	{
		return null;
	}

	public static AndroidJavaObject CreateNotificationBuilder(AndroidNotification notification, string channelId)
	{
		return null;
	}

	private static void CreateNotificationBuilder(AndroidNotification notification, string channelId, out AndroidJavaObject notificationBuilder, out AndroidJavaObject extras)
	{
		notificationBuilder = null;
		extras = null;
	}

	internal static AndroidNotificationIntentData GetNotificationData(AndroidJavaObject notificationObj)
	{
		return null;
	}

	internal static void ReceivedNotificationCallback(AndroidJavaObject notification)
	{
	}
}

using System;
using UnityEngine;

namespace Unity.Notifications.Android;

internal struct NotificationManagerJni(AndroidJavaClass clazz, AndroidJavaObject obj)
{
	private AndroidJavaClass klass = null;

	private AndroidJavaObject self = null;

	public AndroidJavaObject KEY_FIRE_TIME = null;

	public AndroidJavaObject KEY_ID = null;

	public AndroidJavaObject KEY_INTENT_DATA = null;

	public AndroidJavaObject KEY_LARGE_ICON = null;

	public AndroidJavaObject KEY_REPEAT_INTERVAL = null;

	public AndroidJavaObject KEY_NOTIFICATION = null;

	public AndroidJavaObject KEY_SMALL_ICON = null;

	public AndroidJavaObject KEY_SHOW_IN_FOREGROUND = null;

	public AndroidJavaObject KEY_BIG_PICTURE = null;

	public string KEY_BIG_LARGE_ICON = null;

	public string KEY_BIG_CONTENT_TITLE = null;

	public string KEY_BIG_SUMMARY_TEXT = null;

	public string KEY_BIG_CONTENT_DESCRIPTION = null;

	public string KEY_BIG_SHOW_WHEN_COLLAPSED = null;

	private IntPtr getNotificationFromIntent = (IntPtr)0;

	private IntPtr setNotificationIcon = (IntPtr)0;

	private IntPtr setNotificationColor = (IntPtr)0;

	private IntPtr getNotificationColor = (IntPtr)0;

	private IntPtr setNotificationUsesChronometer = (IntPtr)0;

	private IntPtr setNotificationGroupAlertBehavior = (IntPtr)0;

	private IntPtr getNotificationGroupAlertBehavior = (IntPtr)0;

	private IntPtr getNotificationChannelId = (IntPtr)0;

	private IntPtr scheduleNotification = (IntPtr)0;

	private IntPtr createNotificationBuilder = (IntPtr)0;

	private void CollectMethods(AndroidJavaClass clazz)
	{
	}

	public AndroidJavaObject GetNotificationFromIntent(AndroidJavaObject intent)
	{
		return null;
	}

	public void SetNotificationIcon(AndroidJavaObject builder, AndroidJavaObject keyName, string icon)
	{
	}

	public void SetNotificationColor(AndroidJavaObject builder, int color)
	{
	}

	public Color? GetNotificationColor(AndroidJavaObject notification)
	{
		return null;
	}

	public void SetNotificationUsesChronometer(AndroidJavaObject builder, bool usesStopwatch)
	{
	}

	public void SetNotificationGroupAlertBehavior(AndroidJavaObject builder, int groupAlertBehaviour)
	{
	}

	public int GetNotificationGroupAlertBehavior(AndroidJavaObject notification)
	{
		return 0;
	}

	public string GetNotificationChannelId(AndroidJavaObject notification)
	{
		return null;
	}

	public void RegisterNotificationChannel(AndroidNotificationChannel channel)
	{
	}

	public int ScheduleNotification(AndroidJavaObject notificationBuilder, bool customized)
	{
		return 0;
	}

	public void CancelAllPendingNotificationIntents()
	{
	}

	public void CancelAllNotifications()
	{
	}

	public AndroidJavaObject CreateNotificationBuilder(string channelId)
	{
		return null;
	}

	public void SetupBigPictureStyle(AndroidJavaObject builder, BigPictureStyle bigPicture)
	{
	}
}

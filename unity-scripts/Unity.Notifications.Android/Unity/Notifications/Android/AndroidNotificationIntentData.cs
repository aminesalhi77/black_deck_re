using UnityEngine;

namespace Unity.Notifications.Android;

public class AndroidNotificationIntentData
{
	private readonly int Id;

	private readonly string Channel;

	public AndroidNotification Notification { get; }

	internal AndroidJavaObject NativeNotification { set; }

	public AndroidNotificationIntentData(int id, string channelId, AndroidNotification notification)
	{
	}
}

using System;
using UnityEngine;

namespace Unity.Notifications.Android;

internal struct JniApi(AndroidJavaClass notificationManagerClass, AndroidJavaObject notificationManager)
{
	public NotificationManagerJni NotificationManager = default;

	public NotificationJni Notification = default;

	public NotificationBuilderJni NotificationBuilder = default;

	public BundleJni Bundle = default;

	public static IntPtr FindField(AndroidJavaClass clazz, string name, string signature, bool isStatic)
	{
		return (IntPtr)0;
	}

	public static IntPtr FindMethod(AndroidJavaClass clazz, string name, string signature, bool isStatic)
	{
		return (IntPtr)0;
	}
}

using System;
using UnityEngine;

namespace Unity.Notifications.Android;

internal struct NotificationBuilderJni
{
	private IntPtr getExtras;

	private IntPtr setContentTitle;

	private IntPtr setContentText;

	private IntPtr setAutoCancel;

	private IntPtr setNumber;

	private IntPtr setStyle;

	private IntPtr setWhen;

	private IntPtr setGroup;

	private IntPtr setGroupSummary;

	private IntPtr setSortKey;

	private IntPtr setShowWhen;

	public void CollectJni()
	{
	}

	public AndroidJavaObject GetExtras(AndroidJavaObject builder)
	{
		return null;
	}

	public void SetContentTitle(AndroidJavaObject builder, string title)
	{
	}

	public void SetContentText(AndroidJavaObject builder, string text)
	{
	}

	public void SetAutoCancel(AndroidJavaObject builder, bool shouldAutoCancel)
	{
	}

	public void SetNumber(AndroidJavaObject builder, int number)
	{
	}

	public void SetStyle(AndroidJavaObject builder, AndroidJavaObject style)
	{
	}

	public void SetWhen(AndroidJavaObject builder, long timestamp)
	{
	}

	public void SetGroup(AndroidJavaObject builder, string group)
	{
	}

	public void SetGroupSummary(AndroidJavaObject builder, bool groupSummary)
	{
	}

	public void SetSortKey(AndroidJavaObject builder, string sortKey)
	{
	}

	public void SetShowWhen(AndroidJavaObject builder, bool showTimestamp)
	{
	}
}

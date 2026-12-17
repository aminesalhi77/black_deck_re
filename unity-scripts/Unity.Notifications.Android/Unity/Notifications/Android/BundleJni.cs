using System;
using UnityEngine;

namespace Unity.Notifications.Android;

internal struct BundleJni
{
	private IntPtr containsKey;

	private IntPtr getBoolean;

	private IntPtr getInt;

	private IntPtr getLong;

	private IntPtr getString;

	private IntPtr putBoolean;

	private IntPtr putInt;

	private IntPtr putLong;

	private IntPtr putString;

	public void CollectJni()
	{
	}

	public bool ContainsKey(AndroidJavaObject bundle, AndroidJavaObject key)
	{
		return false;
	}

	public bool GetBoolean(AndroidJavaObject bundle, AndroidJavaObject key, bool defaultValue)
	{
		return false;
	}

	public bool GetBoolean(AndroidJavaObject bundle, string key, bool defaultValue)
	{
		return false;
	}

	public int GetInt(AndroidJavaObject bundle, AndroidJavaObject key, int defaultValue)
	{
		return 0;
	}

	public long GetLong(AndroidJavaObject bundle, AndroidJavaObject key, long defaultValue)
	{
		return 0L;
	}

	public string GetString(AndroidJavaObject bundle, AndroidJavaObject key)
	{
		return null;
	}

	public string GetString(AndroidJavaObject bundle, string key)
	{
		return null;
	}

	public void PutBoolean(AndroidJavaObject bundle, AndroidJavaObject key, bool value)
	{
	}

	public void PutLong(AndroidJavaObject bundle, AndroidJavaObject key, long value)
	{
	}

	public void PutString(AndroidJavaObject bundle, AndroidJavaObject key, string value)
	{
	}
}

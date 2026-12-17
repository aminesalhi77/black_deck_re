using System.Collections.Generic;
using UnityEngine;

namespace Google.Play.Core.Internal;

public static class PlayCoreHelper
{
	public static List<TAndroidJava> ConvertJavaList<TAndroidJava>(AndroidJavaObject javaList) where TAndroidJava : notnull
	{
		return null;
	}

	public static Dictionary<TAndroidJavaKey, TAndroidJavaValue> ConvertJavaMap<TAndroidJavaKey, TAndroidJavaValue>(AndroidJavaObject javaMap) where TAndroidJavaKey : notnull where TAndroidJavaValue : notnull
	{
		return null;
	}

	public static string ConvertJavaString(AndroidJavaObject javaString)
	{
		return null;
	}

	public static bool IsNull(AndroidJavaObject javaObject)
	{
		return false;
	}
}

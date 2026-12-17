using UnityEngine;

namespace Sentry.Unity.Android;

internal static class AndroidJavaObjectExtension
{
	public static void SetIfNotNull<T>(this AndroidJavaObject javaObject, string property, T? value, string? valueClass = null)
	{
	}

	public static void SetIfNotNull(this AndroidJavaObject javaObject, string property, int? value)
	{
	}

	public static void SetIfNotNull(this AndroidJavaObject javaObject, string property, bool? value)
	{
	}
}

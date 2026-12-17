namespace PlayFab.Internal;

[Nullable(0)]
[NullableContext(1)]
[Obsolete("This logging utility has been deprecated. Use UnityEngine.Debug.Log")]
public static class Log
{

	[Obsolete("Debug is deprecated.")]
	public static void Debug(string text, Object[] args) { }

	[Obsolete("Error is deprecated.")]
	public static void Error(string text, Object[] args) { }

	[Obsolete("Info is deprecated.")]
	public static void Info(string text, Object[] args) { }

	[Obsolete("Warning is deprecated.")]
	public static void Warning(string text, Object[] args) { }

}


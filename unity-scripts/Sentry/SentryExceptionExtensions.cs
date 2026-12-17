using System;
using System.ComponentModel;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class SentryExceptionExtensions
{
	public static void SetSentryMechanism(this Exception ex, string type, string? description = null, bool? handled = null)
	{
	}
}

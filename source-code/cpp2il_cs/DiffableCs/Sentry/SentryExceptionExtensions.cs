//Type is in global namespace

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class SentryExceptionExtensions
{

	[Extension]
	public static void SetSentryMechanism(Exception ex, string type, string description = null, Nullable<Boolean> handled = null) { }

}


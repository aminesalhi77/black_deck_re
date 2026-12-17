namespace Sentry.Unity.Integrations;

[Nullable(0)]
[NullableContext(1)]
public class ApplicationNotRespondingException : Exception
{

	internal ApplicationNotRespondingException() { }

	internal ApplicationNotRespondingException(string message) { }

	internal ApplicationNotRespondingException(string message, Exception innerException) { }

}


namespace Sentry.Extensibility;

[NullableContext(1)]
public interface IExceptionFilter
{

	public bool Filter(Exception ex) { }

}


namespace Sentry;

[NullableContext(1)]
public interface IScopeObserver
{

	public void AddBreadcrumb(Breadcrumb breadcrumb) { }

	public void SetExtra(string key, object value) { }

	public void SetTag(string key, string value) { }

	[NullableContext(2)]
	public void SetUser(SentryUser user) { }

}


namespace Sentry;

public interface IScopeObserver
{
	void AddBreadcrumb(Breadcrumb breadcrumb);

	void SetExtra(string key, object? value);

	void SetTag(string key, string value);

	void SetUser(SentryUser? user);
}

using UnityEngine;

namespace Sentry.Unity.Android;

internal class AndroidJavaScopeObserver : ScopeObserver
{
	private readonly IJniExecutor _jniExecutor;

	public AndroidJavaScopeObserver(SentryOptions options, IJniExecutor jniExecutor)
		: base(null, null)
	{
	}

	private AndroidJavaObject GetSentryJava()
	{
		return null;
	}

	public override void AddBreadcrumbImpl(Breadcrumb breadcrumb)
	{
	}

	public override void SetExtraImpl(string key, string? value)
	{
	}

	public override void SetTagImpl(string key, string value)
	{
	}

	public override void UnsetTagImpl(string key)
	{
	}

	public override void SetUserImpl(SentryUser user)
	{
	}

	public override void UnsetUserImpl()
	{
	}
}

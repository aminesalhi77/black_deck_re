using UnityEngine;

namespace Sentry.Unity;

public abstract class SentryRuntimeOptionsConfiguration : ScriptableObject
{
	public abstract void Configure(SentryUnityOptions options);
}

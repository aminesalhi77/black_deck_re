using UnityEngine;

namespace Sentry.Unity;

public abstract class SentryBuildTimeOptionsConfiguration : ScriptableObject
{
	public abstract void Configure(SentryUnityOptions options, SentryCliOptions cliOptions);
}

using System;
using UnityEngine;

namespace Sentry.Unity.Integrations;

internal interface IApplication
{
	string ActiveSceneName { get; }

	bool IsEditor { get; }

	string ProductName { get; }

	string Version { get; }

	string BuildGUID { get; }

	string UnityVersion { get; }

	string PersistentDataPath { get; }

	RuntimePlatform Platform { get; }

	event Application.LogCallback LogMessageReceived;

	event Action Quitting;
}

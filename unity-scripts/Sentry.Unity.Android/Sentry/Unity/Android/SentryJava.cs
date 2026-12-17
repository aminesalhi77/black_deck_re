using System;
using Sentry.Extensibility;
using UnityEngine;

namespace Sentry.Unity.Android;

internal class SentryJava : ISentryJava
{
	internal class AndroidOptionsConfiguration : AndroidJavaProxy
	{
		private readonly Action<AndroidJavaObject> _callback;

		private readonly IDiagnosticLogger? _logger;

		public AndroidOptionsConfiguration(Action<AndroidJavaObject> callback, IDiagnosticLogger? logger)
			: base((string)null)
		{
		}

		public override AndroidJavaObject Invoke(string methodName, AndroidJavaObject[] args)
		{
			return null;
		}
	}

	internal class ScopeCallback : AndroidJavaProxy
	{
		private readonly Action<AndroidJavaObject> _callback;

		public ScopeCallback(Action<AndroidJavaObject> callback)
			: base((string)null)
		{
		}

		public override AndroidJavaObject Invoke(string methodName, AndroidJavaObject[] args)
		{
			return null;
		}
	}

	private static AndroidJavaObject GetSentryJava()
	{
		return null;
	}

	public bool IsEnabled(IJniExecutor jniExecutor, TimeSpan timeout)
	{
		return false;
	}

	public void Init(IJniExecutor jniExecutor, SentryUnityOptions options, TimeSpan timeout)
	{
	}

	public string GetInstallationId(IJniExecutor jniExecutor)
	{
		return null;
	}

	public bool? CrashedLastRun(IJniExecutor jniExecutor)
	{
		return null;
	}

	public void Close(IJniExecutor jniExecutor)
	{
	}

	public void WriteScope(IJniExecutor jniExecutor, int? GpuId, string? GpuName, string? GpuVendorName, int? GpuMemorySize, string? GpuNpotSupport, string? GpuVersion, string? GpuApiType, int? GpuMaxTextureSize, bool? GpuSupportsDrawCallInstancing, bool? GpuSupportsRayTracing, bool? GpuSupportsComputeShaders, bool? GpuSupportsGeometryShaders, string? GpuVendorId, bool? GpuMultiThreadedRendering, string? GpuGraphicsShaderLevel)
	{
	}

	public bool IsSentryJavaPresent()
	{
		return false;
	}

	internal static string GetLevelString(SentryLevel level)
	{
		return null;
	}
}

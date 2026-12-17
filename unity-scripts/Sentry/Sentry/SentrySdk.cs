using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Sentry;

public static class SentrySdk
{
	private class DisposeHandle : IDisposable
	{
		private IHub _localHub;

		public DisposeHandle(IHub hub)
		{
		}

		public void Dispose()
		{
		}
	}

	internal static IHub CurrentHub;

	internal static SentryOptions? CurrentOptions => null;

	public static bool IsEnabled
	{
		[DebuggerStepThrough]
		get
		{
			return false;
		}
	}

	internal static IHub InitHub(SentryOptions options)
	{
		return null;
	}

	private static void LogWarningIfProfilingMisconfigured(SentryOptions options, string info)
	{
	}

	public static IDisposable Init(Action<SentryOptions>? configureOptions)
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static IDisposable Init(SentryOptions options)
	{
		return null;
	}

	internal static IDisposable UseHub(IHub hub)
	{
		return null;
	}

	[DebuggerStepThrough]
	public static Task FlushAsync(TimeSpan timeout)
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static void Close()
	{
	}

	[DebuggerStepThrough]
	public static IDisposable PushScope()
	{
		return null;
	}

	[DebuggerStepThrough]
	public static void AddBreadcrumb(string message, string? category = null, string? type = null, IDictionary<string, string>? data = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
	{
	}

	[DebuggerStepThrough]
	public static void ConfigureScope(Action<Scope> configureScope)
	{
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static SentryId CaptureEvent(SentryEvent evt, Scope? scope = null, SentryHint? hint = null)
	{
		return default;
	}

	[DebuggerStepThrough]
	public static SentryId CaptureException(Exception exception)
	{
		return default;
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static void CaptureTransaction(SentryTransaction transaction)
	{
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static void CaptureTransaction(SentryTransaction transaction, Scope? scope, SentryHint? hint)
	{
	}

	[DebuggerStepThrough]
	public static void CaptureSession(SessionUpdate sessionUpdate)
	{
	}

	[DebuggerStepThrough]
	public static ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<string, object?> customSamplingContext)
	{
		return null;
	}

	[DebuggerStepThrough]
	public static ITransactionTracer StartTransaction(string name, string operation)
	{
		return null;
	}

	[DebuggerStepThrough]
	public static ISpan? GetSpan()
	{
		return null;
	}

	[DebuggerStepThrough]
	public static void StartSession()
	{
	}

	[DebuggerStepThrough]
	public static void PauseSession()
	{
	}

	[DebuggerStepThrough]
	public static void ResumeSession()
	{
	}
}

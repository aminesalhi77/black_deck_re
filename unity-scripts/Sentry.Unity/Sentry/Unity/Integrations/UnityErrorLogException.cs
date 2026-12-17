using System;
using System.Collections.Generic;
using Sentry.Extensibility;
using Sentry.Protocol;

namespace Sentry.Unity.Integrations;

internal class UnityErrorLogException : Exception
{
	internal static readonly string ExceptionType;

	private readonly string _logString;

	private readonly string _logStackTrace;

	private readonly SentryOptions? _options;

	private readonly IDiagnosticLogger? _logger;

	private const string AtFileMarker = " (at ";

	public UnityErrorLogException(string logString, string logStackTrace, SentryOptions? options)
	{
	}

	internal UnityErrorLogException()
	{
	}

	private UnityErrorLogException(string message)
	{
	}

	private UnityErrorLogException(string message, Exception innerException)
	{
	}

	public SentryException ToSentryException()
	{
		return null;
	}

	private List<SentryStackFrame> ParseStackTrace(string stackTrace)
	{
		return null;
	}

	private static SentryStackFrame ParseStackFrame(string stackFrameLine, IDiagnosticLogger? logger = null)
	{
		return null;
	}

	private static (string, int) ParseFileLocation(string location)
	{
		return default;
	}

	private static SentryStackFrame CreateBasicStackFrame(string functionName)
	{
		return null;
	}

	private static string StripZeroes(string filename)
	{
		return null;
	}

	private static string TryResolveFileNameForMono(string fileName)
	{
		return null;
	}
}

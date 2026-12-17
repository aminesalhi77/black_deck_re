using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace BlackDeck;

public sealed class Logger : ILogger
{
	[PublicAPI]
	public string? Type { get; }

	[PublicAPI]
	public string? Category { get; }

	private IFeatureSentry? _featureSentry => null;

	DelegateString ILogger.ZLogDebug => null;

	DelegateString ILogger.ZLogInformation => null;

	DelegateString ILogger.ZLogWarning => null;

	DelegateString ILogger.ZLogError => null;

	public Logger(string? category, string? type)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[HideInCallstack]
	private string Format(string format)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[HideInCallstack]
	private void WriteDebug(string message)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[HideInCallstack]
	private void WriteInformation(string message)
	{
	}

	private void TrySendLog(string message, string line)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[HideInCallstack]
	private void WriteWarning(string message)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[HideInCallstack]
	private void WriteError(string message)
	{
	}
}

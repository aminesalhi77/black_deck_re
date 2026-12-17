using System;

namespace BlackDeck;

public class ExceptionWithCustomStackTrace : Exception
{
	private string unityStackTrace;

	public override string StackTrace => null;

	public ExceptionWithCustomStackTrace(string message, string stackTrace)
	{
	}

	public ExceptionWithCustomStackTrace(string message, Exception originalException)
	{
	}
}

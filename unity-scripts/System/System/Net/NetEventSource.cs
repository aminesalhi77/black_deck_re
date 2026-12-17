using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;

namespace System.Net;

internal sealed class NetEventSource : EventSource
{
	public class Keywords
	{
		public const EventKeywords Default = (EventKeywords)1L;

		public const EventKeywords Debug = (EventKeywords)2L;

		public const EventKeywords EnterExit = (EventKeywords)4L;
	}

	public static readonly NetEventSource Log;

	private const string MissingMember = "(?)";

	private const string NullInstance = "(null)";

	private const string StaticMethodObject = "(static)";

	private const string NoParameters = "";

	private const int MaxDumpSize = 1024;

	private const int EnterEventId = 1;

	private const int ExitEventId = 2;

	private const int AssociateEventId = 3;

	private const int InfoEventId = 4;

	private const int ErrorEventId = 5;

	private const int CriticalFailureEventId = 6;

	private const int DumpArrayEventId = 7;

	private const int EnumerateSecurityPackagesId = 8;

	private const int SspiPackageNotFoundId = 9;

	private const int AcquireDefaultCredentialId = 10;

	private const int AcquireCredentialsHandleId = 11;

	private const int InitializeSecurityContextId = 12;

	private const int SecurityContextInputBufferId = 13;

	private const int SecurityContextInputBuffersId = 14;

	private const int AcceptSecuritContextId = 15;

	private const int OperationReturnedSomethingId = 16;

	private const int NextAvailableEventId = 17;

	public new static bool IsEnabled => false;

	[NonEvent]
	public static void Enter(object thisOrContextObject, FormattableString formattableString = null, [CallerMemberName] string memberName = null)
	{
	}

	[NonEvent]
	public static void Enter(object thisOrContextObject, object arg0, [CallerMemberName] string memberName = null)
	{
	}

	[NonEvent]
	public static void Enter(object thisOrContextObject, object arg0, object arg1, [CallerMemberName] string memberName = null)
	{
	}

	[NonEvent]
	public static void Enter(object thisOrContextObject, object arg0, object arg1, object arg2, [CallerMemberName] string memberName = null)
	{
	}

	[Event(1, Level = EventLevel.Informational, Keywords = (EventKeywords)4L)]
	private void Enter(string thisOrContextObject, string memberName, string parameters)
	{
	}

	[NonEvent]
	public static void Exit(object thisOrContextObject, FormattableString formattableString = null, [CallerMemberName] string memberName = null)
	{
	}

	[NonEvent]
	public static void Exit(object thisOrContextObject, object arg0, [CallerMemberName] string memberName = null)
	{
	}

	[NonEvent]
	public static void Exit(object thisOrContextObject, object arg0, object arg1, [CallerMemberName] string memberName = null)
	{
	}

	[Event(2, Level = EventLevel.Informational, Keywords = (EventKeywords)4L)]
	private void Exit(string thisOrContextObject, string memberName, string result)
	{
	}

	[NonEvent]
	public static void Info(object thisOrContextObject, FormattableString formattableString = null, [CallerMemberName] string memberName = null)
	{
	}

	[NonEvent]
	public static void Info(object thisOrContextObject, object message, [CallerMemberName] string memberName = null)
	{
	}

	[Event(4, Level = EventLevel.Informational, Keywords = (EventKeywords)1L)]
	private void Info(string thisOrContextObject, string memberName, string message)
	{
	}

	[NonEvent]
	public static void Error(object thisOrContextObject, FormattableString formattableString, [CallerMemberName] string memberName = null)
	{
	}

	[NonEvent]
	public static void Error(object thisOrContextObject, object message, [CallerMemberName] string memberName = null)
	{
	}

	[Event(5, Level = EventLevel.Warning, Keywords = (EventKeywords)1L)]
	private void ErrorMessage(string thisOrContextObject, string memberName, string message)
	{
	}

	[NonEvent]
	public static void Fail(object thisOrContextObject, FormattableString formattableString, [CallerMemberName] string memberName = null)
	{
	}

	[NonEvent]
	public static void Fail(object thisOrContextObject, object message, [CallerMemberName] string memberName = null)
	{
	}

	[Event(6, Level = EventLevel.Critical, Keywords = (EventKeywords)2L)]
	private void CriticalFailure(string thisOrContextObject, string memberName, string message)
	{
	}

	[NonEvent]
	public static void DumpBuffer(object thisOrContextObject, byte[] buffer, [CallerMemberName] string memberName = null)
	{
	}

	[NonEvent]
	public static void DumpBuffer(object thisOrContextObject, byte[] buffer, int offset, int count, [CallerMemberName] string memberName = null)
	{
	}

	[NonEvent]
	public static void DumpBuffer(object thisOrContextObject, IntPtr bufferPtr, int count, [CallerMemberName] string memberName = null)
	{
	}

	[Event(7, Level = EventLevel.Verbose, Keywords = (EventKeywords)2L)]
	private void DumpBuffer(string thisOrContextObject, string memberName, byte[] buffer)
	{
	}

	[NonEvent]
	public static void Associate(object first, object second, [CallerMemberName] string memberName = null)
	{
	}

	[NonEvent]
	public static void Associate(object thisOrContextObject, object first, object second, [CallerMemberName] string memberName = null)
	{
	}

	[Event(3, Level = EventLevel.Informational, Keywords = (EventKeywords)1L, Message = "[{2}]<-->[{3}]")]
	private void Associate(string thisOrContextObject, string memberName, string first, string second)
	{
	}

	[Conditional("DEBUG_NETEVENTSOURCE_MISUSE")]
	private static void DebugValidateArg(object arg)
	{
	}

	[Conditional("DEBUG_NETEVENTSOURCE_MISUSE")]
	private static void DebugValidateArg(FormattableString arg)
	{
	}

	[NonEvent]
	public static string IdOf(object value)
	{
		return null;
	}

	[NonEvent]
	public static int GetHashCode(object value)
	{
		return 0;
	}

	[NonEvent]
	public static object Format(object value)
	{
		return null;
	}

	[NonEvent]
	private static string Format(FormattableString s)
	{
		return null;
	}

	[NonEvent]
	private void WriteEvent(int eventId, string arg1, string arg2, string arg3, string arg4)
	{
	}

	[NonEvent]
	private void WriteEvent(int eventId, string arg1, string arg2, byte[] arg3)
	{
	}

	[NonEvent]
	private void WriteEvent(int eventId, string arg1, int arg2, int arg3, int arg4)
	{
	}

	[NonEvent]
	private void WriteEvent(int eventId, string arg1, int arg2, string arg3)
	{
	}

	[NonEvent]
	private void WriteEvent(int eventId, string arg1, string arg2, int arg3)
	{
	}

	[NonEvent]
	private void WriteEvent(int eventId, string arg1, string arg2, string arg3, int arg4)
	{
	}
}

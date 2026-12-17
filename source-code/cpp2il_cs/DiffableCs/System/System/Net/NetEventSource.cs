namespace System.Net;

internal sealed class NetEventSource : EventSource
{
	internal class Keywords
	{
		public const EventKeywords Default = 1; //Field offset: 0x0
		public const EventKeywords Debug = 2; //Field offset: 0x0
		public const EventKeywords EnterExit = 4; //Field offset: 0x0

		public Keywords() { }

	}

	public static readonly NetEventSource Log; //Field offset: 0x0
	private const int AcceptSecuritContextId = 15; //Field offset: 0x0
	private const int SecurityContextInputBuffersId = 14; //Field offset: 0x0
	private const int SecurityContextInputBufferId = 13; //Field offset: 0x0
	private const int InitializeSecurityContextId = 12; //Field offset: 0x0
	private const int AcquireCredentialsHandleId = 11; //Field offset: 0x0
	private const int AcquireDefaultCredentialId = 10; //Field offset: 0x0
	private const int SspiPackageNotFoundId = 9; //Field offset: 0x0
	private const int EnumerateSecurityPackagesId = 8; //Field offset: 0x0
	private const int DumpArrayEventId = 7; //Field offset: 0x0
	private const int OperationReturnedSomethingId = 16; //Field offset: 0x0
	private const int CriticalFailureEventId = 6; //Field offset: 0x0
	private const int InfoEventId = 4; //Field offset: 0x0
	private const int AssociateEventId = 3; //Field offset: 0x0
	private const int ExitEventId = 2; //Field offset: 0x0
	private const int EnterEventId = 1; //Field offset: 0x0
	private const int MaxDumpSize = 1024; //Field offset: 0x0
	private const string NoParameters = ""; //Field offset: 0x0
	private const string StaticMethodObject = "(static)"; //Field offset: 0x0
	private const string NullInstance = "(null)"; //Field offset: 0x0
	private const string MissingMember = "(?)"; //Field offset: 0x0
	private const int ErrorEventId = 5; //Field offset: 0x0
	private const int NextAvailableEventId = 17; //Field offset: 0x0

	public static bool IsEnabled
	{
		 get { } //Length: 100
	}

	private static NetEventSource() { }

	public NetEventSource() { }

	[Event(3, Level = EventLevel::Informational (4), Keywords = 1, Message = "[{2}]<-->[{3}]")]
	private void Associate(string thisOrContextObject, string memberName, string first, string second) { }

	[NonEvent]
	public static void Associate(object thisOrContextObject, object first, object second, string memberName = null) { }

	[NonEvent]
	public static void Associate(object first, object second, string memberName = null) { }

	[Event(6, Level = EventLevel::Critical (1), Keywords = 2)]
	private void CriticalFailure(string thisOrContextObject, string memberName, string message) { }

	[Conditional("DEBUG_NETEVENTSOURCE_MISUSE")]
	private static void DebugValidateArg(FormattableString arg) { }

	[Conditional("DEBUG_NETEVENTSOURCE_MISUSE")]
	private static void DebugValidateArg(object arg) { }

	[Event(7, Level = EventLevel::Verbose (5), Keywords = 2)]
	private void DumpBuffer(string thisOrContextObject, string memberName, Byte[] buffer) { }

	[NonEvent]
	public static void DumpBuffer(object thisOrContextObject, IntPtr bufferPtr, int count, string memberName = null) { }

	[NonEvent]
	public static void DumpBuffer(object thisOrContextObject, Byte[] buffer, string memberName = null) { }

	[NonEvent]
	public static void DumpBuffer(object thisOrContextObject, Byte[] buffer, int offset, int count, string memberName = null) { }

	[NonEvent]
	public static void Enter(object thisOrContextObject, object arg0, object arg1, string memberName = null) { }

	[NonEvent]
	public static void Enter(object thisOrContextObject, object arg0, string memberName = null) { }

	[NonEvent]
	public static void Enter(object thisOrContextObject, object arg0, object arg1, object arg2, string memberName = null) { }

	[Event(1, Level = EventLevel::Informational (4), Keywords = 4)]
	private void Enter(string thisOrContextObject, string memberName, string parameters) { }

	[NonEvent]
	public static void Enter(object thisOrContextObject, FormattableString formattableString = null, string memberName = null) { }

	[NonEvent]
	public static void Error(object thisOrContextObject, FormattableString formattableString, string memberName = null) { }

	[NonEvent]
	public static void Error(object thisOrContextObject, object message, string memberName = null) { }

	[Event(5, Level = EventLevel::Warning (3), Keywords = 1)]
	private void ErrorMessage(string thisOrContextObject, string memberName, string message) { }

	[Event(2, Level = EventLevel::Informational (4), Keywords = 4)]
	private void Exit(string thisOrContextObject, string memberName, string result) { }

	[NonEvent]
	public static void Exit(object thisOrContextObject, object arg0, object arg1, string memberName = null) { }

	[NonEvent]
	public static void Exit(object thisOrContextObject, object arg0, string memberName = null) { }

	[NonEvent]
	public static void Exit(object thisOrContextObject, FormattableString formattableString = null, string memberName = null) { }

	[NonEvent]
	public static void Fail(object thisOrContextObject, FormattableString formattableString, string memberName = null) { }

	[NonEvent]
	public static void Fail(object thisOrContextObject, object message, string memberName = null) { }

	[NonEvent]
	private static string Format(FormattableString s) { }

	[NonEvent]
	public static object Format(object value) { }

	public static bool get_IsEnabled() { }

	[NonEvent]
	public static int GetHashCode(object value) { }

	[NonEvent]
	public static string IdOf(object value) { }

	[NonEvent]
	public static void Info(object thisOrContextObject, FormattableString formattableString = null, string memberName = null) { }

	[Event(4, Level = EventLevel::Informational (4), Keywords = 1)]
	private void Info(string thisOrContextObject, string memberName, string message) { }

	[NonEvent]
	public static void Info(object thisOrContextObject, object message, string memberName = null) { }

	[NonEvent]
	private void WriteEvent(int eventId, string arg1, string arg2, string arg3, string arg4) { }

	[NonEvent]
	private void WriteEvent(int eventId, string arg1, string arg2, Byte[] arg3) { }

	[NonEvent]
	private void WriteEvent(int eventId, string arg1, int arg2, int arg3, int arg4) { }

	[NonEvent]
	private void WriteEvent(int eventId, string arg1, int arg2, string arg3) { }

	[NonEvent]
	private void WriteEvent(int eventId, string arg1, string arg2, int arg3) { }

	[NonEvent]
	private void WriteEvent(int eventId, string arg1, string arg2, string arg3, int arg4) { }

}


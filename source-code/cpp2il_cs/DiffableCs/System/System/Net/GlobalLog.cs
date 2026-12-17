namespace System.Net;

internal static class GlobalLog
{
	private static BaseLoggingObject Logobject; //Field offset: 0x0

	internal static ThreadKinds CurrentThreadKind
	{
		internal get { } //Length: 8
	}

	private static GlobalLog() { }

	[Conditional("TRAVE")]
	public static void AddToArray(string msg) { }

	[Conditional("DEBUG")]
	[Conditional("_FORCE_ASSERTS")]
	[ReliabilityContract(Consistency::MayCorruptAppDomain (1), Cer::None (0))]
	public static void Assert(string message, string detailMessage) { }

	[Conditional("DEBUG")]
	[Conditional("_FORCE_ASSERTS")]
	[ReliabilityContract(Consistency::MayCorruptAppDomain (1), Cer::None (0))]
	public static void Assert(bool condition, string messageFormat, Object[] data) { }

	[Conditional("DEBUG")]
	[Conditional("_FORCE_ASSERTS")]
	[ReliabilityContract(Consistency::MayCorruptAppDomain (1), Cer::None (0))]
	public static void Assert(string message) { }

	[Conditional("TRAVE")]
	public static void Dump(Byte[] buffer, int offset, int length) { }

	[Conditional("TRAVE")]
	public static void Dump(Byte[] buffer, int length) { }

	[Conditional("TRAVE")]
	public static void Dump(Byte[] buffer) { }

	[Conditional("TRAVE")]
	public static void Dump(IntPtr buffer, int offset, int length) { }

	[Conditional("TRAVE")]
	public static void DumpArray() { }

	[Conditional("TRAVE")]
	public static void Enter(string func) { }

	[Conditional("TRAVE")]
	public static void Enter(string func, string parms) { }

	internal static ThreadKinds get_CurrentThreadKind() { }

	[Conditional("TRAVE")]
	public static void Ignore(object msg) { }

	[Conditional("TRAVE")]
	public static void Leave(string func) { }

	[Conditional("TRAVE")]
	public static void Leave(string func, string result) { }

	[Conditional("TRAVE")]
	public static void Leave(string func, int returnval) { }

	[Conditional("TRAVE")]
	public static void Leave(string func, bool returnval) { }

	[Conditional("TRAVE")]
	public static void LeaveException(string func, Exception exception) { }

	[ReliabilityContract(Consistency::MayCorruptAppDomain (1), Cer::None (0))]
	private static BaseLoggingObject LoggingInitialize() { }

	[Conditional("TRAVE")]
	[ReliabilityContract(Consistency::MayCorruptAppDomain (1), Cer::None (0))]
	public static void Print(string msg) { }

	[Conditional("TRAVE")]
	public static void PrintHex(string msg, object value) { }

	[Conditional("DEBUG")]
	[ReliabilityContract(Consistency::MayCorruptAppDomain (1), Cer::None (0))]
	internal static void SetThreadSource(ThreadKinds source) { }

	[Conditional("DEBUG")]
	[ReliabilityContract(Consistency::MayCorruptAppDomain (1), Cer::None (0))]
	internal static void ThreadContract(ThreadKinds kind, ThreadKinds allowedSources, string errorMsg) { }

	[Conditional("DEBUG")]
	[ReliabilityContract(Consistency::MayCorruptAppDomain (1), Cer::None (0))]
	internal static void ThreadContract(ThreadKinds kind, string errorMsg) { }

}


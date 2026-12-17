namespace System.Net;

internal static class Logging
{

	internal static TraceSource HttpListener
	{
		internal get { } //Length: 8
	}

	internal static bool On
	{
		internal get { } //Length: 8
	}

	internal static TraceSource Sockets
	{
		internal get { } //Length: 8
	}

	internal static TraceSource Web
	{
		internal get { } //Length: 8
	}

	[Conditional("TRACE")]
	internal static void Enter(TraceSource traceSource, object obj, string method, object paramObject) { }

	[Conditional("TRACE")]
	internal static void Enter(TraceSource traceSource, string msg) { }

	[Conditional("TRACE")]
	internal static void Enter(TraceSource traceSource, string msg, string parameters) { }

	[Conditional("TRACE")]
	internal static void Exception(TraceSource traceSource, object obj, string method, Exception e) { }

	[Conditional("TRACE")]
	internal static void Exit(TraceSource traceSource, object obj, string method, object retObject) { }

	[Conditional("TRACE")]
	internal static void Exit(TraceSource traceSource, string msg, string parameters) { }

	[Conditional("TRACE")]
	internal static void Exit(TraceSource traceSource, string msg) { }

	internal static TraceSource get_HttpListener() { }

	internal static bool get_On() { }

	internal static TraceSource get_Sockets() { }

	internal static TraceSource get_Web() { }

	[Conditional("TRACE")]
	internal static void PrintError(TraceSource traceSource, string msg) { }

	[Conditional("TRACE")]
	internal static void PrintInfo(TraceSource traceSource, object obj, string method, string msg) { }

	[Conditional("TRACE")]
	internal static void PrintInfo(TraceSource traceSource, object obj, string msg) { }

	[Conditional("TRACE")]
	internal static void PrintInfo(TraceSource traceSource, string msg) { }

	[Conditional("TRACE")]
	internal static void PrintWarning(TraceSource traceSource, object obj, string method, string msg) { }

	[Conditional("TRACE")]
	internal static void PrintWarning(TraceSource traceSource, string msg) { }

}


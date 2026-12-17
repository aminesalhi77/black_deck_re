namespace Sentry.Unity.Integrations;

[Nullable(0)]
[NullableContext(1)]
internal class UnityErrorLogException : Exception
{
	internal static readonly string ExceptionType; //Field offset: 0x0
	private const string AtFileMarker = " (at "; //Field offset: 0x0
	private readonly string _logString; //Field offset: 0x90
	private readonly string _logStackTrace; //Field offset: 0x98
	[Nullable(2)]
	private readonly SentryOptions _options; //Field offset: 0xA0
	[Nullable(2)]
	private readonly IDiagnosticLogger _logger; //Field offset: 0xA8

	private static UnityErrorLogException() { }

	public UnityErrorLogException(string logString, string logStackTrace, SentryOptions options) { }

	internal UnityErrorLogException() { }

	private UnityErrorLogException(string message) { }

	private UnityErrorLogException(string message, Exception innerException) { }

	private static SentryStackFrame CreateBasicStackFrame(string functionName) { }

	private static ValueTuple<String, Int32> ParseFileLocation(string location) { }

	private static SentryStackFrame ParseStackFrame(string stackFrameLine, IDiagnosticLogger logger = null) { }

	private List<SentryStackFrame> ParseStackTrace(string stackTrace) { }

	private static string StripZeroes(string filename) { }

	public SentryException ToSentryException() { }

	private static string TryResolveFileNameForMono(string fileName) { }

}


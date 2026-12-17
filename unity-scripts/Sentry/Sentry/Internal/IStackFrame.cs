using System.Diagnostics;
using System.Reflection;

namespace Sentry.Internal;

internal interface IStackFrame
{
	StackFrame? Frame { get; }

	int GetFileColumnNumber();

	int GetFileLineNumber();

	string? GetFileName();

	int GetILOffset();

	MethodBase? GetMethod();
}

using System.Diagnostics.CodeAnalysis;

namespace System.Diagnostics;

public abstract class DiagnosticSource
{
	[RequiresUnreferencedCode("The type of object being written to DiagnosticSource cannot be discovered statically.")]
	public abstract void Write(string name, object? value);

	public abstract bool IsEnabled(string name);

	public virtual bool IsEnabled(string name, object? arg1, object? arg2 = null)
	{
		return false;
	}
}

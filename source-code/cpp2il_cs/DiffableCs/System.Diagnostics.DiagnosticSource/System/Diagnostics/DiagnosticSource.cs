namespace System.Diagnostics;

[Nullable(0)]
[NullableContext(1)]
public abstract class DiagnosticSource
{

	protected DiagnosticSource() { }

	public abstract bool IsEnabled(string name) { }

	[NullableContext(2)]
	public override bool IsEnabled(string name, object arg1, object arg2 = null) { }

	[RequiresUnreferencedCode("The type of object being written to DiagnosticSource cannot be discovered statically.")]
	public abstract void Write(string name, object value) { }

}


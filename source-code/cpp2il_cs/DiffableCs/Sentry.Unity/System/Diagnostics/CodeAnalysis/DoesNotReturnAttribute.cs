namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets::Method (64), Inherited = False)]
[DebuggerNonUserCode]
[ExcludeFromCodeCoverage]
internal sealed class DoesNotReturnAttribute : Attribute
{

	public DoesNotReturnAttribute() { }

}


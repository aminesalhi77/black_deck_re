using Microsoft.CodeAnalysis;

namespace System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets.Module, AllowMultiple = false, Inherited = false)]
[Microsoft.CodeAnalysis.Embedded]
internal sealed class NullablePublicOnlyAttribute : Attribute
{
	public readonly bool IncludesInternals;

	public NullablePublicOnlyAttribute(bool P_0)
	{
	}
}

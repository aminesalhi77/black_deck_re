using System;
using System.Diagnostics;

namespace UnityEngine.Bindings;

[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
[VisibleToOtherModules]
internal class SpanAttribute : Attribute
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly bool IsReadOnly;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly string SizeParameter;

	public SpanAttribute(string sizeParameter, bool isReadOnly = false)
	{
	}
}

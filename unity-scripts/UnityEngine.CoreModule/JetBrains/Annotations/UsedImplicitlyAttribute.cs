using System;
using System.Diagnostics;

namespace JetBrains.Annotations;

[AttributeUsage(AttributeTargets.All, Inherited = false)]
public sealed class UsedImplicitlyAttribute : Attribute
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly ImplicitUseKindFlags UseKindFlags;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly ImplicitUseTargetFlags TargetFlags;

	public UsedImplicitlyAttribute()
	{
	}

	public UsedImplicitlyAttribute(ImplicitUseKindFlags useKindFlags, ImplicitUseTargetFlags targetFlags)
	{
	}
}

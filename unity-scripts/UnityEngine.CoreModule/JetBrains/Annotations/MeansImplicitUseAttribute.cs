using System;
using System.Diagnostics;

namespace JetBrains.Annotations;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Parameter | AttributeTargets.GenericParameter)]
public sealed class MeansImplicitUseAttribute : Attribute
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly ImplicitUseKindFlags UseKindFlags;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly ImplicitUseTargetFlags TargetFlags;

	public MeansImplicitUseAttribute(ImplicitUseTargetFlags targetFlags)
	{
	}

	public MeansImplicitUseAttribute(ImplicitUseKindFlags useKindFlags, ImplicitUseTargetFlags targetFlags)
	{
	}
}

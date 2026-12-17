using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Extensions.Logging;

internal sealed class NullScope : IDisposable
{
	[CompilerGenerated]
	private static readonly NullScope Instance__BackingField;

	public static NullScope Instance
	{
		[CompilerGenerated]
		get
		{
			return Instance__BackingField;
		}
	}

	private NullScope()
	{
	}

	public void Dispose()
	{
	}
}

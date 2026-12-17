namespace Microsoft.Extensions.Logging;

internal sealed class NullScope : IDisposable
{
	[CompilerGenerated]
	private static readonly NullScope <Instance>k__BackingField; //Field offset: 0x0

	[Nullable(1)]
	public static NullScope Instance
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 88
	}

	private static NullScope() { }

	private NullScope() { }

	public override void Dispose() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public static NullScope get_Instance() { }

}


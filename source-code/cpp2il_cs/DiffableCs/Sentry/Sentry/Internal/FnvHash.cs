namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal struct FnvHash
{
	[CompilerGenerated]
	private int <HashCode>k__BackingField; //Field offset: 0x0

	private int HashCode
	{
		[CompilerGenerated]
		[IsReadOnly]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public FnvHash() { }

	private void Combine(byte data) { }

	private static int ComputeHash(Byte[] data) { }

	public static int ComputeHash(string data) { }

	[CompilerGenerated]
	[IsReadOnly]
	private int get_HashCode() { }

	[CompilerGenerated]
	private void set_HashCode(int value) { }

}


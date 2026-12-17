namespace CodeStage.AntiCheat.Genuine.CodeHash;

[Nullable(0)]
[NullableContext(1)]
public class SHA1Wrapper
{
	private SHA1Managed sha1; //Field offset: 0x10

	public SHA1Wrapper() { }

	public void Clear() { }

	public Byte[] ComputeHash(Stream stream) { }

	public Byte[] ComputeHash(Byte[] bytes) { }

}


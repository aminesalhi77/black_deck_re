namespace System.Security;

[MonoTODO("work in progress - encryption is missing")]
public sealed class SecureString : IDisposable
{
	private const int BlockSize = 16; //Field offset: 0x0
	private const int MaxSize = 65536; //Field offset: 0x0
	private int length; //Field offset: 0x10
	private bool disposed; //Field offset: 0x14
	private bool read_only; //Field offset: 0x15
	private Byte[] data; //Field offset: 0x18

	public int Length
	{
		 get { } //Length: 96
	}

	public SecureString() { }

	[CLSCompliant(False)]
	public SecureString(Char* value, int length) { }

	private void Alloc(int length, bool realloc) { }

	public SecureString Copy() { }

	private void Decrypt() { }

	public override void Dispose() { }

	private void Encrypt() { }

	public int get_Length() { }

	internal Byte[] GetBuffer() { }

}


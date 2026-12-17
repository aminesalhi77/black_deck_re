namespace Mono.Security.X509.Extensions;

public class AuthorityKeyIdentifierExtension : X509Extension
{
	private byte[] aki;

	public override string Name => null;

	public byte[] Identifier => null;

	public AuthorityKeyIdentifierExtension(X509Extension extension)
	{
	}

	protected override void Decode()
	{
	}

	protected override void Encode()
	{
	}

	public override string ToString()
	{
		return null;
	}
}

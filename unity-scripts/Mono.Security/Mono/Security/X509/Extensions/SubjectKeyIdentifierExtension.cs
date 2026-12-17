namespace Mono.Security.X509.Extensions;

public class SubjectKeyIdentifierExtension : X509Extension
{
	private byte[] ski;

	public override string Name => null;

	public byte[] Identifier => null;

	public SubjectKeyIdentifierExtension(X509Extension extension)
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

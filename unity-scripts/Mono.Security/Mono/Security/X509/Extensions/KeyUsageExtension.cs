namespace Mono.Security.X509.Extensions;

public class KeyUsageExtension : X509Extension
{
	private int kubits;

	public override string Name => null;

	public KeyUsageExtension(X509Extension extension)
	{
	}

	protected override void Decode()
	{
	}

	protected override void Encode()
	{
	}

	public bool Support(KeyUsages usage)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}

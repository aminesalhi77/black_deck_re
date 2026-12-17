namespace Mono.Security.X509.Extensions;

public class KeyUsageExtension : X509Extension
{
	private int kubits; //Field offset: 0x28

	public virtual string Name
	{
		 get { } //Length: 64
	}

	public KeyUsageExtension(X509Extension extension) { }

	protected virtual void Decode() { }

	protected virtual void Encode() { }

	public virtual string get_Name() { }

	public bool Support(KeyUsages usage) { }

	public virtual string ToString() { }

}


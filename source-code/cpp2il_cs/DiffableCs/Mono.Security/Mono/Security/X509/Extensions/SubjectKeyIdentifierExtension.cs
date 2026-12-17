namespace Mono.Security.X509.Extensions;

public class SubjectKeyIdentifierExtension : X509Extension
{
	private Byte[] ski; //Field offset: 0x28

	public Byte[] Identifier
	{
		 get { } //Length: 116
	}

	public virtual string Name
	{
		 get { } //Length: 64
	}

	public SubjectKeyIdentifierExtension(X509Extension extension) { }

	protected virtual void Decode() { }

	protected virtual void Encode() { }

	public Byte[] get_Identifier() { }

	public virtual string get_Name() { }

	public virtual string ToString() { }

}


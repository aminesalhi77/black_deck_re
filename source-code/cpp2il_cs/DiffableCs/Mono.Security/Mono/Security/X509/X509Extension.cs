namespace Mono.Security.X509;

public class X509Extension
{
	protected string extnOid; //Field offset: 0x10
	protected bool extnCritical; //Field offset: 0x18
	protected ASN1 extnValue; //Field offset: 0x20

	public ASN1 ASN1
	{
		 get { } //Length: 280
	}

	public bool Critical
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public override string Name
	{
		 get { } //Length: 8
	}

	public string Oid
	{
		 get { } //Length: 8
	}

	public ASN1 Value
	{
		 get { } //Length: 44
	}

	protected X509Extension() { }

	public X509Extension(ASN1 asn1) { }

	public X509Extension(X509Extension extension) { }

	protected override void Decode() { }

	protected override void Encode() { }

	public virtual bool Equals(object obj) { }

	public ASN1 get_ASN1() { }

	public bool get_Critical() { }

	public override string get_Name() { }

	public string get_Oid() { }

	public ASN1 get_Value() { }

	public Byte[] GetBytes() { }

	public virtual int GetHashCode() { }

	public void set_Critical(bool value) { }

	public virtual string ToString() { }

	private void WriteLine(StringBuilder sb, int n, int pos) { }

}


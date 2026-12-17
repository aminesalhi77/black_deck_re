namespace System.Security.Cryptography;

[ComVisible(True)]
public class RSAOAEPKeyExchangeDeformatter : AsymmetricKeyExchangeDeformatter
{
	private RSA _rsaKey; //Field offset: 0x10
	private Nullable<Boolean> _rsaOverridesDecrypt; //Field offset: 0x18

	private bool OverridesDecrypt
	{
		private get { } //Length: 512
	}

	public virtual string Parameters
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public RSAOAEPKeyExchangeDeformatter() { }

	public RSAOAEPKeyExchangeDeformatter(AsymmetricAlgorithm key) { }

	public virtual Byte[] DecryptKeyExchange(Byte[] rgbData) { }

	private bool get_OverridesDecrypt() { }

	public virtual string get_Parameters() { }

	public virtual void set_Parameters(string value) { }

	public virtual void SetKey(AsymmetricAlgorithm key) { }

}


namespace System.Security.Cryptography;

[ComVisible(True)]
public class RSAPKCS1KeyExchangeFormatter : AsymmetricKeyExchangeFormatter
{
	private RandomNumberGenerator RngValue; //Field offset: 0x10
	private RSA _rsaKey; //Field offset: 0x18
	private Nullable<Boolean> _rsaOverridesEncrypt; //Field offset: 0x20

	private bool OverridesEncrypt
	{
		private get { } //Length: 512
	}

	public virtual string Parameters
	{
		 get { } //Length: 64
	}

	public RandomNumberGenerator Rng
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RSAPKCS1KeyExchangeFormatter() { }

	public RSAPKCS1KeyExchangeFormatter(AsymmetricAlgorithm key) { }

	public virtual Byte[] CreateKeyExchange(Byte[] rgbData) { }

	public virtual Byte[] CreateKeyExchange(Byte[] rgbData, Type symAlgType) { }

	private bool get_OverridesEncrypt() { }

	public virtual string get_Parameters() { }

	public RandomNumberGenerator get_Rng() { }

	public void set_Rng(RandomNumberGenerator value) { }

	public virtual void SetKey(AsymmetricAlgorithm key) { }

}


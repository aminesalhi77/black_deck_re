namespace System.Security.Cryptography;

[ComVisible(True)]
public sealed class CspKeyContainerInfo
{
	private CspParameters _params; //Field offset: 0x10
	internal bool _random; //Field offset: 0x18

	public bool Accessible
	{
		 get { } //Length: 8
	}

	public CryptoKeySecurity CryptoKeySecurity
	{
		 get { } //Length: 8
	}

	public bool Exportable
	{
		 get { } //Length: 8
	}

	public bool HardwareDevice
	{
		 get { } //Length: 8
	}

	public string KeyContainerName
	{
		 get { } //Length: 28
	}

	public KeyNumber KeyNumber
	{
		 get { } //Length: 28
	}

	public bool MachineKeyStore
	{
		 get { } //Length: 8
	}

	public bool Protected
	{
		 get { } //Length: 8
	}

	public string ProviderName
	{
		 get { } //Length: 28
	}

	public int ProviderType
	{
		 get { } //Length: 28
	}

	public bool RandomlyGenerated
	{
		 get { } //Length: 8
	}

	public bool Removable
	{
		 get { } //Length: 8
	}

	public string UniqueKeyContainerName
	{
		 get { } //Length: 88
	}

	public CspKeyContainerInfo(CspParameters parameters) { }

	public bool get_Accessible() { }

	public CryptoKeySecurity get_CryptoKeySecurity() { }

	public bool get_Exportable() { }

	public bool get_HardwareDevice() { }

	public string get_KeyContainerName() { }

	public KeyNumber get_KeyNumber() { }

	public bool get_MachineKeyStore() { }

	public bool get_Protected() { }

	public string get_ProviderName() { }

	public int get_ProviderType() { }

	public bool get_RandomlyGenerated() { }

	public bool get_Removable() { }

	public string get_UniqueKeyContainerName() { }

}


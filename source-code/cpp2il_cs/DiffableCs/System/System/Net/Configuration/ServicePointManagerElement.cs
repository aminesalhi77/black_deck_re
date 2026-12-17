namespace System.Net.Configuration;

public sealed class ServicePointManagerElement : ConfigurationElement
{

	public bool CheckCertificateName
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public bool CheckCertificateRevocationList
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public int DnsRefreshTimeout
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public bool EnableDnsRoundRobin
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public EncryptionPolicy EncryptionPolicy
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public bool Expect100Continue
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public bool UseNagleAlgorithm
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public ServicePointManagerElement() { }

	public bool get_CheckCertificateName() { }

	public bool get_CheckCertificateRevocationList() { }

	public int get_DnsRefreshTimeout() { }

	public bool get_EnableDnsRoundRobin() { }

	public EncryptionPolicy get_EncryptionPolicy() { }

	public bool get_Expect100Continue() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public bool get_UseNagleAlgorithm() { }

	protected virtual void PostDeserialize() { }

	public void set_CheckCertificateName(bool value) { }

	public void set_CheckCertificateRevocationList(bool value) { }

	public void set_DnsRefreshTimeout(int value) { }

	public void set_EnableDnsRoundRobin(bool value) { }

	public void set_EncryptionPolicy(EncryptionPolicy value) { }

	public void set_Expect100Continue(bool value) { }

	public void set_UseNagleAlgorithm(bool value) { }

}


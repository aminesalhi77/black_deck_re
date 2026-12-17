namespace System.Net.Configuration;

public sealed class ProxyElement : ConfigurationElement
{
	internal enum AutoDetectValues
	{
		False = 0,
		True = 1,
		Unspecified = -1,
	}

	internal enum BypassOnLocalValues
	{
		False = 0,
		True = 1,
		Unspecified = -1,
	}

	internal enum UseSystemDefaultValues
	{
		False = 0,
		True = 1,
		Unspecified = -1,
	}


	public AutoDetectValues AutoDetect
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public BypassOnLocalValues BypassOnLocal
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public Uri ProxyAddress
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public Uri ScriptLocation
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public UseSystemDefaultValues UseSystemDefault
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public ProxyElement() { }

	public AutoDetectValues get_AutoDetect() { }

	public BypassOnLocalValues get_BypassOnLocal() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public Uri get_ProxyAddress() { }

	public Uri get_ScriptLocation() { }

	public UseSystemDefaultValues get_UseSystemDefault() { }

	public void set_AutoDetect(AutoDetectValues value) { }

	public void set_BypassOnLocal(BypassOnLocalValues value) { }

	public void set_ProxyAddress(Uri value) { }

	public void set_ScriptLocation(Uri value) { }

	public void set_UseSystemDefault(UseSystemDefaultValues value) { }

}


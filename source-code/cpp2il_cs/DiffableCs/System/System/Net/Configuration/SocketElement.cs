namespace System.Net.Configuration;

public sealed class SocketElement : ConfigurationElement
{

	public bool AlwaysUseCompletionPortsForAccept
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public bool AlwaysUseCompletionPortsForConnect
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public IPProtectionLevel IPProtectionLevel
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public SocketElement() { }

	public bool get_AlwaysUseCompletionPortsForAccept() { }

	public bool get_AlwaysUseCompletionPortsForConnect() { }

	public IPProtectionLevel get_IPProtectionLevel() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	protected virtual void PostDeserialize() { }

	public void set_AlwaysUseCompletionPortsForAccept(bool value) { }

	public void set_AlwaysUseCompletionPortsForConnect(bool value) { }

	public void set_IPProtectionLevel(IPProtectionLevel value) { }

}


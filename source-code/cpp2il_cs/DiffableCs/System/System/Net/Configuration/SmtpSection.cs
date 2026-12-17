namespace System.Net.Configuration;

public sealed class SmtpSection : ConfigurationSection
{

	public SmtpDeliveryFormat DeliveryFormat
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public SmtpDeliveryMethod DeliveryMethod
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public string From
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public SmtpNetworkElement Network
	{
		 get { } //Length: 56
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public SmtpSpecifiedPickupDirectoryElement SpecifiedPickupDirectory
	{
		 get { } //Length: 56
	}

	public SmtpSection() { }

	public SmtpDeliveryFormat get_DeliveryFormat() { }

	public SmtpDeliveryMethod get_DeliveryMethod() { }

	public string get_From() { }

	public SmtpNetworkElement get_Network() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public SmtpSpecifiedPickupDirectoryElement get_SpecifiedPickupDirectory() { }

	public void set_DeliveryFormat(SmtpDeliveryFormat value) { }

	public void set_DeliveryMethod(SmtpDeliveryMethod value) { }

	public void set_From(string value) { }

}


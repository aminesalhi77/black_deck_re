namespace System.Configuration;

public class NameValueSectionHandler : IConfigurationSectionHandler
{

	protected override string KeyAttributeName
	{
		 get { } //Length: 56
	}

	protected override string ValueAttributeName
	{
		 get { } //Length: 56
	}

	public NameValueSectionHandler() { }

	public override object Create(object parent, object context, XmlNode section) { }

	protected override string get_KeyAttributeName() { }

	protected override string get_ValueAttributeName() { }

}


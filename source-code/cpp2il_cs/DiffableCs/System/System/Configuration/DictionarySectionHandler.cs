namespace System.Configuration;

public class DictionarySectionHandler : IConfigurationSectionHandler
{

	protected override string KeyAttributeName
	{
		 get { } //Length: 56
	}

	protected override string ValueAttributeName
	{
		 get { } //Length: 56
	}

	public DictionarySectionHandler() { }

	public override object Create(object parent, object context, XmlNode section) { }

	protected override string get_KeyAttributeName() { }

	protected override string get_ValueAttributeName() { }

}


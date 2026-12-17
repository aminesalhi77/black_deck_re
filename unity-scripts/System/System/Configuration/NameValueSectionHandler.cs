using System.Xml;

namespace System.Configuration;

public class NameValueSectionHandler : IConfigurationSectionHandler
{
	protected virtual string KeyAttributeName => null;

	protected virtual string ValueAttributeName => null;

	public object Create(object parent, object context, XmlNode section)
	{
		return null;
	}
}

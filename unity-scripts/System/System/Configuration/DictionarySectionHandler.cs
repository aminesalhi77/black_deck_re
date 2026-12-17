using System.Xml;

namespace System.Configuration;

public class DictionarySectionHandler : IConfigurationSectionHandler
{
	protected virtual string KeyAttributeName => null;

	protected virtual string ValueAttributeName => null;

	public virtual object Create(object parent, object context, XmlNode section)
	{
		return null;
	}
}

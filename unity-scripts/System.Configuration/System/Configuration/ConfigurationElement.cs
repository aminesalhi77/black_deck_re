using System.Reflection;
using System.Xml;

namespace System.Configuration;

[DefaultMember("Item")]
public abstract class ConfigurationElement
{
	protected internal virtual ConfigurationPropertyCollection Properties => null;

	protected internal virtual void DeserializeElement(XmlReader reader, bool serializeCollectionKey)
	{
	}

	protected internal virtual void InitializeDefault()
	{
	}

	protected internal virtual bool IsModified()
	{
		return false;
	}

	protected virtual void PostDeserialize()
	{
	}

	protected internal virtual void Reset(ConfigurationElement parentElement)
	{
	}

	protected internal virtual void ResetModified()
	{
	}

	protected internal virtual bool SerializeToXmlElement(XmlWriter writer, string elementName)
	{
		return false;
	}

	protected internal virtual void Unmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
	{
	}
}

using System.Xml;

namespace System.Configuration;

public sealed class SettingValueElement : ConfigurationElement
{
	protected override ConfigurationPropertyCollection Properties => null;

	public XmlNode ValueXml
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	protected override void DeserializeElement(XmlReader reader, bool serializeCollectionKey)
	{
	}

	protected override bool IsModified()
	{
		return false;
	}

	protected override void Reset(ConfigurationElement parentElement)
	{
	}

	protected override void ResetModified()
	{
	}

	protected override bool SerializeToXmlElement(XmlWriter writer, string elementName)
	{
		return false;
	}

	protected override void Unmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
	{
	}
}

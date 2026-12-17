namespace System.Configuration;

public sealed class SettingValueElement : ConfigurationElement
{

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public XmlNode ValueXml
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public SettingValueElement() { }

	protected virtual void DeserializeElement(XmlReader reader, bool serializeCollectionKey) { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public XmlNode get_ValueXml() { }

	protected virtual bool IsModified() { }

	protected virtual void Reset(ConfigurationElement parentElement) { }

	protected virtual void ResetModified() { }

	protected virtual bool SerializeToXmlElement(XmlWriter writer, string elementName) { }

	public void set_ValueXml(XmlNode value) { }

	protected virtual void Unmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode) { }

}


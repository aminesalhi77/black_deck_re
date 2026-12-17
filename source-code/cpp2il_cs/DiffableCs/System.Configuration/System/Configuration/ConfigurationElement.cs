namespace System.Configuration;

[DefaultMember("Item")]
public abstract class ConfigurationElement
{

	protected private override ConfigurationPropertyCollection Properties
	{
		private get { } //Length: 56
	}

	protected private override void DeserializeElement(XmlReader reader, bool serializeCollectionKey) { }

	protected private override ConfigurationPropertyCollection get_Properties() { }

	protected private override void InitializeDefault() { }

	protected private override bool IsModified() { }

	protected override void PostDeserialize() { }

	protected private override void Reset(ConfigurationElement parentElement) { }

	protected private override void ResetModified() { }

	protected private override bool SerializeToXmlElement(XmlWriter writer, string elementName) { }

	protected private override void Unmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode) { }

}


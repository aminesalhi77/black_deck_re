namespace System.Configuration;

public sealed class SettingElementCollection : ConfigurationElementCollection
{

	public virtual ConfigurationElementCollectionType CollectionType
	{
		 get { } //Length: 56
	}

	protected virtual string ElementName
	{
		 get { } //Length: 56
	}

	public SettingElementCollection() { }

	public void Add(SettingElement element) { }

	public void Clear() { }

	protected virtual ConfigurationElement CreateNewElement() { }

	public SettingElement Get(string elementKey) { }

	public virtual ConfigurationElementCollectionType get_CollectionType() { }

	protected virtual string get_ElementName() { }

	protected virtual object GetElementKey(ConfigurationElement element) { }

	public void Remove(SettingElement element) { }

}


namespace System.Configuration;

[ConfigurationCollection(typeof(SchemeSettingElement), CollectionType = ConfigurationElementCollectionType::AddRemoveClearMap (1), AddItemName = "add", ClearItemsName = "clear", RemoveItemName = "remove")]
[DefaultMember("Item")]
public sealed class SchemeSettingElementCollection : ConfigurationElementCollection
{

	public virtual ConfigurationElementCollectionType CollectionType
	{
		 get { } //Length: 56
	}

	public SchemeSettingElement Item
	{
		 get { } //Length: 56
	}

	public SchemeSettingElementCollection() { }

	protected virtual ConfigurationElement CreateNewElement() { }

	public virtual ConfigurationElementCollectionType get_CollectionType() { }

	public SchemeSettingElement get_Item(int index) { }

	public SchemeSettingElement get_Item(string name) { }

	protected virtual object GetElementKey(ConfigurationElement element) { }

	public int IndexOf(SchemeSettingElement element) { }

}


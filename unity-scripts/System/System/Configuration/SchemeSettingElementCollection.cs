using System.Runtime.CompilerServices;

namespace System.Configuration;

[ConfigurationCollection(typeof(SchemeSettingElement), CollectionType = ConfigurationElementCollectionType.AddRemoveClearMap, AddItemName = "add", ClearItemsName = "clear", RemoveItemName = "remove")]
public sealed class SchemeSettingElementCollection : ConfigurationElementCollection
{
	public override ConfigurationElementCollectionType CollectionType => ConfigurationElementCollectionType.BasicMap;

	public SchemeSettingElement this[string name] => null;

	[SpecialName]
	public SchemeSettingElement get_Item(int index)
	{
		return null;
	}

	protected override ConfigurationElement CreateNewElement()
	{
		return null;
	}

	protected override object GetElementKey(ConfigurationElement element)
	{
		return null;
	}

	public int IndexOf(SchemeSettingElement element)
	{
		return 0;
	}
}

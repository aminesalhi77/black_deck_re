namespace System.Configuration;

[AttributeUsage(132)]
public sealed class ConfigurationCollectionAttribute : Attribute
{

	public string AddItemName
	{
		 set { } //Length: 4
	}

	public string ClearItemsName
	{
		 set { } //Length: 4
	}

	public ConfigurationElementCollectionType CollectionType
	{
		 set { } //Length: 4
	}

	public string RemoveItemName
	{
		 set { } //Length: 4
	}

	public ConfigurationCollectionAttribute(Type itemType) { }

	public void set_AddItemName(string value) { }

	public void set_ClearItemsName(string value) { }

	public void set_CollectionType(ConfigurationElementCollectionType value) { }

	public void set_RemoveItemName(string value) { }

}


namespace System.Configuration;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
public sealed class ConfigurationCollectionAttribute : Attribute
{
	public string AddItemName
	{
		set
		{
		}
	}

	public string ClearItemsName
	{
		set
		{
		}
	}

	public ConfigurationElementCollectionType CollectionType
	{
		set
		{
		}
	}

	public string RemoveItemName
	{
		set
		{
		}
	}

	public ConfigurationCollectionAttribute(Type itemType)
	{
	}
}

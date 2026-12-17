namespace System.Configuration;

public sealed class SettingElementCollection : ConfigurationElementCollection
{
	public override ConfigurationElementCollectionType CollectionType => ConfigurationElementCollectionType.BasicMap;

	protected override string ElementName => null;

	public void Add(SettingElement element)
	{
	}

	public void Clear()
	{
	}

	protected override ConfigurationElement CreateNewElement()
	{
		return null;
	}

	public SettingElement Get(string elementKey)
	{
		return null;
	}

	protected override object GetElementKey(ConfigurationElement element)
	{
		return null;
	}

	public void Remove(SettingElement element)
	{
	}
}

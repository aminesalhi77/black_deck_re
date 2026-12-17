using System.Diagnostics;

namespace System.Configuration;

[DebuggerDisplay("Count = {Count}")]
public abstract class ConfigurationElementCollection : ConfigurationElement
{
	public virtual ConfigurationElementCollectionType CollectionType => ConfigurationElementCollectionType.BasicMap;

	protected virtual string ElementName => null;

	protected virtual bool ThrowOnDuplicate => false;

	protected abstract ConfigurationElement CreateNewElement();

	protected abstract object GetElementKey(ConfigurationElement element);
}

namespace System.Configuration;

public class SettingsProperty
{
	public virtual SettingsAttributeDictionary Attributes => null;

	public virtual object DefaultValue
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual bool IsReadOnly
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public virtual string Name
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual Type PropertyType
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual SettingsProvider Provider
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual SettingsSerializeAs SerializeAs
	{
		get
		{
			return SettingsSerializeAs.String;
		}
		set
		{
		}
	}

	public bool ThrowOnErrorDeserializing
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool ThrowOnErrorSerializing
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public SettingsProperty(SettingsProperty propertyToCopy)
	{
	}

	public SettingsProperty(string name)
	{
	}

	public SettingsProperty(string name, Type propertyType, SettingsProvider provider, bool isReadOnly, object defaultValue, SettingsSerializeAs serializeAs, SettingsAttributeDictionary attributes, bool throwOnErrorDeserializing, bool throwOnErrorSerializing)
	{
	}
}

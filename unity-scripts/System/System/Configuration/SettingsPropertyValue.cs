namespace System.Configuration;

public class SettingsPropertyValue
{
	public bool Deserialized
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsDirty
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public string Name => null;

	public SettingsProperty Property => null;

	public object PropertyValue
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public object SerializedValue
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool UsingDefaultValue => false;

	public SettingsPropertyValue(SettingsProperty property)
	{
	}
}

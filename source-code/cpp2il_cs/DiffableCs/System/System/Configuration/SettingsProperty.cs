namespace System.Configuration;

public class SettingsProperty
{

	public override SettingsAttributeDictionary Attributes
	{
		 get { } //Length: 56
	}

	public override object DefaultValue
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public override string Name
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public override Type PropertyType
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public override SettingsProvider Provider
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public override SettingsSerializeAs SerializeAs
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public bool ThrowOnErrorDeserializing
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public bool ThrowOnErrorSerializing
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public SettingsProperty(SettingsProperty propertyToCopy) { }

	public SettingsProperty(string name) { }

	public SettingsProperty(string name, Type propertyType, SettingsProvider provider, bool isReadOnly, object defaultValue, SettingsSerializeAs serializeAs, SettingsAttributeDictionary attributes, bool throwOnErrorDeserializing, bool throwOnErrorSerializing) { }

	public override SettingsAttributeDictionary get_Attributes() { }

	public override object get_DefaultValue() { }

	public override bool get_IsReadOnly() { }

	public override string get_Name() { }

	public override Type get_PropertyType() { }

	public override SettingsProvider get_Provider() { }

	public override SettingsSerializeAs get_SerializeAs() { }

	public bool get_ThrowOnErrorDeserializing() { }

	public bool get_ThrowOnErrorSerializing() { }

	public override void set_DefaultValue(object value) { }

	public override void set_IsReadOnly(bool value) { }

	public override void set_Name(string value) { }

	public override void set_PropertyType(Type value) { }

	public override void set_Provider(SettingsProvider value) { }

	public override void set_SerializeAs(SettingsSerializeAs value) { }

	public void set_ThrowOnErrorDeserializing(bool value) { }

	public void set_ThrowOnErrorSerializing(bool value) { }

}


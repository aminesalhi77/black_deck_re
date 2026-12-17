namespace UnityEngine.Localization.PropertyVariants.TrackedProperties;

[Nullable(0)]
[NullableContext(1)]
public class UnityObjectProperty : ITrackedPropertyValue<Object>, ITrackedProperty, ISerializationCallbackReceiver
{
	[NullableContext(0)]
	public class LocaleIdentifierValuePair
	{
		public LocaleIdentifier localeIdentifier; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public LazyLoadReference<Object> value; //Field offset: 0x20

		public LocaleIdentifierValuePair() { }

	}

	[SerializeField]
	private string m_PropertyPath; //Field offset: 0x10
	[SerializeField]
	private string m_TypeString; //Field offset: 0x18
	[SerializeField]
	private List<LocaleIdentifierValuePair> m_VariantData; //Field offset: 0x20
	internal Dictionary<LocaleIdentifier, LocaleIdentifierValuePair> m_VariantLookup; //Field offset: 0x28
	[CompilerGenerated]
	private Type <PropertyType>k__BackingField; //Field offset: 0x30

	public override string PropertyPath
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Type PropertyType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public UnityObjectProperty() { }

	public override string get_PropertyPath() { }

	[CompilerGenerated]
	public Type get_PropertyType() { }

	public override bool GetValue(LocaleIdentifier localeIdentifier, out object foundValue) { }

	public override bool GetValue(LocaleIdentifier localeIdentifier, LocaleIdentifier fallback, out object foundValue) { }

	public override bool HasVariant(LocaleIdentifier localeIdentifier) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public void RemoveVariant(LocaleIdentifier localeIdentifier) { }

	public override void set_PropertyPath(string value) { }

	[CompilerGenerated]
	public void set_PropertyType(Type value) { }

	public override void SetValue(LocaleIdentifier localeIdentifier, object newValue) { }

}


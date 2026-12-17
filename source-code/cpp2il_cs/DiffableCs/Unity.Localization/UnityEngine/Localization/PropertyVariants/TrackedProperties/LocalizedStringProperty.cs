namespace UnityEngine.Localization.PropertyVariants.TrackedProperties;

[Nullable(0)]
[NullableContext(1)]
public class LocalizedStringProperty : ITrackedProperty
{
	[SerializeField]
	private LocalizedString m_Localized; //Field offset: 0x10
	[SerializeField]
	private string m_PropertyPath; //Field offset: 0x18

	public LocalizedString LocalizedString
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override string PropertyPath
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LocalizedStringProperty() { }

	public LocalizedString get_LocalizedString() { }

	public override string get_PropertyPath() { }

	public override bool HasVariant(LocaleIdentifier localeIdentifier) { }

	public void set_LocalizedString(LocalizedString value) { }

	public override void set_PropertyPath(string value) { }

}


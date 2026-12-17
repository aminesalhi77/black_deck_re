namespace UnityEngine.Localization.Metadata;

[Metadata(AllowedTypes = MetadataType::Locale (1))]
[Nullable(0)]
[NullableContext(1)]
public class FallbackLocale : IMetadata
{
	[SerializeField]
	private Locale m_Locale; //Field offset: 0x10

	public Locale Locale
	{
		 get { } //Length: 8
		 set { } //Length: 76
	}

	public FallbackLocale() { }

	public FallbackLocale(Locale fallback) { }

	public Locale get_Locale() { }

	private bool IsCyclic(Locale locale) { }

	public void set_Locale(Locale value) { }

}


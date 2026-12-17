namespace UnityEngine.Localization.Platform.Android;

[DisplayName("Android Round Icon Info", null)]
[Metadata(AllowedTypes = MetadataType::LocalizationSettings (256), AllowMultiple = False, MenuItem = "Android/Round Icon")]
[Nullable(0)]
[NullableContext(1)]
public class RoundIconsInfo : IMetadata
{
	[SerializeField]
	private LocalizedTexture m_Round_idpi; //Field offset: 0x10
	[SerializeField]
	private LocalizedTexture m_Round_mdpi; //Field offset: 0x18
	[SerializeField]
	private LocalizedTexture m_Round_hdpi; //Field offset: 0x20
	[SerializeField]
	private LocalizedTexture m_Round_xhdpi; //Field offset: 0x28
	[SerializeField]
	private LocalizedTexture m_Round_xxhdpi; //Field offset: 0x30
	[SerializeField]
	private LocalizedTexture m_Round_xxxhdpi; //Field offset: 0x38
	internal List<LocalizedTexture> RoundIcons; //Field offset: 0x40

	public LocalizedTexture RoundHdpi
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LocalizedTexture RoundIdpi
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LocalizedTexture RoundMdpi
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LocalizedTexture RoundXhdpi
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LocalizedTexture RoundXXHdpi
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LocalizedTexture RoundXXXHdpi
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RoundIconsInfo() { }

	public LocalizedTexture get_RoundHdpi() { }

	public LocalizedTexture get_RoundIdpi() { }

	public LocalizedTexture get_RoundMdpi() { }

	public LocalizedTexture get_RoundXhdpi() { }

	public LocalizedTexture get_RoundXXHdpi() { }

	public LocalizedTexture get_RoundXXXHdpi() { }

	internal void RefreshRoundIcons() { }

	public void set_RoundHdpi(LocalizedTexture value) { }

	public void set_RoundIdpi(LocalizedTexture value) { }

	public void set_RoundMdpi(LocalizedTexture value) { }

	public void set_RoundXhdpi(LocalizedTexture value) { }

	public void set_RoundXXHdpi(LocalizedTexture value) { }

	public void set_RoundXXXHdpi(LocalizedTexture value) { }

}


namespace BlackDeck.Assets;

[Nullable(0)]
[NullableContext(1)]
public class ConfigDownloadGroup : IConfigDownloadGroup
{
	[SerializeField]
	private string tag; //Field offset: 0x10
	[SerializeField]
	private bool isNotDownload; //Field offset: 0x18
	[SerializeField]
	private int priority; //Field offset: 0x1C
	[SerializeField]
	private int openRank; //Field offset: 0x20
	[Nullable(2)]
	[SerializeField]
	private string language; //Field offset: 0x28
	[SerializeField]
	private bool isDynamic; //Field offset: 0x30
	[SerializeField]
	private List<AssetReferenceT`1<SpriteAtlas>> atlases; //Field offset: 0x38
	[SerializeField]
	private AssetReferenceT<TMP_SpriteAsset> fontSprite; //Field offset: 0x40
	[SerializeField]
	private AssetReferenceT<TMP_FontAsset> font; //Field offset: 0x48

	public override IReadOnlyList<AssetReferenceT`1<SpriteAtlas>> Atlases
	{
		 get { } //Length: 8
	}

	public override AssetReferenceT<TMP_FontAsset> Font
	{
		 get { } //Length: 8
	}

	public override AssetReferenceT<TMP_SpriteAsset> FontSprite
	{
		 get { } //Length: 8
	}

	public bool IsDynamic
	{
		 get { } //Length: 8
	}

	public override bool IsNotDownload
	{
		 get { } //Length: 8
	}

	[Nullable(2)]
	public override string Language
	{
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public override int OpenRank
	{
		 get { } //Length: 8
	}

	public override int Priority
	{
		 get { } //Length: 8
	}

	public override string Tag
	{
		 get { } //Length: 8
	}

	public ConfigDownloadGroup(string tag, int priority, int openRank) { }

	public override IReadOnlyList<AssetReferenceT`1<SpriteAtlas>> get_Atlases() { }

	public override AssetReferenceT<TMP_FontAsset> get_Font() { }

	public override AssetReferenceT<TMP_SpriteAsset> get_FontSprite() { }

	public bool get_IsDynamic() { }

	public override bool get_IsNotDownload() { }

	[NullableContext(2)]
	public override string get_Language() { }

	public override int get_OpenRank() { }

	public override int get_Priority() { }

	public override string get_Tag() { }

}


namespace BlackDeck;

[NullableContext(1)]
public interface IConfigDownloadGroup
{

	public IReadOnlyList<AssetReferenceT`1<SpriteAtlas>> Atlases
	{
		 get { } //Length: 0
	}

	public AssetReferenceT<TMP_FontAsset> Font
	{
		 get { } //Length: 0
	}

	public AssetReferenceT<TMP_SpriteAsset> FontSprite
	{
		 get { } //Length: 0
	}

	public bool IsNotDownload
	{
		 get { } //Length: 0
	}

	[Nullable(2)]
	public string Language
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	public int OpenRank
	{
		 get { } //Length: 0
	}

	public int Priority
	{
		 get { } //Length: 0
	}

	public string Tag
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<AssetReferenceT`1<SpriteAtlas>> get_Atlases() { }

	public AssetReferenceT<TMP_FontAsset> get_Font() { }

	public AssetReferenceT<TMP_SpriteAsset> get_FontSprite() { }

	public bool get_IsNotDownload() { }

	[NullableContext(2)]
	public string get_Language() { }

	public int get_OpenRank() { }

	public int get_Priority() { }

	public string get_Tag() { }

}


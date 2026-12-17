namespace BlackDeck.Assets;

[Nullable(0)]
[NullableContext(1)]
internal class TextureData : ITextureData
{
	private Texture2D _texture; //Field offset: 0x10
	private Sprite _sprite; //Field offset: 0x18
	private readonly bool _isGenerated; //Field offset: 0x20

	public override Sprite GetSprite
	{
		 get { } //Length: 8
	}

	public override Texture2D GetTexture
	{
		 get { } //Length: 8
	}

	public TextureData(Texture2D texture, Sprite sprite) { }

	public override void Destroy() { }

	public override Sprite get_GetSprite() { }

	public override Texture2D get_GetTexture() { }

}


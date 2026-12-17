namespace BlackDeck;

[NullableContext(1)]
public interface ITextureData
{

	public Sprite GetSprite
	{
		 get { } //Length: 0
	}

	public Texture2D GetTexture
	{
		 get { } //Length: 0
	}

	public void Destroy() { }

	public Sprite get_GetSprite() { }

	public Texture2D get_GetTexture() { }

}


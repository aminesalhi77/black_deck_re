using UnityEngine;

namespace BlackDeck.Assets;

internal class TextureData : ITextureData
{
	private Texture2D _texture;

	private Sprite _sprite;

	private readonly bool _isGenerated;

	public Texture2D GetTexture => null;

	public Sprite GetSprite => null;

	public TextureData(Texture2D texture, Sprite sprite)
	{
	}

	public void Destroy()
	{
	}
}

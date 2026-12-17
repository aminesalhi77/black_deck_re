using UnityEngine;

namespace BlackDeck;

public interface ITextureData
{
	Texture2D GetTexture { get; }

	Sprite GetSprite { get; }

	void Destroy();
}

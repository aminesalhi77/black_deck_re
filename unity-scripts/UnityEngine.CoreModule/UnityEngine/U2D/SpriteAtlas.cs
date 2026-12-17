using UnityEngine.Bindings;

namespace UnityEngine.U2D;

[NativeType(Header = "Runtime/2D/SpriteAtlas/SpriteAtlas.h")]
[NativeHeader("Runtime/Graphics/SpriteFrame.h")]
public class SpriteAtlas : Object
{
	public bool isVariant
	{
		[NativeMethod("IsVariant")]
		get
		{
			return false;
		}
	}

	public string tag => null;

	public int spriteCount => 0;

	public bool CanBindTo([NotNull("ArgumentNullException")] Sprite sprite)
	{
		return false;
	}

	public Sprite GetSprite(string name)
	{
		return null;
	}

	public int GetSprites(Sprite[] sprites)
	{
		return 0;
	}

	public int GetSprites(Sprite[] sprites, string name)
	{
		return 0;
	}

	private int GetSpritesScripting([Unmarshalled] Sprite[] sprites)
	{
		return 0;
	}

	private int GetSpritesWithNameScripting([Unmarshalled] Sprite[] sprites, string name)
	{
		return 0;
	}
}

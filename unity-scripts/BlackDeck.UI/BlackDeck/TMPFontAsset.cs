using BlackDeck.Config;
using TMPro;

namespace BlackDeck;

public readonly struct TMPFontAsset(TMP_FontAsset fontAsset) : IFontAsset
{
	private readonly TMP_FontAsset _fontAsset = null;

	public bool HasCharacter(char character, bool searchFallbacks = false, bool tryAddCharacter = false)
	{
		return false;
	}
}

namespace BlackDeck.Config;

public interface IFontAsset
{
	bool HasCharacter(char character, bool searchFallbacks = false, bool tryAddCharacter = false);
}

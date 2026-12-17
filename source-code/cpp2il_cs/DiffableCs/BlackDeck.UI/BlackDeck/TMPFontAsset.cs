namespace BlackDeck;

[IsReadOnly]
public struct TMPFontAsset : IFontAsset
{
	[Nullable(1)]
	private readonly TMP_FontAsset _fontAsset; //Field offset: 0x0

	[NullableContext(1)]
	public TMPFontAsset(TMP_FontAsset fontAsset) { }

	public override bool HasCharacter(char character, bool searchFallbacks = false, bool tryAddCharacter = false) { }

}


namespace BlackDeck;

[NullableContext(1)]
public interface ITMProAddressable : IModule
{

	public bool HasCharacters(string text) { }

	public void InitLocalMock(bool force = false) { }

	public UniTask InitRemoteFont(AssetReferenceT<TMP_FontAsset> font, CancellationToken token) { }

	public UniTask InitRemoteFontSprite(AssetReferenceT<TMP_SpriteAsset> fontSprite, CancellationToken token) { }

	public void RemoveLocalMock() { }

}


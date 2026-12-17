using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine.AddressableAssets;

namespace BlackDeck;

public interface ITMProAddressable : IModule
{
	void InitLocalMock(bool force = false);

	UniTask InitRemoteFontSprite(AssetReferenceT<TMP_SpriteAsset> fontSprite, CancellationToken token);

	UniTask InitRemoteFont(AssetReferenceT<TMP_FontAsset> font, CancellationToken token);

	void RemoveLocalMock();

	bool HasCharacters(string text);
}

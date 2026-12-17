using System.Collections.Generic;
using TMPro;
using UnityEngine.AddressableAssets;
using UnityEngine.U2D;

namespace BlackDeck;

public interface IConfigDownloadGroup
{
	string Tag { get; }

	bool IsNotDownload { get; }

	int Priority { get; }

	string? Language { get; }

	int OpenRank { get; }

	IReadOnlyList<AssetReferenceT<SpriteAtlas>> Atlases { get; }

	AssetReferenceT<TMP_SpriteAsset> FontSprite { get; }

	AssetReferenceT<TMP_FontAsset> Font { get; }
}

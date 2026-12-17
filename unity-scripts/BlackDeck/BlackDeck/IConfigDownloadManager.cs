using System.Collections.Generic;
using TMPro;
using UnityEngine.AddressableAssets;
using UnityEngine.U2D;

namespace BlackDeck;

public interface IConfigDownloadManager
{
	HashSet<string> GetTags(string language);

	IReadOnlyList<string> GetDynamicTags(string language);

	IReadOnlyList<string> GetMustAwaitTags(int currentRank, string language);

	int GetPriority(string tag);

	(IReadOnlyList<AssetReferenceT<SpriteAtlas>>, AssetReferenceT<TMP_SpriteAsset>, AssetReferenceT<TMP_FontAsset>) GetReferences(string tag);

	void ReleaseAtlases();
}

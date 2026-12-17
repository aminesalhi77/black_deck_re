using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.U2D;

namespace BlackDeck.Assets;

[CreateAssetMenu(fileName = "DownloadManager", menuName = "ScriptableObject/Configs/DownloadManager", order = 0)]
public class ConfigDownloadManager : ScriptableObject, IConfigDownloadManager
{
	[SerializeField]
	private List<ConfigDownloadGroup> groups;

	private Dictionary<string, int>? _tagPriorities;

	public HashSet<string> GetTags(string language)
	{
		return null;
	}

	public IReadOnlyList<string> GetDynamicTags(string language)
	{
		return null;
	}

	public IReadOnlyList<string> GetMustAwaitTags(int currentRank, string language)
	{
		return null;
	}

	public int GetPriority(string tag)
	{
		return 0;
	}

	public (IReadOnlyList<AssetReferenceT<SpriteAtlas>>, AssetReferenceT<TMP_SpriteAsset>, AssetReferenceT<TMP_FontAsset>) GetReferences(string tag)
	{
		return default;
	}

	public void ReleaseAtlases()
	{
	}
}

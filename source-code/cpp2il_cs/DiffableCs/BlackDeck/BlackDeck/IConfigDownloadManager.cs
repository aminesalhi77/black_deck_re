namespace BlackDeck;

[NullableContext(1)]
public interface IConfigDownloadManager
{

	public IReadOnlyList<String> GetDynamicTags(string language) { }

	public IReadOnlyList<String> GetMustAwaitTags(int currentRank, string language) { }

	public int GetPriority(string tag) { }

	public ValueTuple<IReadOnlyList`1<AssetReferenceT`1<SpriteAtlas>>, AssetReferenceT`1<TMP_SpriteAsset>, AssetReferenceT`1<TMP_FontAsset>> GetReferences(string tag) { }

	public HashSet<String> GetTags(string language) { }

	public void ReleaseAtlases() { }

}


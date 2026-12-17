namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigCache
{
	private readonly FileCache _fileCache; //Field offset: 0x10

	public ConfigCache() { }

	public void Clear(IEnumerable<String> excludeHashes) { }

	public bool HasData(string name, string hash) { }

	public EntityPack LoadPack(string name, string hash) { }

	public void SavePack(EntityPack entityPack, string name, string hash) { }

	public bool TryGetValue(string name, string hash, out EntityPack entityPack) { }

}


using System.Collections.Generic;
using Core5;

namespace BlackDeck.Config;

public class ConfigCache
{
	private readonly FileCache _fileCache;

	public void Clear(IEnumerable<string> excludeHashes)
	{
	}

	public bool HasData(string name, string? hash)
	{
		return false;
	}

	public bool TryGetValue(string name, string? hash, out EntityPack entityPack)
	{
		entityPack = null;
		return false;
	}

	public EntityPack LoadPack(string name, string? hash)
	{
		return null;
	}

	public void SavePack(EntityPack entityPack, string name, string? hash)
	{
	}
}

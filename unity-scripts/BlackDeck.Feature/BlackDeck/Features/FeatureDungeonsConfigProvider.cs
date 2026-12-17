using System.Collections.Generic;

namespace BlackDeck.Features;

public class FeatureDungeonsConfigProvider : IFeatureDungeonsConfigProvider
{
	private readonly IConfig _config;

	private IConfigDungeonChapter? _dungeonFactionsAll;

	private List<IConfigDungeonChapter>? _chaptersForMap;

	private List<IConfigDungeonChapter>? _chapterFactions;

	public FeatureDungeonsConfigProvider(IConfig config)
	{
	}

	public IReadOnlyList<IConfigDungeonChapter> GetChaptersAll()
	{
		return null;
	}

	public IReadOnlyList<IConfigDungeonChapter> GetChaptersForMap()
	{
		return null;
	}

	public IConfigDungeonChapter GetChapterFactionsAll()
	{
		return null;
	}

	public IReadOnlyList<IConfigDungeonChapter> GetChapterFactions()
	{
		return null;
	}
}

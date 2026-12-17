using System.Collections.Generic;

namespace BlackDeck;

public interface IFeatureDungeonsConfigProvider
{
	IReadOnlyList<IConfigDungeonChapter> GetChaptersAll();

	IReadOnlyList<IConfigDungeonChapter> GetChaptersForMap();

	IConfigDungeonChapter GetChapterFactionsAll();

	IReadOnlyList<IConfigDungeonChapter> GetChapterFactions();
}

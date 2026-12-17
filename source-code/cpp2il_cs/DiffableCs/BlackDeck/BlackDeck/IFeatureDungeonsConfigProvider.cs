namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureDungeonsConfigProvider
{

	public IReadOnlyList<IConfigDungeonChapter> GetChapterFactions() { }

	public IConfigDungeonChapter GetChapterFactionsAll() { }

	public IReadOnlyList<IConfigDungeonChapter> GetChaptersAll() { }

	public IReadOnlyList<IConfigDungeonChapter> GetChaptersForMap() { }

}


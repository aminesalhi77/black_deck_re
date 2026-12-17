namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureDungeons : IFeature
{

	public bool IsDungeonFactionsLocked
	{
		 get { } //Length: 0
	}

	public void DisableAlert(bool isAllFactions) { }

	public bool get_IsDungeonFactionsLocked() { }

	public IConfigDungeonChapter GetChapter(int index) { }

	public IReadOnlyList<IConfigDungeonChapter> GetChapterFactions() { }

	public IConfigDungeonChapter GetChapterFactionsAll() { }

	public int GetChapterIndex(IConfigDungeonChapter chapter) { }

	public IReadOnlyList<IConfigDungeonChapter> GetChaptersAll() { }

	public IReadOnlyList<IConfigDungeonChapter> GetChaptersForMap() { }

	public List<String> GetDungeonAllDecks() { }

	public string GetDungeonDeckId(IConfigDungeonChapter chapter) { }

	public DateTime GetFactionsDungeonShopRefreshTime() { }

	public bool IsAlert(bool isAllFactions) { }

	[NullableContext(2)]
	public bool IsDungeonOwnDeck(IConfigDungeonChapter chapter) { }

	public void OpenDungeonHubWindow() { }

	public void OpenDungeonNoEnergyPopUp(IConfigDungeonChapter chapter) { }

	public void OpenFactionDungeonShop() { }

	public void OpenFactionDungeonsRulesPopUp() { }

	public void ShowLockedDungeonInfo(RectTransform rect) { }

}


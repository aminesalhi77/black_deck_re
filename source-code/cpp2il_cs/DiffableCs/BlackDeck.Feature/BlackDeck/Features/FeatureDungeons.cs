namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureDungeons : FeatureBase, IFeatureDungeons, IFeature
{
	private IUI _ui; //Field offset: 0x10
	private IFeatureDungeonsConfigProvider _configProvider; //Field offset: 0x18
	private IFeatureDungeonsDataProvider _dataProvider; //Field offset: 0x20

	public override bool IsDungeonFactionsLocked
	{
		 get { } //Length: 292
	}

	public FeatureDungeons() { }

	public override void DisableAlert(bool isAllFactions) { }

	public override bool get_IsDungeonFactionsLocked() { }

	public override IConfigDungeonChapter GetChapter(int index) { }

	public override IReadOnlyList<IConfigDungeonChapter> GetChapterFactions() { }

	public override IConfigDungeonChapter GetChapterFactionsAll() { }

	public override int GetChapterIndex(IConfigDungeonChapter chapter) { }

	public override IReadOnlyList<IConfigDungeonChapter> GetChaptersAll() { }

	public override IReadOnlyList<IConfigDungeonChapter> GetChaptersForMap() { }

	public override List<String> GetDungeonAllDecks() { }

	public override string GetDungeonDeckId(IConfigDungeonChapter chapter) { }

	public override DateTime GetFactionsDungeonShopRefreshTime() { }

	public override bool IsAlert(bool isAllFactions) { }

	[NullableContext(2)]
	public override bool IsDungeonOwnDeck(IConfigDungeonChapter chapter) { }

	public virtual void OnInitialized() { }

	public override void OpenDungeonHubWindow() { }

	public override void OpenDungeonNoEnergyPopUp(IConfigDungeonChapter chapter) { }

	public override void OpenFactionDungeonShop() { }

	public override void OpenFactionDungeonsRulesPopUp() { }

	public override void ShowLockedDungeonInfo(RectTransform rect) { }

}


namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureCampaign : FeatureBase, IFeatureCampaign, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelProgressCampaign, Int32> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <get_CollectedStarsAmount>b__7_0(IDataModelProgressCampaign level) { }

	}

	[CompilerGenerated]
	private Action<Int32> DifficultyChanged; //Field offset: 0x10
	private readonly List<IFeatureCampaignChapter> _chapters; //Field offset: 0x18
	[CompilerGenerated]
	private bool <NewEpisodeUnlocked>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <MaxReachedLevelZeroBase>k__BackingField; //Field offset: 0x24
	private int _currentLevel; //Field offset: 0x28
	private int _currentEpisode; //Field offset: 0x2C
	private int _currentDifficulty; //Field offset: 0x30
	private bool _isFirstCheck; //Field offset: 0x34

	public event Action<Int32> DifficultyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override int CollectedStarsAmount
	{
		 get { } //Length: 512
	}

	public override int CurrentDifficulty
	{
		 get { } //Length: 572
	}

	public override int CurrentEpisode
	{
		 get { } //Length: 8
		 set { } //Length: 740
	}

	public override int CurrentLevel
	{
		 get { } //Length: 8
		 set { } //Length: 744
	}

	public override int LastCampaignEpisodeEntered
	{
		 get { } //Length: 296
		 set { } //Length: 1260
	}

	public override int LastCampaignLevelEntered
	{
		 get { } //Length: 296
		 set { } //Length: 628
	}

	public override int LevelProgressCount
	{
		 get { } //Length: 408
	}

	public private override int MaxReachedLevelZeroBase
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override bool NewEpisodeUnlocked
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public FeatureCampaign() { }

	[CompilerGenerated]
	public void add_DifficultyChanged(Action<Int32> value) { }

	public override int CalcMaxLevelForDiff(int diff) { }

	public override void ClearChaptersMigrate() { }

	public override int CountAliveCards(IReadOnlyList<IBattleCard> cards) { }

	private void CreateChapters() { }

	public override int EpisodeAndLevelToNum(int episodeNum, int levelNum) { }

	public override int get_CollectedStarsAmount() { }

	public override int get_CurrentDifficulty() { }

	public override int get_CurrentEpisode() { }

	public override int get_CurrentLevel() { }

	public override int get_LastCampaignEpisodeEntered() { }

	public override int get_LastCampaignLevelEntered() { }

	public override int get_LevelProgressCount() { }

	[CompilerGenerated]
	public override int get_MaxReachedLevelZeroBase() { }

	[CompilerGenerated]
	public override bool get_NewEpisodeUnlocked() { }

	public override int GetLastLevelInChapter(int episode) { }

	[NullableContext(0)]
	public override ValueTuple<Int32, Int32> GetLevelInfo(int level) { }

	public override int GetLevelStarts(int levelNum) { }

	public override int GetLevelStatus(int episodeNum, int levelNum) { }

	public override int GetLevelWins(int levelNum, int difficult) { }

	private int GetMaxReachedEpisode(Difficult difficult = 0) { }

	public override int GetWins(int level, int episode, int difficult) { }

	public override bool IsChapterComplete(int chapterNum, Difficult diff) { }

	public override void LevelNumToEpisodeAndLevel(int level, ref int episodeNum, ref int levelNum, ref int lastLevelInEpisode) { }

	public override void LevelsProgressUpdate() { }

	private int MaxReachedLevelZeroBaseCalc() { }

	[CompilerGenerated]
	public void remove_DifficultyChanged(Action<Int32> value) { }

	public override void set_CurrentEpisode(int value) { }

	public override void set_CurrentLevel(int value) { }

	public override void set_LastCampaignEpisodeEntered(int value) { }

	public override void set_LastCampaignLevelEntered(int value) { }

	[CompilerGenerated]
	private void set_MaxReachedLevelZeroBase(int value) { }

	[CompilerGenerated]
	public override void set_NewEpisodeUnlocked(bool value) { }

	public override int StarsByCards(int aliveCards, IConfigCampaignStage stageData) { }

	private void UpdateLevels(IReadOnlyList<IDataModelProgressCampaign> levelsAll) { }

}


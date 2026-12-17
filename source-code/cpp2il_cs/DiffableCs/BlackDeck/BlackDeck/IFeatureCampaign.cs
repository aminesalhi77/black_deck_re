namespace BlackDeck;

public interface IFeatureCampaign : IFeature
{

	public int CollectedStarsAmount
	{
		 get { } //Length: 0
	}

	public int CurrentDifficulty
	{
		 get { } //Length: 0
	}

	public int CurrentEpisode
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int CurrentLevel
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int LastCampaignEpisodeEntered
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int LastCampaignLevelEntered
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int LevelProgressCount
	{
		 get { } //Length: 0
	}

	public int MaxReachedLevelZeroBase
	{
		 get { } //Length: 0
	}

	public bool NewEpisodeUnlocked
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int CalcMaxLevelForDiff(int diff) { }

	public void ClearChaptersMigrate() { }

	[NullableContext(1)]
	public int CountAliveCards(IReadOnlyList<IBattleCard> cards) { }

	public int EpisodeAndLevelToNum(int episodeNum, int levelNum) { }

	public int get_CollectedStarsAmount() { }

	public int get_CurrentDifficulty() { }

	public int get_CurrentEpisode() { }

	public int get_CurrentLevel() { }

	public int get_LastCampaignEpisodeEntered() { }

	public int get_LastCampaignLevelEntered() { }

	public int get_LevelProgressCount() { }

	public int get_MaxReachedLevelZeroBase() { }

	public bool get_NewEpisodeUnlocked() { }

	public int GetLastLevelInChapter(int chapter) { }

	public ValueTuple<Int32, Int32> GetLevelInfo(int level) { }

	public int GetLevelStarts(int levelNum) { }

	public int GetLevelStatus(int episodeNum, int levelNum) { }

	public int GetLevelWins(int levelNum, int difficult) { }

	public int GetWins(int level, int episode, int difficult) { }

	public bool IsChapterComplete(int chapterNum, Difficult diff) { }

	public void LevelNumToEpisodeAndLevel(int level, ref int episodeNum, ref int levelNum, ref int lastLevelInEpisode) { }

	public void LevelsProgressUpdate() { }

	public void set_CurrentEpisode(int value) { }

	public void set_CurrentLevel(int value) { }

	public void set_LastCampaignEpisodeEntered(int value) { }

	public void set_LastCampaignLevelEntered(int value) { }

	public void set_NewEpisodeUnlocked(bool value) { }

	[NullableContext(1)]
	public int StarsByCards(int aliveCards, IConfigCampaignStage stageData) { }

}


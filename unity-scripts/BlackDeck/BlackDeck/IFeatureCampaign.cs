using System.Collections.Generic;

namespace BlackDeck;

public interface IFeatureCampaign : IFeature
{
	int LastCampaignEpisodeEntered { get; set; }

	int LastCampaignLevelEntered { get; set; }

	int CollectedStarsAmount { get; }

	int CurrentLevel { get; set; }

	int CurrentEpisode { get; set; }

	int CurrentDifficulty { get; }

	bool NewEpisodeUnlocked { get; set; }

	int MaxReachedLevelZeroBase { get; }

	int LevelProgressCount { get; }

	int StarsByCards(int aliveCards, IConfigCampaignStage stageData);

	int CountAliveCards(IReadOnlyList<IBattleCard> cards);

	int GetLastLevelInChapter(int chapter);

	bool IsChapterComplete(int chapterNum, ConfigEnums.Difficult diff);

	int GetLevelStatus(int episodeNum, int levelNum);

	int GetLevelStarts(int levelNum);

	int GetLevelWins(int levelNum, int difficult);

	int EpisodeAndLevelToNum(int episodeNum, int levelNum);

	int GetWins(int level, int episode, int difficult);

	(int, int) GetLevelInfo(int level);

	void LevelsProgressUpdate();

	void ClearChaptersMigrate();

	void LevelNumToEpisodeAndLevel(int level, ref int episodeNum, ref int levelNum, ref int lastLevelInEpisode);

	int CalcMaxLevelForDiff(int diff);
}

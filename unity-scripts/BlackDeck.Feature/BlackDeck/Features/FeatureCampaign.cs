using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackDeck.Features;

public class FeatureCampaign : FeatureBase, IFeatureCampaign, IFeature
{
	[CompilerGenerated]
	private Action<int> m_DifficultyChanged;

	private readonly List<IFeatureCampaignChapter> _chapters;

	private int _currentLevel;

	private int _currentEpisode;

	private int _currentDifficulty;

	private bool _isFirstCheck;

	public int LastCampaignEpisodeEntered
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int LastCampaignLevelEntered
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int CollectedStarsAmount => 0;

	public int CurrentLevel
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int CurrentEpisode
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int CurrentDifficulty => 0;

	public bool NewEpisodeUnlocked { get; set; }

	public int LevelProgressCount => 0;

	public int MaxReachedLevelZeroBase { get; private set; }

	public event Action<int> DifficultyChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public int StarsByCards(int aliveCards, IConfigCampaignStage stageData)
	{
		return 0;
	}

	public int CountAliveCards(IReadOnlyList<IBattleCard> cards)
	{
		return 0;
	}

	public int GetLastLevelInChapter(int episode)
	{
		return 0;
	}

	public int GetLevelStatus(int episodeNum, int levelNum)
	{
		return 0;
	}

	public int GetLevelStarts(int levelNum)
	{
		return 0;
	}

	public int GetLevelWins(int levelNum, int difficult)
	{
		return 0;
	}

	public int GetWins(int level, int episode, int difficult)
	{
		return 0;
	}

	public (int, int) GetLevelInfo(int level)
	{
		return default;
	}

	public int EpisodeAndLevelToNum(int episodeNum, int levelNum)
	{
		return 0;
	}

	public void LevelNumToEpisodeAndLevel(int level, ref int episodeNum, ref int levelNum, ref int lastLevelInEpisode)
	{
	}

	private int MaxReachedLevelZeroBaseCalc()
	{
		return 0;
	}

	public void LevelsProgressUpdate()
	{
	}

	public void ClearChaptersMigrate()
	{
	}

	private void CreateChapters()
	{
	}

	private void UpdateLevels(IReadOnlyList<IDataModelProgressCampaign> levelsAll)
	{
	}

	private int GetMaxReachedEpisode(ConfigEnums.Difficult difficult = ConfigEnums.Difficult.Normal)
	{
		return 0;
	}

	public bool IsChapterComplete(int chapterNum, ConfigEnums.Difficult diff)
	{
		return false;
	}

	public int CalcMaxLevelForDiff(int diff)
	{
		return 0;
	}
}

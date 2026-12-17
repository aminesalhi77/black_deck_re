using System.Collections.Generic;

namespace BlackDeck.Features;

internal class FeatureCampaignChapter : IFeatureCampaignChapter
{
	private readonly bool[] _isComplete;

	private readonly bool _isLast;

	private readonly bool[] _isReached;

	private readonly List<IDataModelProgressCampaign> _levelProgresses;

	private IFeatureCampaign featureCampaign;

	public IReadOnlyList<IDataModelProgressCampaign> LevelProgress => null;

	public FeatureCampaignChapter(List<IDataModelProgressCampaign> levelProgresses, bool isLast)
	{
	}

	public void UpdateLevels(IReadOnlyList<IDataModelProgressCampaign> levelProgresses)
	{
	}

	private void CalculateIsComplete()
	{
	}

	public void CalculateIsReached(int chapterID)
	{
	}

	public bool IsComplete(ConfigEnums.Difficult difficult)
	{
		return false;
	}

	public bool IsReached(ConfigEnums.Difficult difficult)
	{
		return false;
	}

	public bool IsLast()
	{
		return false;
	}
}

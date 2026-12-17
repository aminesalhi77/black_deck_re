namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureCampaignChapter
{

	public IReadOnlyList<IDataModelProgressCampaign> LevelProgress
	{
		 get { } //Length: 0
	}

	public void CalculateIsReached(int i) { }

	public IReadOnlyList<IDataModelProgressCampaign> get_LevelProgress() { }

	public bool IsComplete(Difficult difficult) { }

	public bool IsLast() { }

	public bool IsReached(Difficult difficult) { }

	public void UpdateLevels(IReadOnlyList<IDataModelProgressCampaign> levelProgresses) { }

}


namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
internal class FeatureCampaignChapter : IFeatureCampaignChapter
{
	private readonly Boolean[] _isComplete; //Field offset: 0x10
	private readonly bool _isLast; //Field offset: 0x18
	private readonly Boolean[] _isReached; //Field offset: 0x20
	private readonly List<IDataModelProgressCampaign> _levelProgresses; //Field offset: 0x28
	private IFeatureCampaign featureCampaign; //Field offset: 0x30

	public override IReadOnlyList<IDataModelProgressCampaign> LevelProgress
	{
		 get { } //Length: 8
	}

	public FeatureCampaignChapter(List<IDataModelProgressCampaign> levelProgresses, bool isLast) { }

	private void CalculateIsComplete() { }

	public override void CalculateIsReached(int chapterID) { }

	public override IReadOnlyList<IDataModelProgressCampaign> get_LevelProgress() { }

	public override bool IsComplete(Difficult difficult) { }

	public override bool IsLast() { }

	public override bool IsReached(Difficult difficult) { }

	public override void UpdateLevels(IReadOnlyList<IDataModelProgressCampaign> levelProgresses) { }

}


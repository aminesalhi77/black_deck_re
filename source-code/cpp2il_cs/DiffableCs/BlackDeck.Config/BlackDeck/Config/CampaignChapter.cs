namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "Chapter", menuName = "ScriptableObject/Campaign/Chapter", order = 41)]
[Nullable(0)]
[NullableContext(1)]
internal class CampaignChapter : BaseConfig, IConfigCampaignChapter
{
	[Header("Chapter")]
	[SerializeField]
	private bool complete; //Field offset: 0x18
	[SerializeField]
	[Space]
	private string background; //Field offset: 0x20
	[SerializeField]
	private string imageMapID; //Field offset: 0x28
	[SerializeField]
	private string chapterBannerID; //Field offset: 0x30
	[SerializeField]
	[Space]
	private List<Int32> levelsID; //Field offset: 0x38

	public override string Background
	{
		 get { } //Length: 8
	}

	public override string ChapterBannerID
	{
		 get { } //Length: 8
	}

	public override bool Complete
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<Int32> GetLevelsID
	{
		 get { } //Length: 8
	}

	public override string ImageID
	{
		 get { } //Length: 8
	}

	public CampaignChapter() { }

	public override string get_Background() { }

	public override string get_ChapterBannerID() { }

	public override bool get_Complete() { }

	public override IReadOnlyList<Int32> get_GetLevelsID() { }

	public override string get_ImageID() { }

}


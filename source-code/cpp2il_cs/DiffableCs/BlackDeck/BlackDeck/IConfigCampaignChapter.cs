namespace BlackDeck;

[NullableContext(1)]
public interface IConfigCampaignChapter
{

	public string Background
	{
		 get { } //Length: 0
	}

	public string ChapterBannerID
	{
		 get { } //Length: 0
	}

	public bool Complete
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Int32> GetLevelsID
	{
		 get { } //Length: 0
	}

	public string ImageID
	{
		 get { } //Length: 0
	}

	public string get_Background() { }

	public string get_ChapterBannerID() { }

	public bool get_Complete() { }

	public IReadOnlyList<Int32> get_GetLevelsID() { }

	public string get_ImageID() { }

}


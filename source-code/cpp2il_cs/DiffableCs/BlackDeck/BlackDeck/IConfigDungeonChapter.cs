namespace BlackDeck;

[NullableContext(1)]
public interface IConfigDungeonChapter : IConfigCampaignChapter
{

	public IReadOnlyList<String> CardTags
	{
		 get { } //Length: 0
	}

	public ResourceType Energy
	{
		 get { } //Length: 0
	}

	public string HubId
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public Color MapIconColor
	{
		 get { } //Length: 0
	}

	public string MapIconId
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> get_CardTags() { }

	public ResourceType get_Energy() { }

	public string get_HubId() { }

	public string get_Id() { }

	public Color get_MapIconColor() { }

	public string get_MapIconId() { }

}


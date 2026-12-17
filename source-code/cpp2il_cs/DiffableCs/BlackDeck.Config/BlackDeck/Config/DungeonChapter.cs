namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DungeonChapter", menuName = "ScriptableObject/Dungeons/Chapter", order = 41)]
[Nullable(0)]
[NullableContext(1)]
internal class DungeonChapter : CampaignChapter, IConfigDungeonChapter, IConfigCampaignChapter
{
	[SerializeField]
	[Space]
	private string id; //Field offset: 0x40
	[SerializeField]
	private string mapIconId; //Field offset: 0x48
	[SerializeField]
	private Color mapIconColor; //Field offset: 0x50
	[SerializeField]
	internal string hubId; //Field offset: 0x60
	[SerializeField]
	internal List<String> cardTags; //Field offset: 0x68
	[SerializeField]
	internal ResourceType energy; //Field offset: 0x70

	public override IReadOnlyList<String> CardTags
	{
		 get { } //Length: 8
	}

	public override ResourceType Energy
	{
		 get { } //Length: 8
	}

	public override string HubId
	{
		 get { } //Length: 8
	}

	public override string Id
	{
		 get { } //Length: 8
	}

	public override Color MapIconColor
	{
		 get { } //Length: 12
	}

	public override string MapIconId
	{
		 get { } //Length: 8
	}

	public DungeonChapter() { }

	public override IReadOnlyList<String> get_CardTags() { }

	public override ResourceType get_Energy() { }

	public override string get_HubId() { }

	public override string get_Id() { }

	public override Color get_MapIconColor() { }

	public override string get_MapIconId() { }

}


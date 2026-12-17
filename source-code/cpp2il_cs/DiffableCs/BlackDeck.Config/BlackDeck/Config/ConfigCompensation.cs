namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigCompensation : IConfigCompensation
{
	[SerializeField]
	private string letterId; //Field offset: 0x10
	[SerializeField]
	private SerializableDateTimeUtc startDate; //Field offset: 0x18
	[SerializeField]
	private SerializableDateTimeUtc endDate; //Field offset: 0x20
	[SerializeField]
	private ConfigCompensationGlobal globalCompensation; //Field offset: 0x28
	[SerializeField]
	private List<ConfigCompensationCard> cardCompensations; //Field offset: 0x30
	[SerializeField]
	private List<ConfigCompensationSetBonus> setBonusCompensations; //Field offset: 0x38
	[SerializeField]
	private List<ConfigCompensationArtifact> artifactCompensations; //Field offset: 0x40

	public override IReadOnlyList<IConfigCompensationArtifact> ArtifactCompensations
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigCompensationCard> CardCompensations
	{
		 get { } //Length: 8
	}

	public override Nullable<DateTime> EndDate
	{
		 get { } //Length: 108
	}

	public override IConfigCompensationGlobal GlobalCompensation
	{
		 get { } //Length: 8
	}

	public override string LetterId
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigCompensationSetBonus> SetBonusCompensations
	{
		 get { } //Length: 8
	}

	public override Nullable<DateTime> StartDate
	{
		 get { } //Length: 108
	}

	public ConfigCompensation() { }

	public override IReadOnlyList<IConfigCompensationArtifact> get_ArtifactCompensations() { }

	public override IReadOnlyList<IConfigCompensationCard> get_CardCompensations() { }

	public override Nullable<DateTime> get_EndDate() { }

	public override IConfigCompensationGlobal get_GlobalCompensation() { }

	public override string get_LetterId() { }

	public override IReadOnlyList<IConfigCompensationSetBonus> get_SetBonusCompensations() { }

	public override Nullable<DateTime> get_StartDate() { }

}


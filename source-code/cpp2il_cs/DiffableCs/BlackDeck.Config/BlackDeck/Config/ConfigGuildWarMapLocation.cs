namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigGuildWarMapLocation : IConfigGuildWarMapLocation
{
	[FromCsv("$WarMap")]
	[JsonProperty("position")]
	[SerializeField]
	internal GuildWarPosition position; //Field offset: 0x10
	[FromCsv("Localization")]
	[JsonProperty("localization")]
	[SerializeField]
	internal string localization; //Field offset: 0x18
	[FromCsv("CaptureBonus")]
	[JsonProperty("captureBonus")]
	[SerializeField]
	internal int captureBonus; //Field offset: 0x20
	[FromCsv("DefenseSlots")]
	[JsonProperty("defenseSlots")]
	[SerializeField]
	internal int defenseSlots; //Field offset: 0x24
	[FromCsv("IsGods")]
	[JsonProperty("isGods")]
	[SerializeField]
	internal bool isGods; //Field offset: 0x28
	[FromCsv("Prerequisites")]
	[JsonProperty("prerequisites")]
	[SerializeField]
	internal string prerequisites; //Field offset: 0x30
	private List<List`1<GuildWarPosition>> _prerequisitesCache; //Field offset: 0x38

	[JsonIgnore]
	public override int CaptureBonus
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override int DefenseSlots
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override bool IsGods
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override GuildWarPosition Position
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyList<IReadOnlyList`1<GuildWarPosition>> Prerequisites
	{
		 get { } //Length: 872
	}

	public ConfigGuildWarMapLocation() { }

	public override int get_CaptureBonus() { }

	public override int get_DefenseSlots() { }

	public override bool get_IsGods() { }

	public override GuildWarPosition get_Position() { }

	public override IReadOnlyList<IReadOnlyList`1<GuildWarPosition>> get_Prerequisites() { }

}


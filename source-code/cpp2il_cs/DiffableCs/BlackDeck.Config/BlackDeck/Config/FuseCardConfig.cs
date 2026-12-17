namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class FuseCardConfig : IConfigFuseCard
{
	[FromCsv("FusionID")]
	[SerializeField]
	internal string id; //Field offset: 0x10
	[FromCsv("CardID")]
	[SerializeField]
	internal string cardId; //Field offset: 0x18
	[FromCsv("FusionType")]
	[SerializeField]
	internal FuseType fusionType; //Field offset: 0x20
	[FromCsv("MainFusion")]
	[SerializeField]
	internal string mainFusion; //Field offset: 0x28
	[FromCsv("FusionLimit")]
	[SerializeField]
	internal int fusionLimit; //Field offset: 0x30
	[FromCsv("StartTime")]
	[SerializeField]
	internal SerializableDateTimeUtc startTime; //Field offset: 0x38
	[FromCsv("Duration")]
	[SerializeField]
	internal int duration; //Field offset: 0x40
	[FromCsv("MinActiveDay")]
	[SerializeField]
	internal int minActiveDay; //Field offset: 0x44
	[SerializeField]
	internal List<FusionConfigSlots> resourcesList; //Field offset: 0x48

	public override DateTime EndTime
	{
		 get { } //Length: 168
	}

	private override string IConfigFuseCard.CardId
	{
		private get { } //Length: 8
	}

	private override int IConfigFuseCard.FusionLimit
	{
		private get { } //Length: 8
	}

	private override FuseType IConfigFuseCard.FusionType
	{
		private get { } //Length: 8
	}

	private override string IConfigFuseCard.Id
	{
		private get { } //Length: 8
	}

	private override string IConfigFuseCard.MainFusion
	{
		private get { } //Length: 8
	}

	private override IReadOnlyList<IConfigFuseResources> IConfigFuseCard.Slots
	{
		private get { } //Length: 8
	}

	public override int MinActiveDay
	{
		 get { } //Length: 8
	}

	public override DateTime StartTime
	{
		 get { } //Length: 28
	}

	public FuseCardConfig(List<FusionConfigSlots> value) { }

	public override DateTime get_EndTime() { }

	public override int get_MinActiveDay() { }

	public override DateTime get_StartTime() { }

	private override string IConfigFuseCard.get_CardId() { }

	private override int IConfigFuseCard.get_FusionLimit() { }

	private override FuseType IConfigFuseCard.get_FusionType() { }

	private override string IConfigFuseCard.get_Id() { }

	private override string IConfigFuseCard.get_MainFusion() { }

	private override IReadOnlyList<IConfigFuseResources> IConfigFuseCard.get_Slots() { }

}


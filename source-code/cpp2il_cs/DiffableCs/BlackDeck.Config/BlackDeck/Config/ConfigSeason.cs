namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class ConfigSeason : BaseConfig, IConfigSeason, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<String, String> <>9__29_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<String, String> <>9__29_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<String, String> <>9__29_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<String, String> <>9__29_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <OnAfterDeserialize>b__29_0(string x) { }

		[NullableContext(0)]
		internal string <OnAfterDeserialize>b__29_1(string x) { }

		[NullableContext(0)]
		internal string <OnAfterDeserialize>b__29_2(string x) { }

		[NullableContext(0)]
		internal string <OnAfterDeserialize>b__29_3(string x) { }

	}

	[FromCsv("%RelatedEvents")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[SerializeField]
	public String[] relatedEvents; //Field offset: 0x18
	[SerializeField]
	private SeasonCardSchedule seasonCardSchedule; //Field offset: 0x20
	[FromCsv("%NewCards")]
	[SerializeField]
	public String[] newCards; //Field offset: 0x28
	[FromCsv("%OldPromoCards")]
	[SerializeField]
	public String[] oldPromoCards; //Field offset: 0x30
	[FromCsv("%HubPromoCards")]
	[SerializeField]
	public String[] hubPromoCards; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	private string relatedEventsRaw; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	private string newCardsRaw; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private string oldPromoCardsRaw; //Field offset: 0x50
	[HideInInspector]
	[SerializeField]
	private string hubPromoCardsRaw; //Field offset: 0x58
	[FromCsv("%BackgroundImage")]
	[SerializeField]
	public string backgroundImage; //Field offset: 0x60
	[FromCsv("ParticlesTag")]
	[SerializeField]
	public string particlesTag; //Field offset: 0x68
	[FromCsv("BackLightColor")]
	[SerializeField]
	public Color backLightColor; //Field offset: 0x70

	public override string BackgroundImage
	{
		 get { } //Length: 8
	}

	public override Color BackLightColor
	{
		 get { } //Length: 12
	}

	public override String[] HubPromoCards
	{
		 get { } //Length: 8
	}

	public override String[] NewCards
	{
		 get { } //Length: 8
	}

	public override String[] OldPromoCards
	{
		 get { } //Length: 8
	}

	public override string ParticlesTag
	{
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public override String[] RelatedEvents
	{
		 get { } //Length: 8
	}

	public override ISeasonCardSchedule SeasonCardSchedule
	{
		 get { } //Length: 8
	}

	public ConfigSeason() { }

	public override string get_BackgroundImage() { }

	public override Color get_BackLightColor() { }

	public override String[] get_HubPromoCards() { }

	public override String[] get_NewCards() { }

	public override String[] get_OldPromoCards() { }

	public override string get_ParticlesTag() { }

	public override String[] get_RelatedEvents() { }

	public override ISeasonCardSchedule get_SeasonCardSchedule() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public override void SetCardsAvailability(ISeasonCardSchedule schedule) { }

	public void Validate(string eventId) { }

}


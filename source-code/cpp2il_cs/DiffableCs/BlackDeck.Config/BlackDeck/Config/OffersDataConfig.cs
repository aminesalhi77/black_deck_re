namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "OffersDataConfig", menuName = "ScriptableObject/OffersDataConfig")]
[Nullable(0)]
[NullableContext(1)]
internal class OffersDataConfig : BaseConfig, IConfigOffersData, IAutoConfigurable, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<OfferConfig> <>9__32_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <GetEventOffers>b__32_0(OfferConfig o) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		[Nullable(0)]
		public string triggerId; //Field offset: 0x10

		public <>c__DisplayClass29_0() { }

		[NullableContext(0)]
		internal bool <IsConfigFromTriggerId>b__0(KeyValuePair<String, OfferConfig> config) { }

	}

	[Header("Offers data config")]
	[SerializeField]
	[Space]
	private int popUpShowCooldownMinutes; //Field offset: 0x18
	[SerializeField]
	private int xpBoostPopupShowCooldownMinutes; //Field offset: 0x1C
	[SerializeField]
	private int showFirstPopUps; //Field offset: 0x20
	[SerializeField]
	private int showSecondPopUps; //Field offset: 0x24
	[SerializeField]
	private int showAfterPopUps; //Field offset: 0x28
	[SerializeField]
	private int showMainMenuOffers; //Field offset: 0x2C
	[SerializeField]
	private int showGuildLobbyOffers; //Field offset: 0x30
	[SerializeField]
	[Space]
	private List<OfferConfig> offersItemsConfigs; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	private List<OfferDynamicDataConfig> offerDynamicDataConfigs; //Field offset: 0x40
	private Dictionary<String, OfferConfig> _configsByID; //Field offset: 0x48
	private Dictionary<String, OfferConfig> _configsByProductID; //Field offset: 0x50
	private List<OfferConfig> _eventOffers; //Field offset: 0x58

	public override IReadOnlyList<IOfferConfig> OffersItemsConfigs
	{
		 get { } //Length: 8
	}

	public override int PopUpShowCooldownMinutes
	{
		 get { } //Length: 8
	}

	public override int ShowAfterPopUps
	{
		 get { } //Length: 8
	}

	public override int ShowFirstPopUps
	{
		 get { } //Length: 8
	}

	public override int ShowGuildLobbyOffers
	{
		 get { } //Length: 8
	}

	public override int ShowMainMenuOffers
	{
		 get { } //Length: 8
	}

	public override int ShowSecondPopUps
	{
		 get { } //Length: 8
	}

	public override int XpBoostPopupShowCooldownMinutes
	{
		 get { } //Length: 8
	}

	public OffersDataConfig() { }

	public override IReadOnlyList<IOfferConfig> get_OffersItemsConfigs() { }

	public override int get_PopUpShowCooldownMinutes() { }

	public override int get_ShowAfterPopUps() { }

	public override int get_ShowFirstPopUps() { }

	public override int get_ShowGuildLobbyOffers() { }

	public override int get_ShowMainMenuOffers() { }

	public override int get_ShowSecondPopUps() { }

	public override int get_XpBoostPopupShowCooldownMinutes() { }

	public override IOfferConfig GetConfig(string id) { }

	public override IOfferConfig GetConfigByProductId(string productId) { }

	public override IReadOnlyList<IOfferConfig> GetEventOffers() { }

	public override string GetOfferIdByProductId(string productId) { }

	public override void Initialize() { }

	public override bool IsConfig(string id) { }

	public override bool IsConfigFromTriggerId(string triggerId) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public override void UpdateConfig(bool strict) { }

}


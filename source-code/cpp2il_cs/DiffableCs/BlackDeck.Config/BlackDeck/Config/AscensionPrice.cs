namespace BlackDeck.Config;

internal class AscensionPrice : IAscensionPrice, ISerializationCallbackReceiver
{
	[SerializeField]
	internal AttackTypes AttackType; //Field offset: 0x10
	[SerializeField]
	internal bool IsHero; //Field offset: 0x14
	[SerializeField]
	internal RarityType Rarity; //Field offset: 0x18
	[SerializeField]
	internal int Ascension; //Field offset: 0x1C
	[Nullable(1)]
	[SerializeField]
	internal List<ResourcePrice> PriceItems; //Field offset: 0x20
	private ObscuredInt _obscuredAscension; //Field offset: 0x28

	private override int BlackDeck.IAscensionPrice.Ascension
	{
		private get { } //Length: 48
	}

	private override AttackTypes BlackDeck.IAscensionPrice.AttackType
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IAscensionPrice.IsHero
	{
		private get { } //Length: 8
	}

	[Nullable(1)]
	private override IReadOnlyList<IResourcePrice> BlackDeck.IAscensionPrice.PriceItems
	{
		[NullableContext(1)]
		private get { } //Length: 8
	}

	private override RarityType BlackDeck.IAscensionPrice.Rarity
	{
		private get { } //Length: 8
	}

	public AscensionPrice() { }

	private override int BlackDeck.IAscensionPrice.get_Ascension() { }

	private override AttackTypes BlackDeck.IAscensionPrice.get_AttackType() { }

	private override bool BlackDeck.IAscensionPrice.get_IsHero() { }

	[NullableContext(1)]
	private override IReadOnlyList<IResourcePrice> BlackDeck.IAscensionPrice.get_PriceItems() { }

	private override RarityType BlackDeck.IAscensionPrice.get_Rarity() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}


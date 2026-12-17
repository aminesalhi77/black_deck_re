namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "CardsConfigs", menuName = "ScriptableObject/CardsConfigs", order = 22)]
public class CardsConfigs : BaseConfig, IConfigCards, IAutoConfigurable
{
	[Header("Cards")]
	[Nullable(1)]
	[SerializeField]
	private List<CardConfig> cardsConfigs; //Field offset: 0x18

	[Nullable(1)]
	public override IReadOnlyList<IConfigCard> GetCardsConfigs
	{
		[NullableContext(1)]
		 get { } //Length: 156
	}

	public CardsConfigs() { }

	[NullableContext(1)]
	public override IReadOnlyList<IConfigCard> get_GetCardsConfigs() { }

	public override void UpdateConfig(bool strict) { }

}


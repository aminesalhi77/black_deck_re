namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "Stage", menuName = "ScriptableObject/Campaign/Stage", order = 41)]
[Nullable(0)]
[NullableContext(1)]
public class CampaignStage : BaseConfig, IConfigCampaignStage
{
	[SerializeField]
	private int stageID; //Field offset: 0x18
	[SerializeField]
	private bool randomPosition; //Field offset: 0x1C
	[SerializeField]
	private float powerDifferenceExponent; //Field offset: 0x20
	[SerializeField]
	private List<StageCardsConfig> stageCardsConfigs; //Field offset: 0x28
	[SerializeField]
	[Space]
	private int cardsForStars2; //Field offset: 0x30
	[SerializeField]
	private int cardsForStars3; //Field offset: 0x34

	public override int CardsForStars2
	{
		 get { } //Length: 8
	}

	public override int CardsForStars3
	{
		 get { } //Length: 8
	}

	public override float PowerDifferenceExponent
	{
		 get { } //Length: 8
	}

	public override bool RandomPosition
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IStageCardsConfig> StageCards
	{
		 get { } //Length: 8
	}

	public override int StageID
	{
		 get { } //Length: 8
	}

	public CampaignStage() { }

	public override int get_CardsForStars2() { }

	public override int get_CardsForStars3() { }

	public override float get_PowerDifferenceExponent() { }

	public override bool get_RandomPosition() { }

	public override IReadOnlyList<IStageCardsConfig> get_StageCards() { }

	public override int get_StageID() { }

}


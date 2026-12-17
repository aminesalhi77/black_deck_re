namespace BlackDeck.Config;

public class TownHallFactionConfig : IConfigTownHallFaction, ISerializationCallbackReceiver
{
	[FromCsv("StrengthBonus")]
	[SerializeField]
	private int strength; //Field offset: 0x10
	[FromCsv("Cost")]
	[SerializeField]
	private int cost; //Field offset: 0x14
	[FromCsv("MedalType")]
	[SerializeField]
	private ResourceType resourceType; //Field offset: 0x18
	private ObscuredInt _obscuredStrength; //Field offset: 0x1C
	private ObscuredInt _obscuredCost; //Field offset: 0x30
	private ObscuredInt _obscuredResourceType; //Field offset: 0x44

	private override int BlackDeck.IConfigTownHallFaction.Cost
	{
		private get { } //Length: 48
	}

	private override ResourceType BlackDeck.IConfigTownHallFaction.ResourceType
	{
		private get { } //Length: 48
	}

	private override int BlackDeck.IConfigTownHallFaction.Strength
	{
		private get { } //Length: 48
	}

	public TownHallFactionConfig() { }

	private override int BlackDeck.IConfigTownHallFaction.get_Cost() { }

	private override ResourceType BlackDeck.IConfigTownHallFaction.get_ResourceType() { }

	private override int BlackDeck.IConfigTownHallFaction.get_Strength() { }

	public bool IsValid() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}


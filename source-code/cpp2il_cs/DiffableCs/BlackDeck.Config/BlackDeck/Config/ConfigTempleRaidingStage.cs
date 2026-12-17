namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigTempleRaidingStage : IConfigTempleRaidingStage
{
	[FromCsv("%DoorId")]
	[SerializeField]
	private string doorId; //Field offset: 0x10
	[FromCsv("FieldWidth")]
	[SerializeField]
	private int fieldWidth; //Field offset: 0x18
	[FromCsv("FieldHeight")]
	[SerializeField]
	private int fieldHeight; //Field offset: 0x1C
	[FromCsv("LootPackage")]
	[SerializeField]
	private string lootPackage; //Field offset: 0x20
	[FromCsv("BackgroundColor")]
	[SerializeField]
	private Color backgroundColor; //Field offset: 0x28

	public override Color BackgroundColor
	{
		 get { } //Length: 12
	}

	public override string DoorId
	{
		 get { } //Length: 8
	}

	public override Vector2Int FieldSize
	{
		 get { } //Length: 8
	}

	public override string LootPackage
	{
		 get { } //Length: 8
	}

	public ConfigTempleRaidingStage() { }

	public override Color get_BackgroundColor() { }

	public override string get_DoorId() { }

	public override Vector2Int get_FieldSize() { }

	public override string get_LootPackage() { }

}


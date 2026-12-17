namespace BlackDeck.Config;

internal class ExtraSellPriceByLevelConfig : ISerializationCallbackReceiver
{
	[SerializeField]
	private int level; //Field offset: 0x10
	[SerializeField]
	private int price; //Field offset: 0x14
	private ObscuredInt _obscuredLevel; //Field offset: 0x18
	private ObscuredInt _obscuredPrice; //Field offset: 0x2C

	public int Level
	{
		 get { } //Length: 48
	}

	public int Price
	{
		 get { } //Length: 48
	}

	public ExtraSellPriceByLevelConfig(int level, int price) { }

	public int get_Level() { }

	public int get_Price() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}


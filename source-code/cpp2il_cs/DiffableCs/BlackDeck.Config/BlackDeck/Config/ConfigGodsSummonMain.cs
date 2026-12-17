namespace BlackDeck.Config;

public class ConfigGodsSummonMain : IConfigGodsSummonMain, ISerializationCallbackReceiver
{
	[FromCsv("$TopDropFactor")]
	[SerializeField]
	internal float topDropFactor; //Field offset: 0x10
	[FromCsv("OverheadExp")]
	[SerializeField]
	internal int overheadExp; //Field offset: 0x14
	[FromCsv("GemPrice 1")]
	[SerializeField]
	internal int gemPrice1; //Field offset: 0x18
	[FromCsv("GemPrice 10")]
	[SerializeField]
	internal int gemPrice10; //Field offset: 0x1C
	private ObscuredInt _obscuredGemPrice1; //Field offset: 0x20
	private ObscuredInt _obscuredGemPrice10; //Field offset: 0x34

	public override int GemPrice1
	{
		 get { } //Length: 48
	}

	public override int GemPrice10
	{
		 get { } //Length: 48
	}

	public override int OverheadExp
	{
		 get { } //Length: 8
	}

	public override float TopDropFactor
	{
		 get { } //Length: 8
	}

	public ConfigGodsSummonMain() { }

	public override int get_GemPrice1() { }

	public override int get_GemPrice10() { }

	public override int get_OverheadExp() { }

	public override float get_TopDropFactor() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}


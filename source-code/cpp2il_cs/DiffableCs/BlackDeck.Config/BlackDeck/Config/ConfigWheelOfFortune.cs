namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "WheelOfFortuneConfig", menuName = "ScriptableObject/WheelOfFortune/WheelOfFortuneConfig")]
[Nullable(0)]
[NullableContext(1)]
public class ConfigWheelOfFortune : BaseConfig, IConfigWheelOfFortune, ISerializationCallbackReceiver
{
	[SerializeField]
	private ConfigWheelOfFortuneItem[] goldRewards; //Field offset: 0x18
	[SerializeField]
	private ConfigWheelOfFortuneItem[] silverRewards; //Field offset: 0x20
	[SerializeField]
	private int goldSpinPrice; //Field offset: 0x28
	[SerializeField]
	private Int32[] firstSilverRewards; //Field offset: 0x30
	[SerializeField]
	private Int32[] firstGoldRewards; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	private ConfigWheelOfFortuneRaw[] rawData; //Field offset: 0x40
	private ObscuredInt _obscuredGoldSpinPrice; //Field offset: 0x48

	public override Int32[] FirstGoldRewards
	{
		 get { } //Length: 8
	}

	public override Int32[] FirstSilverRewards
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigWheelOfFortuneItem> GoldRewards
	{
		 get { } //Length: 8
	}

	public override int GoldSpinPrice
	{
		 get { } //Length: 48
	}

	public override IReadOnlyList<IConfigWheelOfFortuneItem> SilverRewards
	{
		 get { } //Length: 8
	}

	public ConfigWheelOfFortune() { }

	public override Int32[] get_FirstGoldRewards() { }

	public override Int32[] get_FirstSilverRewards() { }

	public override IReadOnlyList<IConfigWheelOfFortuneItem> get_GoldRewards() { }

	public override int get_GoldSpinPrice() { }

	public override IReadOnlyList<IConfigWheelOfFortuneItem> get_SilverRewards() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}


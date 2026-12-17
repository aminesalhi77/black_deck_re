namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "AdConfig", menuName = "ScriptableObject/Configs/AdConfig", order = 0)]
public class AdConfig : BaseConfig, IAdConfig
{
	[SerializeField]
	private int afterBattleButtonsDelayMilliseconds; //Field offset: 0x18
	[SerializeField]
	private int redealHideAutoplayDelayMilliseconds; //Field offset: 0x1C
	[SerializeField]
	private int adResurrectAutoplayDelayMilliseconds; //Field offset: 0x20
	[SerializeField]
	private float adResurrectMaxCardPowerRatio; //Field offset: 0x24

	public override int AdResurrectAutoplayDelayMilliseconds
	{
		 get { } //Length: 8
	}

	public override float AdResurrectMaxCardPowerRatio
	{
		 get { } //Length: 8
	}

	public override int AfterBattleButtonsDelayMilliseconds
	{
		 get { } //Length: 8
	}

	public override int RedealHideAutoplayDelayMilliseconds
	{
		 get { } //Length: 8
	}

	public AdConfig() { }

	public override int get_AdResurrectAutoplayDelayMilliseconds() { }

	public override float get_AdResurrectMaxCardPowerRatio() { }

	public override int get_AfterBattleButtonsDelayMilliseconds() { }

	public override int get_RedealHideAutoplayDelayMilliseconds() { }

}


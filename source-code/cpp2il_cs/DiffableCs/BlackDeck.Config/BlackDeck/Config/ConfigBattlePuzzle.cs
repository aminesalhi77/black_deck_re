namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigBattlePuzzle : IConfigBattlePuzzle
{
	[SerializeField]
	private int _starAmount; //Field offset: 0x10
	[SerializeField]
	private ConfigMiniGame _configMiniGame; //Field offset: 0x18

	public override IConfigMiniGame ConfigMiniGame
	{
		 get { } //Length: 8
	}

	public override int StarAmount
	{
		 get { } //Length: 8
	}

	internal ConfigBattlePuzzle(int starAmount, ConfigMiniGame configMiniGame) { }

	public override IConfigMiniGame get_ConfigMiniGame() { }

	public override int get_StarAmount() { }

}


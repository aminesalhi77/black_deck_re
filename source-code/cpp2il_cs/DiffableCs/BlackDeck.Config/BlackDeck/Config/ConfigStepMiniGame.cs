namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class ConfigStepMiniGame : IConfigStepMiniGame
{
	[SerializeField]
	private List<ConfigCardMiniGame> _enemies; //Field offset: 0x10

	public override IReadOnlyList<IConfigCardMiniGame> Enemies
	{
		 get { } //Length: 8
	}

	internal ConfigStepMiniGame(List<ConfigCardMiniGame> enemies) { }

	public override IReadOnlyList<IConfigCardMiniGame> get_Enemies() { }

}


namespace BlackDeck;

[NullableContext(1)]
public interface IConfigStepMiniGame
{

	public IReadOnlyList<IConfigCardMiniGame> Enemies
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigCardMiniGame> get_Enemies() { }

}


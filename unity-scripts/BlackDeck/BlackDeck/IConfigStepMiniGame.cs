using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigStepMiniGame
{
	IReadOnlyList<IConfigCardMiniGame> Enemies { get; }
}

using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace BlackDeck.UI;

public class MahjongLogs : IMinigameLogs
{
	public class MahjongLogCard
	{
		public readonly string type;

		public readonly int value;

		public readonly int slot;

		public MahjongLogCard(IConfigCardMiniGame configCardMiniGame, int id)
		{
		}
	}

	private struct Step
	{
		public int startPlayerCardPower;

		public int endPlayerCardPower;

		public List<MahjongLogCard> availableCards;

		public MahjongLogCard selectCard;
	}

	private List<Step> _steps;

	public MiniGameMode GameMode { get; private set; }

	public int StepCounter => 0;

	public void Reset(MiniGameMode gameMode)
	{
	}

	public void AddStep(IEnumerable<MahjongLogCard> availableCards, MahjongLogCard selectCard, int startPlayerCardPower, int endPlayerCardPower)
	{
	}

	public JObject CreateLogObject()
	{
		return null;
	}
}

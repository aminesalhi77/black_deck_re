using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace BlackDeck.UI;

public class MinigameLogs : IMinigameLogs
{
	public class StepLog
	{
		public int? updatedAllyCardPower;

		public List<int> enemiesPower;

		public int? selectedCardPower;

		public LootFactorType factorType;

		public int? factorValue;
	}

	private readonly List<StepLog> _stepLogs;

	private int _startAllyPower;

	private int _stepIndex;

	public MiniGameMode GameMode { get; private set; }

	public int StepCounter => 0;

	public void Reset(MiniGameMode gameMode)
	{
	}

	public void AddStep(IConfigStepMiniGame stepConfig, int startAllyCardPower)
	{
	}

	public void SetSelectedCardPower(int selectedCardPower)
	{
	}

	public void SetSelectedLoot(IConfigLootFactorMiniGame lootFactor, int updatedAllyCardPower)
	{
	}

	public JObject CreateLogObject()
	{
		return null;
	}
}

namespace BlackDeck.Config;

internal sealed class ConfigTutorialStageBattleTurn : IConfigTutorialStageBattleTurn
{
	[SerializeField]
	internal int turn; //Field offset: 0x10
	[SerializeField]
	internal int slotSelected; //Field offset: 0x14
	[SerializeField]
	internal int slotAttacked; //Field offset: 0x18

	private override int BlackDeck.IConfigTutorialStageBattleTurn.SlotAttacked
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigTutorialStageBattleTurn.SlotSelected
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigTutorialStageBattleTurn.Turn
	{
		private get { } //Length: 8
	}

	public ConfigTutorialStageBattleTurn() { }

	private override int BlackDeck.IConfigTutorialStageBattleTurn.get_SlotAttacked() { }

	private override int BlackDeck.IConfigTutorialStageBattleTurn.get_SlotSelected() { }

	private override int BlackDeck.IConfigTutorialStageBattleTurn.get_Turn() { }

}


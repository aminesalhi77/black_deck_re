namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelDungeons
{

	public bool IsAlertDungeonsAllEnergy
	{
		 get { } //Length: 0
	}

	public bool IsAlertDungeonsFactionEnergy
	{
		 get { } //Length: 0
	}

	public int LastDungeonsEpisodeEntered
	{
		 get { } //Length: 0
	}

	public int LastDungeonsLevelEntered
	{
		 get { } //Length: 0
	}

	public bool get_IsAlertDungeonsAllEnergy() { }

	public bool get_IsAlertDungeonsFactionEnergy() { }

	public int get_LastDungeonsEpisodeEntered() { }

	public int get_LastDungeonsLevelEntered() { }

	public IDataModelProgressDungeon GetProgress(string id) { }

}


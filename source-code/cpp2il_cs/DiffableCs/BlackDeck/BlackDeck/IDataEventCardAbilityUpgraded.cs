namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventCardAbilityUpgraded : IDataEventBase, IEventBase
{

	public string CardId
	{
		 get { } //Length: 0
	}

	public IDataModelCard OldCard
	{
		 get { } //Length: 0
	}

	public HashSet<AbilitySlot> Skills
	{
		 get { } //Length: 0
	}

	public string get_CardId() { }

	public IDataModelCard get_OldCard() { }

	public HashSet<AbilitySlot> get_Skills() { }

}


namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelCard
{

	public IReadOnlyList<Int32> AbilityLevels
	{
		 get { } //Length: 0
	}

	public int Ascension
	{
		 get { } //Length: 0
	}

	public IConfigCard ConfigCard
	{
		 get { } //Length: 0
	}

	public string ConfigId
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelEquipment> Equipments
	{
		 get { } //Length: 0
	}

	public int Exp
	{
		 get { } //Length: 0
	}

	public int FoilLevel
	{
		 get { } //Length: 0
	}

	public string FQTN
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public bool IsOld
	{
		 get { } //Length: 0
	}

	public int Level
	{
		 get { } //Length: 0
	}

	public int Rank
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Int32> get_AbilityLevels() { }

	public int get_Ascension() { }

	public IConfigCard get_ConfigCard() { }

	public string get_ConfigId() { }

	public IReadOnlyList<IDataModelEquipment> get_Equipments() { }

	public int get_Exp() { }

	public int get_FoilLevel() { }

	public string get_FQTN() { }

	public string get_Id() { }

	public bool get_IsOld() { }

	public int get_Level() { }

	public int get_Rank() { }

}


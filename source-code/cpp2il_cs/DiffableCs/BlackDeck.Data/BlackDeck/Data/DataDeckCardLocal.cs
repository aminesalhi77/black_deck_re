namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
internal class DataDeckCardLocal : IDataModelCard
{
	[CompilerGenerated]
	private readonly IConfigCard <ConfigCard>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Id>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <ConfigId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <Rank>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <Level>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly int <Exp>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <Ascension>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32> <AbilityLevels>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IReadOnlyList<IDataModelEquipment> <Equipments>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <FQTN>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly int <FoilLevel>k__BackingField; //Field offset: 0x50

	public override IReadOnlyList<Int32> AbilityLevels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int Ascension
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IConfigCard ConfigCard
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string ConfigId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataModelEquipment> Equipments
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int Exp
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int FoilLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string FQTN
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsOld
	{
		 get { } //Length: 8
	}

	public override int Level
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override int Rank
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataDeckCardLocal(IDataModelCard dataDeckCard) { }

	public DataDeckCardLocal(IDataContext context, string configId, int rank = 1, int level = 1, int exp = 0, int ascension = 0, IReadOnlyList<Int32> abilityLevels = null, IReadOnlyList<IDataModelEquipment> equipments = null, int foilLevel = 0, string cardId = "") { }

	[CompilerGenerated]
	public override IReadOnlyList<Int32> get_AbilityLevels() { }

	[CompilerGenerated]
	public override int get_Ascension() { }

	[CompilerGenerated]
	public override IConfigCard get_ConfigCard() { }

	[CompilerGenerated]
	public override string get_ConfigId() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelEquipment> get_Equipments() { }

	[CompilerGenerated]
	public override int get_Exp() { }

	[CompilerGenerated]
	public override int get_FoilLevel() { }

	[CompilerGenerated]
	public override string get_FQTN() { }

	[CompilerGenerated]
	public override string get_Id() { }

	public override bool get_IsOld() { }

	[CompilerGenerated]
	public override int get_Level() { }

	[CompilerGenerated]
	public override int get_Rank() { }

	[CompilerGenerated]
	public void set_Level(int value) { }

}


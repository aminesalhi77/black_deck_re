namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class StageCardsConfig : IStageCardsConfig
{
	[HideInInspector]
	[SerializeField]
	private string name; //Field offset: 0x10
	[SerializeField]
	[Space]
	private int level; //Field offset: 0x18
	[SerializeField]
	private int count; //Field offset: 0x1C
	[SerializeField]
	[Space]
	private int rank; //Field offset: 0x20
	[SerializeField]
	private int ascension; //Field offset: 0x24
	[SerializeField]
	[Space]
	private int accuracyModifier; //Field offset: 0x28
	[SerializeField]
	private int spellBlockModifier; //Field offset: 0x2C
	[SerializeField]
	private int criticalChanceModifier; //Field offset: 0x30
	[SerializeField]
	private int criticalDamageModifier; //Field offset: 0x34
	[SerializeField]
	private int antiCriticalChanceModifier; //Field offset: 0x38
	[SerializeField]
	private int antiCriticalDamageModifier; //Field offset: 0x3C
	[SerializeField]
	[Space]
	private bool isLeader; //Field offset: 0x40
	[Range(0, 5)]
	[SerializeField]
	[Space]
	private int godDeckPosition; //Field offset: 0x44

	public override int AccuracyModifier
	{
		 get { } //Length: 8
	}

	public override int AntiCriticalChanceModifier
	{
		 get { } //Length: 8
	}

	public override int AntiCriticalDamageModifier
	{
		 get { } //Length: 8
	}

	public override int Ascension
	{
		 get { } //Length: 8
	}

	public override int Count
	{
		 get { } //Length: 8
	}

	public override int CriticalChanceModifier
	{
		 get { } //Length: 8
	}

	public override int CriticalDamageModifier
	{
		 get { } //Length: 8
	}

	public override int GodDeckPosition
	{
		 get { } //Length: 8
	}

	public override bool IsLeader
	{
		 get { } //Length: 8
	}

	public override int Level
	{
		 get { } //Length: 8
	}

	public override string Name
	{
		 get { } //Length: 8
	}

	public override int Rank
	{
		 get { } //Length: 8
	}

	public override int SpellBlockModifier
	{
		 get { } //Length: 8
	}

	public StageCardsConfig(string name) { }

	public override int get_AccuracyModifier() { }

	public override int get_AntiCriticalChanceModifier() { }

	public override int get_AntiCriticalDamageModifier() { }

	public override int get_Ascension() { }

	public override int get_Count() { }

	public override int get_CriticalChanceModifier() { }

	public override int get_CriticalDamageModifier() { }

	public override int get_GodDeckPosition() { }

	public override bool get_IsLeader() { }

	public override int get_Level() { }

	public override string get_Name() { }

	public override int get_Rank() { }

	public override int get_SpellBlockModifier() { }

}


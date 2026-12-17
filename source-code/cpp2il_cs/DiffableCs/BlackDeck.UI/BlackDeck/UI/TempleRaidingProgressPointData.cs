namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TempleRaidingProgressPointData
{
	[NullableContext(0)]
	internal enum ProgressState
	{
		None = 0,
		Active = 1,
		Complete = 2,
	}

	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IDataModelItem <Loot>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ProgressState <State>k__BackingField; //Field offset: 0x20

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IDataModelItem Loot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ProgressState State
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public TempleRaidingProgressPointData(int id, IDataModelItem loot, ProgressState state) { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public IDataModelItem get_Loot() { }

	[CompilerGenerated]
	public ProgressState get_State() { }

	[CompilerGenerated]
	public void set_State(ProgressState value) { }

}


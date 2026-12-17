namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class DataEventPlayerNameChanged : IDataEventPlayerNameChanged, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private string <OldName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <NewName>k__BackingField; //Field offset: 0x18

	public override string NewName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override string OldName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DataEventPlayerNameChanged() { }

	[CompilerGenerated]
	public override string get_NewName() { }

	[CompilerGenerated]
	public override string get_OldName() { }

	[CompilerGenerated]
	public void set_NewName(string value) { }

	[CompilerGenerated]
	public void set_OldName(string value) { }

}


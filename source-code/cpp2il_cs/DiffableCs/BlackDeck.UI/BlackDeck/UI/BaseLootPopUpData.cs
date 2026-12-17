namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class BaseLootPopUpData : WindowData
{
	[CompilerGenerated]
	private IDataModelItem <LootItem>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Description>k__BackingField; //Field offset: 0x18

	public string Description
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public IDataModelItem LootItem
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected BaseLootPopUpData() { }

	[CompilerGenerated]
	public string get_Description() { }

	[CompilerGenerated]
	public IDataModelItem get_LootItem() { }

	[CompilerGenerated]
	protected void set_Description(string value) { }

	[CompilerGenerated]
	protected void set_LootItem(IDataModelItem value) { }

}


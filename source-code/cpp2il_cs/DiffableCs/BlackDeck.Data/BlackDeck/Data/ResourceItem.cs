namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
internal class ResourceItem : IResourceItem
{
	[CompilerGenerated]
	private Action OnSelectedChanged; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ResourceType <ResourceType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <Amount>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <Selected>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private bool <IsMergeResource>k__BackingField; //Field offset: 0x30

	public override event Action OnSelectedChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override int Amount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override bool IsMergeResource
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public override string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override ResourceType ResourceType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override int Selected
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ResourceItem(ResourceType resType, int amount) { }

	public ResourceItem(ResourceType resType, int amount, bool isMergeResource) { }

	[CompilerGenerated]
	public override void add_OnSelectedChanged(Action value) { }

	public override void AddSelected(int addSelected = 1) { }

	[CompilerGenerated]
	public override int get_Amount() { }

	[CompilerGenerated]
	public override bool get_IsMergeResource() { }

	[CompilerGenerated]
	public override string get_Name() { }

	[CompilerGenerated]
	public override ResourceType get_ResourceType() { }

	[CompilerGenerated]
	public override int get_Selected() { }

	[CompilerGenerated]
	public override void remove_OnSelectedChanged(Action value) { }

	[CompilerGenerated]
	private void set_IsMergeResource(bool value) { }

	[CompilerGenerated]
	private void set_Selected(int value) { }

	public override void Unselect() { }

}


namespace BlackDeck;

[NullableContext(1)]
public interface IResourceItem
{

	public event Action OnSelectedChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public int Amount
	{
		 get { } //Length: 0
	}

	public bool IsMergeResource
	{
		 get { } //Length: 0
	}

	public string Name
	{
		 get { } //Length: 0
	}

	public ResourceType ResourceType
	{
		 get { } //Length: 0
	}

	public int Selected
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnSelectedChanged(Action value) { }

	public void AddSelected(int addSelected = 1) { }

	public int get_Amount() { }

	public bool get_IsMergeResource() { }

	public string get_Name() { }

	public ResourceType get_ResourceType() { }

	public int get_Selected() { }

	[CompilerGenerated]
	public void remove_OnSelectedChanged(Action value) { }

	public void Unselect() { }

}


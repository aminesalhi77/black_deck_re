namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventCardSkinReset : IDataEventBase, IEventBase, IHasSourceData
{

	public IReadOnlyDictionary<ResourceType, Int32> AddResources
	{
		 get { } //Length: 0
	}

	public IDataModelCard Card
	{
		 get { } //Length: 0
	}

	public bool IsSelected
	{
		 get { } //Length: 0
	}

	public int Level
	{
		 get { } //Length: 0
	}

	[Nullable(2)]
	public IReadOnlyDictionary<ResourceType, Int32> RemoveResources
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	public string SkinId
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<ResourceType, Int32> get_AddResources() { }

	public IDataModelCard get_Card() { }

	public bool get_IsSelected() { }

	public int get_Level() { }

	[NullableContext(2)]
	public IReadOnlyDictionary<ResourceType, Int32> get_RemoveResources() { }

	public string get_SkinId() { }

}


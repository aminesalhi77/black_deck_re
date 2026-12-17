namespace BlackDeck.Config;

internal class DataResource : IDataResource, ISerializationCallbackReceiver
{
	[SerializeField]
	internal ResourceType resourceType; //Field offset: 0x10
	[SerializeField]
	internal int count; //Field offset: 0x14
	private ObscuredInt _obscuredResourceType; //Field offset: 0x18
	private ObscuredInt _obscuredCount; //Field offset: 0x2C

	private override int BlackDeck.IDataResource.Count
	{
		private get { } //Length: 48
	}

	private override ResourceType BlackDeck.IDataResource.ResourceType
	{
		private get { } //Length: 48
	}

	public DataResource(ResourceType resourceType, int count) { }

	private override int BlackDeck.IDataResource.get_Count() { }

	private override ResourceType BlackDeck.IDataResource.get_ResourceType() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}


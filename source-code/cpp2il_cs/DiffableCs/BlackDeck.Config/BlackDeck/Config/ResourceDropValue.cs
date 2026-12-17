namespace BlackDeck.Config;

internal class ResourceDropValue : IResourceDropValue, ISerializationCallbackReceiver
{
	[SerializeField]
	private ResourceType resourceType; //Field offset: 0x10
	[SerializeField]
	private int value; //Field offset: 0x14
	private ObscuredInt _obscuredResourceType; //Field offset: 0x18
	private ObscuredInt _obscuredValue; //Field offset: 0x2C

	public override ResourceType ResourceType
	{
		 get { } //Length: 48
	}

	public override int Value
	{
		 get { } //Length: 48
	}

	public ResourceDropValue(ResourceType resourceType, int value) { }

	[NullableContext(1)]
	public ResourceDropValue(ResourceType resourceType, string value) { }

	public override ResourceType get_ResourceType() { }

	public override int get_Value() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}


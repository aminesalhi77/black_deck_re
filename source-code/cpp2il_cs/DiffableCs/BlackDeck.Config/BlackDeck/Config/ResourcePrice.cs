namespace BlackDeck.Config;

internal class ResourcePrice : IResourcePrice, ISerializationCallbackReceiver
{
	public ResourceType resourceType; //Field offset: 0x10
	public int resourceAmount; //Field offset: 0x14
	private ObscuredInt _obscuredResourceType; //Field offset: 0x18
	private ObscuredInt _obscuredResourceAmount; //Field offset: 0x2C

	[JsonIgnore]
	public override int ResourceAmount
	{
		 get { } //Length: 48
	}

	[JsonIgnore]
	public override ResourceType ResourceType
	{
		 get { } //Length: 48
	}

	internal ResourcePrice(ResourceType resourceType, int resourceAmount) { }

	[NullableContext(1)]
	public override IResourcePrice ConvertType(ResourceType newType, float amountMultiplier = 1) { }

	public override int get_ResourceAmount() { }

	public override ResourceType get_ResourceType() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}


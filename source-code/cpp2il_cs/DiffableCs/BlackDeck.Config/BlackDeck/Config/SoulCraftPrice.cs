namespace BlackDeck.Config;

internal class SoulCraftPrice : ISoulCraftPrice, ISerializationCallbackReceiver
{
	[SerializeField]
	internal ResourceType TargetResourceType; //Field offset: 0x10
	[SerializeField]
	internal int Price; //Field offset: 0x14
	private ObscuredInt _obscuredTargetResourceType; //Field offset: 0x18
	private ObscuredInt _obscuredPrice; //Field offset: 0x2C

	private override int BlackDeck.ISoulCraftPrice.Price
	{
		private get { } //Length: 48
	}

	private override ResourceType BlackDeck.ISoulCraftPrice.TargetResourceType
	{
		private get { } //Length: 48
	}

	public SoulCraftPrice() { }

	private override int BlackDeck.ISoulCraftPrice.get_Price() { }

	private override ResourceType BlackDeck.ISoulCraftPrice.get_TargetResourceType() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}


namespace BlackDeck.Config;

[Preserve]
public class InAppPrices : IInAppPrices, ISerializationCallbackReceiver
{
	[FromCsv("Product ID")]
	[JsonProperty]
	[Nullable(1)]
	[SerializeField]
	private string id; //Field offset: 0x10
	[FromCsv("Price")]
	[JsonProperty]
	[SerializeField]
	private float price; //Field offset: 0x18
	[JsonIgnore]
	private ObscuredFloat _obscuredPrice; //Field offset: 0x1C

	[JsonIgnore]
	[Nullable(1)]
	private override string BlackDeck.IInAppPrices.Id
	{
		[NullableContext(1)]
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override float BlackDeck.IInAppPrices.Price
	{
		private get { } //Length: 48
	}

	public InAppPrices() { }

	[NullableContext(1)]
	private override string BlackDeck.IInAppPrices.get_Id() { }

	private override float BlackDeck.IInAppPrices.get_Price() { }

	public override void OnAfterDeserialize() { }

	[OnDeserialized]
	internal void OnAfterDeserialize(StreamingContext context) { }

	public override void OnBeforeSerialize() { }

}


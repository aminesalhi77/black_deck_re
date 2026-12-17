namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class GameItemWeight : IGameItemWeight, ISerializationCallbackReceiver
{
	[JsonProperty("w")]
	[SerializeField]
	private float weight; //Field offset: 0x10
	[JsonProperty("item")]
	[SerializeField]
	private DataLootConfig item; //Field offset: 0x18
	private ObscuredFloat _obscuredWeight; //Field offset: 0x20

	public override IDataLootConfig Item
	{
		 get { } //Length: 8
	}

	public override float Weight
	{
		 get { } //Length: 48
	}

	public GameItemWeight(float weight, DataLootConfig item) { }

	private void EncryptData() { }

	public override IDataLootConfig get_Item() { }

	public override float get_Weight() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public override void SetWeight(float newWeight) { }

}


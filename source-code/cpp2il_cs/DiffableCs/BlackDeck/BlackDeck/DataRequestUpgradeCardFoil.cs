namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestUpgradeCardFoil : BaseRequest<DataRequestUpgradeCardFoil, DataResultUpgradeCardFoil>
{
	public string CardId; //Field offset: 0x48
	public int TotalPrice; //Field offset: 0x50
	public int NextFoilLevel; //Field offset: 0x54
	public bool IsMaxUpgrade; //Field offset: 0x58

	[JsonConstructor]
	public DataRequestUpgradeCardFoil() { }

	public DataRequestUpgradeCardFoil(string cardId, int totalPrice, int nextFoilLevel, bool isMaxUpgrade) { }

}


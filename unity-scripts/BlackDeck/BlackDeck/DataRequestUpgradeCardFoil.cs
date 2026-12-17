using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestUpgradeCardFoil : BaseRequest<DataRequestUpgradeCardFoil, DataResultUpgradeCardFoil>
{
	public string CardId;

	public int TotalPrice;

	public int NextFoilLevel;

	public bool IsMaxUpgrade;

	[JsonConstructor]
	public DataRequestUpgradeCardFoil()
	{
	}

	public DataRequestUpgradeCardFoil(string cardId, int totalPrice, int nextFoilLevel, bool isMaxUpgrade)
	{
	}
}

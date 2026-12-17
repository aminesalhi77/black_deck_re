namespace BlackDeck.Config;

internal class CardUpgradeConfigRaw : CardUpgradeConfig
{
	[Nullable(1)]
	[SerializeField]
	private List<List`1<Int32>> ascensionPricesRaw; //Field offset: 0x88

	public CardUpgradeConfigRaw() { }

	public virtual void OnAfterDeserialize() { }

}


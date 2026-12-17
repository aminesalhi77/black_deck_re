namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "SoftCurrencyConfig", menuName = "ScriptableObject/Configs/SoftCurrency")]
[Nullable(0)]
[NullableContext(1)]
public class ConfigSoftCurrency : BaseConfig, IConfigSoftCurrency
{
	[SerializeField]
	private SoftCurrencyItem[] items; //Field offset: 0x18
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, SoftCurrencyItem> _itemsMap; //Field offset: 0x20

	private Dictionary<String, SoftCurrencyItem> ItemsMap
	{
		private get { } //Length: 264
	}

	public ConfigSoftCurrency() { }

	private Dictionary<String, SoftCurrencyItem> get_ItemsMap() { }

	public override bool HasSoftCurrency(string softCurrency) { }

	public override bool IsHidden(string softCurrency) { }

	public override bool IsSoftCurrencyExpire(string softCurrency, DateTime currentTime, out ResourceExchange resourceExchange) { }

	public override IEnumerable<PlaceOfReceipt> PlacesOfReceipt(string softCurrency) { }

	public override bool TryGetResourceExchange(string softCurrency, out ResourceExchange resourceExchange) { }

}


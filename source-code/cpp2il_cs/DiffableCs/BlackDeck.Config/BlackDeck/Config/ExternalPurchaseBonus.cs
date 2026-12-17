namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ExternalPurchaseBonus
{
	[SerializeField]
	private string id; //Field offset: 0x10
	[SerializeField]
	private DataLootConfig bonus; //Field offset: 0x18

	public IDataLootConfig Bonus
	{
		 get { } //Length: 8
	}

	public string Id
	{
		 get { } //Length: 8
	}

	public ExternalPurchaseBonus() { }

	public IDataLootConfig get_Bonus() { }

	public string get_Id() { }

}


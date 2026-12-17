namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarTrophiesWeeklyRuleItem : PoolElement
{
	[SerializeField]
	[Space]
	private Image headerBackImage; //Field offset: 0x50
	[SerializeField]
	private TMP_Text headerText; //Field offset: 0x58
	[SerializeField]
	[Space]
	private Image bodyBackImage; //Field offset: 0x60
	[SerializeField]
	private TMP_Text amountText; //Field offset: 0x68

	public GuildWarTrophiesWeeklyRuleItem() { }

	public void Setup(string headerText, string amountText, int index) { }

}


namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarInfoRulesPanel : BaseElement
{
	[SerializeField]
	private EffectScroll scroll; //Field offset: 0x30
	[SerializeField]
	private RuleBlock[] blocks; //Field offset: 0x38
	[SerializeField]
	[Space]
	private string localizeKey; //Field offset: 0x40

	public GuildWarInfoRulesPanel() { }

	public void Setup() { }

}


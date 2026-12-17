namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class RulesPopUp : BaseWindow
{
	[SerializeField]
	private EffectScroll scroll; //Field offset: 0x118
	[SerializeField]
	private RuleBlock[] blocks; //Field offset: 0x120
	[SerializeField]
	private string localizeKey; //Field offset: 0x128

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public RulesPopUp() { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnOpen() { }

}


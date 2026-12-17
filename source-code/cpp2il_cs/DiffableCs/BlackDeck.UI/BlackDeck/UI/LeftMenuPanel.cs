namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LeftMenuPanel : BaseMenuPanel
{
	[SerializeField]
	private MoneyBoxWidget moneyBoxWidget; //Field offset: 0x60
	private IFeatureMoneyBox _moneyBox; //Field offset: 0x68
	private bool _moneyBoxWidgetIsNotNull; //Field offset: 0x70

	public LeftMenuPanel() { }

	protected virtual bool IsNeedShow(GameObject go) { }

	public virtual void OnCreate() { }

}


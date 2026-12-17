namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class CardCurrentWarAlertWindow : BaseWindowWithData<CardAlertWindowData>
{
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x120
	private string _cardId; //Field offset: 0x128

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public CardCurrentWarAlertWindow() { }

	[CompilerGenerated]
	private void <OnUnequipButtonClick>b__8_0() { }

	public virtual WindowType get_WindowType() { }

	public void OnCancelButtonClick() { }

	private void OnCardDestroyed(string id) { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	public void OnUnequipButtonClick() { }

	protected virtual void ResetWindow() { }

}


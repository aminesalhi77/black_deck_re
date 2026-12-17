namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SellPopUp : BaseWindow, ISubWindow
{
	[SerializeField]
	private SellPanel sellPanel; //Field offset: 0x118

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public SellPopUp() { }

	public virtual WindowType get_WindowType() { }

	private void OnCancel(SellPanel obj) { }

	private void OnSell(SellPanel obj) { }

	protected virtual void ResetWindow() { }

	public void Setup(SellPanel artifactsSellPanel) { }

}


namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class CardAlertWindow : BaseWindowWithData<CardAlertWindowData>
{
	private const string Localization = "PopUps.Card.Alert."; //Field offset: 0x0
	[SerializeField]
	private TextMeshProUGUI description; //Field offset: 0x120
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x128
	private string _cardId; //Field offset: 0x130

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public CardAlertWindow() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <OnUnequipButtonClick>b__10_0(KeyValuePair<String, IDataModelDeck> deck) { }

	[CompilerGenerated]
	private void <OnUnequipButtonClick>b__10_1() { }

	public virtual WindowType get_WindowType() { }

	public void OnCancelButtonClick() { }

	private void OnCardDestroyed(string id) { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	public void OnUnequipButtonClick() { }

	protected virtual void ResetWindow() { }

}


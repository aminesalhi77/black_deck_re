namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleDebugBalanceInfoItem : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI _infoText; //Field offset: 0x20

	public string InfoText
	{
		 set { } //Length: 36
	}

	public BattleDebugBalanceInfoItem() { }

	public void set_InfoText(string value) { }

}


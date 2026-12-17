namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleDebugMoveInfoItem : MonoBehaviour
{
	[SerializeField]
	private Image _background; //Field offset: 0x20
	[SerializeField]
	[Space]
	private TextMeshProUGUI _attackCardName; //Field offset: 0x28
	[SerializeField]
	private TextMeshProUGUI _attackCardBalance; //Field offset: 0x30
	[SerializeField]
	[Space]
	private TextMeshProUGUI _targetCardName; //Field offset: 0x38
	[SerializeField]
	private TextMeshProUGUI _targetCardBalance; //Field offset: 0x40
	[SerializeField]
	[Space]
	private TextMeshProUGUI _result; //Field offset: 0x48

	public BattleDebugMoveInfoItem() { }

	public void Setup(IBattleMoveResult moveResult, int index) { }

}


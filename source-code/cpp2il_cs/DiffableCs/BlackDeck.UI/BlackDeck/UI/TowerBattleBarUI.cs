namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TowerBattleBarUI : MonoBehaviour, ITowerBattleBarUI
{
	[SerializeField]
	private RectTransform mainRect; //Field offset: 0x20
	[SerializeField]
	[Space]
	private Slider slider1; //Field offset: 0x28
	[SerializeField]
	private Slider slider2; //Field offset: 0x30
	[SerializeField]
	[Space]
	private RectTransform indexRect; //Field offset: 0x38
	[SerializeField]
	[Space]
	private TextMeshProUGUI currentFloorText; //Field offset: 0x40
	[SerializeField]
	private TextMeshProUGUI nextFloorText; //Field offset: 0x48
	private bool _changeAnimationInProgress; //Field offset: 0x50
	private int _destroyedCards; //Field offset: 0x54
	private int _counter; //Field offset: 0x58
	private int _unitsCount; //Field offset: 0x5C
	private Tween _changeProgressAnimation; //Field offset: 0x60

	public TowerBattleBarUI() { }

	private void OnAnimationFinished() { }

	public override void OnCardDestroyed() { }

	private void PlayAnimation(float animTime = 0.25) { }

	public void Reset() { }

	private void ResetFields() { }

	public override void SetTowerPanel(int currentFloor, int nextFloor, int unitsCount) { }

}


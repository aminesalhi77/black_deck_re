namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DailyRewardsButton : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI timerText; //Field offset: 0x20
	[SerializeField]
	[Space]
	private GameObject highlight; //Field offset: 0x28
	[SerializeField]
	[Space]
	private Color textColor; //Field offset: 0x30
	[SerializeField]
	private Color readyTextColor; //Field offset: 0x40
	private string staticTimerText; //Field offset: 0x50
	private int _lastRewardsCount; //Field offset: 0x58
	private IFeatureTimer _featureTimer; //Field offset: 0x60

	public DailyRewardsButton() { }

	private void Awake() { }

	private void CheckButtonState() { }

	private void CheckTimerText() { }

	public void OnDailyButtonClicked() { }

	private void OnDestroy() { }

	private void Start() { }

}


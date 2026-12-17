namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ActivityRewardsButton : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI timerText; //Field offset: 0x20
	[SerializeField]
	private RectTransform buttonPos; //Field offset: 0x28
	[SerializeField]
	private GameObject alert; //Field offset: 0x30
	[SerializeField]
	[Space]
	private Image icon; //Field offset: 0x38
	[SerializeField]
	private Material grayScale; //Field offset: 0x40
	private IFeatureRewards _featureRewards; //Field offset: 0x48
	private IFeatureRank _featureRank; //Field offset: 0x50
	private int _lastRewardsCount; //Field offset: 0x58

	public ActivityRewardsButton() { }

	private void CheckTimerText() { }

	public void OnButtonClicked() { }

	public void ResetElement() { }

	public void Setup() { }

}


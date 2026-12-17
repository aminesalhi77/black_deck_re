//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class SayKitInterstitialCirclePopup : MonoBehaviour
{
	private static SayKitInterstitialCirclePopup _instance; //Field offset: 0x0
	private static string _place; //Field offset: 0x8
	[SerializeField]
	private Text timerText; //Field offset: 0x20
	[SerializeField]
	private Image progressBar; //Field offset: 0x28
	private float _remainingTime; //Field offset: 0x30
	public bool isShowing; //Field offset: 0x34
	private bool _isPaused; //Field offset: 0x35
	private bool _shouldSkipUpdate; //Field offset: 0x36
	private float _duration; //Field offset: 0x38
	private Action _interstitialCloseCallback; //Field offset: 0x40

	public SayKitInterstitialCirclePopup() { }

	public static SayKitInterstitialCirclePopup GetInstance() { }

	private void HidePopUp(string eventName, bool force, string rewardPlace = "") { }

	private void InternalShow(int countdown) { }

	private void OnApplicationPause(bool pauseStatus) { }

	public void ShowPopup(string place, Action onInterstitialClosed, int countdown) { }

	private void Update() { }

}


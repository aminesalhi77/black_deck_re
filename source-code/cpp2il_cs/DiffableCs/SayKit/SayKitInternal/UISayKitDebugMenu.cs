namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class UISayKitDebugMenu : MonoBehaviour
{
	private static UISayKitDebugMenu _instance; //Field offset: 0x0
	private string _selectedVersion; //Field offset: 0x20
	public Text configText; //Field offset: 0x28
	public Text sayKitVersionText; //Field offset: 0x30
	public Text idfaText; //Field offset: 0x38
	public Text ipCountryText; //Field offset: 0x40
	public Text localTimeText; //Field offset: 0x48
	public Text appKeyText; //Field offset: 0x50
	public Text gdprText; //Field offset: 0x58
	public Text sayKitLoadTime; //Field offset: 0x60
	public Text skAdNetworkStatus; //Field offset: 0x68
	public Text thermalState; //Field offset: 0x70
	public Text rateApp; //Field offset: 0x78
	public Button closeButton; //Field offset: 0x80
	public Button closeAndReloadButton; //Field offset: 0x88
	public Text selectVersionTitleText; //Field offset: 0x90
	public Button rewardedOffBtn; //Field offset: 0x98
	public Button interstitialOffBtn; //Field offset: 0xA0
	public Button bannerOffBtn; //Field offset: 0xA8
	public GameObject versionScrollViewContent; //Field offset: 0xB0
	public UISayKitVersionItem versionCardView; //Field offset: 0xB8
	private List<UISayKitVersionItem> _versionCards; //Field offset: 0xC0
	public Text minFPSRateText; //Field offset: 0xC8
	public Text minFPSSpikesText; //Field offset: 0xD0
	public Text fpsTagsText; //Field offset: 0xD8
	public Button reloadConfigBtn; //Field offset: 0xE0
	public Button openConfigsBtn; //Field offset: 0xE8
	public Button closeConfigBtn; //Field offset: 0xF0
	public GameObject goConfigsWindow; //Field offset: 0xF8
	public Button medDebuggerBtn; //Field offset: 0x100
	public GameObject goAdsInfoWindow; //Field offset: 0x108
	public GameObject adInfoScrollViewContent; //Field offset: 0x110
	public UISayKitAdInfoItem adInfoCardView; //Field offset: 0x118
	private List<UISayKitAdInfoItem> _adInfoCards; //Field offset: 0x120
	public Button openAdsInfoBtn; //Field offset: 0x128
	public Button closeAdsInfoBtn; //Field offset: 0x130
	public GameObject toast; //Field offset: 0x138
	private long _lastThermalCheckTimestampMs; //Field offset: 0x140

	public UISayKitDebugMenu() { }

	private void CloseAdsInfoWindow() { }

	private void CloseConfigsWindow() { }

	public void ConfigUpdated(bool updated) { }

	public static UISayKitDebugMenu GetInstance() { }

	public void HidePopup() { }

	private void OnBannerOffBtnClick() { }

	private void OnCloseAndReloadBtnClicked() { }

	private void OnCloseBtnClicked() { }

	private void OnInterstitialOffBtnClick() { }

	private void OnReloadConfigOffBtnClick() { }

	private void OnRewardedOffBtnClick() { }

	private void OpenAdsInfoWindow() { }

	private void OpenConfigsWindow() { }

	private void OpenMediationDebugger() { }

	public void SelectNewConfigVersion(string version) { }

	public void ShowPopup() { }

	private void Update() { }

	private void UpdateReloadConfigBtn() { }

	private void UpdateSelectedVersionInList() { }

}


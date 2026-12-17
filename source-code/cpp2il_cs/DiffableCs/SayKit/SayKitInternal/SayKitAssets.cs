namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
internal class SayKitAssets : ScriptableObject
{
	private const string AssetName = "SayKitAssets"; //Field offset: 0x0
	private static SayKitAssets _instance; //Field offset: 0x0
	[SerializeField]
	private SayKitUI _sayKitUI; //Field offset: 0x18
	[SerializeField]
	private SayKitUI _sayKitUiLandscape; //Field offset: 0x20
	[SerializeField]
	private SayKitInterstitialCirclePopup _sayKitInterstitialCirclePopup; //Field offset: 0x28
	[SerializeField]
	private SayKitAdIdPopup _sayKitAdIdPopup; //Field offset: 0x30

	public static SayKitAssets Instance
	{
		 get { } //Length: 228
	}

	public SayKitAdIdPopup SayKitAdIdPopupPrefab
	{
		 get { } //Length: 8
	}

	public SayKitInterstitialCirclePopup SayKitInterstitialCirclePopup
	{
		 get { } //Length: 8
	}

	public SayKitUI SayKitUI
	{
		 get { } //Length: 64
	}

	public SayKitAssets() { }

	public static SayKitAssets get_Instance() { }

	public SayKitAdIdPopup get_SayKitAdIdPopupPrefab() { }

	public SayKitInterstitialCirclePopup get_SayKitInterstitialCirclePopup() { }

	public SayKitUI get_SayKitUI() { }

}


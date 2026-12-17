namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class SayKitBridgeCallbacks : ISayKitBridgeCallbacks
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Action <>9__13_0; //Field offset: 0x8
		[Nullable(0)]
		public static Action <>9__19_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <OnInterstitialClosed>b__13_0() { }

		internal void <OnNonConfirmedPurchaseReceived>b__19_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public int number; //Field offset: 0x10
		public float progress; //Field offset: 0x14

		public <>c__DisplayClass10_0() { }

		internal void <OnInitStateChanged>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		[Nullable(0)]
		public string token; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal void <OnNotificationTokenReceived>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public string path; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal void <OnRemoteConfigUpdated>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public bool rewarded; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		internal void <OnRewardedClosed>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		[Nullable(0)]
		public string placement; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		internal void <OnSayCatalogueShown>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		[Nullable(0)]
		public string data; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		internal void <OnLocalizationsUpdated>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		[Nullable(0)]
		public string data; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		internal void <OnDeepLinkReceived>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public bool result; //Field offset: 0x10

		public <>c__DisplayClass18_0() { }

		internal void <OnSupportRequestSubmitted>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(0)]
		public string time; //Field offset: 0x10
		[Nullable(0)]
		public string type; //Field offset: 0x18
		[Nullable(0)]
		public string network; //Field offset: 0x20
		[Nullable(0)]
		public string creativeId; //Field offset: 0x28

		public <>c__DisplayClass6_0() { }

		internal void <OnAdShown>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public string type; //Field offset: 0x10
		[Nullable(0)]
		public string adRevenueInfo; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal void <OnAdRevenuePaid>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public string type; //Field offset: 0x10
		[Nullable(0)]
		public string adInfo; //Field offset: 0x18

		public <>c__DisplayClass8_0() { }

		internal void <OnAdDisplayed>b__0() { }

	}

	private const string TAG = "[SayKitBridgeCallbacks]"; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly SayKitBridgeCallbacks <Instance>k__BackingField; //Field offset: 0x0

	public static SayKitBridgeCallbacks Instance
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	private static SayKitBridgeCallbacks() { }

	public SayKitBridgeCallbacks() { }

	[CompilerGenerated]
	public static SayKitBridgeCallbacks get_Instance() { }

	public void Initialize() { }

	public override void OnAdDisplayed(string type, string adInfo) { }

	public override void OnAdRevenuePaid(string type, string adRevenueInfo) { }

	public override void OnAdShown(string type, string time, string network, string creativeId) { }

	public override void OnDeepLinkReceived(string data) { }

	public override void OnInAppProductChecked(string json) { }

	public override void OnInitStateChanged(int number, float progress) { }

	public override void OnInterstitialClosed() { }

	public override void OnLocalizationsUpdated(string data) { }

	public override void OnNonConfirmedPurchaseReceived() { }

	public override void OnNotificationTokenReceived(string token) { }

	public override void OnOfferwallRewardReceived(string data) { }

	public override void OnRemoteConfigUpdated(string path) { }

	public override void OnRewardedClosed(bool rewarded) { }

	public override void OnSayCatalogueShown(string placement) { }

	public override void OnSupportRequestSubmitted(bool result) { }

	private void SetSayKitBridgeCallbacks(ISayKitBridgeCallbacks listener) { }

}


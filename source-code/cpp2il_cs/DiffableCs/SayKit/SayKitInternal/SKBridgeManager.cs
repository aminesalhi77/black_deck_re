namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class SKBridgeManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Action <>9__31_0; //Field offset: 0x8
		[Nullable(0)]
		public static Action <>9__32_0; //Field offset: 0x10
		[Nullable(0)]
		public static Action <>9__63_0; //Field offset: 0x18
		[Nullable(0)]
		public static Action <>9__64_0; //Field offset: 0x20
		[Nullable(0)]
		public static Action <>9__67_0; //Field offset: 0x28
		[Nullable(0)]
		public static Action <>9__69_0; //Field offset: 0x30
		[Nullable(0)]
		public static Action <>9__89_0; //Field offset: 0x38
		[Nullable(0)]
		public static Action <>9__91_0; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal void <DisableLogs>b__89_0() { }

		internal void <DisablePremium>b__63_0() { }

		internal void <EnablePremium>b__64_0() { }

		internal void <RequestNotificationToken>b__69_0() { }

		internal void <RevokeGdprConsent>b__67_0() { }

		internal void <ShowMaxMediationDebug>b__91_0() { }

		internal void <TrackApplicationLoaded>b__31_0() { }

		internal void <TrackAvailableMemory>b__32_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		[Nullable(0)]
		public string place; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal bool <IsRewardedPlacementAvailable>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass101_0
	{
		[Nullable(0)]
		public string requestName; //Field offset: 0x10
		[Nullable(0)]
		public string requestData; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<String> onRequestResult; //Field offset: 0x20

		public <>c__DisplayClass101_0() { }

		internal void <RequestLiveServer>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass102_0
	{
		[Nullable(0)]
		public string deviceId; //Field offset: 0x10

		public <>c__DisplayClass102_0() { }

		internal void <SetExperimentDeviceId>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass106_0
	{
		[Nullable(0)]
		public string gameContext; //Field offset: 0x10

		public <>c__DisplayClass106_0() { }

		internal void <SetGameContext>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass107_0
	{
		[Nullable(0)]
		public string firebaseUserId; //Field offset: 0x10

		public <>c__DisplayClass107_0() { }

		internal void <SetFirebaseUserId>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass108_0
	{
		[Nullable(0)]
		public string url; //Field offset: 0x10

		public <>c__DisplayClass108_0() { }

		internal void <OpenCustomUrl>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass109_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public SKProductInfo[] productInfos; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public Action<SKProduct[], SKBillingError> onAvailableProductsFetched; //Field offset: 0x18

		public <>c__DisplayClass109_0() { }

		internal void <GetAvailableProducts>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		[Nullable(0)]
		public string place; //Field offset: 0x10
		public int countdown; //Field offset: 0x18

		public <>c__DisplayClass11_0() { }

		internal bool <IsInterstitialAvailable>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass110_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1, 1, 1})]
		public Action<String[], SKInAppSubscription[], SKBillingError> onPurchasedProductsFetched; //Field offset: 0x10

		public <>c__DisplayClass110_0() { }

		internal void <GetPurchasedProducts>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass111_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public Action<SKPurchasedProduct[], SKBillingError> onNonConfirmedProductsFetched; //Field offset: 0x10

		public <>c__DisplayClass111_0() { }

		internal void <GetNonConfirmedProducts>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass112_0
	{
		[Nullable(0)]
		public SKProductInfo productInfo; //Field offset: 0x10
		[Nullable(0)]
		public SKPurchaseOptions options; //Field offset: 0x18
		[Nullable(0)]
		public string offer; //Field offset: 0x20
		[Nullable(0)]
		public string placement; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Action<Boolean, SKPurchasedProduct, SKBillingError> onPurchaseProductCompleted; //Field offset: 0x30

		public <>c__DisplayClass112_0() { }

		internal void <PurchaseProduct>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass113_0
	{
		[Nullable(0)]
		public SKPurchasedProduct purchasedProduct; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<Boolean, SKBillingError> onConfirmProductCompleted; //Field offset: 0x18

		public <>c__DisplayClass113_0() { }

		internal void <ConfirmPurchase>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass114_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1, 1, 1})]
		public Action<String[], SKInAppSubscription[], SKBillingError> onRestorePurchasesCompleted; //Field offset: 0x10

		public <>c__DisplayClass114_0() { }

		internal void <RestorePurchases>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public string place; //Field offset: 0x10
		public int countdown; //Field offset: 0x18

		public <>c__DisplayClass12_0() { }

		internal bool <ShowInterstitial>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		[Nullable(0)]
		public string place; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		internal bool <IsRewardedAvailable>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		[Nullable(0)]
		public string place; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		internal bool <ShowRewarded>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		[Nullable(0)]
		public string place; //Field offset: 0x10
		[Nullable(0)]
		public string extra; //Field offset: 0x18

		public <>c__DisplayClass15_0() { }

		internal void <TrackInterstitialOffer>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		[Nullable(0)]
		public string place; //Field offset: 0x10
		[Nullable(0)]
		public string extra; //Field offset: 0x18

		public <>c__DisplayClass16_0() { }

		internal void <TrackRewardedOffer>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		[Nullable(0)]
		public string packageName; //Field offset: 0x10

		public <>c__DisplayClass20_0() { }

		internal bool <IsAppInstalled>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		[Nullable(0)]
		public string productId; //Field offset: 0x10

		public <>c__DisplayClass21_0() { }

		internal void <OpenGooglePlaySubscriptionCenter>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public int storeId; //Field offset: 0x10
		[Nullable(0)]
		public string skadData; //Field offset: 0x18
		[Nullable(0)]
		public string storeUrl; //Field offset: 0x20

		public <>c__DisplayClass22_0() { }

		internal void <OpenStoreProductView>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		[Nullable(0)]
		public string extra; //Field offset: 0x10

		public <>c__DisplayClass23_0() { }

		[NullableContext(0)]
		internal string <OpenSupportPage>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		[Nullable(0)]
		public string name; //Field offset: 0x10
		public float valueToSum; //Field offset: 0x18
		[Nullable(0)]
		public string paramsJson; //Field offset: 0x20

		public <>c__DisplayClass25_0() { }

		internal void <LogFacebookEvent>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		[Nullable(0)]
		public string name; //Field offset: 0x10
		public float valueToSum; //Field offset: 0x18
		[Nullable(0)]
		public string paramsJson; //Field offset: 0x20

		public <>c__DisplayClass26_0() { }

		internal void <LogFirebaseEvent>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		[Nullable(0)]
		public string key; //Field offset: 0x10
		[Nullable(0)]
		public string value; //Field offset: 0x18

		public <>c__DisplayClass27_0() { }

		internal void <SetFirebaseUserProperty>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		[Nullable(0)]
		public string message; //Field offset: 0x10

		public <>c__DisplayClass28_0() { }

		internal void <LogCrashlytics>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		[Nullable(0)]
		public Exception exception; //Field offset: 0x10

		public <>c__DisplayClass29_0() { }

		internal void <LogCrashlyticsException>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		[Nullable(0)]
		public string key; //Field offset: 0x10
		[Nullable(0)]
		public string value; //Field offset: 0x18

		public <>c__DisplayClass30_0() { }

		internal void <SetCrashlyticsParam>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		[Nullable(0)]
		public string name; //Field offset: 0x10
		public long param1; //Field offset: 0x18
		public long param2; //Field offset: 0x20
		public long param3; //Field offset: 0x28
		public long param4; //Field offset: 0x30
		[Nullable(0)]
		public string extra1; //Field offset: 0x38
		[Nullable(0)]
		public string extra2; //Field offset: 0x40
		[Nullable(0)]
		public string tag; //Field offset: 0x48
		[Nullable(0)]
		public string context; //Field offset: 0x50

		public <>c__DisplayClass33_0() { }

		internal void <TrackEvent>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		public int level; //Field offset: 0x10
		public long score; //Field offset: 0x18
		public int number; //Field offset: 0x20
		[Nullable(0)]
		public string extra1; //Field offset: 0x28
		[Nullable(0)]
		public string extra2; //Field offset: 0x30
		[Nullable(0)]
		public string tag; //Field offset: 0x38
		[Nullable(0)]
		public string context; //Field offset: 0x40

		public <>c__DisplayClass34_0() { }

		internal void <TrackLevelStarted>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		public int level; //Field offset: 0x10
		public long score; //Field offset: 0x18
		public int number; //Field offset: 0x20
		[Nullable(0)]
		public string extra1; //Field offset: 0x28
		[Nullable(0)]
		public string extra2; //Field offset: 0x30
		[Nullable(0)]
		public string tag; //Field offset: 0x38
		[Nullable(0)]
		public string context; //Field offset: 0x40

		public <>c__DisplayClass35_0() { }

		internal void <TrackLevelCompleted>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_0
	{
		public int level; //Field offset: 0x10
		public long score; //Field offset: 0x18
		public int number; //Field offset: 0x20
		[Nullable(0)]
		public string extra1; //Field offset: 0x28
		[Nullable(0)]
		public string extra2; //Field offset: 0x30
		[Nullable(0)]
		public string tag; //Field offset: 0x38
		[Nullable(0)]
		public string context; //Field offset: 0x40

		public <>c__DisplayClass36_0() { }

		internal void <TrackLevelFailed>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_0
	{
		public int number; //Field offset: 0x10
		[Nullable(0)]
		public string extra1; //Field offset: 0x18
		[Nullable(0)]
		public string extra2; //Field offset: 0x20
		[Nullable(0)]
		public string tag; //Field offset: 0x28
		[Nullable(0)]
		public string context; //Field offset: 0x30

		public <>c__DisplayClass37_0() { }

		internal void <TrackLevelExtraStarted>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass38_0
	{
		public long score; //Field offset: 0x10
		public int number; //Field offset: 0x18
		[Nullable(0)]
		public string extra1; //Field offset: 0x20
		[Nullable(0)]
		public string extra2; //Field offset: 0x28
		[Nullable(0)]
		public string tag; //Field offset: 0x30
		[Nullable(0)]
		public string context; //Field offset: 0x38

		public <>c__DisplayClass38_0() { }

		internal void <TrackLevelExtraCompleted>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		public long score; //Field offset: 0x10
		public int number; //Field offset: 0x18
		[Nullable(0)]
		public string extra1; //Field offset: 0x20
		[Nullable(0)]
		public string extra2; //Field offset: 0x28
		[Nullable(0)]
		public string tag; //Field offset: 0x30
		[Nullable(0)]
		public string context; //Field offset: 0x38

		public <>c__DisplayClass39_0() { }

		internal void <TrackLevelExtraFailed>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		public int number; //Field offset: 0x10
		[Nullable(0)]
		public string extra1; //Field offset: 0x18
		[Nullable(0)]
		public string extra2; //Field offset: 0x20
		[Nullable(0)]
		public string tag; //Field offset: 0x28
		[Nullable(0)]
		public string context; //Field offset: 0x30

		public <>c__DisplayClass40_0() { }

		internal void <TrackLevelStageStarted>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		public long score; //Field offset: 0x10
		public int number; //Field offset: 0x18
		[Nullable(0)]
		public string extra1; //Field offset: 0x20
		[Nullable(0)]
		public string extra2; //Field offset: 0x28
		[Nullable(0)]
		public string tag; //Field offset: 0x30
		[Nullable(0)]
		public string context; //Field offset: 0x38

		public <>c__DisplayClass41_0() { }

		internal void <TrackLevelStageCompleted>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass42_0
	{
		public long score; //Field offset: 0x10
		public int number; //Field offset: 0x18
		[Nullable(0)]
		public string extra1; //Field offset: 0x20
		[Nullable(0)]
		public string extra2; //Field offset: 0x28
		[Nullable(0)]
		public string tag; //Field offset: 0x30
		[Nullable(0)]
		public string context; //Field offset: 0x38

		public <>c__DisplayClass42_0() { }

		internal void <TrackLevelStageFailed>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass43_0
	{
		[Nullable(0)]
		public string name; //Field offset: 0x10
		public int number; //Field offset: 0x18
		[Nullable(0)]
		public string paramsJson; //Field offset: 0x20
		[Nullable(0)]
		public string tag; //Field offset: 0x28
		[Nullable(0)]
		public string context; //Field offset: 0x30

		public <>c__DisplayClass43_0() { }

		internal void <TrackChunkStarted>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass44_0
	{
		[Nullable(0)]
		public string paramsJson; //Field offset: 0x10
		[Nullable(0)]
		public string tag; //Field offset: 0x18
		[Nullable(0)]
		public string context; //Field offset: 0x20

		public <>c__DisplayClass44_0() { }

		internal void <TrackChunkCompleted>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_0
	{
		[Nullable(0)]
		public string paramsJson; //Field offset: 0x10
		[Nullable(0)]
		public string tag; //Field offset: 0x18
		[Nullable(0)]
		public string context; //Field offset: 0x20

		public <>c__DisplayClass45_0() { }

		internal void <TrackChunkFailed>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass46_0
	{
		[Nullable(0)]
		public string context; //Field offset: 0x10

		public <>c__DisplayClass46_0() { }

		internal void <TrackTutorialCompleted>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass47_0
	{
		[Nullable(0)]
		public string name; //Field offset: 0x10
		[Nullable(0)]
		public string step; //Field offset: 0x18
		[Nullable(0)]
		public string context; //Field offset: 0x20

		public <>c__DisplayClass47_0() { }

		internal void <TrackTutorialStep>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_0
	{
		[Nullable(0)]
		public string name; //Field offset: 0x10
		public int ownedItems; //Field offset: 0x18
		public int sourceType; //Field offset: 0x1C
		[Nullable(0)]
		public string paramsJson; //Field offset: 0x20
		[Nullable(0)]
		public string context; //Field offset: 0x28

		public <>c__DisplayClass48_0() { }

		internal void <TrackItem>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass49_0
	{
		[Nullable(0)]
		public string name; //Field offset: 0x10
		public int ownedItems; //Field offset: 0x18
		public int sourceType; //Field offset: 0x1C
		[Nullable(0)]
		public string paramsJson; //Field offset: 0x20
		[Nullable(0)]
		public string context; //Field offset: 0x28

		public <>c__DisplayClass49_0() { }

		internal void <TrackItemLoss>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass50_0
	{
		[Nullable(0)]
		public string screen; //Field offset: 0x10
		[Nullable(0)]
		public string element; //Field offset: 0x18
		[Nullable(0)]
		public string context; //Field offset: 0x20

		public <>c__DisplayClass50_0() { }

		internal void <TrackClick>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass51_0
	{
		[Nullable(0)]
		public string screen; //Field offset: 0x10
		[Nullable(0)]
		public string context; //Field offset: 0x18

		public <>c__DisplayClass51_0() { }

		internal void <TrackScreen>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass52_0
	{
		public long amount; //Field offset: 0x10
		public long total; //Field offset: 0x18
		[Nullable(0)]
		public string place; //Field offset: 0x20
		[Nullable(0)]
		public string extra; //Field offset: 0x28
		[Nullable(0)]
		public string context; //Field offset: 0x30

		public <>c__DisplayClass52_0() { }

		internal void <TrackHardIncome>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass53_0
	{
		public long amount; //Field offset: 0x10
		public long total; //Field offset: 0x18
		[Nullable(0)]
		public string place; //Field offset: 0x20
		[Nullable(0)]
		public string extra; //Field offset: 0x28
		[Nullable(0)]
		public string context; //Field offset: 0x30

		public <>c__DisplayClass53_0() { }

		internal void <TrackHardOutcome>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass54_0
	{
		public long amount; //Field offset: 0x10
		public long total; //Field offset: 0x18
		[Nullable(0)]
		public string place; //Field offset: 0x20
		[Nullable(0)]
		public string extra; //Field offset: 0x28
		[Nullable(0)]
		public string context; //Field offset: 0x30

		public <>c__DisplayClass54_0() { }

		internal void <TrackSoftIncome>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass55_0
	{
		public long amount; //Field offset: 0x10
		public long total; //Field offset: 0x18
		[Nullable(0)]
		public string place; //Field offset: 0x20
		[Nullable(0)]
		public string extra; //Field offset: 0x28
		[Nullable(0)]
		public string context; //Field offset: 0x30

		public <>c__DisplayClass55_0() { }

		internal void <TrackSoftOutcome>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass56_0
	{
		[Nullable(0)]
		public string json; //Field offset: 0x10

		public <>c__DisplayClass56_0() { }

		internal void <CheckInAppProduct>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass58_0
	{
		[Nullable(0)]
		public string sourceVersion; //Field offset: 0x10

		public <>c__DisplayClass58_0() { }

		internal void <RequestConfigMigration>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(0)]
		public string configJson; //Field offset: 0x10
		[Nullable(0)]
		public string environmentParams; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal void <InitIfNeeded>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass60_0
	{
		public int rate; //Field offset: 0x10

		public <>c__DisplayClass60_0() { }

		internal bool <ShowCustomRateAppPopup>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass73_0
	{
		[Nullable(0)]
		public string language; //Field offset: 0x10

		public <>c__DisplayClass73_0() { }

		internal bool <OverrideSystemLanguage>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass90_0
	{
		public int level; //Field offset: 0x10

		public <>c__DisplayClass90_0() { }

		internal void <OverrideTrackLevel>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass94_0
	{
		[Nullable(0)]
		public ISayKitBridgeCallbacks listener; //Field offset: 0x10

		public <>c__DisplayClass94_0() { }

		internal void <SetSayKitBridgeCallbacks>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass95_0
	{
		[Nullable(0)]
		public string placement; //Field offset: 0x10
		[Nullable(0)]
		public string catalogParams; //Field offset: 0x18

		public <>c__DisplayClass95_0() { }

		internal void <ShowSayCatalogue>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass96_0
	{
		[Nullable(0)]
		public string sourceType; //Field offset: 0x10

		public <>c__DisplayClass96_0() { }

		internal void <TrackSayCatalogueOffer>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass97_0
	{
		[Nullable(0)]
		public string place; //Field offset: 0x10
		[Nullable(0)]
		public string extra; //Field offset: 0x18

		public <>c__DisplayClass97_0() { }

		internal void <TrackInAppOffer>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass98_0
	{
		[Nullable(0)]
		public string playerId; //Field offset: 0x10

		public <>c__DisplayClass98_0() { }

		internal void <SetPlayerId>b__0() { }

	}

	[CompilerGenerated]
	private static readonly SKBridgeManager <Instance>k__BackingField; //Field offset: 0x0

	public static SKBridgeManager Instance
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	private static SKBridgeManager() { }

	public SKBridgeManager() { }

	public void CheckInAppProduct(string json) { }

	public void ConfirmPurchase(SKPurchasedProduct purchasedProduct, Action<Boolean, SKBillingError> onConfirmProductCompleted) { }

	public void DisableLogs() { }

	public void DisablePremium() { }

	public void EnablePremium() { }

	[CompilerGenerated]
	public static SKBridgeManager get_Instance() { }

	public string GetAdvertisingId() { }

	public string GetAppVersion() { }

	public int GetAppVersionCode() { }

	public string GetAppVersionFullName() { }

	public string GetAppVersionOriginalName() { }

	public AttributionResponseData GetAttributionData() { }

	public string GetATTStatus() { }

	public void GetAvailableProducts(SKProductInfo[] productInfos, Action<SKProduct[], SKBillingError> onAvailableProductsFetched) { }

	public float GetBackgroundBannerSize() { }

	public SayKitLanguage GetCurrentLanguage() { }

	public string GetDeviceId() { }

	public string GetDeviceModel() { }

	public string GetDeviceOs() { }

	public int GetFreeMemory() { }

	public string GetFullCurrentLanguage() { }

	public ValueTuple<String, CultureInfo> GetFullCurrentLanguageWithCultureInfo() { }

	public bool GetGdprStatus() { }

	public int GetInitStateNumber() { }

	public float GetInitStateProgress() { }

	public void GetNonConfirmedProducts(Action<SKPurchasedProduct[], SKBillingError> onNonConfirmedProductsFetched) { }

	public string GetNotificationToken() { }

	public int GetPlayingTime() { }

	public string GetPrivacyPolicyLink() { }

	public void GetPurchasedProducts(Action<String[], SKInAppSubscription[], SKBillingError> onPurchasedProductsFetched) { }

	public bool GetRateAppShown() { }

	public int GetRequestConfigTimestamp() { }

	public string GetRuntimeInfo() { }

	public int GetSdkVersionCode() { }

	public string GetSdkVersionName() { }

	public string GetSessionId() { }

	public int GetSubscriptionExpirationTimestamp() { }

	public string GetSystemProxy() { }

	public string GetThermalState() { }

	public int GetTotalMemory() { }

	public void HideBanner() { }

	public void InitIfNeeded(string configJson, string environmentParams) { }

	public bool IsAppInstalled(string packageName) { }

	public bool IsAppStoreAvailable() { }

	public bool IsFacebookSdkInitialized() { }

	public bool IsGdprApplicable() { }

	public bool IsInitialized() { }

	public bool IsInterstitialAvailable(string place, int countdown = 0) { }

	public bool IsPremium() { }

	public bool IsRewardedAvailable(string place) { }

	public bool IsRewardedPlacementAvailable(string place) { }

	public void LogCrashlytics(string message) { }

	public void LogCrashlyticsException(Exception exception) { }

	public void LogFacebookEvent(string name, float valueToSum, string paramsJson) { }

	public void LogFirebaseEvent(string name, float valueToSum, string paramsJson) { }

	public void OpenCustomUrl(string url) { }

	public void OpenGooglePlaySubscriptionCenter(string productId) { }

	public void OpenStoreProductView(int storeId, string skadData, string storeUrl) { }

	public string OpenSupportPage(string extra) { }

	public void OpenSystemSettings() { }

	public bool OverrideSystemLanguage(string language) { }

	public void OverrideTrackLevel(int level) { }

	public string PrioritizedLanguages() { }

	public void PurchaseProduct(SKProductInfo productInfo, string offer, string placement, Action<Boolean, SKPurchasedProduct, SKBillingError> onPurchaseProductCompleted, SKPurchaseOptions options = null) { }

	public void RequestConfigMigration(string sourceVersion) { }

	public void RequestLiveServer(string requestName, string requestData, Action<String> onRequestResult) { }

	public void RequestNotificationToken() { }

	public bool RequestRemoteConfigUpdate() { }

	public void RestorePurchases(Action<String[], SKInAppSubscription[], SKBillingError> onRestorePurchasesCompleted) { }

	public void RevokeGdprConsent() { }

	public void SetCrashlyticsParam(string key, string value) { }

	public void SetExperimentDeviceId(string deviceId) { }

	public void SetFirebaseUserId(string firebaseUserId) { }

	public void SetFirebaseUserProperty(string key, string value) { }

	public void SetGameContext(string gameContext) { }

	public void SetPlayerId(string playerId) { }

	public void SetSayKitBridgeCallbacks(ISayKitBridgeCallbacks listener) { }

	public void ShowBanner() { }

	public bool ShowCustomRateAppPopup(int rate) { }

	public bool ShowInterstitial(string place, int countdown = 0) { }

	public void ShowMaxMediationDebug() { }

	public bool ShowRateAppPopup() { }

	public bool ShowRewarded(string place) { }

	public void ShowSayCatalogue(string placement, string catalogParams = "") { }

	public void TrackApplicationLoaded() { }

	public void TrackAvailableMemory() { }

	public void TrackChunkCompleted(string paramsJson, string tag, string context = null) { }

	public void TrackChunkFailed(string paramsJson, string tag, string context = null) { }

	public void TrackChunkStarted(string name, int number, string paramsJson, string tag, string context = null) { }

	public void TrackClick(string screen, string element, string context = null) { }

	public void TrackEvent(string name, long param1 = 0, long param2 = 0, long param3 = 0, long param4 = 0, string extra1 = "", string extra2 = "", string tag = "", string context = null) { }

	public void TrackHardIncome(long amount, long total, string place, string extra, string context = null) { }

	public void TrackHardOutcome(long amount, long total, string place, string extra, string context = null) { }

	public void TrackInAppOffer(string place, string extra) { }

	public void TrackInterstitialOffer(string place, string extra) { }

	public void TrackItem(string name, int ownedItems, int sourceType, string paramsJson, string context = null) { }

	public void TrackItemLoss(string name, int ownedItems, int sourceType, string paramsJson, string context = null) { }

	public void TrackLevelCompleted(int level, long score, int number, string extra1, string extra2, string tag, string context = null) { }

	public void TrackLevelExtraCompleted(long score, int number, string extra1, string extra2, string tag, string context = null) { }

	public void TrackLevelExtraFailed(long score, int number, string extra1, string extra2, string tag, string context = null) { }

	public void TrackLevelExtraStarted(int number, string extra1, string extra2, string tag, string context = null) { }

	public void TrackLevelFailed(int level, long score, int number, string extra1, string extra2, string tag, string context = null) { }

	public void TrackLevelStageCompleted(long score, int number, string extra1, string extra2, string tag, string context = null) { }

	public void TrackLevelStageFailed(long score, int number, string extra1, string extra2, string tag, string context = null) { }

	public void TrackLevelStageStarted(int number, string extra1, string extra2, string tag, string context = null) { }

	public void TrackLevelStarted(int level, long score, int number, string extra1, string extra2, string tag, string context = null) { }

	public void TrackRewardedOffer(string place, string extra) { }

	public void TrackSayCatalogueOffer(string sourceType) { }

	public void TrackScreen(string screen, string context = null) { }

	public void TrackSoftIncome(long amount, long total, string place, string extra, string context = null) { }

	public void TrackSoftOutcome(long amount, long total, string place, string extra, string context = null) { }

	public void TrackTutorialCompleted(string context = null) { }

	public void TrackTutorialStep(string name, string step, string context = null) { }

}


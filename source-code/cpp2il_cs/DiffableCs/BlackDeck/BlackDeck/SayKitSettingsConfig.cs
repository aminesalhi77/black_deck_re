namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class SayKitSettingsConfig
{
	public int IsActive; //Field offset: 0x10
	public int IsBetaTest; //Field offset: 0x14
	public string CodeVersion; //Field offset: 0x18
	public bool IsHelpshiftEnabled; //Field offset: 0x20
	public bool CompressOnServerMigrate; //Field offset: 0x21
	public bool DelayOnResume; //Field offset: 0x22
	public int DelayOnResumeDuration; //Field offset: 0x24
	public bool IsStepByStepLoading; //Field offset: 0x28
	public bool IsCrateAllPoolAtStart; //Field offset: 0x29
	public bool UseNakamaSubscriptions; //Field offset: 0x2A
	public bool LocalDataJsonFormat; //Field offset: 0x2B
	public bool IsWriteLocalDataViaTempFile; //Field offset: 0x2C
	public bool IsWaitInitArenaOnLoad; //Field offset: 0x2D
	public string SentryDns; //Field offset: 0x30
	public string TapjoyKey; //Field offset: 0x38
	public List<String> TapjoyPlacements; //Field offset: 0x40
	public string TapjoyCurrencyId; //Field offset: 0x48
	public int TapjoyExchange; //Field offset: 0x50
	public int BundlesTryCount; //Field offset: 0x54
	public int BundlesTryDelay; //Field offset: 0x58
	public int BundlesTimeout; //Field offset: 0x5C
	public int GuildInfoCooldownMinutes; //Field offset: 0x60
	public int RemoteAssetsTimeOut; //Field offset: 0x64
	public int RemoteAssetsTryCount; //Field offset: 0x68
	public int RemoteAssetsTryDelay; //Field offset: 0x6C
	public int RemoteAssetsLongTimeout; //Field offset: 0x70
	public bool IsDontWaitRemoteAssets; //Field offset: 0x74
	public int GetServerTimeTimeOut; //Field offset: 0x78
	public bool EnableOperations; //Field offset: 0x7C
	public bool UseX2SpeedByDefault; //Field offset: 0x7D
	public bool IsSentryEnabled; //Field offset: 0x7E
	public bool CanPurchaseChipsViaGems; //Field offset: 0x7F
	public bool Use3dChipInSummonWindow; //Field offset: 0x80
	public bool IsProtoConfigs; //Field offset: 0x81
	public bool IsExternalPaymentService; //Field offset: 0x82
	public int IapInitTryCount; //Field offset: 0x84
	public bool IapInitIgnoreError; //Field offset: 0x88
	public string MarketUrl; //Field offset: 0x90

	public SayKitSettingsConfig() { }

	public bool CheckProtoConfigs() { }

}


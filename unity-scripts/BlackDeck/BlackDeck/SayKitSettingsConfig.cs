using System;
using System.Collections.Generic;

namespace BlackDeck;

[Serializable]
public class SayKitSettingsConfig
{
	public int IsActive;

	public int IsBetaTest;

	public string CodeVersion;

	public bool IsHelpshiftEnabled;

	public bool CompressOnServerMigrate;

	public bool DelayOnResume;

	public int DelayOnResumeDuration;

	public bool IsStepByStepLoading;

	public bool IsCrateAllPoolAtStart;

	public bool UseNakamaSubscriptions;

	public bool LocalDataJsonFormat;

	public bool IsWriteLocalDataViaTempFile;

	public bool IsWaitInitArenaOnLoad;

	public string SentryDns;

	public string TapjoyKey;

	public List<string> TapjoyPlacements;

	public string TapjoyCurrencyId;

	public int TapjoyExchange;

	public int BundlesTryCount;

	public int BundlesTryDelay;

	public int BundlesTimeout;

	public int GuildInfoCooldownMinutes;

	public int RemoteAssetsTimeOut;

	public int RemoteAssetsTryCount;

	public int RemoteAssetsTryDelay;

	public int RemoteAssetsLongTimeout;

	public bool IsDontWaitRemoteAssets;

	public int GetServerTimeTimeOut;

	public bool EnableOperations;

	public bool UseX2SpeedByDefault;

	public bool IsSentryEnabled;

	public bool CanPurchaseChipsViaGems;

	public bool Use3dChipInSummonWindow;

	public bool IsProtoConfigs;

	public bool IsExternalPaymentService;

	public int IapInitTryCount;

	public bool IapInitIgnoreError;

	public string MarketUrl;

	public bool CheckProtoConfigs()
	{
		return false;
	}
}

using System;

namespace BlackDeck.Editor.Login;

[Serializable]
public class AccountDetails
{
	public BackendType BackendType;

	public ConfigEnums.LoginProviderType AuthType;

	public bool IsTestDevAndStageSwitch;

	public bool IsLocalConfigs;

	public bool IgnoreBundleValidation;

	public bool AntiCheatImmuneNewUser;

	public bool IsUseFakeConfigID;

	public int FakeConfigID;

	public bool OverrideNetworkMode;

	public NetworkMode NetworkMode;

	public bool OverrideNakamaSettings;

	public string NakamaScheme;

	public string NakamaServerKey;

	public string NakamaServerAddress;

	public int NakamaServerPort;

	public bool NakamaSecure;

	public bool AutoCreate;

	public int RankMin;

	public int RankMax;

	public int CupsMin;

	public int CupsMax;

	public AutoCreateResource[] Resource;

	public bool IsSaveRequestsResult;

	public bool IsLoadRequestsResult;
}

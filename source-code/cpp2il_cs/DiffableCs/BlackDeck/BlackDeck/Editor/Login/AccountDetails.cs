namespace BlackDeck.Editor.Login;

[Nullable(0)]
[NullableContext(1)]
public class AccountDetails
{
	public BackendType BackendType; //Field offset: 0x10
	public LoginProviderType AuthType; //Field offset: 0x14
	public bool IsTestDevAndStageSwitch; //Field offset: 0x18
	public bool IsLocalConfigs; //Field offset: 0x19
	public bool IgnoreBundleValidation; //Field offset: 0x1A
	public bool AntiCheatImmuneNewUser; //Field offset: 0x1B
	public bool IsUseFakeConfigID; //Field offset: 0x1C
	public int FakeConfigID; //Field offset: 0x20
	public bool OverrideNetworkMode; //Field offset: 0x24
	public NetworkMode NetworkMode; //Field offset: 0x28
	public bool OverrideNakamaSettings; //Field offset: 0x2C
	public string NakamaScheme; //Field offset: 0x30
	public string NakamaServerKey; //Field offset: 0x38
	public string NakamaServerAddress; //Field offset: 0x40
	public int NakamaServerPort; //Field offset: 0x48
	public bool NakamaSecure; //Field offset: 0x4C
	public bool AutoCreate; //Field offset: 0x4D
	public int RankMin; //Field offset: 0x50
	public int RankMax; //Field offset: 0x54
	public int CupsMin; //Field offset: 0x58
	public int CupsMax; //Field offset: 0x5C
	public AutoCreateResource[] Resource; //Field offset: 0x60
	public bool IsSaveRequestsResult; //Field offset: 0x68
	public bool IsLoadRequestsResult; //Field offset: 0x69

	public AccountDetails() { }

}


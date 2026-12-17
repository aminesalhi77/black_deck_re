using UnityEngine;
using UnityEngine.Serialization;

namespace BlackDeck;

[CreateAssetMenu(fileName = "LoginSettings", menuName = "ScriptableObject/Configs/LoginSettings", order = 0)]
public class LoginSettings : ScriptableObject
{
	[SerializeField]
	private BackendType backendType;

	[SerializeField]
	public ConfigEnums.LoginProviderType authType;

	[FormerlySerializedAs("customId")]
	[SerializeField]
	public string authToken;

	[SerializeField]
	public bool isTestDevAndStageSwitch;

	[Space]
	[SerializeField]
	public bool isLocalConfigs;

	[SerializeField]
	public ConfigSource localConfigSource;

	[SerializeField]
	public string localConfigPath;

	[SerializeField]
	[Space]
	public bool ignoreBundleValidation;

	[SerializeField]
	private bool antiCheatImmuneNewUser;

	[SerializeField]
	private bool isUseFakeConfigSettings;

	[SerializeField]
	private int fakeConfigID;

	[SerializeField]
	private string[] fakeAbTags;

	[Header("Network")]
	[SerializeField]
	public bool OverrideNetworkMode;

	[SerializeField]
	public NetworkMode NetworkMode;

	[SerializeField]
	public bool OverrideNakamaSettings;

	[SerializeField]
	public string NakamaScheme;

	[SerializeField]
	public string NakamaServerKey;

	[SerializeField]
	public string NakamaServerAddress;

	[SerializeField]
	public int NakamaServerPort;

	[SerializeField]
	public bool NakamaSecure;

	[SerializeField]
	[Header("Auto accounts")]
	public bool autoCreate;

	[SerializeField]
	public int rankMin;

	[SerializeField]
	public int rankMax;

	[SerializeField]
	public int cupsMin;

	[SerializeField]
	public int cupsMax;

	[SerializeField]
	public AutoCreateResource[] resource;

	[SerializeField]
	[Header("TestRequests")]
	public bool isSaveRequestsResult;

	[SerializeField]
	public bool isLoadRequestsResult;

	public static bool IsUseFakeConfigSettings
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static string[] FakeAbTags
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool IsUseFakeConfigIDInternal => false;

	public static int FakeConfigID
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int FakeConfigIDInternal => 0;
}

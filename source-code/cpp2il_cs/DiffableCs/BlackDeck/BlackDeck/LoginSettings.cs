namespace BlackDeck;

[CreateAssetMenu(fileName = "LoginSettings", menuName = "ScriptableObject/Configs/LoginSettings", order = 0)]
[Nullable(0)]
[NullableContext(1)]
public class LoginSettings : ScriptableObject
{
	[SerializeField]
	private BackendType backendType; //Field offset: 0x18
	[SerializeField]
	public LoginProviderType authType; //Field offset: 0x1C
	[FormerlySerializedAs("customId")]
	[SerializeField]
	public string authToken; //Field offset: 0x20
	[SerializeField]
	public bool isTestDevAndStageSwitch; //Field offset: 0x28
	[SerializeField]
	[Space]
	public bool isLocalConfigs; //Field offset: 0x29
	[SerializeField]
	public ConfigSource localConfigSource; //Field offset: 0x2C
	[SerializeField]
	public string localConfigPath; //Field offset: 0x30
	[SerializeField]
	[Space]
	public bool ignoreBundleValidation; //Field offset: 0x38
	[SerializeField]
	private bool antiCheatImmuneNewUser; //Field offset: 0x39
	[SerializeField]
	private bool isUseFakeConfigSettings; //Field offset: 0x3A
	[SerializeField]
	private int fakeConfigID; //Field offset: 0x3C
	[SerializeField]
	private String[] fakeAbTags; //Field offset: 0x40
	[Header("Network")]
	[SerializeField]
	public bool OverrideNetworkMode; //Field offset: 0x48
	[SerializeField]
	public NetworkMode NetworkMode; //Field offset: 0x4C
	[SerializeField]
	public bool OverrideNakamaSettings; //Field offset: 0x50
	[SerializeField]
	public string NakamaScheme; //Field offset: 0x58
	[SerializeField]
	public string NakamaServerKey; //Field offset: 0x60
	[SerializeField]
	public string NakamaServerAddress; //Field offset: 0x68
	[SerializeField]
	public int NakamaServerPort; //Field offset: 0x70
	[SerializeField]
	public bool NakamaSecure; //Field offset: 0x74
	[Header("Auto accounts")]
	[SerializeField]
	public bool autoCreate; //Field offset: 0x75
	[SerializeField]
	public int rankMin; //Field offset: 0x78
	[SerializeField]
	public int rankMax; //Field offset: 0x7C
	[SerializeField]
	public int cupsMin; //Field offset: 0x80
	[SerializeField]
	public int cupsMax; //Field offset: 0x84
	[SerializeField]
	public AutoCreateResource[] resource; //Field offset: 0x88
	[Header("TestRequests")]
	[SerializeField]
	public bool isSaveRequestsResult; //Field offset: 0x90
	[SerializeField]
	public bool isLoadRequestsResult; //Field offset: 0x91

	public static String[] FakeAbTags
	{
		 get { } //Length: 116
		 set { } //Length: 96
	}

	public static int FakeConfigID
	{
		 get { } //Length: 68
		 set { } //Length: 76
	}

	public int FakeConfigIDInternal
	{
		 get { } //Length: 8
	}

	public bool IsUseFakeConfigIDInternal
	{
		 get { } //Length: 8
	}

	public static bool IsUseFakeConfigSettings
	{
		 get { } //Length: 80
		 set { } //Length: 84
	}

	public LoginSettings() { }

	public static String[] get_FakeAbTags() { }

	public static int get_FakeConfigID() { }

	public int get_FakeConfigIDInternal() { }

	public bool get_IsUseFakeConfigIDInternal() { }

	public static bool get_IsUseFakeConfigSettings() { }

	public static void set_FakeAbTags(String[] value) { }

	public static void set_FakeConfigID(int value) { }

	public static void set_IsUseFakeConfigSettings(bool value) { }

}


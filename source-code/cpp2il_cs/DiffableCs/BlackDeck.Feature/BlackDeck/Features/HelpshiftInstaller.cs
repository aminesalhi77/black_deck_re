namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class HelpshiftInstaller : MonoBehaviour
{
	private const string HelpshiftDomainName = "blackdeck.helpshift.com"; //Field offset: 0x0
	private const string HelpshiftAppId = "blackdeck_platform_20230830135155592-d797cb4a22e3750"; //Field offset: 0x0
	[CompilerGenerated]
	private static HelpshiftSdk <HelpshiftSdk>k__BackingField; //Field offset: 0x0

	public private static HelpshiftSdk HelpshiftSdk
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 88
	}

	public HelpshiftInstaller() { }

	private void Awake() { }

	[CompilerGenerated]
	public static HelpshiftSdk get_HelpshiftSdk() { }

	private Dictionary<String, Object> GetHelpshiftConfig() { }

	[CompilerGenerated]
	private static void set_HelpshiftSdk(HelpshiftSdk value) { }

}


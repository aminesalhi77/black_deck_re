using System.Collections.Generic;
using Helpshift;
using UnityEngine;

namespace BlackDeck.Features;

public class HelpshiftInstaller : MonoBehaviour
{
	private const string HelpshiftDomainName = "blackdeck.helpshift.com";

	private const string HelpshiftAppId = "blackdeck_platform_20230830135155592-d797cb4a22e3750";

	public static HelpshiftSdk HelpshiftSdk { get; private set; }

	private void Awake()
	{
	}

	private Dictionary<string, object> GetHelpshiftConfig()
	{
		return null;
	}
}

using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DEV_ConfigMailLauncher", menuName = "ScriptableObject/Mail/DEV_ConfigMailLauncher", order = 108)]
public class DevConfigMailLauncher : BaseConfig
{
	public MailConfig MailConfig;

	public List<string> Versions;

	public bool IsMailConfigValid()
	{
		return false;
	}
}

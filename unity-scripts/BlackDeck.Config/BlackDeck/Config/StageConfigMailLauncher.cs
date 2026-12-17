using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "STAGE_ConfigMailLauncher", menuName = "ScriptableObject/Mail/STAGE_ConfigMailLauncher", order = 109)]
public class StageConfigMailLauncher : BaseConfig
{
	public MailConfig MailConfig;

	public List<string> Versions;

	public bool IsMailConfigValid()
	{
		return false;
	}
}

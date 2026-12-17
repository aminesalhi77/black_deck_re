using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "PROD_ConfigMailLauncher", menuName = "ScriptableObject/Mail/PROD_ConfigMailLauncher", order = 108)]
public class ProdConfigMailLauncher : BaseConfig
{
	public MailConfig MailConfig;

	public List<string> Versions;

	public bool IsMailConfigValid()
	{
		return false;
	}
}

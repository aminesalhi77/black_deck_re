using System.Collections.Generic;
using Helpshift;
using UnityEngine;
using UnityEngine.UI;

namespace HelpshiftExample;

public class HelpshiftUserLoginEventListener : MonoBehaviour, IHelpshiftUserLoginEventListener
{
	private HelpshiftSdk _helpshiftX;

	private Text statusText;

	public void OnLoginSuccess()
	{
	}

	public void OnLoginFailure(string reason, Dictionary<string, string> errorMap)
	{
	}

	private void UpdateStatusUI(string message)
	{
	}
}

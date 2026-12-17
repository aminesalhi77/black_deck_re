using System.Collections.Generic;
using Helpshift;
using UnityEngine;

namespace HelpshiftExample;

public class HelpshiftExampleScript : MonoBehaviour
{
	private HelpshiftSdk _helpshiftX;

	private HelpshiftXExampleDebug _helpshiftDebug;

	private Dictionary<string, object> cifDictionary;

	private Dictionary<string, object> genericConfigDictionary;

	private void Awake()
	{
	}

	public void updatePushTokenOnUI()
	{
	}

	public void ShowConversation()
	{
	}

	public void ShowFAQs()
	{
	}

	public void ShowFAQSection()
	{
	}

	public void ShowSingleFAQ()
	{
	}

	public void AddUserTrail()
	{
	}

	public void AddDebugLog()
	{
	}

	public void SetSDKLanguage()
	{
	}

	public void LeaveBreadCrumb()
	{
	}

	public void ClearBreadCrumb()
	{
	}

	public void ClearAnonUser()
	{
	}

	public void RequestUnreadCount()
	{
	}

	public void Login()
	{
	}

	public void Logout()
	{
	}

	public void GetPluginVersion()
	{
	}

	public void CloseHelpshift()
	{
	}

	private void CloseSession()
	{
	}

	public void openMiscFeatureScene()
	{
	}

	public void Purge()
	{
	}

	public void AddCIF()
	{
	}

	public void AddGenericConfig()
	{
	}

	public void ClearConfig()
	{
	}

	public void LoadIdentityScene()
	{
	}

	public void openEventLogger()
	{
	}

	private Dictionary<string, string> GetUserDetails()
	{
		return null;
	}

	private Dictionary<string, object> GetConversationConfig()
	{
		return null;
	}

	public static Dictionary<string, object> GetCifs()
	{
		return null;
	}

	private Dictionary<string, object> GetInstallConfig()
	{
		return null;
	}

	private string getDataFromInputField(string fieldName)
	{
		return null;
	}

	private void setDataInInputField(string fieldName, string value)
	{
	}

	private bool getFlagFromToggleField(string fieldName)
	{
		return false;
	}

	private void setFlagInToggleField(string fieldName, bool value)
	{
	}

	private string getDataFromDropDownField(string fieldName)
	{
		return null;
	}
}

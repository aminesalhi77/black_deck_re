using System.Collections.Generic;
using Helpshift;
using UnityEngine;

namespace HelpshiftExample;

public class HelpshiftIdentityLoginScript : MonoBehaviour
{
	private HelpshiftSdk _helpshiftX;

	private HelpshiftUserLoginEventListener _userLoginEventListener;

	private Dictionary<string, object> loginConfig;

	private Dictionary<string, object> appAttributes;

	private Dictionary<string, string> appAttributesCUF;

	private Dictionary<string, object> masterAttributes;

	private Dictionary<string, string> masterAttributesCUF;

	private void Awake()
	{
	}

	public void LoginIdentityUser()
	{
	}

	public void AddUserIdentities()
	{
	}

	public void LoginAnonIdentityUser()
	{
	}

	public void AddLoginConfig()
	{
	}

	public void AddAppAttributesConfig()
	{
	}

	public void AddMasterAttributesConfig()
	{
	}

	public void AddAppAttributesCUF()
	{
	}

	public void AddMasterAttributesCUF()
	{
	}

	public void UpdateAppAttributes()
	{
	}

	public void ClearData()
	{
	}

	public void UpdateMasterAttributes()
	{
	}

	public void CloseIdentityScene()
	{
	}

	public void openEventLogger()
	{
	}

	private string getDataFromInputField(string fieldName)
	{
		return null;
	}

	private void setDataInInputField(string fieldName, string value)
	{
	}
}

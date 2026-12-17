namespace HelpshiftExample;

[Nullable(0)]
[NullableContext(1)]
public class HelpshiftExampleScript : MonoBehaviour
{
	private HelpshiftSdk _helpshiftX; //Field offset: 0x20
	private HelpshiftXExampleDebug _helpshiftDebug; //Field offset: 0x28
	private Dictionary<String, Object> cifDictionary; //Field offset: 0x30
	private Dictionary<String, Object> genericConfigDictionary; //Field offset: 0x38

	public HelpshiftExampleScript() { }

	public void AddCIF() { }

	public void AddDebugLog() { }

	public void AddGenericConfig() { }

	public void AddUserTrail() { }

	private void Awake() { }

	public void ClearAnonUser() { }

	public void ClearBreadCrumb() { }

	public void ClearConfig() { }

	public void CloseHelpshift() { }

	private void CloseSession() { }

	public static Dictionary<String, Object> GetCifs() { }

	private Dictionary<String, Object> GetConversationConfig() { }

	private string getDataFromDropDownField(string fieldName) { }

	private string getDataFromInputField(string fieldName) { }

	private bool getFlagFromToggleField(string fieldName) { }

	private Dictionary<String, Object> GetInstallConfig() { }

	public void GetPluginVersion() { }

	private Dictionary<String, String> GetUserDetails() { }

	public void LeaveBreadCrumb() { }

	public void LoadIdentityScene() { }

	public void Login() { }

	public void Logout() { }

	public void openEventLogger() { }

	public void openMiscFeatureScene() { }

	public void Purge() { }

	public void RequestUnreadCount() { }

	private void setDataInInputField(string fieldName, string value) { }

	private void setFlagInToggleField(string fieldName, bool value) { }

	public void SetSDKLanguage() { }

	public void ShowConversation() { }

	public void ShowFAQs() { }

	public void ShowFAQSection() { }

	public void ShowSingleFAQ() { }

	public void updatePushTokenOnUI() { }

}


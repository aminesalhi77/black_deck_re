namespace HelpshiftExample;

[Nullable(0)]
[NullableContext(1)]
public class HelpshiftIdentityLoginScript : MonoBehaviour
{
	private HelpshiftSdk _helpshiftX; //Field offset: 0x20
	private HelpshiftUserLoginEventListener _userLoginEventListener; //Field offset: 0x28
	private Dictionary<String, Object> loginConfig; //Field offset: 0x30
	private Dictionary<String, Object> appAttributes; //Field offset: 0x38
	private Dictionary<String, String> appAttributesCUF; //Field offset: 0x40
	private Dictionary<String, Object> masterAttributes; //Field offset: 0x48
	private Dictionary<String, String> masterAttributesCUF; //Field offset: 0x50

	public HelpshiftIdentityLoginScript() { }

	public void AddAppAttributesConfig() { }

	public void AddAppAttributesCUF() { }

	public void AddLoginConfig() { }

	public void AddMasterAttributesConfig() { }

	public void AddMasterAttributesCUF() { }

	public void AddUserIdentities() { }

	private void Awake() { }

	public void ClearData() { }

	public void CloseIdentityScene() { }

	private string getDataFromInputField(string fieldName) { }

	public void LoginAnonIdentityUser() { }

	public void LoginIdentityUser() { }

	public void openEventLogger() { }

	private void setDataInInputField(string fieldName, string value) { }

	public void UpdateAppAttributes() { }

	public void UpdateMasterAttributes() { }

}


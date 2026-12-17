namespace HelpshiftExample;

[Nullable(0)]
[NullableContext(1)]
public class HelpshiftUserLoginEventListener : MonoBehaviour, IHelpshiftUserLoginEventListener
{
	private HelpshiftSdk _helpshiftX; //Field offset: 0x20
	private Text statusText; //Field offset: 0x28

	public HelpshiftUserLoginEventListener() { }

	public override void OnLoginFailure(string reason, Dictionary<String, String> errorMap) { }

	public override void OnLoginSuccess() { }

	private void UpdateStatusUI(string message) { }

}


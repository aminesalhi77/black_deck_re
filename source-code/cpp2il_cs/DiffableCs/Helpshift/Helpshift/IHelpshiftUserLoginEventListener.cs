namespace Helpshift;

[NullableContext(1)]
public interface IHelpshiftUserLoginEventListener
{

	public void OnLoginFailure(string reason, Dictionary<String, String> errorMap) { }

	public void OnLoginSuccess() { }

}


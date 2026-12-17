namespace PlayFab.Public;

[NullableContext(1)]
public interface IScreenTimeTracker
{

	public void ClientSessionStart(string entityId, string entityType, string playFabUserId) { }

	public void OnApplicationFocus(bool isFocused) { }

	public void OnApplicationQuit() { }

	public void OnDestroy() { }

	public void OnDisable() { }

	public void OnEnable() { }

	public void Send() { }

}


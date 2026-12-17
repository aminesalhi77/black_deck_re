namespace PlayFab;

[NullableContext(1)]
public interface ITransportPlugin : IPlayFabPlugin
{

	public bool IsInitialized
	{
		 get { } //Length: 0
	}

	public bool get_IsInitialized() { }

	public int GetPendingMessages() { }

	public void Initialize() { }

	public void MakeApiCall(object reqContainer) { }

	public void OnDestroy() { }

	public void SimpleGetCall(string fullUrl, Action<Byte[]> successCallback, Action<String> errorCallback) { }

	public void SimplePostCall(string fullUrl, Byte[] payload, Action<Byte[]> successCallback, Action<String> errorCallback) { }

	public void SimplePutCall(string fullUrl, Byte[] payload, Action<Byte[]> successCallback, Action<String> errorCallback) { }

	public void Update() { }

}


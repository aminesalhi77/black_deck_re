namespace PlayFab;

[Nullable(0)]
[NullableContext(1)]
public class PlayFabDataInstanceAPI : IPlayFabInstanceApi
{
	public readonly PlayFabApiSettings apiSettings; //Field offset: 0x10
	public readonly PlayFabAuthenticationContext authenticationContext; //Field offset: 0x18

	public PlayFabDataInstanceAPI(PlayFabAuthenticationContext context) { }

	public PlayFabDataInstanceAPI(PlayFabApiSettings settings, PlayFabAuthenticationContext context) { }

	public void AbortFileUploads(AbortFileUploadsRequest request, Action<AbortFileUploadsResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void DeleteFiles(DeleteFilesRequest request, Action<DeleteFilesResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void FinalizeFileUploads(FinalizeFileUploadsRequest request, Action<FinalizeFileUploadsResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void ForgetAllCredentials() { }

	public void GetFiles(GetFilesRequest request, Action<GetFilesResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void GetObjects(GetObjectsRequest request, Action<GetObjectsResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void InitiateFileUploads(InitiateFileUploadsRequest request, Action<InitiateFileUploadsResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public bool IsEntityLoggedIn() { }

	public void SetObjects(SetObjectsRequest request, Action<SetObjectsResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

}


namespace PlayFab;

[Nullable(0)]
[NullableContext(1)]
public class PlayFabExperimentationInstanceAPI : IPlayFabInstanceApi
{
	public readonly PlayFabApiSettings apiSettings; //Field offset: 0x10
	public readonly PlayFabAuthenticationContext authenticationContext; //Field offset: 0x18

	public PlayFabExperimentationInstanceAPI(PlayFabAuthenticationContext context) { }

	public PlayFabExperimentationInstanceAPI(PlayFabApiSettings settings, PlayFabAuthenticationContext context) { }

	public void CreateExclusionGroup(CreateExclusionGroupRequest request, Action<CreateExclusionGroupResult> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void CreateExperiment(CreateExperimentRequest request, Action<CreateExperimentResult> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void DeleteExclusionGroup(DeleteExclusionGroupRequest request, Action<EmptyResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void DeleteExperiment(DeleteExperimentRequest request, Action<EmptyResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void ForgetAllCredentials() { }

	public void GetExclusionGroups(GetExclusionGroupsRequest request, Action<GetExclusionGroupsResult> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void GetExclusionGroupTraffic(GetExclusionGroupTrafficRequest request, Action<GetExclusionGroupTrafficResult> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void GetExperiments(GetExperimentsRequest request, Action<GetExperimentsResult> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void GetLatestScorecard(GetLatestScorecardRequest request, Action<GetLatestScorecardResult> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void GetTreatmentAssignment(GetTreatmentAssignmentRequest request, Action<GetTreatmentAssignmentResult> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public bool IsEntityLoggedIn() { }

	public void StartExperiment(StartExperimentRequest request, Action<EmptyResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void StopExperiment(StopExperimentRequest request, Action<EmptyResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void UpdateExclusionGroup(UpdateExclusionGroupRequest request, Action<EmptyResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void UpdateExperiment(UpdateExperimentRequest request, Action<EmptyResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

}


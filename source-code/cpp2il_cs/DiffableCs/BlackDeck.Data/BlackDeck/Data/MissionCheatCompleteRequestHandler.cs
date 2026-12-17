namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class MissionCheatCompleteRequestHandler : DataHandlerBase<MissionCheatCompleteRequest, MissionCheatCompleteResult>
{

	public MissionCheatCompleteRequestHandler() { }

	private static DataModelMission GetMission(IEnumerable<DataModelMission> missions, string id) { }

	protected virtual bool HandleRequest(MissionCheatCompleteRequest request, IDataRequestContext context) { }

}


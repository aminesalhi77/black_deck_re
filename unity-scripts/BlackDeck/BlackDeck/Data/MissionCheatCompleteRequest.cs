namespace BlackDeck.Data;

public sealed class MissionCheatCompleteRequest : BaseRequest<MissionCheatCompleteRequest, MissionCheatCompleteResult>
{
	public string MissionId;
}

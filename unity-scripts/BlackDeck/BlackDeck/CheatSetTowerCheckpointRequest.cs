using Newtonsoft.Json;

namespace BlackDeck;

public sealed class CheatSetTowerCheckpointRequest : BaseRequest<CheatSetTowerCheckpointRequest, CheatSetTowerCheckpointResult>
{
	public int Checkpoint;

	[JsonConstructor]
	public CheatSetTowerCheckpointRequest()
	{
	}

	public CheatSetTowerCheckpointRequest(int checkpoint)
	{
	}
}

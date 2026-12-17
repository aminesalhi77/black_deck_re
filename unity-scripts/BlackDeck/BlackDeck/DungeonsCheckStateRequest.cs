using System;

namespace BlackDeck;

public sealed class DungeonsCheckStateRequest : BaseRequest<DungeonsCheckStateRequest, DungeonsCheckStateResult>
{
	public DateTime Time;
}

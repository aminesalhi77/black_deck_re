namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class DungeonCheckStateRequestHandler : DataHandlerBase<DungeonsCheckStateRequest, DungeonsCheckStateResult>
{

	public DungeonCheckStateRequestHandler() { }

	[NullableContext(0)]
	private static ValueTuple<DateTime, DateTime> GetStartEndTime(IDungeonConfig config, DateTime now) { }

	protected virtual bool HandleRequest(DungeonsCheckStateRequest request, IDataRequestContext context) { }

	private static bool UpdateDungeonTimers(string id, IDataRequestContext context, DateTime now) { }

}


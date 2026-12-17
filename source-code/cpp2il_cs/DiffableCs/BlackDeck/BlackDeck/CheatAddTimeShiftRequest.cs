namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public class CheatAddTimeShiftRequest : BaseRequest<CheatAddTimeShiftRequest, CheatAddTimeShiftResult>
{
	public TimeSpan TimeShift; //Field offset: 0x48

	public CheatAddTimeShiftRequest() { }

}


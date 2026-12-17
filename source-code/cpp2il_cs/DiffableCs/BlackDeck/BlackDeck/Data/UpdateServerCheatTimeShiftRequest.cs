namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public class UpdateServerCheatTimeShiftRequest : BaseRequest<UpdateServerCheatTimeShiftRequest, UpdateServerCheatTimeShiftResult>
{
	public TimeSpan TimeShift; //Field offset: 0x48

	public UpdateServerCheatTimeShiftRequest() { }

}


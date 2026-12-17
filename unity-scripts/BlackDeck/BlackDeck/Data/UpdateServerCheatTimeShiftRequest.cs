using System;

namespace BlackDeck.Data;

public class UpdateServerCheatTimeShiftRequest : BaseRequest<UpdateServerCheatTimeShiftRequest, UpdateServerCheatTimeShiftResult>
{
	public TimeSpan TimeShift;
}

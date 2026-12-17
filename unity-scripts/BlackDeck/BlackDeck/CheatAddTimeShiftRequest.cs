using System;

namespace BlackDeck;

public class CheatAddTimeShiftRequest : BaseRequest<CheatAddTimeShiftRequest, CheatAddTimeShiftResult>
{
	public TimeSpan TimeShift;
}

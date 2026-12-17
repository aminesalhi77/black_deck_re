using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataRequestUpdateResourceTimer : BaseRequest<DataRequestUpdateResourceTimer, DataResultUpdateResourceTimer>
{
	public ICollection<UpdateResourceTimerRequestData> UpdateData { get; }

	public DataRequestUpdateResourceTimer(ICollection<UpdateResourceTimerRequestData> updateData)
	{
	}
}

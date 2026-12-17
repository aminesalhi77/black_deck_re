using System;

namespace BlackDeck.Config;

[Serializable]
internal class DataSummonEventProgress : IDataSummonEventProgress
{
	public string ID { get; }

	public DateTime EndTime { get; private set; }

	public bool IsActive { get; private set; }

	public void SetEndTime(DateTime value)
	{
	}

	public void SetState(bool value)
	{
	}

	public DataSummonEventProgress(string id, DateTime endTime, bool isActive)
	{
	}
}

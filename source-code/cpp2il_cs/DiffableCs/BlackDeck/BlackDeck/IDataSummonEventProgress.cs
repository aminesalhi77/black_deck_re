namespace BlackDeck;

[NullableContext(1)]
public interface IDataSummonEventProgress
{

	public DateTime EndTime
	{
		 get { } //Length: 0
	}

	public string ID
	{
		 get { } //Length: 0
	}

	public bool IsActive
	{
		 get { } //Length: 0
	}

	public DateTime get_EndTime() { }

	public string get_ID() { }

	public bool get_IsActive() { }

	public void SetEndTime(DateTime value) { }

	public void SetState(bool value) { }

}


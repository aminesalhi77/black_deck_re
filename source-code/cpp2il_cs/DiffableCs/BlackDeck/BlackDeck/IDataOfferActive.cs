namespace BlackDeck;

public interface IDataOfferActive : IDataOfferBase
{

	public int BoughtCount
	{
		 get { } //Length: 0
	}

	public DateTime EndTime
	{
		 get { } //Length: 0
	}

	public bool IsActive
	{
		 get { } //Length: 0
	}

	public bool IsAlerts
	{
		 get { } //Length: 0
	}

	public bool IsBought
	{
		 get { } //Length: 0
	}

	public bool IsCalendarAvailable
	{
		 get { } //Length: 0
	}

	public bool IsMultiSelected
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsShowPopUp
	{
		 get { } //Length: 0
	}

	public DateTime StartTime
	{
		 get { } //Length: 0
	}

	public float Weight
	{
		 get { } //Length: 0
	}

	public int get_BoughtCount() { }

	public DateTime get_EndTime() { }

	public bool get_IsActive() { }

	public bool get_IsAlerts() { }

	public bool get_IsBought() { }

	public bool get_IsCalendarAvailable() { }

	public bool get_IsMultiSelected() { }

	public bool get_IsShowPopUp() { }

	public DateTime get_StartTime() { }

	public float get_Weight() { }

	public void set_IsMultiSelected(bool value) { }

}


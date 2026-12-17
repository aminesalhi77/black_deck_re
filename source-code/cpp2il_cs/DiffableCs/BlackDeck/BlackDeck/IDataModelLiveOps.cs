namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelLiveOps
{

	public bool IsActiveStatus
	{
		 get { } //Length: 0
	}

	public bool IsAnnounced
	{
		 get { } //Length: 0
	}

	public bool IsClaimed
	{
		 get { } //Length: 0
	}

	public bool IsNeedEndedPopup
	{
		 get { } //Length: 0
	}

	public bool IsNeedStartedPopup
	{
		 get { } //Length: 0
	}

	public bool IsNew
	{
		 get { } //Length: 0
	}

	public int Points
	{
		 get { } //Length: 0
	}

	public int Position
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> Rewards
	{
		 get { } //Length: 0
	}

	public long ShopRefreshTime
	{
		 get { } //Length: 0
	}

	public LiveOpsStatus Status
	{
		 get { } //Length: 0
	}

	public long TriggeredTime
	{
		 get { } //Length: 0
	}

	public long UpdateTime
	{
		 get { } //Length: 0
	}

	public bool get_IsActiveStatus() { }

	public bool get_IsAnnounced() { }

	public bool get_IsClaimed() { }

	public bool get_IsNeedEndedPopup() { }

	public bool get_IsNeedStartedPopup() { }

	public bool get_IsNew() { }

	public int get_Points() { }

	public int get_Position() { }

	public IReadOnlyList<IDataModelItem> get_Rewards() { }

	public long get_ShopRefreshTime() { }

	public LiveOpsStatus get_Status() { }

	public long get_TriggeredTime() { }

	public long get_UpdateTime() { }

}


namespace BlackDeck;

[NullableContext(2)]
public interface IDataModelShopPack
{

	public int CountBuys
	{
		 get { } //Length: 0
	}

	public DateTime GetUpdateTime
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public bool InCoolDown
	{
		 get { } //Length: 0
	}

	public bool IsCanShow
	{
		 get { } //Length: 0
	}

	public int get_CountBuys() { }

	public DateTime get_GetUpdateTime() { }

	public string get_Id() { }

	public bool get_InCoolDown() { }

	public bool get_IsCanShow() { }

	public bool IsNeedShowAlert() { }

}


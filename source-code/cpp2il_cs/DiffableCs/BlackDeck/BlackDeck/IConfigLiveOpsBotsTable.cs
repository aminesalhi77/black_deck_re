namespace BlackDeck;

[NullableContext(1)]
public interface IConfigLiveOpsBotsTable
{

	public float GroupFillingStartPercent
	{
		 get { } //Length: 0
	}

	public int GroupFillingTime
	{
		 get { } //Length: 0
	}

	public int LeaderBoardRefreshTime
	{
		 get { } //Length: 0
	}

	public List<Int32> PointsValues
	{
		 get { } //Length: 0
	}

	public List<Int32> PointsWeights
	{
		 get { } //Length: 0
	}

	public Vector2 ScreenOpenCorrection
	{
		 get { } //Length: 0
	}

	public int StartBotsPointsValue
	{
		 get { } //Length: 0
	}

	public Vector2 StartValueCorrection
	{
		 get { } //Length: 0
	}

	public float get_GroupFillingStartPercent() { }

	public int get_GroupFillingTime() { }

	public int get_LeaderBoardRefreshTime() { }

	public List<Int32> get_PointsValues() { }

	public List<Int32> get_PointsWeights() { }

	public Vector2 get_ScreenOpenCorrection() { }

	public int get_StartBotsPointsValue() { }

	public Vector2 get_StartValueCorrection() { }

}


namespace BlackDeck;

[NullableContext(1)]
public interface IRankLock
{

	public string Description
	{
		 get { } //Length: 0
	}

	public string Image
	{
		 get { } //Length: 0
	}

	public bool IsCheckBanned
	{
		 get { } //Length: 0
	}

	public bool IsShowAtRankUpWindow
	{
		 get { } //Length: 0
	}

	public bool IsShowWindow
	{
		 get { } //Length: 0
	}

	public string Label
	{
		 get { } //Length: 0
	}

	public LockFeature LockFeature
	{
		 get { } //Length: 0
	}

	public LockMode Mode
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string PopUpTag
	{
		 get { } //Length: 0
	}

	public int Rank
	{
		 get { } //Length: 0
	}

	public int Stage
	{
		 get { } //Length: 0
	}

	public int VisibleRank
	{
		 get { } //Length: 0
	}

	public int VisibleStage
	{
		 get { } //Length: 0
	}

	public string get_Description() { }

	public string get_Image() { }

	public bool get_IsCheckBanned() { }

	public bool get_IsShowAtRankUpWindow() { }

	public bool get_IsShowWindow() { }

	public string get_Label() { }

	public LockFeature get_LockFeature() { }

	public LockMode get_Mode() { }

	public string get_PopUpTag() { }

	public int get_Rank() { }

	public int get_Stage() { }

	public int get_VisibleRank() { }

	public int get_VisibleStage() { }

	public void set_Mode(LockMode value) { }

}


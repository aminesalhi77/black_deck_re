//Type is in global namespace

[NullableContext(1)]
public interface IConfigFuseCard
{

	public string CardId
	{
		 get { } //Length: 0
	}

	public DateTime EndTime
	{
		 get { } //Length: 0
	}

	public int FusionLimit
	{
		 get { } //Length: 0
	}

	public FuseType FusionType
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public string MainFusion
	{
		 get { } //Length: 0
	}

	public int MinActiveDay
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigFuseResources> Slots
	{
		 get { } //Length: 0
	}

	public DateTime StartTime
	{
		 get { } //Length: 0
	}

	public string get_CardId() { }

	public DateTime get_EndTime() { }

	public int get_FusionLimit() { }

	public FuseType get_FusionType() { }

	public string get_Id() { }

	public string get_MainFusion() { }

	public int get_MinActiveDay() { }

	public IReadOnlyList<IConfigFuseResources> get_Slots() { }

	public DateTime get_StartTime() { }

}


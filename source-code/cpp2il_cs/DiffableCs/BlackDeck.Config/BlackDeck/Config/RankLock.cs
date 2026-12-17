namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class RankLock : IRankLock
{
	[SerializeField]
	private LockFeature lockFeature; //Field offset: 0x10
	[SerializeField]
	private int rank; //Field offset: 0x14
	[SerializeField]
	private int stage; //Field offset: 0x18
	[SerializeField]
	private int visibleRank; //Field offset: 0x1C
	[SerializeField]
	private int visibleStage; //Field offset: 0x20
	[SerializeField]
	private bool isShowWindow; //Field offset: 0x24
	[SerializeField]
	private bool isShowAtRankUpWindow; //Field offset: 0x25
	[SerializeField]
	private bool isCheckBanned; //Field offset: 0x26
	[SerializeField]
	private string image; //Field offset: 0x28
	[SerializeField]
	private string label; //Field offset: 0x30
	[SerializeField]
	private string description; //Field offset: 0x38
	[SerializeField]
	private string popUpTag; //Field offset: 0x40
	[CompilerGenerated]
	private LockMode <Mode>k__BackingField; //Field offset: 0x48

	public override string Description
	{
		 get { } //Length: 8
	}

	public override string Image
	{
		 get { } //Length: 8
	}

	public override bool IsCheckBanned
	{
		 get { } //Length: 8
	}

	public override bool IsShowAtRankUpWindow
	{
		 get { } //Length: 8
	}

	public override bool IsShowWindow
	{
		 get { } //Length: 8
	}

	public override string Label
	{
		 get { } //Length: 8
	}

	public override LockFeature LockFeature
	{
		 get { } //Length: 8
	}

	public override LockMode Mode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override string PopUpTag
	{
		 get { } //Length: 8
	}

	public override int Rank
	{
		 get { } //Length: 8
	}

	public override int Stage
	{
		 get { } //Length: 8
	}

	public override int VisibleRank
	{
		 get { } //Length: 8
	}

	public override int VisibleStage
	{
		 get { } //Length: 8
	}

	public RankLock() { }

	public override string get_Description() { }

	public override string get_Image() { }

	public override bool get_IsCheckBanned() { }

	public override bool get_IsShowAtRankUpWindow() { }

	public override bool get_IsShowWindow() { }

	public override string get_Label() { }

	public override LockFeature get_LockFeature() { }

	[CompilerGenerated]
	public override LockMode get_Mode() { }

	public override string get_PopUpTag() { }

	public override int get_Rank() { }

	public override int get_Stage() { }

	public override int get_VisibleRank() { }

	public override int get_VisibleStage() { }

	[CompilerGenerated]
	public override void set_Mode(LockMode value) { }

}


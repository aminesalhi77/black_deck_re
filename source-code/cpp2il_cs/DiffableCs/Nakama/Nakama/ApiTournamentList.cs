namespace Nakama;

internal class ApiTournamentList
{
	[CompilerGenerated]
	private string <Cursor>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private List<ApiTournament> <_tournaments>k__BackingField; //Field offset: 0x18

	[DataMember(Name = "tournaments")]
	[Preserve]
	public List<ApiTournament> _tournaments
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[DataMember(Name = "cursor")]
	[Preserve]
	public override string Cursor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	public List<ApiTournament> get__tournaments() { }

	[CompilerGenerated]
	public override string get_Cursor() { }

	[CompilerGenerated]
	public void set__tournaments(List<ApiTournament> value) { }

	[CompilerGenerated]
	public void set_Cursor(string value) { }

}


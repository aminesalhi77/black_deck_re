namespace Nakama;

internal class ApiLinkSteamRequest
{
	[CompilerGenerated]
	private ApiAccountSteam <_account>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <Sync>k__BackingField; //Field offset: 0x18

	[DataMember(Name = "account")]
	[Preserve]
	public ApiAccountSteam _account
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[DataMember(Name = "sync")]
	[Preserve]
	public override bool Sync
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[CompilerGenerated]
	public ApiAccountSteam get__account() { }

	[CompilerGenerated]
	public override bool get_Sync() { }

	[CompilerGenerated]
	public void set__account(ApiAccountSteam value) { }

	[CompilerGenerated]
	public void set_Sync(bool value) { }

}


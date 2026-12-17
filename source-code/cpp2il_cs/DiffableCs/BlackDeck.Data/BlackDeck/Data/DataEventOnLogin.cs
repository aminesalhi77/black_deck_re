namespace BlackDeck.Data;

public class DataEventOnLogin : IDataEventOnLogin, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly LoginSourceType <SourceType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(1)]
	private readonly IAuthProvider <Provider>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <FirstTime>k__BackingField; //Field offset: 0x20

	public override bool FirstTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(1)]
	public override IAuthProvider Provider
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public override LoginSourceType SourceType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventOnLogin(LoginSourceType sourceType, IAuthProvider provider, bool firstTime) { }

	[CompilerGenerated]
	public override bool get_FirstTime() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override IAuthProvider get_Provider() { }

	[CompilerGenerated]
	public override LoginSourceType get_SourceType() { }

}


namespace BlackDeck;

public class DataFragmentSummonEvent : IDataFragmentSummonEvent, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private IConfigCard <CardConfig>k__BackingField; //Field offset: 0x10

	[Nullable(1)]
	public override IConfigCard CardConfig
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 8
	}

	public DataFragmentSummonEvent() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override IConfigCard get_CardConfig() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_CardConfig(IConfigCard value) { }

}


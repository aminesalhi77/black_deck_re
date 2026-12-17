namespace Cysharp.Threading.Tasks;

[Nullable(0)]
[NullableContext(1)]
public abstract class Channel
{
	[CompilerGenerated]
	private ChannelReader<TRead> <Reader>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ChannelWriter<TWrite> <Writer>k__BackingField; //Field offset: 0x0

	public ChannelReader<TRead> Reader
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ChannelWriter<TWrite> Writer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected Channel`2() { }

	[CompilerGenerated]
	public ChannelReader<TRead> get_Reader() { }

	[CompilerGenerated]
	public ChannelWriter<TWrite> get_Writer() { }

	[CompilerGenerated]
	protected void set_Reader(ChannelReader<TRead> value) { }

	[CompilerGenerated]
	protected void set_Writer(ChannelWriter<TWrite> value) { }

}


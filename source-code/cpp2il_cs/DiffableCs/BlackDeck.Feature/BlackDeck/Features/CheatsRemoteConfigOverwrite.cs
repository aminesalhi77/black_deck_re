namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(2)]
public class CheatsRemoteConfigOverwrite : INotifyPropertyChanged
{
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x10

	public override event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	[Category("RemoteConfigOverwrite")]
	public int RemoteConfigOverwriteId
	{
		 get { } //Length: 268
		 set { } //Length: 380
	}

	[Category("RemoteConfigOverwrite")]
	[Nullable(1)]
	public string RemoteConfigOverwriteName
	{
		[NullableContext(1)]
		 get { } //Length: 300
	}

	public CheatsRemoteConfigOverwrite() { }

	[CompilerGenerated]
	public override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	public int get_RemoteConfigOverwriteId() { }

	[NullableContext(1)]
	public string get_RemoteConfigOverwriteName() { }

	[CompilerGenerated]
	public override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	public void set_RemoteConfigOverwriteId(int value) { }

}


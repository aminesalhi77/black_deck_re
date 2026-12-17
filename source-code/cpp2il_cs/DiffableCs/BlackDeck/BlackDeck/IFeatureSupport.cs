namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureSupport : IFeature
{

	public event Action OnNewMessageCounterChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public int NewMessageCounter
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnNewMessageCounterChanged(Action value) { }

	public int get_NewMessageCounter() { }

	public void Initialize() { }

	[CompilerGenerated]
	public void remove_OnNewMessageCounterChanged(Action value) { }

	public void ShowSupport(string reason = null, string description = null) { }

}


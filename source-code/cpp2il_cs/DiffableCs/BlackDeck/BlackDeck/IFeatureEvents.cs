namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureEvents : IFeature
{

	public string CurrentEvent
	{
		 get { } //Length: 0
	}

	public int CurrentEventBattle
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string get_CurrentEvent() { }

	public int get_CurrentEventBattle() { }

	public void set_CurrentEventBattle(int value) { }

}


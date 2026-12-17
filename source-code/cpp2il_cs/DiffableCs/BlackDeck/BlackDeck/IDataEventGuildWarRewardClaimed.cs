namespace BlackDeck;

public interface IDataEventGuildWarRewardClaimed : IDataEventBase, IEventBase
{

	public int Amount
	{
		 get { } //Length: 0
	}

	public bool IsDefenseMvp
	{
		 get { } //Length: 0
	}

	public bool IsOffenseMvp
	{
		 get { } //Length: 0
	}

	[Nullable(1)]
	public string Source
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public int get_Amount() { }

	public bool get_IsDefenseMvp() { }

	public bool get_IsOffenseMvp() { }

	[NullableContext(1)]
	public string get_Source() { }

}


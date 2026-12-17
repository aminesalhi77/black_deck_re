namespace BlackDeck;

public interface ITowerCheckpointProgress
{

	public int ChestCollected
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int DefeatedEnemies
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int GoldCollected
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int MaxProgress
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int StartFloor
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int get_ChestCollected() { }

	public int get_DefeatedEnemies() { }

	public int get_GoldCollected() { }

	public int get_MaxProgress() { }

	public int get_StartFloor() { }

	public void set_ChestCollected(int value) { }

	public void set_DefeatedEnemies(int value) { }

	public void set_GoldCollected(int value) { }

	public void set_MaxProgress(int value) { }

	public void set_StartFloor(int value) { }

}


namespace BlackDeck;

public interface ITowerCheckpointProgress
{
	int GoldCollected { get; set; }

	int DefeatedEnemies { get; set; }

	int StartFloor { get; set; }

	int ChestCollected { get; set; }

	int MaxProgress { get; set; }
}

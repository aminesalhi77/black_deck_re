namespace BlackDeck;

public sealed class TowerStartBattleRequest : BaseRequest<TowerStartBattleRequest, TowerStartBattleResult>
{
	public int Checkpoint;
}

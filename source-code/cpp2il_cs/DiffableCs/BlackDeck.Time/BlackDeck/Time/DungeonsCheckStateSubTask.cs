namespace BlackDeck.Time;

public class DungeonsCheckStateSubTask : IUpdateEverySecondSubTask
{

	public DungeonsCheckStateSubTask() { }

	public override bool Check(UpdateEverySecondContext context) { }

	public override UniTask Execute(UpdateEverySecondContext context) { }

	private bool IdDungeonsCheckState(DateTime time) { }

	[NullableContext(1)]
	private bool IdUpdateDungeonTimers(IDataModelProgressDungeon progress, DateTime now) { }

}


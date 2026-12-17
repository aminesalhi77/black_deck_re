namespace BlackDeck.Time;

public class UpdateFuseSubTask : IUpdateEverySecondSubTask
{

	public UpdateFuseSubTask() { }

	public override bool Check(UpdateEverySecondContext context) { }

	public override UniTask Execute(UpdateEverySecondContext context) { }

	private bool IsUpdateFuse(DateTime time) { }

}


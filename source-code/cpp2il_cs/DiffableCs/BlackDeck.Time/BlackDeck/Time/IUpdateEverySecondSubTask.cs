namespace BlackDeck.Time;

public interface IUpdateEverySecondSubTask
{

	public bool Check(UpdateEverySecondContext context) { }

	public UniTask Execute(UpdateEverySecondContext context) { }

}


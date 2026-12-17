using Cysharp.Threading.Tasks;

namespace BlackDeck.Time;

public interface IUpdateEverySecondSubTask
{
	bool Check(UpdateEverySecondContext context);

	UniTask Execute(UpdateEverySecondContext context);
}

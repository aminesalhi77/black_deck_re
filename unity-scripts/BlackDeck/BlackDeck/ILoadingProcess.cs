namespace BlackDeck;

public interface ILoadingProcess
{
	bool IsStepByStepLoading { get; }

	float StartTime { get; }

	string CurrentStep { get; }
}

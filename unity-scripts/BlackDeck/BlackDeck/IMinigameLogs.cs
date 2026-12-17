using Newtonsoft.Json.Linq;

namespace BlackDeck;

public interface IMinigameLogs
{
	MiniGameMode GameMode { get; }

	int StepCounter { get; }

	JObject CreateLogObject();
}

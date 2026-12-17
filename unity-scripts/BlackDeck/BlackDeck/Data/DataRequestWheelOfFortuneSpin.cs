using Newtonsoft.Json;

namespace BlackDeck.Data;

public sealed class DataRequestWheelOfFortuneSpin : BaseRequest<DataRequestWheelOfFortuneSpin, WheelOfFortuneSpinResult>
{
	public bool IsGoldSpin;

	[JsonConstructor]
	public DataRequestWheelOfFortuneSpin()
	{
	}

	public DataRequestWheelOfFortuneSpin(bool isGoldSpin)
	{
	}
}

namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class DataRequestWheelOfFortuneSpin : BaseRequest<DataRequestWheelOfFortuneSpin, WheelOfFortuneSpinResult>
{
	public bool IsGoldSpin; //Field offset: 0x48

	[JsonConstructor]
	public DataRequestWheelOfFortuneSpin() { }

	public DataRequestWheelOfFortuneSpin(bool isGoldSpin) { }

}


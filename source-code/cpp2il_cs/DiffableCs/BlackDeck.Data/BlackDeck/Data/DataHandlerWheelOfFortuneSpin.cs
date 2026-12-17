namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class DataHandlerWheelOfFortuneSpin : DataHandlerBase<DataRequestWheelOfFortuneSpin, WheelOfFortuneSpinResult>
{

	public DataHandlerWheelOfFortuneSpin() { }

	private int GetRandomReward(IReadOnlyList<IConfigWheelOfFortuneItem> rewardsConfig, IGameRandom random) { }

	protected virtual bool HandleRequest(DataRequestWheelOfFortuneSpin request, IDataRequestContext context) { }

}


namespace BlackDeck;

public interface ITime : IModuleInitialize, IModule
{

	public DateTime TimeLocal
	{
		 get { } //Length: 0
	}

	public DateTime TimeUtc
	{
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public void AddTask(ITimeModuleTask timeModuleTask) { }

	public UniTask ForceUpdate(DateTime time, CancellationToken cancellationToken) { }

	public DateTime get_TimeLocal() { }

	public DateTime get_TimeUtc() { }

	public UniTask InitData(CancellationToken cancellationToken) { }

	[NullableContext(1)]
	public void RemoveTask(ITimeModuleTask timeModuleTask) { }

}


using System;

namespace BlackDeck;

public interface IFeatureTimer : IFeature
{
	bool IsAvailable { get; }

	event Action OnTimerUpdated;

	event Action OnDayCircleChanged;

	DateTime GetServerTime();

	DateTime GetUtcTime();

	DateTime GetTime();

	DateTime GetTime(TimeSpan shift);

	DateTime GetTimer(TimersType timerType);

	TimeSpan GetLeftTime(TimersType timerType);

	TimeSpan GetLeftTime(DateTime dataTime);

	TimeSpan GetResourceLeftTime(ConfigEnums.ResourceType resource);

	TimeSpan GetTemporaryResourceLeftTime(ConfigEnums.ResourceType resource);

	TimeSpan GetPassedTime(IDataPlayer player, TimersType timerType);

	TimeSpan GetPassedTime(DateTime dataTime);
}

using System;

namespace BlackDeck;

public interface ITimeModuleTask : ITimeModuleSubTask
{
	DateTime Time { get; }
}

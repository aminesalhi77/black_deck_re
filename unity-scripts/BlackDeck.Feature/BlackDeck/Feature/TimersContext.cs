using System;
using System.Collections.Generic;

namespace BlackDeck.Feature;

[Serializable]
public class TimersContext
{
	public Dictionary<TimersType, long> Timers { get; set; }
}

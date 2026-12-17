using System;
using System.Collections.Generic;

namespace BlackDeck.Feature;

[Serializable]
public class ResourcesContext
{
	public Dictionary<ConfigEnums.ResourceType, int> Resources { get; set; }
}

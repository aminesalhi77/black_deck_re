using UnityEngine;

namespace BlackDeck;

public interface IResourceData
{
	Object Object { get; set; }

	int RefCount { get; set; }
}

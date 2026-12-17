using UnityEngine;

namespace BlackDeck.Assets;

internal class ResourceData : IResourceData
{
	public Object Object { get; set; }

	public int RefCount { get; set; }

	public ResourceData(Object obj, int refCount)
	{
	}
}

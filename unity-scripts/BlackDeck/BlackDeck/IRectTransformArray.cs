using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IRectTransformArray
{
	IReadOnlyList<RectTransform> RectTransforms { get; }
}

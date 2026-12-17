using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

[Serializable]
public class RectTransformArray : IRectTransformArray
{
	[SerializeField]
	private List<RectTransform> rectTransforms;

	public IReadOnlyList<RectTransform> RectTransforms => null;
}

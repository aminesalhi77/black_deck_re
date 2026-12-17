using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck;

public class PerspectiveImage : Image
{
	[SerializeField]
	private float scale;

	protected override void OnPopulateMesh(VertexHelper vh)
	{
	}
}

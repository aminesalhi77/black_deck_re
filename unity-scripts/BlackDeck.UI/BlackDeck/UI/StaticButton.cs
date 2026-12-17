using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class StaticButton : ButtonController
{
	[SerializeField]
	[Space]
	private Color backgroundColor;

	public override Color color
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
	}
}

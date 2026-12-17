using UnityEngine;
using UnityEngine.UI;

namespace Coffee.UIEffects;

[AddComponentMenu("UI/UIEffects/UIFlip", 102)]
[DisallowMultipleComponent]
public class UIFlip : BaseMeshEffect
{
	[SerializeField]
	[Tooltip("Flip horizontally.")]
	private bool m_Horizontal;

	[SerializeField]
	[Tooltip("Flip vertically.")]
	private bool m_Veritical;

	public bool horizontal
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool vertical
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override void ModifyMesh(VertexHelper vh, Graphic graphic)
	{
	}
}

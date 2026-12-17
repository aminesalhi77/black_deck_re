using UnityEngine;
using UnityEngine.UI;

namespace Coffee.UIEffects;

[AddComponentMenu("UI/UIEffects/UIGradient", 101)]
[DisallowMultipleComponent]
public class UIGradient : BaseMeshEffect
{
	public enum Direction
	{
		Horizontal = 0,
		Vertical = 1,
		Angle = 2,
		Diagonal = 3
	}

	public enum GradientStyle
	{
		Rect = 0,
		Fit = 1,
		Split = 2
	}

	private static readonly Vector2[] s_SplitedCharacterPosition;

	[Tooltip("Gradient Direction.")]
	[SerializeField]
	private Direction m_Direction;

	[SerializeField]
	[Tooltip("Color1: Top or Left.")]
	private Color m_Color1;

	[Tooltip("Color2: Bottom or Right.")]
	[SerializeField]
	private Color m_Color2;

	[Tooltip("Color3: For diagonal.")]
	[SerializeField]
	private Color m_Color3;

	[Tooltip("Color4: For diagonal.")]
	[SerializeField]
	private Color m_Color4;

	[Range(-180f, 180f)]
	[SerializeField]
	[Tooltip("Gradient rotation.")]
	private float m_Rotation;

	[Tooltip("Gradient offset for Horizontal, Vertical or Angle.")]
	[SerializeField]
	[Range(-1f, 1f)]
	private float m_Offset1;

	[Tooltip("Gradient offset for Diagonal.")]
	[SerializeField]
	[Range(-1f, 1f)]
	private float m_Offset2;

	[SerializeField]
	[Tooltip("Gradient style for Text.")]
	private GradientStyle m_GradientStyle;

	[Tooltip("Color space to correct color.")]
	[SerializeField]
	private ColorSpace m_ColorSpace;

	[Tooltip("Ignore aspect ratio.")]
	[SerializeField]
	private bool m_IgnoreAspectRatio;

	public Direction direction
	{
		get
		{
			return Direction.Horizontal;
		}
		set
		{
		}
	}

	public Color color1
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Color color2
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Color color3
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Color color4
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public float rotation
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float offset
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Vector2 offset2
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public GradientStyle gradientStyle
	{
		get
		{
			return GradientStyle.Rect;
		}
		set
		{
		}
	}

	public ColorSpace colorSpace
	{
		get
		{
			return ColorSpace.Gamma;
		}
		set
		{
		}
	}

	public bool ignoreAspectRatio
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

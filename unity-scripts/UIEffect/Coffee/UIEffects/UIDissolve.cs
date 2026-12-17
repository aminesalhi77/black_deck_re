using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Coffee.UIEffects;

[AddComponentMenu("UI/UIEffects/UIDissolve", 3)]
public class UIDissolve : BaseMaterialEffect, IMaterialModifier
{
	private const uint k_ShaderId = 0u;

	private static readonly ParameterTexture s_ParamTex;

	private static readonly int k_TransitionTexId;

	private bool _lastKeepAspectRatio;

	private EffectArea _lastEffectArea;

	private static Texture _defaultTransitionTexture;

	[Range(0f, 1f)]
	[SerializeField]
	[Tooltip("Current location[0-1] for dissolve effect. 0 is not dissolved, 1 is completely dissolved.")]
	[FormerlySerializedAs("m_Location")]
	private float m_EffectFactor;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("Edge width.")]
	private float m_Width;

	[SerializeField]
	[Tooltip("Edge softness.")]
	[Range(0f, 1f)]
	private float m_Softness;

	[ColorUsage(false)]
	[SerializeField]
	[Tooltip("Edge color.")]
	private Color m_Color;

	[Tooltip("Edge color effect mode.")]
	[SerializeField]
	private ColorMode m_ColorMode;

	[Tooltip("Noise texture for dissolving (single channel texture).")]
	[FormerlySerializedAs("m_NoiseTexture")]
	[SerializeField]
	private Texture m_TransitionTexture;

	[Header("Advanced Option")]
	[Tooltip("The area for effect.")]
	[SerializeField]
	protected EffectArea m_EffectArea;

	[SerializeField]
	[Tooltip("Keep effect aspect ratio.")]
	private bool m_KeepAspectRatio;

	[SerializeField]
	[Header("Effect Player")]
	private EffectPlayer m_Player;

	[FormerlySerializedAs("m_ReverseAnimation")]
	[Tooltip("Reverse the dissolve effect.")]
	[SerializeField]
	private bool m_Reverse;

	public float effectFactor
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float width
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float softness
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Color color
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Texture transitionTexture
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private static Texture defaultTransitionTexture => null;

	public EffectArea effectArea
	{
		get
		{
			return EffectArea.RectTransform;
		}
		set
		{
		}
	}

	public bool keepAspectRatio
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public ColorMode colorMode
	{
		get
		{
			return ColorMode.Multiply;
		}
		set
		{
		}
	}

	public override ParameterTexture paramTex => null;

	public EffectPlayer effectPlayer => null;

	public override Hash128 GetMaterialHash(Material material)
	{
		return default;
	}

	public override void ModifyMaterial(Material newMaterial, Graphic graphic)
	{
	}

	public override void ModifyMesh(VertexHelper vh, Graphic graphic)
	{
	}

	protected override void SetEffectParamsDirty()
	{
	}

	protected override void SetVerticesDirty()
	{
	}

	protected override void OnDidApplyAnimationProperties()
	{
	}

	public void Play(bool reset = true)
	{
	}

	public void Stop(bool reset = true)
	{
	}

	protected override void OnEnable()
	{
	}

	protected override void OnDisable()
	{
	}
}

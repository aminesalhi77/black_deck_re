namespace Coffee.UIEffects;

[AddComponentMenu("UI/UIEffects/UITransitionEffect", 5)]
[Nullable(0)]
[NullableContext(1)]
public class UITransitionEffect : BaseMaterialEffect
{
	[NullableContext(0)]
	internal enum EffectMode
	{
		Fade = 1,
		Cutoff = 2,
		Dissolve = 3,
	}

	private const uint k_ShaderId = 40; //Field offset: 0x0
	private static readonly int k_TransitionTexId; //Field offset: 0x0
	private static readonly ParameterTexture s_ParamTex; //Field offset: 0x8
	private static Texture _defaultTransitionTexture; //Field offset: 0x10
	private bool _lastKeepAspectRatio; //Field offset: 0x54
	[SerializeField]
	[Tooltip("Effect mode.")]
	private EffectMode m_EffectMode; //Field offset: 0x58
	[Range(0, 1)]
	[SerializeField]
	[Tooltip("Effect factor between 0(hidden) and 1(shown).")]
	private float m_EffectFactor; //Field offset: 0x5C
	[SerializeField]
	[Tooltip("Transition texture (single channel texture).")]
	private Texture m_TransitionTexture; //Field offset: 0x60
	[Header("Advanced Option")]
	[SerializeField]
	[Tooltip("The area for effect.")]
	private EffectArea m_EffectArea; //Field offset: 0x68
	[SerializeField]
	[Tooltip("Keep effect aspect ratio.")]
	private bool m_KeepAspectRatio; //Field offset: 0x6C
	[Range(0, 1)]
	[SerializeField]
	[Tooltip("Dissolve edge width.")]
	private float m_DissolveWidth; //Field offset: 0x70
	[Range(0, 1)]
	[SerializeField]
	[Tooltip("Dissolve edge softness.")]
	private float m_DissolveSoftness; //Field offset: 0x74
	[ColorUsage(False)]
	[SerializeField]
	[Tooltip("Dissolve edge color.")]
	private Color m_DissolveColor; //Field offset: 0x78
	[SerializeField]
	[Tooltip("Disable the graphic's raycast target on hidden.")]
	private bool m_PassRayOnHidden; //Field offset: 0x88
	[Header("Effect Player")]
	[SerializeField]
	private EffectPlayer m_Player; //Field offset: 0x90

	private static Texture defaultTransitionTexture
	{
		private get { } //Length: 276
	}

	public Color dissolveColor
	{
		 get { } //Length: 12
		 set { } //Length: 96
	}

	public float dissolveSoftness
	{
		 get { } //Length: 8
		 set { } //Length: 200
	}

	public float dissolveWidth
	{
		 get { } //Length: 8
		 set { } //Length: 200
	}

	public float effectFactor
	{
		 get { } //Length: 8
		 set { } //Length: 200
	}

	public EffectMode effectMode
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public EffectPlayer effectPlayer
	{
		 get { } //Length: 120
	}

	public bool keepAspectRatio
	{
		 get { } //Length: 8
		 set { } //Length: 40
	}

	public virtual ParameterTexture paramTex
	{
		 get { } //Length: 88
	}

	public bool passRayOnHidden
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public Texture transitionTexture
	{
		 get { } //Length: 152
		 set { } //Length: 156
	}

	private static UITransitionEffect() { }

	public UITransitionEffect() { }

	[CompilerGenerated]
	private void <Hide>b__47_0(float f) { }

	[CompilerGenerated]
	private void <Show>b__46_0(float f) { }

	private static Texture get_defaultTransitionTexture() { }

	public Color get_dissolveColor() { }

	public float get_dissolveSoftness() { }

	public float get_dissolveWidth() { }

	public float get_effectFactor() { }

	public EffectMode get_effectMode() { }

	public EffectPlayer get_effectPlayer() { }

	public bool get_keepAspectRatio() { }

	public virtual ParameterTexture get_paramTex() { }

	public bool get_passRayOnHidden() { }

	public Texture get_transitionTexture() { }

	public virtual Hash128 GetMaterialHash(Material material) { }

	public void Hide(bool reset = true) { }

	public virtual void ModifyMaterial(Material newMaterial, Graphic graphic) { }

	public virtual void ModifyMesh(VertexHelper vh, Graphic graphic) { }

	protected virtual void OnDidApplyAnimationProperties() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void set_dissolveColor(Color value) { }

	public void set_dissolveSoftness(float value) { }

	public void set_dissolveWidth(float value) { }

	public void set_effectFactor(float value) { }

	public void set_effectMode(EffectMode value) { }

	public void set_keepAspectRatio(bool value) { }

	public void set_passRayOnHidden(bool value) { }

	public void set_transitionTexture(Texture value) { }

	protected virtual void SetEffectParamsDirty() { }

	protected virtual void SetVerticesDirty() { }

	public void Show(bool reset = true) { }

}


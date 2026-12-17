namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/UIParticleSystem")]
[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(CanvasRenderer), typeof(ParticleSystem))]
public class UIParticleSystem : MaskableGraphic
{
	[Tooltip("Having this enabled run the system in LateUpdate rather than in Update making it faster but less precise (more clunky)")]
	public bool fixedTime; //Field offset: 0xD8
	[Tooltip("Enables 3d rotation for the particles")]
	public bool use3dRotation; //Field offset: 0xD9
	private Transform _transform; //Field offset: 0xE0
	private ParticleSystem pSystem; //Field offset: 0xE8
	private Particle[] particles; //Field offset: 0xF0
	private UIVertex[] _quad; //Field offset: 0xF8
	private Vector4 imageUV; //Field offset: 0x100
	private TextureSheetAnimationModule textureSheetAnimation; //Field offset: 0x110
	private int textureSheetAnimationFrames; //Field offset: 0x118
	private Vector2 textureSheetAnimationFrameSize; //Field offset: 0x11C
	private ParticleSystemRenderer pRenderer; //Field offset: 0x128
	private bool isInitialised; //Field offset: 0x130
	private Material currentMaterial; //Field offset: 0x138
	private Texture currentTexture; //Field offset: 0x140
	private MainModule mainModule; //Field offset: 0x148

	public virtual Texture mainTexture
	{
		 get { } //Length: 8
	}

	public UIParticleSystem() { }

	protected virtual void Awake() { }

	public virtual Texture get_mainTexture() { }

	protected bool Initialize() { }

	private void LateUpdate() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	public void PauseParticleEmission() { }

	public void StartParticleEmission() { }

	public void StopParticleEmission() { }

	private void Update() { }

}


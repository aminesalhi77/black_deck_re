namespace Coffee.UIEffects;

[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(Graphic))]
[RequireComponent(typeof(RectTransform))]
public abstract class BaseMeshEffect : UIBehaviour, IMeshModifier
{
	private RectTransform _rectTransform; //Field offset: 0x20
	private Graphic _graphic; //Field offset: 0x28
	private GraphicConnector _connector; //Field offset: 0x30
	internal readonly List<UISyncEffect> syncEffects; //Field offset: 0x38

	protected GraphicConnector connector
	{
		 get { } //Length: 140
	}

	public Graphic graphic
	{
		 get { } //Length: 176
	}

	protected RectTransform rectTransform
	{
		 get { } //Length: 176
	}

	protected BaseMeshEffect() { }

	protected GraphicConnector get_connector() { }

	public Graphic get_graphic() { }

	protected RectTransform get_rectTransform() { }

	public override void ModifyMesh(Mesh mesh) { }

	public override void ModifyMesh(VertexHelper vh) { }

	public override void ModifyMesh(VertexHelper vh, Graphic graphic) { }

	protected virtual void OnDidApplyAnimationProperties() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	protected override void SetEffectParamsDirty() { }

	protected override void SetVerticesDirty() { }

}


namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/Mono Spacing")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(Text))]
public class MonoSpacing : BaseMeshEffect
{
	[SerializeField]
	private float m_spacing; //Field offset: 0x28
	public float HalfCharWidth; //Field offset: 0x2C
	public bool UseHalfCharWidth; //Field offset: 0x30
	private RectTransform rectTransform; //Field offset: 0x38
	private Text text; //Field offset: 0x40

	public float Spacing
	{
		 get { } //Length: 8
		 set { } //Length: 196
	}

	protected MonoSpacing() { }

	protected virtual void Awake() { }

	public float get_Spacing() { }

	public virtual void ModifyMesh(VertexHelper vh) { }

	public void set_Spacing(float value) { }

}


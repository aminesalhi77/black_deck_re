namespace geniikw.DataRenderer2D;

[Nullable(0)]
[NullableContext(1)]
public abstract class UIDataMesh : Image, IMeshModifier
{
	private bool m_geometryUpdateFlag; //Field offset: 0x110
	private IEnumerable<IMesh> _mesh; //Field offset: 0x118

	protected abstract IEnumerable<IMesh> DrawerFactory
	{
		 get { } //Length: 0
	}

	private IEnumerable<IMesh> Mesh
	{
		private get { } //Length: 76
	}

	protected UIDataMesh() { }

	protected virtual void Awake() { }

	public void GeometyUpdateFlagUp() { }

	protected abstract IEnumerable<IMesh> get_DrawerFactory() { }

	private IEnumerable<IMesh> get_Mesh() { }

	public void LateUpdate() { }

	public override void ModifyMesh(Mesh mesh) { }

	public override void ModifyMesh(VertexHelper verts) { }

}


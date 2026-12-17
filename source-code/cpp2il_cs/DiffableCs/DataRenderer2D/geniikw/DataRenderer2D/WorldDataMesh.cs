namespace geniikw.DataRenderer2D;

[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public abstract class WorldDataMesh : MonoBehaviour
{
	public bool updateInUpdate; //Field offset: 0x20
	private IEnumerable<IMesh> _mesh; //Field offset: 0x28
	private int bufferSize; //Field offset: 0x30
	private Vector3[] vBuffer; //Field offset: 0x38
	private Vector2[] uvBuffer; //Field offset: 0x40
	private Color[] colorBuffer; //Field offset: 0x48
	private Int32[] tBuffer; //Field offset: 0x50
	private bool m_geometryUpdateFlag; //Field offset: 0x58
	private MeshFilter m_mf; //Field offset: 0x60

	private IEnumerable<IMesh> Mesh
	{
		private get { } //Length: 72
	}

	protected abstract IEnumerable<IMesh> MeshFactory
	{
		 get { } //Length: 0
	}

	private MeshFilter Mf
	{
		private get { } //Length: 112
	}

	protected WorldDataMesh() { }

	private void AllocateBuffer(int size) { }

	protected override void Awake() { }

	private void ExtendBuffer() { }

	public void GeometyUpdateFlagUp() { }

	private IEnumerable<IMesh> get_Mesh() { }

	protected abstract IEnumerable<IMesh> get_MeshFactory() { }

	private MeshFilter get_Mf() { }

	public void LateUpdate() { }

	public void MakeNewMesh() { }

	public void Reset() { }

	private void Update() { }

	public void UpdateGeometry() { }

}


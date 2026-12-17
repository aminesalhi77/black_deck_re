using System.Collections.Generic;
using UnityEngine;

namespace geniikw.DataRenderer2D;

[RequireComponent(typeof(MeshFilter))]
[ExecuteInEditMode]
[RequireComponent(typeof(MeshRenderer))]
public abstract class WorldDataMesh : MonoBehaviour
{
	public bool updateInUpdate;

	private IEnumerable<IMesh> _mesh;

	private int bufferSize;

	private Vector3[] vBuffer;

	private Vector2[] uvBuffer;

	private Color[] colorBuffer;

	private int[] tBuffer;

	private bool m_geometryUpdateFlag;

	private MeshFilter m_mf;

	private IEnumerable<IMesh> Mesh => null;

	protected abstract IEnumerable<IMesh> MeshFactory { get; }

	private MeshFilter Mf => null;

	protected virtual void Awake()
	{
	}

	public void Reset()
	{
	}

	private void Update()
	{
	}

	public void LateUpdate()
	{
	}

	public void MakeNewMesh()
	{
	}

	public void UpdateGeometry()
	{
	}

	private void AllocateBuffer(int size)
	{
	}

	private void ExtendBuffer()
	{
	}

	public void GeometyUpdateFlagUp()
	{
	}
}

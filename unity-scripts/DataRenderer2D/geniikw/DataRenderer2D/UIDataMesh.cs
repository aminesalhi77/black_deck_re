using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace geniikw.DataRenderer2D;

public abstract class UIDataMesh : Image, IMeshModifier
{
	private bool m_geometryUpdateFlag;

	private IEnumerable<IMesh> _mesh;

	private IEnumerable<IMesh> Mesh => null;

	protected abstract IEnumerable<IMesh> DrawerFactory { get; }

	protected override void Awake()
	{
	}

	public void GeometyUpdateFlagUp()
	{
	}

	public void LateUpdate()
	{
	}

	public void ModifyMesh(Mesh mesh)
	{
	}

	public void ModifyMesh(VertexHelper verts)
	{
	}
}

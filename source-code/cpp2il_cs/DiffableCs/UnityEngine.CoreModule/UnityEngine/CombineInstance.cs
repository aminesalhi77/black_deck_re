namespace UnityEngine;

public struct CombineInstance
{
	private int m_MeshInstanceID; //Field offset: 0x0
	private int m_SubMeshIndex; //Field offset: 0x4
	private Matrix4x4 m_Transform; //Field offset: 0x8
	private Vector4 m_LightmapScaleOffset; //Field offset: 0x48
	private Vector4 m_RealtimeLightmapScaleOffset; //Field offset: 0x58

	public Mesh mesh
	{
		 get { } //Length: 12
		 set { } //Length: 144
	}

	public Matrix4x4 transform
	{
		 get { } //Length: 28
		 set { } //Length: 28
	}

	public Mesh get_mesh() { }

	public Matrix4x4 get_transform() { }

	public void set_mesh(Mesh value) { }

	public void set_transform(Matrix4x4 value) { }

}


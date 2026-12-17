namespace UnityEngine;

[NativeHeader("Runtime/Graphics/Mesh/MeshRenderer.h")]
public class MeshRenderer : Renderer
{

	public Mesh additionalVertexStreams
	{
		 get { } //Length: 60
		 set { } //Length: 68
	}

	public Mesh enlightenVertexStream
	{
		 get { } //Length: 60
		 set { } //Length: 68
	}

	public int subMeshStartIndex
	{
		[NativeName("GetSubMeshStartIndex")]
		 get { } //Length: 60
	}

	public MeshRenderer() { }

	[RequiredByNativeCode]
	private void DontStripMeshRenderer() { }

	public Mesh get_additionalVertexStreams() { }

	public Mesh get_enlightenVertexStream() { }

	[NativeName("GetSubMeshStartIndex")]
	public int get_subMeshStartIndex() { }

	public void set_additionalVertexStreams(Mesh value) { }

	public void set_enlightenVertexStream(Mesh value) { }

}


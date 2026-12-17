namespace geniikw.DataRenderer2D;

[NullableContext(1)]
public interface IMesh
{

	public IEnumerable<Int32> Triangles
	{
		 get { } //Length: 0
	}

	public IEnumerable<Vertex> Vertices
	{
		 get { } //Length: 0
	}

	public IEnumerable<Int32> get_Triangles() { }

	public IEnumerable<Vertex> get_Vertices() { }

}


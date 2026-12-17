using System.Collections.Generic;

namespace geniikw.DataRenderer2D;

public interface IMesh
{
	IEnumerable<Vertex> Vertices { get; }

	IEnumerable<int> Triangles { get; }
}

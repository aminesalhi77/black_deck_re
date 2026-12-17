namespace geniikw.DataRenderer2D;

[NullableContext(1)]
public interface IJointBuilder
{

	public IEnumerable<IMesh> Build(Triple triple) { }

}


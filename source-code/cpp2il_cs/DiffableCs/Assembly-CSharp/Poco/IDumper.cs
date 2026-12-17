namespace Poco;

[NullableContext(1)]
public interface IDumper
{

	public Dictionary<String, Object> dumpHierarchy() { }

	public Dictionary<String, Object> dumpHierarchy(bool onlyVisibleNode) { }

	public List<Single> getPortSize() { }

	public AbstractNode getRoot() { }

}


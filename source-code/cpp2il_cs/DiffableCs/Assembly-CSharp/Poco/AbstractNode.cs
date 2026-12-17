namespace Poco;

[Nullable(0)]
[NullableContext(1)]
public class AbstractNode
{
	private List<String> requiredAttrs; //Field offset: 0x10

	public AbstractNode() { }

	public override Dictionary<String, Object> enumerateAttrs() { }

	public override object getAttr(string attrName) { }

	public override List<AbstractNode> getChildren() { }

	public override AbstractNode getParent() { }

	public override void setAttr(string attrName, object val) { }

}


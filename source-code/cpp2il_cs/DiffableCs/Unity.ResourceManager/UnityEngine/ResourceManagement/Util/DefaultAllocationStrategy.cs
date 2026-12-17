namespace UnityEngine.ResourceManagement.Util;

public class DefaultAllocationStrategy : IAllocationStrategy
{

	public DefaultAllocationStrategy() { }

	[NullableContext(1)]
	public override object New(Type type, int typeHash) { }

	[NullableContext(1)]
	public override void Release(int typeHash, object obj) { }

}


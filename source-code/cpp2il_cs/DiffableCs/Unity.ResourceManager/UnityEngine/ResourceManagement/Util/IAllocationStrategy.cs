namespace UnityEngine.ResourceManagement.Util;

[NullableContext(1)]
public interface IAllocationStrategy
{

	public object New(Type type, int typeHash) { }

	public void Release(int typeHash, object obj) { }

}


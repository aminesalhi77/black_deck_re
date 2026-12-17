namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class SayKitAdsInfoBuffer : IEnumerable<T>, IEnumerable
{
	private readonly Queue<T> _queue; //Field offset: 0x0
	private readonly int _maxCount; //Field offset: 0x0

	public SayKitAdsInfoBuffer`1(int maxCount) { }

	public void Add(T item) { }

	public override IEnumerator<T> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}


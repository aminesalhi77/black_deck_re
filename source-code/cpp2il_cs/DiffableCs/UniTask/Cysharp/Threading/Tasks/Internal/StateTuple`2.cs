namespace Cysharp.Threading.Tasks.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class StateTuple : IDisposable
{
	public T1 Item1; //Field offset: 0x0
	public T2 Item2; //Field offset: 0x0

	public StateTuple`2() { }

	public void Deconstruct(out T1 item1, out T2 item2) { }

	public override void Dispose() { }

}


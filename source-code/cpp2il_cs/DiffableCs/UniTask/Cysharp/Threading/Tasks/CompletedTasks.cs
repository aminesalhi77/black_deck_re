namespace Cysharp.Threading.Tasks;

internal static class CompletedTasks
{
	public static readonly UniTask<AsyncUnit> AsyncUnit; //Field offset: 0x0
	public static readonly UniTask<Boolean> True; //Field offset: 0x10
	public static readonly UniTask<Boolean> False; //Field offset: 0x20
	public static readonly UniTask<Int32> Zero; //Field offset: 0x30
	public static readonly UniTask<Int32> MinusOne; //Field offset: 0x40
	public static readonly UniTask<Int32> One; //Field offset: 0x50

	private static CompletedTasks() { }

}


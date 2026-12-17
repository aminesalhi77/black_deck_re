namespace Cysharp.Threading.Tasks;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class UniTaskCancellationExtensions
{

	[Extension]
	public static CancellationToken GetCancellationTokenOnDestroy(MonoBehaviour monoBehaviour) { }

	[Extension]
	public static CancellationToken GetCancellationTokenOnDestroy(GameObject gameObject) { }

}


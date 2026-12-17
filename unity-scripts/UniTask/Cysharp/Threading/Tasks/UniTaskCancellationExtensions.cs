using System.Threading;
using UnityEngine;

namespace Cysharp.Threading.Tasks;

public static class UniTaskCancellationExtensions
{
	public static CancellationToken GetCancellationTokenOnDestroy(this MonoBehaviour monoBehaviour)
	{
		return default;
	}

	public static CancellationToken GetCancellationTokenOnDestroy(this GameObject gameObject)
	{
		return default;
	}
}

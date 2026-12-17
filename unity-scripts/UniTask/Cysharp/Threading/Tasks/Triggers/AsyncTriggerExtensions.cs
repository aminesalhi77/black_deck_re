using UnityEngine;

namespace Cysharp.Threading.Tasks.Triggers;

public static class AsyncTriggerExtensions
{
	public static AsyncDestroyTrigger GetAsyncDestroyTrigger(this GameObject gameObject)
	{
		return null;
	}

	private static T GetOrAddComponent<T>(GameObject gameObject) where T : notnull, Component
	{
		return null;
	}
}

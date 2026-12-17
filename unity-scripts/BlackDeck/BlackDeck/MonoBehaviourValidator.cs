using UnityEngine;

namespace BlackDeck;

public static class MonoBehaviourValidator
{
	public static void Validate<T>(T component) where T : notnull, MonoBehaviour
	{
	}
}

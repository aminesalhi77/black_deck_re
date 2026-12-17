using System;
using System.Collections.Generic;

namespace BlackDeck;

public static class EventManager
{
	private static readonly Dictionary<Type, List<Action<IEventBase>>> DataEventMap;

	private static readonly Dictionary<Type, List<Action>> EventMap;

	private static void GetListeners<T>(T eventBase, ref List<Action<IEventBase>> listeners) where T : notnull, IEventBase
	{
	}

	private static void GetListeners<T>(T eventBase, ref List<Action> listeners) where T : notnull, IEventBase
	{
	}

	public static void AddListener<T>(Action<IEventBase> listener) where T : notnull, IEventBase
	{
	}

	public static void AddListener<T>(Action listener) where T : notnull, IEventBase
	{
	}

	public static void RemoveListener<T>(Action<IEventBase> listener) where T : notnull, IEventBase
	{
	}

	public static void RemoveListener<T>(Action listener) where T : notnull, IEventBase
	{
	}

	public static void Dispatch<T>(T eventBase, bool logs = true) where T : notnull, IEventBase
	{
	}

	public static void Reset()
	{
	}
}

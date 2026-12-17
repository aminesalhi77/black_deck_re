using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Core5;
using Newtonsoft.Json.Serialization;

namespace BlackDeck.Config;

public class EntitySerializer
{
	private struct EntityData
	{
		public uint key;

		public Entity entity;

		public object? instance;

		public string typeName;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public EntitySerializer _003C_003E4__this;

		public IDictionary<string, Entity> collections;

		private List<EntityData[]> _003Cresults_003E5__2;

		private IAsyncEnumerator<WhenEachResult<EntityData[]>> _003C_003E7__wrap2;

		private object _003C_003E7__wrap3;

		private int _003C_003E7__wrap4;

		private ValueTaskAwaiter<bool> _003C_003Eu__1;

		private ValueTaskAwaiter _003C_003Eu__2;

		private TaskAwaiter _003C_003Eu__3;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly List<BaseConfig> _scriptableObjects;

	private readonly NamingStrategy _namingStrategy;

	private readonly Dictionary<Type, long> _timeLog;

	private readonly uint typeFullNameKey;

	private readonly uint nameKey;

	private readonly uint nameRef;

	private readonly uint nameValue;

	private readonly ConcurrentDictionary<Type, KeyValuePair<uint, FieldInfo>[]> _fields;

	private Dictionary<long, (Entity entity, string type)> _collections;

	private readonly Dictionary<long, object> _instanceMap;

	public IReadOnlyList<BaseConfig> ScriptableObjects => null;

	public IReadOnlyDictionary<Type, long> TimeLog => null;

	public EntitySerializer(NamingStrategy namingStrategy)
	{
	}

	public EntitySerializer(NamingStrategy namingStrategy, IDictionary<string, Entity> collections)
	{
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__16))]
	public Task Init(IDictionary<string, Entity> collections)
	{
		return null;
	}

	public T ToObject<T>(Entity entity) where T : notnull
	{
		return default;
	}

	private object ToObject(Entity entity, Type type, string? typeName = null)
	{
		return null;
	}

	private object CreateObject(Entity entity, Type type, string? typeName = null)
	{
		return null;
	}

	private void InitObject(Entity entity, object result)
	{
	}

	private object ChangeType(object? obj, Type type)
	{
		return null;
	}

	private object ChangeType(DateTime dateTime, Type type)
	{
		return null;
	}

	private object ChangeType(List list, Type type)
	{
		return null;
	}

	private object CreateInstance(Type type, Entity entity, string? typeName)
	{
		return null;
	}

	private bool TryApplyRef(Entity entity, Type type, out object result)
	{
		result = null;
		return false;
	}

	private object ApplyRef(long reference, Type type)
	{
		return null;
	}

	private KeyValuePair<uint, FieldInfo>[] GetSerializeFilds(Type type)
	{
		return null;
	}

	private KeyValuePair<uint, FieldInfo> GetFieldInfoWithKey(FieldInfo fieldInfo)
	{
		return default;
	}

	private bool IsCollection(Type type)
	{
		return false;
	}

	private object ParsEnum(Type enumType, string value)
	{
		return null;
	}

	private Type GetType(string typeName)
	{
		return null;
	}

	private EntityData[] ParseCollection(string typeName, Entity entity)
	{
		return null;
	}

	private void InitInstance(EntityData[] entityData)
	{
	}

	private void CallAfterDeserialize(object instance)
	{
	}
}

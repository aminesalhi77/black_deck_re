using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace BlackDeck.Config;

public class JsonSchemaCreator
{
	[CompilerGenerated]
	private sealed class _003CGetAllJsonFiles_003Ed__20 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public JsonSchemaCreator _003C_003E4__this;

		private string[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetAllJsonFiles_003Ed__20(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetAllTypes_003Ed__26 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IEnumerable<string> filePaths;

		public IEnumerable<string> _003C_003E3__filePaths;

		private IEnumerator<string> _003C_003E7__wrap1;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetAllTypes_003Ed__26(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private readonly NamingStrategy _namingStrategy;

	private readonly Dictionary<Type, KeyValuePair<string, FieldInfo>[]> _fields;

	private readonly HashSet<Type> _allTypes;

	private readonly HashSet<Type> _generatedTypes;

	private readonly Dictionary<string, Type> _availableTypes;

	private readonly Dictionary<string, string> _typesMap;

	private readonly HashSet<string> _allJsonFileTypes;

	private string _env;

	public JsonSchemaCreator(NamingStrategy namingStrategy)
	{
	}

	public void Run()
	{
	}

	private void GenerateSchema(Dictionary<string, Dictionary<uint, JObject>> jsonData, string[] files)
	{
	}

	private void CreteSchemaFile(string jsonName, ICollection<JObject> objects)
	{
	}

	private void SetSchemaForJson()
	{
	}

	private JObject GenerateSchema(string typeName, ICollection<JObject> objects)
	{
		return null;
	}

	private JToken MapJsonTypes(HashSet<JTokenType> types)
	{
		return null;
	}

	private static string MapType(Type type)
	{
		return null;
	}

	private JObject GetSchemaForUnknownType(string typeName, Dictionary<string, HashSet<JTokenType>> props = null)
	{
		return null;
	}

	private JObject GetSchemaForType(Type type, Dictionary<string, HashSet<JTokenType>> props = null)
	{
		return null;
	}

	private JObject GetPropertiesForType(Type type, Dictionary<string, HashSet<JTokenType>> jsonProps = null)
	{
		return null;
	}

	private JObject GetPropSchema(Type fieldType)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetAllJsonFiles_003Ed__20))]
	private IEnumerable<string> GetAllJsonFiles()
	{
		return null;
	}

	private string[] GetAllInternalJsonFiles()
	{
		return null;
	}

	private string[] GetAllExternalJsonFiles()
	{
		return null;
	}

	private KeyValuePair<string, FieldInfo>[] GetSerializeFields(Type type)
	{
		return null;
	}

	private KeyValuePair<string, FieldInfo> GetFieldInfoWithKey(FieldInfo fieldInfo)
	{
		return default;
	}

	private string GetRefPath(string typeName)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetAllTypes_003Ed__26))]
	private IEnumerable<string> GetAllTypes(IEnumerable<string> filePaths)
	{
		return null;
	}
}

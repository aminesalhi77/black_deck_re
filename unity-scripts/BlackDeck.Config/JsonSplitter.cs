using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Linq;

public class JsonSplitter
{
	[CompilerGenerated]
	private sealed class _003CCollectRefs_003Ed__12 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private JToken token;

		public JToken _003C_003E3__token;

		public JsonSplitter _003C_003E4__this;

		private IEnumerator<JProperty> _003C_003E7__wrap1;

		private IEnumerator<string> _003C_003E7__wrap2;

		private IEnumerator<JToken> _003C_003E7__wrap3;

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
		public _003CCollectRefs_003Ed__12(int _003C_003E1__state)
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

		private void _003C_003Em__Finally2()
		{
		}

		private void _003C_003Em__Finally3()
		{
		}

		private void _003C_003Em__Finally4()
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

	private readonly string[]? _idFields;

	private readonly string _outputDir;

	private readonly string _inputDir;

	public JsonSplitter(string inputDir, string outputDir, string[]? idFields = null)
	{
	}

	public void SplitJson(string json)
	{
	}

	private bool TryGetId(JObject jObject, out string id)
	{
		id = null;
		return false;
	}

	private void SwitchRef(JObject jObject, Dictionary<string, string> pathById, Dictionary<string, JObject> objectsById)
	{
	}

	private Dictionary<string, JObject> GetJsonMap(JObject root)
	{
		return null;
	}

	private Dictionary<string, int> GetReferenceCount(IEnumerable<JObject> objects)
	{
		return null;
	}

	private void FindObjectsWithId(JToken token, Dictionary<string, JObject> result)
	{
	}

	private static void PreserveExternalRefs(JToken oldToken, JToken newToken)
	{
	}

	public HashSet<string> GetAllRefs(string path, Dictionary<string, JObject> objectByPath)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CCollectRefs_003Ed__12))]
	private IEnumerable<string> CollectRefs(JToken token)
	{
		return null;
	}

	private string FormatRef(string path)
	{
		return null;
	}
}

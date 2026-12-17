using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Reflection;

public abstract class TypeInfo : Type, IReflectableType
{
	[CompilerGenerated]
	private sealed class _003CGetDeclaredMethods_003Ed__10 : IEnumerable<MethodInfo>, IEnumerable, IEnumerator<MethodInfo>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private MethodInfo _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public TypeInfo _003C_003E4__this;

		private string name;

		public string _003C_003E3__name;

		private MethodInfo[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		MethodInfo IEnumerator<MethodInfo>.Current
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
		public _003CGetDeclaredMethods_003Ed__10(int _003C_003E1__state)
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
		IEnumerator<MethodInfo> IEnumerable<MethodInfo>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private const BindingFlags DeclaredOnlyLookup = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

	public virtual IEnumerable<FieldInfo> DeclaredFields => null;

	public virtual IEnumerable<Type> ImplementedInterfaces => null;

	TypeInfo IReflectableType.GetTypeInfo()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetDeclaredMethods_003Ed__10))]
	public virtual IEnumerable<MethodInfo> GetDeclaredMethods(string name)
	{
		return null;
	}
}

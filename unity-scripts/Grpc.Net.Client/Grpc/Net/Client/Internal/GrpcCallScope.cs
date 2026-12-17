using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Grpc.Core;

namespace Grpc.Net.Client.Internal;

internal sealed class GrpcCallScope : IReadOnlyList<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable, IReadOnlyCollection<KeyValuePair<string, object>>
{
	[CompilerGenerated]
	private sealed class _003CGetEnumerator_003Ed__10 : IEnumerator<KeyValuePair<string, object>>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, object> _003C_003E2__current;

		public GrpcCallScope _003C_003E4__this;

		private int _003Ci_003E5__2;

		KeyValuePair<string, object> IEnumerator<KeyValuePair<string, object>>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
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
		public _003CGetEnumerator_003Ed__10(int _003C_003E1__state)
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
	}

	private readonly MethodType _methodType;

	private readonly Uri _uri;

	private string? _cachedToString;

	public KeyValuePair<string, object> this[int index] => default;

	public int Count => 0;

	public GrpcCallScope(MethodType methodType, Uri uri)
	{
	}

	[IteratorStateMachine(typeof(_003CGetEnumerator_003Ed__10))]
	public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}
}

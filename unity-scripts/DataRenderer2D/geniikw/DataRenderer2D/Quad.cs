using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace geniikw.DataRenderer2D;

public struct Quad : IMesh
{
	[CompilerGenerated]
	private sealed class _003Cget_Triangles_003Ed__9 : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private int _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Quad _003C_003E4__this;

		public Quad _003C_003E3___003C_003E4__this;

		private int[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		int IEnumerator<int>.Current
		{
			[DebuggerHidden]
			get
			{
				return 0;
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
		public _003Cget_Triangles_003Ed__9(int _003C_003E1__state)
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
		IEnumerator<int> IEnumerable<int>.GetEnumerator()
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
	private sealed class _003Cget_Vertices_003Ed__7 : IEnumerable<Vertex>, IEnumerable, IEnumerator<Vertex>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Vertex _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Quad _003C_003E4__this;

		public Quad _003C_003E3___003C_003E4__this;

		Vertex IEnumerator<Vertex>.Current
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
		public _003Cget_Vertices_003Ed__7(int _003C_003E1__state)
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
		IEnumerator<Vertex> IEnumerable<Vertex>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private Vertex _p0 = default;

	private Vertex _p1 = default;

	private Vertex _p2 = default;

	private Vertex _p3 = default;

	public IEnumerable<Vertex> Vertices
	{
		[IteratorStateMachine(typeof(_003Cget_Vertices_003Ed__7))]
		get
		{
			return null;
		}
	}

	public IEnumerable<int> Triangles
	{
		[IteratorStateMachine(typeof(_003Cget_Triangles_003Ed__9))]
		get
		{
			return null;
		}
	}

	public Quad(Vertex p0, Vertex p1, Vertex p2, Vertex p3)
	{
	}

	public Quad(Vector2 size, Vector2 center, Color color)
	{
	}
}

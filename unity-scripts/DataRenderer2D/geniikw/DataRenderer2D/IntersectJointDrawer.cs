using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace geniikw.DataRenderer2D;

public class IntersectJointDrawer : IJointBuilder
{
	[CompilerGenerated]
	private sealed class _003CBuild_003Ed__2 : IEnumerable<IMesh>, IEnumerable, IEnumerator<IMesh>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IMesh _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private Spline.Triple triple;

		public Spline.Triple _003C_003E3__triple;

		public IntersectJointDrawer _003C_003E4__this;

		private Vertex[] _003Cvertice_003E5__2;

		IMesh IEnumerator<IMesh>.Current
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
		public _003CBuild_003Ed__2(int _003C_003E1__state)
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
		IEnumerator<IMesh> IEnumerable<IMesh>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private readonly ISpline _line;

	public IntersectJointDrawer(ISpline target)
	{
	}

	[IteratorStateMachine(typeof(_003CBuild_003Ed__2))]
	public IEnumerable<IMesh> Build(Spline.Triple triple)
	{
		return null;
	}

	private bool ClosestPointsOnTwoLines(out Vector3 closestPointLine1, out Vector3 closestPointLine2, Vector3 linePoint1, Vector3 lineVec1, Vector3 linePoint2, Vector3 lineVec2)
	{
		closestPointLine1 = default;
		closestPointLine2 = default;
		return false;
	}
}

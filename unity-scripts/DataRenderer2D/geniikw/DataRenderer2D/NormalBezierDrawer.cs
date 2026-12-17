using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace geniikw.DataRenderer2D;

public class NormalBezierDrawer : IBezierBuilder
{
	[CompilerGenerated]
	private sealed class _003CBuild_003Ed__2 : IEnumerable<IMesh>, IEnumerable, IEnumerator<IMesh>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IMesh _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public NormalBezierDrawer _003C_003E4__this;

		private Spline.LinePair pair;

		public Spline.LinePair _003C_003E3__pair;

		private Spline _003CLineData_003E5__2;

		private float _003Cdt_003E5__3;

		private Vector3 _003Cprv1_003E5__4;

		private Vector3 _003Cprv2_003E5__5;

		private float _003Ct_003E5__6;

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

	public NormalBezierDrawer(ISpline line)
	{
	}

	[IteratorStateMachine(typeof(_003CBuild_003Ed__2))]
	public IEnumerable<IMesh> Build(Spline.LinePair pair)
	{
		return null;
	}
}

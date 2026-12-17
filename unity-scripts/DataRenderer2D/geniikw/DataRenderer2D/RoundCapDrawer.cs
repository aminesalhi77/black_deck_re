using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace geniikw.DataRenderer2D;

public class RoundCapDrawer : ICapBuilder
{
	[CompilerGenerated]
	private sealed class _003CBuild_003Ed__2 : IEnumerable<IMesh>, IEnumerable, IEnumerator<IMesh>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IMesh _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public RoundCapDrawer _003C_003E4__this;

		private bool isEnd;

		public bool _003C_003E3__isEnd;

		private Spline.LinePair pair;

		public Spline.LinePair _003C_003E3__pair;

		private Color _003Ccolor_003E5__2;

		private Vector3 _003Cposition_003E5__3;

		private Vector3 _003Cwv_003E5__4;

		private float _003Cda_003E5__5;

		private Quaternion _003Crot_003E5__6;

		private Vector2[] _003Cuv_003E5__7;

		private Vector2 _003Ccenter_003E5__8;

		private float _003Ca_003E5__9;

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

	private ISpline _line;

	public RoundCapDrawer(ISpline target)
	{
	}

	[IteratorStateMachine(typeof(_003CBuild_003Ed__2))]
	public IEnumerable<IMesh> Build(Spline.LinePair pair, bool isEnd)
	{
		return null;
	}
}

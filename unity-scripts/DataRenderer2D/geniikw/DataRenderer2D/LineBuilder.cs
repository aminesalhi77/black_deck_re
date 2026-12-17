using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace geniikw.DataRenderer2D;

public class LineBuilder : IMeshDrawer
{
	public class Factory
	{
		public static IMeshDrawer Normal(ISpline line, Transform trans)
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CDraw_003Ed__6 : IEnumerable<IMesh>, IEnumerable, IEnumerator<IMesh>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IMesh _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public LineBuilder _003C_003E4__this;

		private bool _003Cff_003E5__2;

		private Spline.LinePair _003Clast_003E5__3;

		private IEnumerator<Spline.LinePair> _003C_003E7__wrap3;

		private Spline.LinePair _003Cpair_003E5__5;

		private IEnumerator<IMesh> _003C_003E7__wrap5;

		private IEnumerator<Spline.Triple> _003C_003E7__wrap6;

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
		public _003CDraw_003Ed__6(int _003C_003E1__state)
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

		private void _003C_003Em__Finally5()
		{
		}

		private void _003C_003Em__Finally6()
		{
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

	private readonly IBezierBuilder _bezierDrawer;

	private readonly IJointBuilder _jointDrawer;

	private readonly IJointBuilder _jointIntersectDrawer;

	private readonly ICapBuilder _capDrawer;

	private readonly ISpline _line;

	public LineBuilder(IBezierBuilder b, IJointBuilder j, IJointBuilder js, ICapBuilder c, ISpline line)
	{
	}

	[IteratorStateMachine(typeof(_003CDraw_003Ed__6))]
	public IEnumerable<IMesh> Draw()
	{
		return null;
	}
}

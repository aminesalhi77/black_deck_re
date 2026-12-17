using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace geniikw.DataRenderer2D;

[Serializable]
public struct Spline : IEnumerable<Point>, IEnumerable
{
	public enum LineMode
	{
		SplineMode = 0,
		BezierMode = 1
	}

	[Serializable]
	public struct LinePair
	{
		public Point n0 = default;

		public Point n1 = default;

		[NonSerialized]
		public float sRatio = 0f;

		[NonSerialized]
		public float eRatio = 0f;

		[NonSerialized]
		public float start = 0f;

		[NonSerialized]
		public float end = 0f;

		public float RatioLength => 0f;

		public float Length => 0f;

		public LinePair(Point n0, Point n1, float s, float e, float sr, float er)
		{
		}

		public float GetDT(float divideLength)
		{
			return 0f;
		}

		public Vector3 GetPoisition(float r)
		{
			return default;
		}

		public Vector3 GetDirection(float r)
		{
			return default;
		}

		public float GetWidth(float t)
		{
			return 0f;
		}
	}

	public struct Triple(Point p, Point c, Point n, Color cl)
	{
		private Point previous = default;

		private Point target = default;

		private Point next = default;

		private Color color = default;

		public Vector3 ForwardDirection => default;

		public Vector3 BackDirection => default;

		public Vector3 Position => default;

		public float CurrentWidth => 0f;

		public Color CurrentColor => default;
	}

	[CompilerGenerated]
	private sealed class _003CGetEnumerator_003Ed__16 : IEnumerator<Point>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Point _003C_003E2__current;

		public Spline _003C_003E4__this;

		private List<Point>.Enumerator _003C_003E7__wrap1;

		Point IEnumerator<Point>.Current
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
		public _003CGetEnumerator_003Ed__16(int _003C_003E1__state)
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
	}

	[CompilerGenerated]
	private sealed class _003CTripleEnumerator_003Ed__17 : IEnumerable<Point>, IEnumerable, IEnumerator<Point>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Point _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Spline _003C_003E4__this;

		public Spline _003C_003E3___003C_003E4__this;

		private List<Point>.Enumerator _003C_003E7__wrap1;

		Point IEnumerator<Point>.Current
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
		public _003CTripleEnumerator_003Ed__17(int _003C_003E1__state)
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
		IEnumerator<Point> IEnumerable<Point>.GetEnumerator()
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
	private sealed class _003Cget_AllPair_003Ed__36 : IEnumerable<Point[]>, IEnumerable, IEnumerator<Point[]>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Point[] _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Spline _003C_003E4__this;

		public Spline _003C_003E3___003C_003E4__this;

		private bool _003Cfirst_003E5__2;

		private Point _003CfirstPoint_003E5__3;

		private int _003Ccount_003E5__4;

		private IEnumerator<Point> _003C_003E7__wrap4;

		private Point _003Cp_003E5__6;

		Point[] IEnumerator<Point[]>.Current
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
		public _003Cget_AllPair_003Ed__36(int _003C_003E1__state)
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
		IEnumerator<Point[]> IEnumerable<Point[]>.GetEnumerator()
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
	private sealed class _003Cget_TargetPairList_003Ed__38 : IEnumerable<LinePair>, IEnumerable, IEnumerator<LinePair>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private LinePair _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Spline _003C_003E4__this;

		public Spline _003C_003E3___003C_003E4__this;

		private float _003Cl_003E5__2;

		private float _003Cls_003E5__3;

		private float _003Cle_003E5__4;

		private float _003Cpe_003E5__5;

		private IEnumerator<Point[]> _003C_003E7__wrap5;

		LinePair IEnumerator<LinePair>.Current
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
		public _003Cget_TargetPairList_003Ed__38(int _003C_003E1__state)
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
		IEnumerator<LinePair> IEnumerable<LinePair>.GetEnumerator()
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
	private sealed class _003Cget_TripleList_003Ed__41 : IEnumerable<Triple>, IEnumerable, IEnumerator<Triple>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Triple _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Spline _003C_003E4__this;

		public Spline _003C_003E3___003C_003E4__this;

		private LineOption.Mode _003Cmode_003E5__2;

		private float _003Csr_003E5__3;

		private float _003Cer_003E5__4;

		private Gradient _003Ccolor_003E5__5;

		private float _003Cl_003E5__6;

		private float _003Cls_003E5__7;

		private float _003Cle_003E5__8;

		private float _003Cc_003E5__9;

		private Point _003CfB_003E5__10;

		private bool _003Cff_003E5__11;

		private Point _003CsB_003E5__12;

		private bool _003Csf_003E5__13;

		private int _003Cindex_003E5__14;

		private IEnumerator<Point> _003C_003E7__wrap14;

		private Point _003Cp_003E5__16;

		Triple IEnumerator<Triple>.Current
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
		public _003Cget_TripleList_003Ed__41(int _003C_003E1__state)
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
		IEnumerator<Triple> IEnumerable<Triple>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[SerializeField]
	private LineMode mode;

	[SerializeField]
	private LinePair pair;

	[SerializeField]
	private List<Point> points;

	[CompilerGenerated]
	private Action m_EditCallBack;

	public MonoBehaviour owner;

	public LineOption option;

	public static Spline Default => default;

	public float AllLength => 0f;

	public float Length => 0f;

	public int Count => 0;

	private IEnumerable<Point[]> AllPair
	{
		[IteratorStateMachine(typeof(_003Cget_AllPair_003Ed__36))]
		get
		{
			return null;
		}
	}

	public IEnumerable<LinePair> TargetPairList
	{
		[IteratorStateMachine(typeof(_003Cget_TargetPairList_003Ed__38))]
		get
		{
			return null;
		}
	}

	public IEnumerable<Triple> TripleList
	{
		[IteratorStateMachine(typeof(_003Cget_TripleList_003Ed__41))]
		get
		{
			return null;
		}
	}

	public event Action EditCallBack
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private Point GetFirstPoint()
	{
		return default;
	}

	private Point GetLastPoint()
	{
		return default;
	}

	private int GetCount()
	{
		return 0;
	}

	public Vector3 GetPosition(float ratio)
	{
		return default;
	}

	public Vector3 GetDirection(float ratio)
	{
		return default;
	}

	[IteratorStateMachine(typeof(_003CGetEnumerator_003Ed__16))]
	public IEnumerator<Point> GetEnumerator()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CTripleEnumerator_003Ed__17))]
	public IEnumerable<Point> TripleEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public void Initialize()
	{
	}

	public void Push(Point p)
	{
	}

	public void Push()
	{
	}

	public void Push(Vector3 worldPosition, Vector3 nextOffset, Vector3 prevOffset, float width)
	{
	}

	public void EditPoint(int idx, Point p)
	{
	}

	public void EditPoint(Vector3 worldPos)
	{
	}

	public void EditPoint(int idx, Vector3 worldPos, Vector3 nOffset, Vector3 pOffset, float width)
	{
	}

	public void EditPoint(int idx, Vector3 worldPos, float width)
	{
	}

	public Point Pop()
	{
		return default;
	}

	public void Clear()
	{
	}
}

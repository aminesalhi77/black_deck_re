using System.Diagnostics;
using UnityEngine;

namespace SRF;

public abstract class SRMonoBehaviour : MonoBehaviour
{
	private Transform _transform;

	private GameObject _gameObject;

	public Transform CachedTransform
	{
		[DebuggerStepThrough]
		[DebuggerNonUserCode]
		get
		{
			return null;
		}
	}

	public GameObject CachedGameObject
	{
		[DebuggerNonUserCode]
		[DebuggerStepThrough]
		get
		{
			return null;
		}
	}

	public new Transform transform => null;

	[DebuggerNonUserCode]
	[DebuggerStepThrough]
	protected void AssertNotNull(object value, string fieldName = null)
	{
	}

	[DebuggerStepThrough]
	[DebuggerNonUserCode]
	protected void Assert(bool condition, string message = null)
	{
	}

	[Conditional("UNITY_EDITOR")]
	[DebuggerNonUserCode]
	[DebuggerStepThrough]
	protected void EditorAssertNotNull(object value, string fieldName = null)
	{
	}

	[Conditional("UNITY_EDITOR")]
	[DebuggerStepThrough]
	[DebuggerNonUserCode]
	protected void EditorAssert(bool condition, string message = null)
	{
	}
}

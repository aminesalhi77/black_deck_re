using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

[NativeHeader("Configuration/UnityConfigure.h")]
[RequiredByNativeCode]
[NativeHeader("Runtime/Transform/ScriptBindings/TransformScriptBindings.h")]
[NativeHeader("Runtime/Transform/Transform.h")]
public class Transform : Component, IEnumerable
{
	private class Enumerator : IEnumerator
	{
		private Transform outer;

		private int currentIndex;

		public object Current => null;

		internal Enumerator(Transform outer)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	public Vector3 position
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 localPosition
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 eulerAngles
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 localEulerAngles
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 right
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 up
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 forward
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Quaternion rotation
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Quaternion localRotation
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	[NativeConditional("UNITY_EDITOR")]
	internal RotationOrder rotationOrder
	{
		get
		{
			return RotationOrder.OrderXYZ;
		}
		set
		{
		}
	}

	public Vector3 localScale
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Transform parent
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal Transform parentInternal
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Matrix4x4 worldToLocalMatrix => default;

	public Matrix4x4 localToWorldMatrix => default;

	public Transform root => null;

	public int childCount
	{
		[NativeMethod("GetChildrenCount")]
		get
		{
			return 0;
		}
	}

	public Vector3 lossyScale
	{
		[NativeMethod("GetWorldScaleLossy")]
		get
		{
			return default;
		}
	}

	[NativeProperty("HasChangedDeprecated")]
	public bool hasChanged
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int hierarchyCapacity
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int hierarchyCount => 0;

	[NativeConditional("UNITY_EDITOR")]
	internal bool constrainProportionsScale
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	protected Transform()
	{
	}

	internal Vector3 GetLocalEulerAngles(RotationOrder order)
	{
		return default;
	}

	internal void SetLocalEulerAngles(Vector3 euler, RotationOrder order)
	{
	}

	[NativeConditional("UNITY_EDITOR")]
	internal void SetLocalEulerHint(Vector3 euler)
	{
	}

	[NativeMethod("GetRotationOrder")]
	[NativeConditional("UNITY_EDITOR")]
	internal int GetRotationOrderInternal()
	{
		return 0;
	}

	[NativeConditional("UNITY_EDITOR")]
	[NativeMethod("SetRotationOrder")]
	internal void SetRotationOrderInternal(RotationOrder rotationOrder)
	{
	}

	private Transform GetParent()
	{
		return null;
	}

	public void SetParent(Transform p)
	{
	}

	[FreeFunction("SetParent", HasExplicitThis = true)]
	public void SetParent(Transform parent, bool worldPositionStays)
	{
	}

	public void SetPositionAndRotation(Vector3 position, Quaternion rotation)
	{
	}

	public void SetLocalPositionAndRotation(Vector3 localPosition, Quaternion localRotation)
	{
	}

	public void GetPositionAndRotation(out Vector3 position, out Quaternion rotation)
	{
		position = default;
		rotation = default;
	}

	public void GetLocalPositionAndRotation(out Vector3 localPosition, out Quaternion localRotation)
	{
		localPosition = default;
		localRotation = default;
	}

	public void Translate(Vector3 translation, [DefaultValue("Space.Self")] Space relativeTo)
	{
	}

	public void Translate(Vector3 translation)
	{
	}

	public void Translate(float x, float y, float z, [DefaultValue("Space.Self")] Space relativeTo)
	{
	}

	public void Translate(float x, float y, float z)
	{
	}

	public void Translate(Vector3 translation, Transform relativeTo)
	{
	}

	public void Translate(float x, float y, float z, Transform relativeTo)
	{
	}

	public void Rotate(Vector3 eulers, [DefaultValue("Space.Self")] Space relativeTo)
	{
	}

	public void Rotate(Vector3 eulers)
	{
	}

	public void Rotate(float xAngle, float yAngle, float zAngle, [DefaultValue("Space.Self")] Space relativeTo)
	{
	}

	public void Rotate(float xAngle, float yAngle, float zAngle)
	{
	}

	[NativeMethod("RotateAround")]
	internal void RotateAroundInternal(Vector3 axis, float angle)
	{
	}

	public void Rotate(Vector3 axis, float angle, [DefaultValue("Space.Self")] Space relativeTo)
	{
	}

	public void Rotate(Vector3 axis, float angle)
	{
	}

	public void RotateAround(Vector3 point, Vector3 axis, float angle)
	{
	}

	public void LookAt(Transform target, [DefaultValue("Vector3.up")] Vector3 worldUp)
	{
	}

	public void LookAt(Transform target)
	{
	}

	public void LookAt(Vector3 worldPosition, [DefaultValue("Vector3.up")] Vector3 worldUp)
	{
	}

	public void LookAt(Vector3 worldPosition)
	{
	}

	[FreeFunction("Internal_LookAt", HasExplicitThis = true)]
	private void Internal_LookAt(Vector3 worldPosition, Vector3 worldUp)
	{
	}

	public Vector3 TransformDirection(Vector3 direction)
	{
		return default;
	}

	public Vector3 TransformDirection(float x, float y, float z)
	{
		return default;
	}

	internal unsafe void TransformDirections([Span("count", true)] Vector3* directions, int count, [Span("transformedCount", false)] Vector3* transformedDirections, int transformedCount)
	{
	}

	public void TransformDirections(ReadOnlySpan<Vector3> directions, Span<Vector3> transformedDirections)
	{
	}

	public void TransformDirections(Span<Vector3> directions)
	{
	}

	public Vector3 InverseTransformDirection(Vector3 direction)
	{
		return default;
	}

	public Vector3 InverseTransformDirection(float x, float y, float z)
	{
		return default;
	}

	internal unsafe void InverseTransformDirections([Span("count", true)] Vector3* directions, int count, [Span("transformedCount", false)] Vector3* transformedDirections, int transformedCount)
	{
	}

	public void InverseTransformDirections(ReadOnlySpan<Vector3> directions, Span<Vector3> transformedDirections)
	{
	}

	public void InverseTransformDirections(Span<Vector3> directions)
	{
	}

	public Vector3 TransformVector(Vector3 vector)
	{
		return default;
	}

	public Vector3 TransformVector(float x, float y, float z)
	{
		return default;
	}

	internal unsafe void TransformVectors([Span("count", true)] Vector3* vectors, int count, [Span("transformedCount", false)] Vector3* transformedVectors, int transformedCount)
	{
	}

	public void TransformVectors(ReadOnlySpan<Vector3> vectors, Span<Vector3> transformedVectors)
	{
	}

	public void TransformVectors(Span<Vector3> vectors)
	{
	}

	public Vector3 InverseTransformVector(Vector3 vector)
	{
		return default;
	}

	public Vector3 InverseTransformVector(float x, float y, float z)
	{
		return default;
	}

	internal unsafe void InverseTransformVectors([Span("count", true)] Vector3* vectors, int count, [Span("transformedCount", false)] Vector3* transformedVectors, int transformedCount)
	{
	}

	public void InverseTransformVectors(ReadOnlySpan<Vector3> vectors, Span<Vector3> transformedVectors)
	{
	}

	public void InverseTransformVectors(Span<Vector3> vectors)
	{
	}

	public Vector3 TransformPoint(Vector3 position)
	{
		return default;
	}

	public Vector3 TransformPoint(float x, float y, float z)
	{
		return default;
	}

	internal unsafe void TransformPoints([Span("count", true)] Vector3* positions, int count, [Span("transformedCount", false)] Vector3* transformedPositions, int transformedCount)
	{
	}

	public void TransformPoints(ReadOnlySpan<Vector3> positions, Span<Vector3> transformedPositions)
	{
	}

	public void TransformPoints(Span<Vector3> positions)
	{
	}

	public Vector3 InverseTransformPoint(Vector3 position)
	{
		return default;
	}

	public Vector3 InverseTransformPoint(float x, float y, float z)
	{
		return default;
	}

	internal unsafe void InverseTransformPoints([Span("count", true)] Vector3* positions, int count, [Span("transformedCount", false)] Vector3* transformedPositions, int transformedCount)
	{
	}

	public void InverseTransformPoints(ReadOnlySpan<Vector3> positions, Span<Vector3> transformedPositions)
	{
	}

	public void InverseTransformPoints(Span<Vector3> positions)
	{
	}

	private Transform GetRoot()
	{
		return null;
	}

	[FreeFunction("DetachChildren", HasExplicitThis = true)]
	public void DetachChildren()
	{
	}

	public void SetAsFirstSibling()
	{
	}

	public void SetAsLastSibling()
	{
	}

	public void SetSiblingIndex(int index)
	{
	}

	[NativeMethod("MoveAfterSiblingInternal")]
	internal void MoveAfterSibling(Transform transform, bool notifyEditorAndMarkDirty)
	{
	}

	public int GetSiblingIndex()
	{
		return 0;
	}

	[FreeFunction]
	private static Transform FindRelativeTransformWithPath([NotNull("NullExceptionObject")] Transform transform, string path, [DefaultValue("false")] bool isActiveOnly)
	{
		return null;
	}

	public Transform Find(string n)
	{
		return null;
	}

	[NativeConditional("UNITY_EDITOR")]
	internal void SendTransformChangedScale()
	{
	}

	[FreeFunction("Internal_IsChildOrSameTransform", HasExplicitThis = true)]
	public bool IsChildOf([NotNull("ArgumentNullException")] Transform parent)
	{
		return false;
	}

	[Obsolete("FindChild has been deprecated. Use Find instead (UnityUpgradable) -> Find([mscorlib] System.String)", false)]
	public Transform FindChild(string n)
	{
		return null;
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}

	[Obsolete("warning use Transform.Rotate instead.")]
	public void RotateAround(Vector3 axis, float angle)
	{
	}

	[Obsolete("warning use Transform.Rotate instead.")]
	public void RotateAroundLocal(Vector3 axis, float angle)
	{
	}

	[NativeThrows]
	[FreeFunction("GetChild", HasExplicitThis = true)]
	public Transform GetChild(int index)
	{
		return null;
	}

	[Obsolete("warning use Transform.childCount instead (UnityUpgradable) -> Transform.childCount", false)]
	[NativeMethod("GetChildrenCount")]
	public int GetChildCount()
	{
		return 0;
	}

	[FreeFunction("GetHierarchyCapacity", HasExplicitThis = true)]
	private int internal_getHierarchyCapacity()
	{
		return 0;
	}

	[FreeFunction("SetHierarchyCapacity", HasExplicitThis = true)]
	private void internal_setHierarchyCapacity(int value)
	{
	}

	[FreeFunction("GetHierarchyCount", HasExplicitThis = true)]
	private int internal_getHierarchyCount()
	{
		return 0;
	}

	[NativeConditional("UNITY_EDITOR")]
	[FreeFunction("IsNonUniformScaleTransform", HasExplicitThis = true)]
	internal bool IsNonUniformScaleTransform()
	{
		return false;
	}

	[NativeConditional("UNITY_EDITOR")]
	private void SetConstrainProportionsScale(bool isLinked)
	{
	}

	[NativeConditional("UNITY_EDITOR")]
	private bool IsConstrainProportionsScale()
	{
		return false;
	}

	[SpecialName]
	private void get_position_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_position_Injected(ref Vector3 value)
	{
	}

	[SpecialName]
	private void get_localPosition_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_localPosition_Injected(ref Vector3 value)
	{
	}

	private void GetLocalEulerAngles_Injected(RotationOrder order, out Vector3 ret)
	{
		ret = default;
	}

	private void SetLocalEulerAngles_Injected(ref Vector3 euler, RotationOrder order)
	{
	}

	private void SetLocalEulerHint_Injected(ref Vector3 euler)
	{
	}

	[SpecialName]
	private void get_rotation_Injected(out Quaternion ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_rotation_Injected(ref Quaternion value)
	{
	}

	[SpecialName]
	private void get_localRotation_Injected(out Quaternion ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_localRotation_Injected(ref Quaternion value)
	{
	}

	[SpecialName]
	private void get_localScale_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_localScale_Injected(ref Vector3 value)
	{
	}

	[SpecialName]
	private void get_worldToLocalMatrix_Injected(out Matrix4x4 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_localToWorldMatrix_Injected(out Matrix4x4 ret)
	{
		ret = default;
	}

	private void SetPositionAndRotation_Injected(ref Vector3 position, ref Quaternion rotation)
	{
	}

	private void SetLocalPositionAndRotation_Injected(ref Vector3 localPosition, ref Quaternion localRotation)
	{
	}

	private void RotateAroundInternal_Injected(ref Vector3 axis, float angle)
	{
	}

	private void Internal_LookAt_Injected(ref Vector3 worldPosition, ref Vector3 worldUp)
	{
	}

	private void TransformDirection_Injected(ref Vector3 direction, out Vector3 ret)
	{
		ret = default;
	}

	private void InverseTransformDirection_Injected(ref Vector3 direction, out Vector3 ret)
	{
		ret = default;
	}

	private void TransformVector_Injected(ref Vector3 vector, out Vector3 ret)
	{
		ret = default;
	}

	private void InverseTransformVector_Injected(ref Vector3 vector, out Vector3 ret)
	{
		ret = default;
	}

	private void TransformPoint_Injected(ref Vector3 position, out Vector3 ret)
	{
		ret = default;
	}

	private void InverseTransformPoint_Injected(ref Vector3 position, out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_lossyScale_Injected(out Vector3 ret)
	{
		ret = default;
	}

	private void RotateAround_Injected(ref Vector3 axis, float angle)
	{
	}

	private void RotateAroundLocal_Injected(ref Vector3 axis, float angle)
	{
	}
}

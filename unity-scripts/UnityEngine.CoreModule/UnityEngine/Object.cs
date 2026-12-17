using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting;
using UnityEngineInternal;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[RequiredByNativeCode(GenerateProxy = true)]
[NativeHeader("Runtime/Export/Scripting/UnityEngineObject.bindings.h")]
[NativeHeader("Runtime/GameCode/CloneObject.h")]
[NativeHeader("Runtime/SceneManager/SceneManager.h")]
public class Object
{
	private IntPtr m_CachedPtr;

	internal static int OffsetOfInstanceIDInCPlusPlusObject;

	private const string objectIsNullMessage = "The Object you want to instantiate is null.";

	private const string cloneDestroyedMessage = "Instantiate failed because the clone was destroyed during creation. This can happen if DestroyImmediate is called in MonoBehaviour.Awake.";

	public string name
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public HideFlags hideFlags
	{
		get
		{
			return HideFlags.None;
		}
		set
		{
		}
	}

	public int GetInstanceID()
	{
		return 0;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object other)
	{
		return false;
	}

	public static implicit operator bool(Object exists)
	{
		return false;
	}

	private static bool CompareBaseObjects(Object lhs, Object rhs)
	{
		return false;
	}

	private void EnsureRunningOnMainThread()
	{
	}

	private static bool IsNativeObjectAlive(Object o)
	{
		return false;
	}

	private IntPtr GetCachedPtr()
	{
		return (IntPtr)0;
	}

	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original) where T : Object
	{
		return null;
	}

	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, Transform parent) where T : Object
	{
		return null;
	}

	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, Vector3 position, Quaternion rotation) where T : Object
	{
		return null;
	}

	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, Transform parent, Vector3 position, Quaternion rotation) where T : Object
	{
		return null;
	}

	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, int count) where T : Object
	{
		return null;
	}

	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, int count, Transform parent) where T : Object
	{
		return null;
	}

	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, int count, Vector3 position, Quaternion rotation) where T : Object
	{
		return null;
	}

	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, int count, ReadOnlySpan<Vector3> positions, ReadOnlySpan<Quaternion> rotations) where T : Object
	{
		return null;
	}

	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, int count, Transform parent, Vector3 position, Quaternion rotation) where T : Object
	{
		return null;
	}

	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, int count, Transform parent, ReadOnlySpan<Vector3> positions, ReadOnlySpan<Quaternion> rotations) where T : Object
	{
		return null;
	}

	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, InstantiateParameters parameters) where T : Object
	{
		return null;
	}

	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, int count, InstantiateParameters parameters) where T : Object
	{
		return null;
	}

	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, Vector3 position, Quaternion rotation, InstantiateParameters parameters) where T : Object
	{
		return null;
	}

	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, int count, Vector3 position, Quaternion rotation, InstantiateParameters parameters) where T : Object
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, int count, ReadOnlySpan<Vector3> positions, ReadOnlySpan<Quaternion> rotations, InstantiateParameters parameters) where T : Object
	{
		return null;
	}

	[TypeInferenceRule(TypeInferenceRules.TypeOfFirstArgument)]
	public static Object Instantiate(Object original, Vector3 position, Quaternion rotation)
	{
		return null;
	}

	[TypeInferenceRule(TypeInferenceRules.TypeOfFirstArgument)]
	public static Object Instantiate(Object original, Vector3 position, Quaternion rotation, Transform parent)
	{
		return null;
	}

	[TypeInferenceRule(TypeInferenceRules.TypeOfFirstArgument)]
	public static Object Instantiate(Object original)
	{
		return null;
	}

	[TypeInferenceRule(TypeInferenceRules.TypeOfFirstArgument)]
	public static Object Instantiate(Object original, Scene scene)
	{
		return null;
	}

	public static T Instantiate<T>(T original, InstantiateParameters parameters) where T : Object
	{
		return null;
	}

	public static T Instantiate<T>(T original, Vector3 position, Quaternion rotation, InstantiateParameters parameters) where T : Object
	{
		return null;
	}

	[TypeInferenceRule(TypeInferenceRules.TypeOfFirstArgument)]
	public static Object Instantiate(Object original, Transform parent)
	{
		return null;
	}

	[TypeInferenceRule(TypeInferenceRules.TypeOfFirstArgument)]
	public static Object Instantiate(Object original, Transform parent, bool instantiateInWorldSpace)
	{
		return null;
	}

	public static T Instantiate<T>(T original) where T : Object
	{
		return null;
	}

	public static T Instantiate<T>(T original, Vector3 position, Quaternion rotation) where T : Object
	{
		return null;
	}

	public static T Instantiate<T>(T original, Vector3 position, Quaternion rotation, Transform parent) where T : Object
	{
		return null;
	}

	public static T Instantiate<T>(T original, Transform parent) where T : Object
	{
		return null;
	}

	public static T Instantiate<T>(T original, Transform parent, bool worldPositionStays) where T : Object
	{
		return null;
	}

	[NativeMethod(Name = "Scripting::DestroyObjectFromScripting", IsFreeFunction = true, ThrowsException = true)]
	public static void Destroy(Object obj, [DefaultValue("0.0F")] float t)
	{
	}

	[ExcludeFromDocs]
	public static void Destroy(Object obj)
	{
	}

	[NativeMethod(Name = "Scripting::DestroyObjectFromScriptingImmediate", IsFreeFunction = true, ThrowsException = true)]
	public static void DestroyImmediate(Object obj, [DefaultValue("false")] bool allowDestroyingAssets)
	{
	}

	[ExcludeFromDocs]
	public static void DestroyImmediate(Object obj)
	{
	}

	public static Object[] FindObjectsOfType(Type type)
	{
		return null;
	}

	[TypeInferenceRule(TypeInferenceRules.ArrayOfTypeReferencedByFirstArgument)]
	[FreeFunction("UnityEngineObjectBindings::FindObjectsOfType")]
	public static Object[] FindObjectsOfType(Type type, bool includeInactive)
	{
		return null;
	}

	public static Object[] FindObjectsByType(Type type, FindObjectsSortMode sortMode)
	{
		return null;
	}

	[TypeInferenceRule(TypeInferenceRules.ArrayOfTypeReferencedByFirstArgument)]
	[FreeFunction("UnityEngineObjectBindings::FindObjectsByType")]
	public static Object[] FindObjectsByType(Type type, FindObjectsInactive findObjectsInactive, FindObjectsSortMode sortMode)
	{
		return null;
	}

	[FreeFunction("GetSceneManager().DontDestroyOnLoad", ThrowsException = true)]
	public static void DontDestroyOnLoad([NotNull("NullExceptionObject")] Object target)
	{
	}

	[Obsolete("use Object.Destroy instead.")]
	public static void DestroyObject(Object obj, [DefaultValue("0.0F")] float t)
	{
	}

	[ExcludeFromDocs]
	[Obsolete("use Object.Destroy instead.")]
	public static void DestroyObject(Object obj)
	{
	}

	[Obsolete("warning use Object.FindObjectsByType instead.")]
	public static Object[] FindSceneObjectsOfType(Type type)
	{
		return null;
	}

	[FreeFunction("UnityEngineObjectBindings::FindObjectsOfTypeIncludingAssets")]
	[Obsolete("use Resources.FindObjectsOfTypeAll instead.")]
	public static Object[] FindObjectsOfTypeIncludingAssets(Type type)
	{
		return null;
	}

	public static T[] FindObjectsOfType<T>() where T : Object
	{
		return null;
	}

	public static T[] FindObjectsByType<T>(FindObjectsSortMode sortMode) where T : Object
	{
		return null;
	}

	public static T[] FindObjectsOfType<T>(bool includeInactive) where T : Object
	{
		return null;
	}

	public static T[] FindObjectsByType<T>(FindObjectsInactive findObjectsInactive, FindObjectsSortMode sortMode) where T : Object
	{
		return null;
	}

	public static T FindObjectOfType<T>() where T : Object
	{
		return null;
	}

	public static T FindObjectOfType<T>(bool includeInactive) where T : Object
	{
		return null;
	}

	public static T FindFirstObjectByType<T>() where T : Object
	{
		return null;
	}

	public static T FindAnyObjectByType<T>() where T : Object
	{
		return null;
	}

	public static T FindFirstObjectByType<T>(FindObjectsInactive findObjectsInactive) where T : Object
	{
		return null;
	}

	public static T FindAnyObjectByType<T>(FindObjectsInactive findObjectsInactive) where T : Object
	{
		return null;
	}

	[Obsolete("Please use Resources.FindObjectsOfTypeAll instead")]
	public static Object[] FindObjectsOfTypeAll(Type type)
	{
		return null;
	}

	private static void CheckNullArgument(object arg, string message)
	{
	}

	[TypeInferenceRule(TypeInferenceRules.TypeReferencedByFirstArgument)]
	public static Object FindObjectOfType(Type type)
	{
		return null;
	}

	public static Object FindFirstObjectByType(Type type)
	{
		return null;
	}

	public static Object FindAnyObjectByType(Type type)
	{
		return null;
	}

	[TypeInferenceRule(TypeInferenceRules.TypeReferencedByFirstArgument)]
	public static Object FindObjectOfType(Type type, bool includeInactive)
	{
		return null;
	}

	public static Object FindFirstObjectByType(Type type, FindObjectsInactive findObjectsInactive)
	{
		return null;
	}

	public static Object FindAnyObjectByType(Type type, FindObjectsInactive findObjectsInactive)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public static bool operator ==(Object x, Object y)
	{
		return false;
	}

	public static bool operator !=(Object x, Object y)
	{
		return false;
	}

	[NativeMethod(Name = "Object::GetOffsetOfInstanceIdMember", IsFreeFunction = true, IsThreadSafe = true)]
	private static int GetOffsetOfInstanceIDInCPlusPlusObject()
	{
		return 0;
	}

	[NativeMethod(Name = "CurrentThreadIsMainThread", IsFreeFunction = true, IsThreadSafe = true)]
	private static bool CurrentThreadIsMainThread()
	{
		return false;
	}

	[NativeMethod(Name = "CloneObject", IsFreeFunction = true, ThrowsException = true)]
	private static Object Internal_CloneSingle([NotNull("NullExceptionObject")] Object data)
	{
		return null;
	}

	[FreeFunction("CloneObjectToScene")]
	private static Object Internal_CloneSingleWithScene([NotNull("ArgumentNullException")] Object data, Scene scene)
	{
		return null;
	}

	[FreeFunction("CloneObjectWithParams")]
	private static Object Internal_CloneSingleWithParams([NotNull("ArgumentNullException")] Object data, InstantiateParameters parameters)
	{
		return null;
	}

	[FreeFunction("InstantiateObjectWithParams")]
	private static Object Internal_InstantiateSingleWithParams([NotNull("ArgumentNullException")] Object data, Vector3 position, Quaternion rotation, InstantiateParameters parameters)
	{
		return null;
	}

	[FreeFunction("CloneObject")]
	private static Object Internal_CloneSingleWithParent([NotNull("NullExceptionObject")] Object data, [NotNull("NullExceptionObject")] Transform parent, bool worldPositionStays)
	{
		return null;
	}

	[FreeFunction("InstantiateAsyncObjects")]
	private static AsyncInstantiateOperation Internal_InstantiateAsyncWithParams([NotNull("NullExceptionObject")] Object original, int count, InstantiateParameters parameters, IntPtr positions, int positionsCount, IntPtr rotations, int rotationsCount)
	{
		return null;
	}

	[FreeFunction("InstantiateObject")]
	private static Object Internal_InstantiateSingle([NotNull("NullExceptionObject")] Object data, Vector3 pos, Quaternion rot)
	{
		return null;
	}

	[FreeFunction("InstantiateObject")]
	private static Object Internal_InstantiateSingleWithParent([NotNull("NullExceptionObject")] Object data, [NotNull("NullExceptionObject")] Transform parent, Vector3 pos, Quaternion rot)
	{
		return null;
	}

	[FreeFunction("UnityEngineObjectBindings::ToString")]
	private static string ToString(Object obj)
	{
		return null;
	}

	[FreeFunction("UnityEngineObjectBindings::GetName")]
	private static string GetName([NotNull("NullExceptionObject")] Object obj)
	{
		return null;
	}

	[FreeFunction("UnityEngineObjectBindings::IsPersistent")]
	internal static bool IsPersistent([NotNull("NullExceptionObject")] Object obj)
	{
		return false;
	}

	[FreeFunction("UnityEngineObjectBindings::SetName")]
	private static void SetName([NotNull("NullExceptionObject")] Object obj, string name)
	{
	}

	[NativeMethod(Name = "UnityEngineObjectBindings::DoesObjectWithInstanceIDExist", IsFreeFunction = true, IsThreadSafe = true)]
	internal static bool DoesObjectWithInstanceIDExist(int instanceID)
	{
		return false;
	}

	[VisibleToOtherModules]
	[FreeFunction("UnityEngineObjectBindings::FindObjectFromInstanceID")]
	internal static Object FindObjectFromInstanceID(int instanceID)
	{
		return null;
	}

	[FreeFunction("UnityEngineObjectBindings::ForceLoadFromInstanceID")]
	[VisibleToOtherModules]
	internal static Object ForceLoadFromInstanceID(int instanceID)
	{
		return null;
	}

	[FreeFunction("UnityEngineObjectBindings::MarkObjectDirty", HasExplicitThis = true)]
	internal void MarkDirty()
	{
	}

	private static Object Internal_CloneSingleWithScene_Injected(Object data, ref Scene scene)
	{
		return null;
	}

	private static Object Internal_CloneSingleWithParams_Injected(Object data, ref InstantiateParameters parameters)
	{
		return null;
	}

	private static Object Internal_InstantiateSingleWithParams_Injected(Object data, ref Vector3 position, ref Quaternion rotation, ref InstantiateParameters parameters)
	{
		return null;
	}

	private static AsyncInstantiateOperation Internal_InstantiateAsyncWithParams_Injected(Object original, int count, ref InstantiateParameters parameters, IntPtr positions, int positionsCount, IntPtr rotations, int rotationsCount)
	{
		return null;
	}

	private static Object Internal_InstantiateSingle_Injected(Object data, ref Vector3 pos, ref Quaternion rot)
	{
		return null;
	}

	private static Object Internal_InstantiateSingleWithParent_Injected(Object data, Transform parent, ref Vector3 pos, ref Quaternion rot)
	{
		return null;
	}
}

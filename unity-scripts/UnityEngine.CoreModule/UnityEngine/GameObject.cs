using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting;
using UnityEngineInternal;

namespace UnityEngine;

[NativeHeader("Runtime/Export/Scripting/GameObject.bindings.h")]
[ExcludeFromPreset]
[UsedByNativeCode]
public sealed class GameObject : Object
{
	public Transform transform
	{
		[FreeFunction("GameObjectBindings::GetTransform", HasExplicitThis = true)]
		get
		{
			return null;
		}
	}

	public int layer
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[Obsolete("GameObject.active is obsolete. Use GameObject.SetActive(), GameObject.activeSelf or GameObject.activeInHierarchy.")]
	public bool active
	{
		[NativeMethod(Name = "IsActive")]
		get
		{
			return false;
		}
		[NativeMethod(Name = "SetSelfActive")]
		set
		{
		}
	}

	public bool activeSelf
	{
		[NativeMethod(Name = "IsSelfActive")]
		get
		{
			return false;
		}
	}

	public bool activeInHierarchy
	{
		[NativeMethod(Name = "IsActive")]
		get
		{
			return false;
		}
	}

	public bool isStatic
	{
		[NativeMethod(Name = "GetIsStaticDeprecated")]
		get
		{
			return false;
		}
		[NativeMethod(Name = "SetIsStaticDeprecated")]
		set
		{
		}
	}

	internal bool isStaticBatchable
	{
		[NativeMethod(Name = "IsStaticBatchable")]
		get
		{
			return false;
		}
	}

	public string tag
	{
		[FreeFunction("GameObjectBindings::GetTag", HasExplicitThis = true)]
		get
		{
			return null;
		}
		[FreeFunction("GameObjectBindings::SetTag", HasExplicitThis = true)]
		set
		{
		}
	}

	public Scene scene
	{
		[FreeFunction("GameObjectBindings::GetScene", HasExplicitThis = true)]
		get
		{
			return default;
		}
	}

	public ulong sceneCullingMask
	{
		[FreeFunction(Name = "GameObjectBindings::GetSceneCullingMask", HasExplicitThis = true)]
		get
		{
			return 0uL;
		}
	}

	public GameObject gameObject => null;

	[FreeFunction("GameObjectBindings::CreatePrimitive")]
	public static GameObject CreatePrimitive(PrimitiveType type)
	{
		return null;
	}

	public T GetComponent<T>()
	{
		return default;
	}

	[FreeFunction(Name = "GameObjectBindings::GetComponentFromType", HasExplicitThis = true, ThrowsException = true)]
	[TypeInferenceRule(TypeInferenceRules.TypeReferencedByFirstArgument)]
	public Component GetComponent(Type type)
	{
		return null;
	}

	[FreeFunction(Name = "GameObjectBindings::GetComponentFastPath", HasExplicitThis = true, ThrowsException = true)]
	[NativeWritableSelf]
	internal void GetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue)
	{
	}

	[FreeFunction(Name = "Scripting::GetScriptingWrapperOfComponentOfGameObject", HasExplicitThis = true)]
	internal Component GetComponentByName(string type)
	{
		return null;
	}

	[FreeFunction(Name = "Scripting::GetScriptingWrapperOfComponentOfGameObjectWithCase", HasExplicitThis = true)]
	internal Component GetComponentByNameWithCase(string type, bool caseSensitive)
	{
		return null;
	}

	public Component GetComponent(string type)
	{
		return null;
	}

	[TypeInferenceRule(TypeInferenceRules.TypeReferencedByFirstArgument)]
	[FreeFunction(Name = "GameObjectBindings::GetComponentInChildren", HasExplicitThis = true, ThrowsException = true)]
	public Component GetComponentInChildren(Type type, bool includeInactive)
	{
		return null;
	}

	[TypeInferenceRule(TypeInferenceRules.TypeReferencedByFirstArgument)]
	public Component GetComponentInChildren(Type type)
	{
		return null;
	}

	[ExcludeFromDocs]
	public T GetComponentInChildren<T>()
	{
		return default;
	}

	public T GetComponentInChildren<T>([DefaultValue("false")] bool includeInactive)
	{
		return default;
	}

	[FreeFunction(Name = "GameObjectBindings::GetComponentInParent", HasExplicitThis = true, ThrowsException = true)]
	[TypeInferenceRule(TypeInferenceRules.TypeReferencedByFirstArgument)]
	public Component GetComponentInParent(Type type, bool includeInactive)
	{
		return null;
	}

	[TypeInferenceRule(TypeInferenceRules.TypeReferencedByFirstArgument)]
	public Component GetComponentInParent(Type type)
	{
		return null;
	}

	[ExcludeFromDocs]
	public T GetComponentInParent<T>()
	{
		return default;
	}

	public T GetComponentInParent<T>([DefaultValue("false")] bool includeInactive)
	{
		return default;
	}

	[FreeFunction(Name = "GameObjectBindings::GetComponentsInternal", HasExplicitThis = true, ThrowsException = true)]
	private Array GetComponentsInternal(Type type, bool useSearchTypeAsArrayReturnType, bool recursive, bool includeInactive, bool reverse, object resultList)
	{
		return null;
	}

	public Component[] GetComponents(Type type)
	{
		return null;
	}

	public T[] GetComponents<T>()
	{
		return null;
	}

	public void GetComponents(Type type, List<Component> results)
	{
	}

	public void GetComponents<T>(List<T> results)
	{
	}

	[ExcludeFromDocs]
	public Component[] GetComponentsInChildren(Type type)
	{
		return null;
	}

	public Component[] GetComponentsInChildren(Type type, [DefaultValue("false")] bool includeInactive)
	{
		return null;
	}

	public T[] GetComponentsInChildren<T>(bool includeInactive)
	{
		return null;
	}

	public void GetComponentsInChildren<T>(bool includeInactive, List<T> results)
	{
	}

	public T[] GetComponentsInChildren<T>()
	{
		return null;
	}

	public void GetComponentsInChildren<T>(List<T> results)
	{
	}

	[ExcludeFromDocs]
	public Component[] GetComponentsInParent(Type type)
	{
		return null;
	}

	public Component[] GetComponentsInParent(Type type, [DefaultValue("false")] bool includeInactive)
	{
		return null;
	}

	public void GetComponentsInParent<T>(bool includeInactive, List<T> results)
	{
	}

	public T[] GetComponentsInParent<T>(bool includeInactive)
	{
		return null;
	}

	public T[] GetComponentsInParent<T>()
	{
		return null;
	}

	public bool TryGetComponent<T>(out T component)
	{
		component = default;
		return false;
	}

	public bool TryGetComponent(Type type, out Component component)
	{
		component = null;
		return false;
	}

	[TypeInferenceRule(TypeInferenceRules.TypeReferencedByFirstArgument)]
	[FreeFunction(Name = "GameObjectBindings::TryGetComponentFromType", HasExplicitThis = true, ThrowsException = true)]
	internal Component TryGetComponentInternal(Type type)
	{
		return null;
	}

	[NativeWritableSelf]
	[FreeFunction(Name = "GameObjectBindings::TryGetComponentFastPath", HasExplicitThis = true, ThrowsException = true)]
	internal void TryGetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue)
	{
	}

	public static GameObject FindWithTag(string tag)
	{
		return null;
	}

	public void SendMessageUpwards(string methodName, SendMessageOptions options)
	{
	}

	public void SendMessage(string methodName, SendMessageOptions options)
	{
	}

	public void BroadcastMessage(string methodName, SendMessageOptions options)
	{
	}

	[FreeFunction(Name = "MonoAddComponent", HasExplicitThis = true)]
	internal Component AddComponentInternal(string className)
	{
		return null;
	}

	[FreeFunction(Name = "MonoAddComponentWithType", HasExplicitThis = true)]
	private Component Internal_AddComponentWithType(Type componentType)
	{
		return null;
	}

	[TypeInferenceRule(TypeInferenceRules.TypeReferencedByFirstArgument)]
	public Component AddComponent(Type componentType)
	{
		return null;
	}

	public T AddComponent<T>() where T : Component
	{
		return null;
	}

	public int GetComponentCount()
	{
		return 0;
	}

	[NativeName("QueryComponentAtIndex<Unity::Component>")]
	internal Component QueryComponentAtIndex(int index)
	{
		return null;
	}

	public Component GetComponentAtIndex(int index)
	{
		return null;
	}

	public T GetComponentAtIndex<T>(int index) where T : Component
	{
		return null;
	}

	public int GetComponentIndex(Component component)
	{
		return 0;
	}

	[NativeMethod(Name = "SetSelfActive")]
	public void SetActive(bool value)
	{
	}

	[Obsolete("gameObject.SetActiveRecursively() is obsolete. Use GameObject.SetActive(), which is now inherited by children.")]
	[NativeMethod(Name = "SetActiveRecursivelyDeprecated")]
	public void SetActiveRecursively(bool state)
	{
	}

	[FreeFunction(Name = "GameObjectBindings::CompareTag", HasExplicitThis = true)]
	public bool CompareTag(string tag)
	{
		return false;
	}

	[FreeFunction(Name = "GameObjectBindings::FindGameObjectWithTag", ThrowsException = true)]
	public static GameObject FindGameObjectWithTag(string tag)
	{
		return null;
	}

	[FreeFunction(Name = "GameObjectBindings::FindGameObjectsWithTag", ThrowsException = true)]
	public static GameObject[] FindGameObjectsWithTag(string tag)
	{
		return null;
	}

	[FreeFunction(Name = "Scripting::SendScriptingMessageUpwards", HasExplicitThis = true)]
	public void SendMessageUpwards(string methodName, [DefaultValue("null")] object value, [DefaultValue("SendMessageOptions.RequireReceiver")] SendMessageOptions options)
	{
	}

	[ExcludeFromDocs]
	public void SendMessageUpwards(string methodName, object value)
	{
	}

	[ExcludeFromDocs]
	public void SendMessageUpwards(string methodName)
	{
	}

	[FreeFunction(Name = "Scripting::SendScriptingMessage", HasExplicitThis = true)]
	public void SendMessage(string methodName, [DefaultValue("null")] object value, [DefaultValue("SendMessageOptions.RequireReceiver")] SendMessageOptions options)
	{
	}

	[ExcludeFromDocs]
	public void SendMessage(string methodName, object value)
	{
	}

	[ExcludeFromDocs]
	public void SendMessage(string methodName)
	{
	}

	[FreeFunction(Name = "Scripting::BroadcastScriptingMessage", HasExplicitThis = true)]
	public void BroadcastMessage(string methodName, [DefaultValue("null")] object parameter, [DefaultValue("SendMessageOptions.RequireReceiver")] SendMessageOptions options)
	{
	}

	[ExcludeFromDocs]
	public void BroadcastMessage(string methodName, object parameter)
	{
	}

	[ExcludeFromDocs]
	public void BroadcastMessage(string methodName)
	{
	}

	public GameObject(string name)
	{
	}

	public GameObject()
	{
	}

	public GameObject(string name, params Type[] components)
	{
	}

	[FreeFunction(Name = "GameObjectBindings::Internal_CreateGameObject")]
	private static void Internal_CreateGameObject([Writable] GameObject self, string name)
	{
	}

	[FreeFunction(Name = "GameObjectBindings::Find")]
	public static GameObject Find(string name)
	{
		return null;
	}

	[FreeFunction(Name = "GameObjectBindings::SetGameObjectsActiveByInstanceID")]
	private static void SetGameObjectsActive(IntPtr instanceIds, int instanceCount, bool active)
	{
	}

	public static void SetGameObjectsActive(NativeArray<int> instanceIDs, bool active)
	{
	}

	public static void SetGameObjectsActive(ReadOnlySpan<int> instanceIDs, bool active)
	{
	}

	[FreeFunction("GameObjectBindings::InstantiateGameObjectsByInstanceID")]
	private static void InstantiateGameObjects(int sourceInstanceID, IntPtr newInstanceIDs, IntPtr newTransformInstanceIDs, int count, Scene destinationScene)
	{
	}

	public static void InstantiateGameObjects(int sourceInstanceID, int count, NativeArray<int> newInstanceIDs, NativeArray<int> newTransformInstanceIDs, Scene destinationScene = default(Scene))
	{
	}

	[FreeFunction(Name = "GameObjectBindings::GetSceneByInstanceID")]
	public static Scene GetScene(int instanceID)
	{
		return default;
	}

	private static void InstantiateGameObjects_Injected(int sourceInstanceID, IntPtr newInstanceIDs, IntPtr newTransformInstanceIDs, int count, ref Scene destinationScene)
	{
	}

	private static void GetScene_Injected(int instanceID, out Scene ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_scene_Injected(out Scene ret)
	{
		ret = default;
	}
}

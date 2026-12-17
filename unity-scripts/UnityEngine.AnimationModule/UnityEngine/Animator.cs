using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine;

[UsedByNativeCode]
[NativeHeader("Modules/Animation/ScriptBindings/Animator.bindings.h")]
[NativeHeader("Modules/Animation/Animator.h")]
[NativeHeader("Modules/Animation/ScriptBindings/AnimatorControllerParameter.bindings.h")]
public class Animator : Behaviour
{
	public bool isOptimizable
	{
		[NativeMethod("IsOptimizable")]
		get
		{
			return false;
		}
	}

	public bool isHuman
	{
		[NativeMethod("IsHuman")]
		get
		{
			return false;
		}
	}

	public bool hasRootMotion
	{
		[NativeMethod("HasRootMotion")]
		get
		{
			return false;
		}
	}

	internal bool isRootPositionOrRotationControlledByCurves
	{
		[NativeMethod("IsRootTranslationOrRotationControllerByCurves")]
		get
		{
			return false;
		}
	}

	public float humanScale => 0f;

	public bool isInitialized
	{
		[NativeMethod("IsInitialized")]
		get
		{
			return false;
		}
	}

	public Vector3 deltaPosition => default;

	public Quaternion deltaRotation => default;

	public Vector3 velocity => default;

	public Vector3 angularVelocity => default;

	public Vector3 rootPosition
	{
		[NativeMethod("GetAvatarPosition")]
		get
		{
			return default;
		}
		[NativeMethod("SetAvatarPosition")]
		set
		{
		}
	}

	public Quaternion rootRotation
	{
		[NativeMethod("GetAvatarRotation")]
		get
		{
			return default;
		}
		[NativeMethod("SetAvatarRotation")]
		set
		{
		}
	}

	public bool applyRootMotion
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Obsolete("Animator.linearVelocityBlending is no longer used and has been deprecated.")]
	public bool linearVelocityBlending
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Obsolete("Animator.animatePhysics has been deprecated. Use Animator.updateMode instead.")]
	public bool animatePhysics
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public AnimatorUpdateMode updateMode
	{
		get
		{
			return AnimatorUpdateMode.Normal;
		}
		set
		{
		}
	}

	public bool hasTransformHierarchy => false;

	internal bool allowConstantClipSamplingOptimization
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public float gravityWeight => 0f;

	public Vector3 bodyPosition
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	internal Vector3 bodyPositionInternal
	{
		[NativeMethod("GetBodyPosition")]
		get
		{
			return default;
		}
		[NativeMethod("SetBodyPosition")]
		set
		{
		}
	}

	public Quaternion bodyRotation
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	internal Quaternion bodyRotationInternal
	{
		[NativeMethod("GetBodyRotation")]
		get
		{
			return default;
		}
		[NativeMethod("SetBodyRotation")]
		set
		{
		}
	}

	public bool stabilizeFeet
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int layerCount => 0;

	public AnimatorControllerParameter[] parameters
	{
		[FreeFunction(Name = "AnimatorBindings::GetParameters", HasExplicitThis = true)]
		get
		{
			return null;
		}
	}

	public int parameterCount => 0;

	public float feetPivotActive
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float pivotWeight => 0f;

	public Vector3 pivotPosition => default;

	public bool isMatchingTarget
	{
		[NativeMethod("IsMatchingTarget")]
		get
		{
			return false;
		}
	}

	public float speed
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Vector3 targetPosition => default;

	public Quaternion targetRotation => default;

	public Transform avatarRoot => null;

	public AnimatorCullingMode cullingMode
	{
		get
		{
			return AnimatorCullingMode.AlwaysAnimate;
		}
		set
		{
		}
	}

	public float playbackTime
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float recorderStartTime
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float recorderStopTime
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public AnimatorRecorderMode recorderMode => AnimatorRecorderMode.Offline;

	public RuntimeAnimatorController runtimeAnimatorController
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool hasBoundPlayables
	{
		[NativeMethod("HasBoundPlayables")]
		get
		{
			return false;
		}
	}

	public Avatar avatar
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public PlayableGraph playableGraph => default;

	public bool layersAffectMassCenter
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public float leftFeetBottomHeight => 0f;

	public float rightFeetBottomHeight => 0f;

	[NativeConditional("UNITY_EDITOR")]
	internal bool supportsOnAnimatorMove
	{
		[NativeMethod("SupportsOnAnimatorMove")]
		get
		{
			return false;
		}
	}

	public bool logWarnings
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool fireEvents
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Obsolete("keepAnimatorControllerStateOnDisable is deprecated, use keepAnimatorStateOnDisable instead. (UnityUpgradable) -> keepAnimatorStateOnDisable", false)]
	public bool keepAnimatorControllerStateOnDisable
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool keepAnimatorStateOnDisable
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool writeDefaultValuesOnDisable
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public float GetFloat(string name)
	{
		return 0f;
	}

	public float GetFloat(int id)
	{
		return 0f;
	}

	public void SetFloat(string name, float value)
	{
	}

	public void SetFloat(string name, float value, float dampTime, float deltaTime)
	{
	}

	public void SetFloat(int id, float value)
	{
	}

	public void SetFloat(int id, float value, float dampTime, float deltaTime)
	{
	}

	public bool GetBool(string name)
	{
		return false;
	}

	public bool GetBool(int id)
	{
		return false;
	}

	public void SetBool(string name, bool value)
	{
	}

	public void SetBool(int id, bool value)
	{
	}

	public int GetInteger(string name)
	{
		return 0;
	}

	public int GetInteger(int id)
	{
		return 0;
	}

	public void SetInteger(string name, int value)
	{
	}

	public void SetInteger(int id, int value)
	{
	}

	public void SetTrigger(string name)
	{
	}

	public void SetTrigger(int id)
	{
	}

	public void ResetTrigger(string name)
	{
	}

	public void ResetTrigger(int id)
	{
	}

	public bool IsParameterControlledByCurve(string name)
	{
		return false;
	}

	public bool IsParameterControlledByCurve(int id)
	{
		return false;
	}

	public Vector3 GetIKPosition(AvatarIKGoal goal)
	{
		return default;
	}

	private Vector3 GetGoalPosition(AvatarIKGoal goal)
	{
		return default;
	}

	public void SetIKPosition(AvatarIKGoal goal, Vector3 goalPosition)
	{
	}

	private void SetGoalPosition(AvatarIKGoal goal, Vector3 goalPosition)
	{
	}

	public Quaternion GetIKRotation(AvatarIKGoal goal)
	{
		return default;
	}

	private Quaternion GetGoalRotation(AvatarIKGoal goal)
	{
		return default;
	}

	public void SetIKRotation(AvatarIKGoal goal, Quaternion goalRotation)
	{
	}

	private void SetGoalRotation(AvatarIKGoal goal, Quaternion goalRotation)
	{
	}

	public float GetIKPositionWeight(AvatarIKGoal goal)
	{
		return 0f;
	}

	private float GetGoalWeightPosition(AvatarIKGoal goal)
	{
		return 0f;
	}

	public void SetIKPositionWeight(AvatarIKGoal goal, float value)
	{
	}

	private void SetGoalWeightPosition(AvatarIKGoal goal, float value)
	{
	}

	public float GetIKRotationWeight(AvatarIKGoal goal)
	{
		return 0f;
	}

	private float GetGoalWeightRotation(AvatarIKGoal goal)
	{
		return 0f;
	}

	public void SetIKRotationWeight(AvatarIKGoal goal, float value)
	{
	}

	private void SetGoalWeightRotation(AvatarIKGoal goal, float value)
	{
	}

	public Vector3 GetIKHintPosition(AvatarIKHint hint)
	{
		return default;
	}

	private Vector3 GetHintPosition(AvatarIKHint hint)
	{
		return default;
	}

	public void SetIKHintPosition(AvatarIKHint hint, Vector3 hintPosition)
	{
	}

	private void SetHintPosition(AvatarIKHint hint, Vector3 hintPosition)
	{
	}

	public float GetIKHintPositionWeight(AvatarIKHint hint)
	{
		return 0f;
	}

	private float GetHintWeightPosition(AvatarIKHint hint)
	{
		return 0f;
	}

	public void SetIKHintPositionWeight(AvatarIKHint hint, float value)
	{
	}

	private void SetHintWeightPosition(AvatarIKHint hint, float value)
	{
	}

	public void SetLookAtPosition(Vector3 lookAtPosition)
	{
	}

	[NativeMethod("SetLookAtPosition")]
	private void SetLookAtPositionInternal(Vector3 lookAtPosition)
	{
	}

	public void SetLookAtWeight(float weight)
	{
	}

	public void SetLookAtWeight(float weight, float bodyWeight)
	{
	}

	public void SetLookAtWeight(float weight, float bodyWeight, float headWeight)
	{
	}

	public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight)
	{
	}

	public void SetLookAtWeight(float weight, [UnityEngine.Internal.DefaultValue("0.0f")] float bodyWeight, [UnityEngine.Internal.DefaultValue("1.0f")] float headWeight, [UnityEngine.Internal.DefaultValue("0.0f")] float eyesWeight, [UnityEngine.Internal.DefaultValue("0.5f")] float clampWeight)
	{
	}

	[NativeMethod("SetLookAtWeight")]
	private void SetLookAtWeightInternal(float weight, float bodyWeight, float headWeight, float eyesWeight, float clampWeight)
	{
	}

	public void SetBoneLocalRotation(HumanBodyBones humanBoneId, Quaternion rotation)
	{
	}

	[NativeMethod("SetBoneLocalRotation")]
	private void SetBoneLocalRotationInternal(int humanBoneId, Quaternion rotation)
	{
	}

	private ScriptableObject GetBehaviour([NotNull("ArgumentNullException")] Type type)
	{
		return null;
	}

	public T GetBehaviour<T>() where T : StateMachineBehaviour
	{
		return null;
	}

	private static T[] ConvertStateMachineBehaviour<T>(ScriptableObject[] rawObjects) where T : StateMachineBehaviour
	{
		return null;
	}

	public T[] GetBehaviours<T>() where T : StateMachineBehaviour
	{
		return null;
	}

	[FreeFunction(Name = "AnimatorBindings::InternalGetBehaviours", HasExplicitThis = true)]
	internal ScriptableObject[] InternalGetBehaviours([NotNull("ArgumentNullException")] Type type)
	{
		return null;
	}

	public StateMachineBehaviour[] GetBehaviours(int fullPathHash, int layerIndex)
	{
		return null;
	}

	[FreeFunction(Name = "AnimatorBindings::InternalGetBehavioursByKey", HasExplicitThis = true)]
	internal ScriptableObject[] InternalGetBehavioursByKey(int fullPathHash, int layerIndex, [NotNull("ArgumentNullException")] Type type)
	{
		return null;
	}

	public string GetLayerName(int layerIndex)
	{
		return null;
	}

	public int GetLayerIndex(string layerName)
	{
		return 0;
	}

	public float GetLayerWeight(int layerIndex)
	{
		return 0f;
	}

	public void SetLayerWeight(int layerIndex, float weight)
	{
	}

	private void GetAnimatorStateInfo(int layerIndex, StateInfoIndex stateInfoIndex, out AnimatorStateInfo info)
	{
		info = default;
	}

	public AnimatorStateInfo GetCurrentAnimatorStateInfo(int layerIndex)
	{
		return default;
	}

	public AnimatorStateInfo GetNextAnimatorStateInfo(int layerIndex)
	{
		return default;
	}

	private void GetAnimatorTransitionInfo(int layerIndex, out AnimatorTransitionInfo info)
	{
		info = default;
	}

	public AnimatorTransitionInfo GetAnimatorTransitionInfo(int layerIndex)
	{
		return default;
	}

	internal int GetAnimatorClipInfoCount(int layerIndex, bool current)
	{
		return 0;
	}

	public int GetCurrentAnimatorClipInfoCount(int layerIndex)
	{
		return 0;
	}

	public int GetNextAnimatorClipInfoCount(int layerIndex)
	{
		return 0;
	}

	[FreeFunction(Name = "AnimatorBindings::GetCurrentAnimatorClipInfo", HasExplicitThis = true)]
	public AnimatorClipInfo[] GetCurrentAnimatorClipInfo(int layerIndex)
	{
		return null;
	}

	[FreeFunction(Name = "AnimatorBindings::GetNextAnimatorClipInfo", HasExplicitThis = true)]
	public AnimatorClipInfo[] GetNextAnimatorClipInfo(int layerIndex)
	{
		return null;
	}

	public void GetCurrentAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips)
	{
	}

	[FreeFunction(Name = "AnimatorBindings::GetAnimatorClipInfoInternal", HasExplicitThis = true)]
	private void GetAnimatorClipInfoInternal(int layerIndex, bool isCurrent, object clips)
	{
	}

	public void GetNextAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips)
	{
	}

	public bool IsInTransition(int layerIndex)
	{
		return false;
	}

	[FreeFunction(Name = "AnimatorBindings::GetParameterInternal", HasExplicitThis = true)]
	private AnimatorControllerParameter GetParameterInternal(int index)
	{
		return null;
	}

	public AnimatorControllerParameter GetParameter(int index)
	{
		return null;
	}

	private void MatchTarget(Vector3 matchPosition, Quaternion matchRotation, int targetBodyPart, MatchTargetWeightMask weightMask, float startNormalizedTime, float targetNormalizedTime, bool completeMatch)
	{
	}

	public void MatchTarget(Vector3 matchPosition, Quaternion matchRotation, AvatarTarget targetBodyPart, MatchTargetWeightMask weightMask, float startNormalizedTime)
	{
	}

	public void MatchTarget(Vector3 matchPosition, Quaternion matchRotation, AvatarTarget targetBodyPart, MatchTargetWeightMask weightMask, float startNormalizedTime, [UnityEngine.Internal.DefaultValue("1")] float targetNormalizedTime)
	{
	}

	public void MatchTarget(Vector3 matchPosition, Quaternion matchRotation, AvatarTarget targetBodyPart, MatchTargetWeightMask weightMask, float startNormalizedTime, [UnityEngine.Internal.DefaultValue("1")] float targetNormalizedTime, [UnityEngine.Internal.DefaultValue("true")] bool completeMatch)
	{
	}

	public void InterruptMatchTarget()
	{
	}

	public void InterruptMatchTarget([UnityEngine.Internal.DefaultValue("true")] bool completeMatch)
	{
	}

	[Obsolete("ForceStateNormalizedTime is deprecated. Please use Play or CrossFade instead.")]
	public void ForceStateNormalizedTime(float normalizedTime)
	{
	}

	public void CrossFadeInFixedTime(string stateName, float fixedTransitionDuration)
	{
	}

	public void CrossFadeInFixedTime(string stateName, float fixedTransitionDuration, int layer)
	{
	}

	public void CrossFadeInFixedTime(string stateName, float fixedTransitionDuration, int layer, float fixedTimeOffset)
	{
	}

	public void CrossFadeInFixedTime(string stateName, float fixedTransitionDuration, [UnityEngine.Internal.DefaultValue("-1")] int layer, [UnityEngine.Internal.DefaultValue("0.0f")] float fixedTimeOffset, [UnityEngine.Internal.DefaultValue("0.0f")] float normalizedTransitionTime)
	{
	}

	public void CrossFadeInFixedTime(int stateHashName, float fixedTransitionDuration, int layer, float fixedTimeOffset)
	{
	}

	public void CrossFadeInFixedTime(int stateHashName, float fixedTransitionDuration, int layer)
	{
	}

	public void CrossFadeInFixedTime(int stateHashName, float fixedTransitionDuration)
	{
	}

	[FreeFunction(Name = "AnimatorBindings::CrossFadeInFixedTime", HasExplicitThis = true)]
	public void CrossFadeInFixedTime(int stateHashName, float fixedTransitionDuration, [UnityEngine.Internal.DefaultValue("-1")] int layer, [UnityEngine.Internal.DefaultValue("0.0f")] float fixedTimeOffset, [UnityEngine.Internal.DefaultValue("0.0f")] float normalizedTransitionTime)
	{
	}

	[FreeFunction(Name = "AnimatorBindings::WriteDefaultValues", HasExplicitThis = true)]
	public void WriteDefaultValues()
	{
	}

	public void CrossFade(string stateName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset)
	{
	}

	public void CrossFade(string stateName, float normalizedTransitionDuration, int layer)
	{
	}

	public void CrossFade(string stateName, float normalizedTransitionDuration)
	{
	}

	public void CrossFade(string stateName, float normalizedTransitionDuration, [UnityEngine.Internal.DefaultValue("-1")] int layer, [UnityEngine.Internal.DefaultValue("float.NegativeInfinity")] float normalizedTimeOffset, [UnityEngine.Internal.DefaultValue("0.0f")] float normalizedTransitionTime)
	{
	}

	[FreeFunction(Name = "AnimatorBindings::CrossFade", HasExplicitThis = true)]
	public void CrossFade(int stateHashName, float normalizedTransitionDuration, [UnityEngine.Internal.DefaultValue("-1")] int layer, [UnityEngine.Internal.DefaultValue("0.0f")] float normalizedTimeOffset, [UnityEngine.Internal.DefaultValue("0.0f")] float normalizedTransitionTime)
	{
	}

	public void CrossFade(int stateHashName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset)
	{
	}

	public void CrossFade(int stateHashName, float normalizedTransitionDuration, int layer)
	{
	}

	public void CrossFade(int stateHashName, float normalizedTransitionDuration)
	{
	}

	public void PlayInFixedTime(string stateName, int layer)
	{
	}

	public void PlayInFixedTime(string stateName)
	{
	}

	public void PlayInFixedTime(string stateName, [UnityEngine.Internal.DefaultValue("-1")] int layer, [UnityEngine.Internal.DefaultValue("float.NegativeInfinity")] float fixedTime)
	{
	}

	[FreeFunction(Name = "AnimatorBindings::PlayInFixedTime", HasExplicitThis = true)]
	public void PlayInFixedTime(int stateNameHash, [UnityEngine.Internal.DefaultValue("-1")] int layer, [UnityEngine.Internal.DefaultValue("float.NegativeInfinity")] float fixedTime)
	{
	}

	public void PlayInFixedTime(int stateNameHash, int layer)
	{
	}

	public void PlayInFixedTime(int stateNameHash)
	{
	}

	public void Play(string stateName, int layer)
	{
	}

	public void Play(string stateName)
	{
	}

	public void Play(string stateName, [UnityEngine.Internal.DefaultValue("-1")] int layer, [UnityEngine.Internal.DefaultValue("float.NegativeInfinity")] float normalizedTime)
	{
	}

	[FreeFunction(Name = "AnimatorBindings::Play", HasExplicitThis = true)]
	public void Play(int stateNameHash, [UnityEngine.Internal.DefaultValue("-1")] int layer, [UnityEngine.Internal.DefaultValue("float.NegativeInfinity")] float normalizedTime)
	{
	}

	public void Play(int stateNameHash, int layer)
	{
	}

	public void Play(int stateNameHash)
	{
	}

	public void SetTarget(AvatarTarget targetIndex, float targetNormalizedTime)
	{
	}

	[Obsolete("Use mask and layers to control subset of transfroms in a skeleton.", true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool IsControlled(Transform transform)
	{
		return false;
	}

	internal bool IsBoneTransform(Transform transform)
	{
		return false;
	}

	public Transform GetBoneTransform(HumanBodyBones humanBoneId)
	{
		return null;
	}

	[NativeMethod("GetBoneTransform")]
	internal Transform GetBoneTransformInternal(int humanBoneId)
	{
		return null;
	}

	public void StartPlayback()
	{
	}

	public void StopPlayback()
	{
	}

	public void StartRecording(int frameCount)
	{
	}

	public void StopRecording()
	{
	}

	private float GetRecorderStartTime()
	{
		return 0f;
	}

	private float GetRecorderStopTime()
	{
		return 0f;
	}

	internal void ClearInternalControllerPlayable()
	{
	}

	public bool HasState(int layerIndex, int stateID)
	{
		return false;
	}

	[NativeMethod(Name = "ScriptingStringToCRC32", IsThreadSafe = true)]
	public static int StringToHash(string name)
	{
		return 0;
	}

	internal string GetStats()
	{
		return null;
	}

	[FreeFunction(Name = "AnimatorBindings::GetCurrentGraph", HasExplicitThis = true)]
	private void GetCurrentGraph(ref PlayableGraph graph)
	{
	}

	private void CheckIfInIKPass()
	{
	}

	private bool IsInIKPass()
	{
		return false;
	}

	[FreeFunction(Name = "AnimatorBindings::SetFloatString", HasExplicitThis = true)]
	private void SetFloatString(string name, float value)
	{
	}

	[FreeFunction(Name = "AnimatorBindings::SetFloatID", HasExplicitThis = true)]
	private void SetFloatID(int id, float value)
	{
	}

	[FreeFunction(Name = "AnimatorBindings::GetFloatString", HasExplicitThis = true)]
	private float GetFloatString(string name)
	{
		return 0f;
	}

	[FreeFunction(Name = "AnimatorBindings::GetFloatID", HasExplicitThis = true)]
	private float GetFloatID(int id)
	{
		return 0f;
	}

	[FreeFunction(Name = "AnimatorBindings::SetBoolString", HasExplicitThis = true)]
	private void SetBoolString(string name, bool value)
	{
	}

	[FreeFunction(Name = "AnimatorBindings::SetBoolID", HasExplicitThis = true)]
	private void SetBoolID(int id, bool value)
	{
	}

	[FreeFunction(Name = "AnimatorBindings::GetBoolString", HasExplicitThis = true)]
	private bool GetBoolString(string name)
	{
		return false;
	}

	[FreeFunction(Name = "AnimatorBindings::GetBoolID", HasExplicitThis = true)]
	private bool GetBoolID(int id)
	{
		return false;
	}

	[FreeFunction(Name = "AnimatorBindings::SetIntegerString", HasExplicitThis = true)]
	private void SetIntegerString(string name, int value)
	{
	}

	[FreeFunction(Name = "AnimatorBindings::SetIntegerID", HasExplicitThis = true)]
	private void SetIntegerID(int id, int value)
	{
	}

	[FreeFunction(Name = "AnimatorBindings::GetIntegerString", HasExplicitThis = true)]
	private int GetIntegerString(string name)
	{
		return 0;
	}

	[FreeFunction(Name = "AnimatorBindings::GetIntegerID", HasExplicitThis = true)]
	private int GetIntegerID(int id)
	{
		return 0;
	}

	[FreeFunction(Name = "AnimatorBindings::SetTriggerString", HasExplicitThis = true)]
	private void SetTriggerString(string name)
	{
	}

	[FreeFunction(Name = "AnimatorBindings::SetTriggerID", HasExplicitThis = true)]
	private void SetTriggerID(int id)
	{
	}

	[FreeFunction(Name = "AnimatorBindings::ResetTriggerString", HasExplicitThis = true)]
	private void ResetTriggerString(string name)
	{
	}

	[FreeFunction(Name = "AnimatorBindings::ResetTriggerID", HasExplicitThis = true)]
	private void ResetTriggerID(int id)
	{
	}

	[FreeFunction(Name = "AnimatorBindings::IsParameterControlledByCurveString", HasExplicitThis = true)]
	private bool IsParameterControlledByCurveString(string name)
	{
		return false;
	}

	[FreeFunction(Name = "AnimatorBindings::IsParameterControlledByCurveID", HasExplicitThis = true)]
	private bool IsParameterControlledByCurveID(int id)
	{
		return false;
	}

	[FreeFunction(Name = "AnimatorBindings::SetFloatStringDamp", HasExplicitThis = true)]
	private void SetFloatStringDamp(string name, float value, float dampTime, float deltaTime)
	{
	}

	[FreeFunction(Name = "AnimatorBindings::SetFloatIDDamp", HasExplicitThis = true)]
	private void SetFloatIDDamp(int id, float value, float dampTime, float deltaTime)
	{
	}

	[NativeConditional("UNITY_EDITOR")]
	internal void OnUpdateModeChanged()
	{
	}

	[NativeConditional("UNITY_EDITOR")]
	internal void OnCullingModeChanged()
	{
	}

	[NativeConditional("UNITY_EDITOR")]
	internal void WriteDefaultPose()
	{
	}

	[NativeMethod("UpdateWithDelta")]
	public void Update(float deltaTime)
	{
	}

	public void Rebind()
	{
	}

	private void Rebind(bool writeDefaultValues)
	{
	}

	public void ApplyBuiltinRootMotion()
	{
	}

	[NativeConditional("UNITY_EDITOR")]
	internal void EvaluateController()
	{
	}

	private void EvaluateController(float deltaTime)
	{
	}

	[NativeConditional("UNITY_EDITOR")]
	internal string GetCurrentStateName(int layerIndex)
	{
		return null;
	}

	[NativeConditional("UNITY_EDITOR")]
	internal string GetNextStateName(int layerIndex)
	{
		return null;
	}

	[NativeConditional("UNITY_EDITOR")]
	private string GetAnimatorStateName(int layerIndex, bool current)
	{
		return null;
	}

	internal string ResolveHash(int hash)
	{
		return null;
	}

	[Obsolete("GetVector is deprecated.")]
	public Vector3 GetVector(string name)
	{
		return default;
	}

	[Obsolete("GetVector is deprecated.")]
	public Vector3 GetVector(int id)
	{
		return default;
	}

	[Obsolete("SetVector is deprecated.")]
	public void SetVector(string name, Vector3 value)
	{
	}

	[Obsolete("SetVector is deprecated.")]
	public void SetVector(int id, Vector3 value)
	{
	}

	[Obsolete("GetQuaternion is deprecated.")]
	public Quaternion GetQuaternion(string name)
	{
		return default;
	}

	[Obsolete("GetQuaternion is deprecated.")]
	public Quaternion GetQuaternion(int id)
	{
		return default;
	}

	[Obsolete("SetQuaternion is deprecated.")]
	public void SetQuaternion(string name, Quaternion value)
	{
	}

	[Obsolete("SetQuaternion is deprecated.")]
	public void SetQuaternion(int id, Quaternion value)
	{
	}

	[SpecialName]
	private void get_deltaPosition_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_deltaRotation_Injected(out Quaternion ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_velocity_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_angularVelocity_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_rootPosition_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_rootPosition_Injected(ref Vector3 value)
	{
	}

	[SpecialName]
	private void get_rootRotation_Injected(out Quaternion ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_rootRotation_Injected(ref Quaternion value)
	{
	}

	[SpecialName]
	private void get_bodyPositionInternal_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_bodyPositionInternal_Injected(ref Vector3 value)
	{
	}

	[SpecialName]
	private void get_bodyRotationInternal_Injected(out Quaternion ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_bodyRotationInternal_Injected(ref Quaternion value)
	{
	}

	private void GetGoalPosition_Injected(AvatarIKGoal goal, out Vector3 ret)
	{
		ret = default;
	}

	private void SetGoalPosition_Injected(AvatarIKGoal goal, ref Vector3 goalPosition)
	{
	}

	private void GetGoalRotation_Injected(AvatarIKGoal goal, out Quaternion ret)
	{
		ret = default;
	}

	private void SetGoalRotation_Injected(AvatarIKGoal goal, ref Quaternion goalRotation)
	{
	}

	private void GetHintPosition_Injected(AvatarIKHint hint, out Vector3 ret)
	{
		ret = default;
	}

	private void SetHintPosition_Injected(AvatarIKHint hint, ref Vector3 hintPosition)
	{
	}

	private void SetLookAtPositionInternal_Injected(ref Vector3 lookAtPosition)
	{
	}

	private void SetBoneLocalRotationInternal_Injected(int humanBoneId, ref Quaternion rotation)
	{
	}

	[SpecialName]
	private void get_pivotPosition_Injected(out Vector3 ret)
	{
		ret = default;
	}

	private void MatchTarget_Injected(ref Vector3 matchPosition, ref Quaternion matchRotation, int targetBodyPart, ref MatchTargetWeightMask weightMask, float startNormalizedTime, float targetNormalizedTime, bool completeMatch)
	{
	}

	[SpecialName]
	private void get_targetPosition_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_targetRotation_Injected(out Quaternion ret)
	{
		ret = default;
	}
}

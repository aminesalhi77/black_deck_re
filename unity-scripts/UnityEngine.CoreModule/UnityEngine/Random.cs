using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine;

[NativeHeader("Runtime/Export/Random/Random.bindings.h")]
public static class Random
{
	[Serializable]
	public struct State
	{
		[SerializeField]
		private int s0;

		[SerializeField]
		private int s1;

		[SerializeField]
		private int s2;

		[SerializeField]
		private int s3;
	}

	[StaticAccessor("GetScriptingRand()", StaticAccessorType.Dot)]
	public static State state
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public static float value
	{
		[FreeFunction]
		get
		{
			return 0f;
		}
	}

	public static Quaternion rotation
	{
		[FreeFunction]
		get
		{
			return default;
		}
	}

	[NativeMethod("SetSeed")]
	[StaticAccessor("GetScriptingRand()", StaticAccessorType.Dot)]
	public static void InitState(int seed)
	{
	}

	[FreeFunction]
	public static float Range(float minInclusive, float maxInclusive)
	{
		return 0f;
	}

	public static int Range(int minInclusive, int maxExclusive)
	{
		return 0;
	}

	[FreeFunction]
	private static int RandomRangeInt(int minInclusive, int maxExclusive)
	{
		return 0;
	}

	public static Color ColorHSV(float hueMin, float hueMax, float saturationMin, float saturationMax, float valueMin, float valueMax, float alphaMin, float alphaMax)
	{
		return default;
	}

	[SpecialName]
	private static void get_state_Injected(out State ret)
	{
		ret = default;
	}

	[SpecialName]
	private static void set_state_Injected(ref State value)
	{
	}

	[SpecialName]
	private static void get_rotation_Injected(out Quaternion ret)
	{
		ret = default;
	}
}

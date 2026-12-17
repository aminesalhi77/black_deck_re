using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.ParticleSystemJobs;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine;

[NativeHeader("Modules/ParticleSystem/ParticleSystem.h")]
[UsedByNativeCode]
[RequireComponent(typeof(Transform))]
[NativeHeader("ParticleSystemScriptingClasses.h")]
[NativeHeader("Modules/ParticleSystem/ParticleSystem.h")]
[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemScriptBindings.h")]
[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemModulesScriptBindings.h")]
[NativeHeader("ParticleSystemScriptingClasses.h")]
[NativeHeader("Modules/ParticleSystem/ParticleSystemGeometryJob.h")]
[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemScriptBindings.h")]
public sealed class ParticleSystem : Component
{
	public struct MainModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		public float duration => 0f;

		public bool loop
		{
			get
			{
				return false;
			}
			[NativeThrows]
			set
			{
			}
		}

		public bool prewarm => false;

		public float startDelayMultiplier
		{
			get
			{
				return 0f;
			}
			[NativeThrows]
			set
			{
			}
		}

		public float startLifetimeMultiplier
		{
			get
			{
				return 0f;
			}
			[NativeThrows]
			set
			{
			}
		}

		public float startSpeedMultiplier
		{
			get
			{
				return 0f;
			}
			[NativeThrows]
			set
			{
			}
		}

		[NativeName("StartSizeXMultiplier")]
		public float startSizeMultiplier
		{
			get
			{
				return 0f;
			}
			[NativeThrows]
			set
			{
			}
		}

		[NativeName("StartRotationZMultiplier")]
		public float startRotationMultiplier
		{
			get
			{
				return 0f;
			}
			[NativeThrows]
			set
			{
			}
		}

		public float startRotationXMultiplier
		{
			get
			{
				return 0f;
			}
			[NativeThrows]
			set
			{
			}
		}

		public float startRotationYMultiplier
		{
			get
			{
				return 0f;
			}
			[NativeThrows]
			set
			{
			}
		}

		public float startRotationZMultiplier
		{
			get
			{
				return 0f;
			}
			[NativeThrows]
			set
			{
			}
		}

		public MinMaxGradient startColor
		{
			get
			{
				return default;
			}
			[NativeThrows]
			set
			{
			}
		}

		public float gravityModifierMultiplier
		{
			get
			{
				return 0f;
			}
			[NativeThrows]
			set
			{
			}
		}

		public ParticleSystemSimulationSpace simulationSpace
		{
			get
			{
				return ParticleSystemSimulationSpace.Local;
			}
			[NativeThrows]
			set
			{
			}
		}

		public Transform customSimulationSpace => null;

		public float simulationSpeed
		{
			get
			{
				return 0f;
			}
			[NativeThrows]
			set
			{
			}
		}

		public ParticleSystemScalingMode scalingMode
		{
			get
			{
				return ParticleSystemScalingMode.Hierarchy;
			}
			[NativeThrows]
			set
			{
			}
		}

		public bool playOnAwake
		{
			get
			{
				return false;
			}
			[NativeThrows]
			set
			{
			}
		}

		public int maxParticles
		{
			get
			{
				return 0;
			}
			[NativeThrows]
			set
			{
			}
		}

		internal MainModule(ParticleSystem particleSystem)
		{
		}

		[SpecialName]
		private static float get_duration_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static bool get_loop_Injected(ref MainModule _unity_self)
		{
			return false;
		}

		[SpecialName]
		private static void set_loop_Injected(ref MainModule _unity_self, bool value)
		{
		}

		[SpecialName]
		private static bool get_prewarm_Injected(ref MainModule _unity_self)
		{
			return false;
		}

		[SpecialName]
		private static float get_startDelayMultiplier_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static void set_startDelayMultiplier_Injected(ref MainModule _unity_self, float value)
		{
		}

		[SpecialName]
		private static float get_startLifetimeMultiplier_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static void set_startLifetimeMultiplier_Injected(ref MainModule _unity_self, float value)
		{
		}

		[SpecialName]
		private static float get_startSpeedMultiplier_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static void set_startSpeedMultiplier_Injected(ref MainModule _unity_self, float value)
		{
		}

		[SpecialName]
		private static float get_startSizeMultiplier_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static void set_startSizeMultiplier_Injected(ref MainModule _unity_self, float value)
		{
		}

		[SpecialName]
		private static float get_startRotationMultiplier_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static void set_startRotationMultiplier_Injected(ref MainModule _unity_self, float value)
		{
		}

		[SpecialName]
		private static float get_startRotationXMultiplier_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static void set_startRotationXMultiplier_Injected(ref MainModule _unity_self, float value)
		{
		}

		[SpecialName]
		private static float get_startRotationYMultiplier_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static void set_startRotationYMultiplier_Injected(ref MainModule _unity_self, float value)
		{
		}

		[SpecialName]
		private static float get_startRotationZMultiplier_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static void set_startRotationZMultiplier_Injected(ref MainModule _unity_self, float value)
		{
		}

		[SpecialName]
		private static void get_startColor_Injected(ref MainModule _unity_self, out MinMaxGradient ret)
		{
			ret = default;
		}

		[SpecialName]
		private static void set_startColor_Injected(ref MainModule _unity_self, ref MinMaxGradient value)
		{
		}

		[SpecialName]
		private static float get_gravityModifierMultiplier_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static void set_gravityModifierMultiplier_Injected(ref MainModule _unity_self, float value)
		{
		}

		[SpecialName]
		private static ParticleSystemSimulationSpace get_simulationSpace_Injected(ref MainModule _unity_self)
		{
			return ParticleSystemSimulationSpace.Local;
		}

		[SpecialName]
		private static void set_simulationSpace_Injected(ref MainModule _unity_self, ParticleSystemSimulationSpace value)
		{
		}

		[SpecialName]
		private static Transform get_customSimulationSpace_Injected(ref MainModule _unity_self)
		{
			return null;
		}

		[SpecialName]
		private static float get_simulationSpeed_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static void set_simulationSpeed_Injected(ref MainModule _unity_self, float value)
		{
		}

		[SpecialName]
		private static ParticleSystemScalingMode get_scalingMode_Injected(ref MainModule _unity_self)
		{
			return ParticleSystemScalingMode.Hierarchy;
		}

		[SpecialName]
		private static void set_scalingMode_Injected(ref MainModule _unity_self, ParticleSystemScalingMode value)
		{
		}

		[SpecialName]
		private static bool get_playOnAwake_Injected(ref MainModule _unity_self)
		{
			return false;
		}

		[SpecialName]
		private static void set_playOnAwake_Injected(ref MainModule _unity_self, bool value)
		{
		}

		[SpecialName]
		private static int get_maxParticles_Injected(ref MainModule _unity_self)
		{
			return 0;
		}

		[SpecialName]
		private static void set_maxParticles_Injected(ref MainModule _unity_self, int value)
		{
		}
	}

	public struct EmissionModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		public bool enabled
		{
			get
			{
				return false;
			}
			[NativeThrows]
			set
			{
			}
		}

		public MinMaxCurve rateOverTime
		{
			[NativeThrows]
			set
			{
			}
		}

		public float rateOverTimeMultiplier => 0f;

		internal EmissionModule(ParticleSystem particleSystem)
		{
		}

		[SpecialName]
		private static bool get_enabled_Injected(ref EmissionModule _unity_self)
		{
			return false;
		}

		[SpecialName]
		private static void set_enabled_Injected(ref EmissionModule _unity_self, bool value)
		{
		}

		[SpecialName]
		private static void set_rateOverTime_Injected(ref EmissionModule _unity_self, ref MinMaxCurve value)
		{
		}

		[SpecialName]
		private static float get_rateOverTimeMultiplier_Injected(ref EmissionModule _unity_self)
		{
			return 0f;
		}
	}

	public struct ShapeModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal ShapeModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct CollisionModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal CollisionModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct TriggerModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal TriggerModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct SubEmittersModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		public bool enabled => false;

		internal SubEmittersModule(ParticleSystem particleSystem)
		{
		}

		[SpecialName]
		private static bool get_enabled_Injected(ref SubEmittersModule _unity_self)
		{
			return false;
		}
	}

	public struct TextureSheetAnimationModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		[Obsolete("useRandomRow property is deprecated. Use rowMode instead.", false)]
		public bool useRandomRow => false;

		public bool enabled => false;

		public ParticleSystemAnimationMode mode => ParticleSystemAnimationMode.Grid;

		public int numTilesX => 0;

		public int numTilesY => 0;

		public ParticleSystemAnimationType animation => ParticleSystemAnimationType.WholeSheet;

		public ParticleSystemAnimationRowMode rowMode => ParticleSystemAnimationRowMode.Custom;

		public MinMaxCurve frameOverTime => default;

		public int cycleCount => 0;

		public int rowIndex => 0;

		public UVChannelFlags uvChannelMask
		{
			get
			{
				return (UVChannelFlags)0;
			}
			[NativeThrows]
			set
			{
			}
		}

		public int spriteCount => 0;

		internal TextureSheetAnimationModule(ParticleSystem particleSystem)
		{
		}

		[NativeThrows]
		public Sprite GetSprite(int index)
		{
			return null;
		}

		[SpecialName]
		private static bool get_enabled_Injected(ref TextureSheetAnimationModule _unity_self)
		{
			return false;
		}

		[SpecialName]
		private static ParticleSystemAnimationMode get_mode_Injected(ref TextureSheetAnimationModule _unity_self)
		{
			return ParticleSystemAnimationMode.Grid;
		}

		[SpecialName]
		private static int get_numTilesX_Injected(ref TextureSheetAnimationModule _unity_self)
		{
			return 0;
		}

		[SpecialName]
		private static int get_numTilesY_Injected(ref TextureSheetAnimationModule _unity_self)
		{
			return 0;
		}

		[SpecialName]
		private static ParticleSystemAnimationType get_animation_Injected(ref TextureSheetAnimationModule _unity_self)
		{
			return ParticleSystemAnimationType.WholeSheet;
		}

		[SpecialName]
		private static ParticleSystemAnimationRowMode get_rowMode_Injected(ref TextureSheetAnimationModule _unity_self)
		{
			return ParticleSystemAnimationRowMode.Custom;
		}

		[SpecialName]
		private static void get_frameOverTime_Injected(ref TextureSheetAnimationModule _unity_self, out MinMaxCurve ret)
		{
			ret = default;
		}

		[SpecialName]
		private static int get_cycleCount_Injected(ref TextureSheetAnimationModule _unity_self)
		{
			return 0;
		}

		[SpecialName]
		private static int get_rowIndex_Injected(ref TextureSheetAnimationModule _unity_self)
		{
			return 0;
		}

		[SpecialName]
		private static UVChannelFlags get_uvChannelMask_Injected(ref TextureSheetAnimationModule _unity_self)
		{
			return (UVChannelFlags)0;
		}

		[SpecialName]
		private static void set_uvChannelMask_Injected(ref TextureSheetAnimationModule _unity_self, UVChannelFlags value)
		{
		}

		[SpecialName]
		private static int get_spriteCount_Injected(ref TextureSheetAnimationModule _unity_self)
		{
			return 0;
		}

		private static Sprite GetSprite_Injected(ref TextureSheetAnimationModule _unity_self, int index)
		{
			return null;
		}
	}

	[RequiredByNativeCode("particleSystemParticle", Optional = true)]
	public struct Particle
	{
		private Vector3 m_Position;

		private Vector3 m_Velocity;

		private Vector3 m_AnimatedVelocity;

		private Vector3 m_InitialVelocity;

		private Vector3 m_AxisOfRotation;

		private Vector3 m_Rotation;

		private Vector3 m_AngularVelocity;

		private Vector3 m_StartSize;

		private Color32 m_StartColor;

		private uint m_RandomSeed;

		private uint m_ParentRandomSeed;

		private float m_Lifetime;

		private float m_StartLifetime;

		private int m_MeshIndex;

		private float m_EmitAccumulator0;

		private float m_EmitAccumulator1;

		private uint m_Flags;

		[Obsolete("Please use Particle.remainingLifetime instead. (UnityUpgradable) -> UnityEngine.ParticleSystem/Particle.remainingLifetime", false)]
		public float lifetime
		{
			set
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

		public Vector3 velocity
		{
			set
			{
			}
		}

		public float remainingLifetime
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float startLifetime
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Color32 startColor
		{
			set
			{
			}
		}

		public uint randomSeed
		{
			get
			{
				return 0u;
			}
			set
			{
			}
		}

		public float startSize
		{
			set
			{
			}
		}

		public float rotation => 0f;

		public Vector3 rotation3D
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public Vector3 angularVelocity3D
		{
			set
			{
			}
		}

		public float GetCurrentSize(ParticleSystem system)
		{
			return 0f;
		}

		public Color32 GetCurrentColor(ParticleSystem system)
		{
			return default;
		}
	}

	[Serializable]
	[NativeType(CodegenOptions.Custom, "MonoMinMaxCurve", Header = "Runtime/Scripting/ScriptingCommonStructDefinitions.h")]
	public struct MinMaxCurve(float constant)
	{
		[SerializeField]
		private ParticleSystemCurveMode m_Mode = ParticleSystemCurveMode.Constant;

		[SerializeField]
		private float m_CurveMultiplier = 0f;

		[SerializeField]
		private AnimationCurve m_CurveMin = null;

		[SerializeField]
		private AnimationCurve m_CurveMax = null;

		[SerializeField]
		private float m_ConstantMin = 0f;

		[SerializeField]
		private float m_ConstantMax = 0f;

		public AnimationCurve curveMin => null;

		public float constant => 0f;

		public AnimationCurve curve => null;

		public static implicit operator MinMaxCurve(float constant)
		{
			return default;
		}
	}

	[Serializable]
	[NativeType(CodegenOptions.Custom, "MonoMinMaxGradient", Header = "Runtime/Scripting/ScriptingCommonStructDefinitions.h")]
	public struct MinMaxGradient
	{
		[SerializeField]
		private ParticleSystemGradientMode m_Mode = ParticleSystemGradientMode.Color;

		[SerializeField]
		private Gradient m_GradientMin = null;

		[SerializeField]
		private Gradient m_GradientMax = null;

		[SerializeField]
		private Color m_ColorMin = default;

		[SerializeField]
		private Color m_ColorMax = default;

		public Color color => default;

		public Gradient gradient => null;

		public MinMaxGradient(Color color)
		{
		}

		public MinMaxGradient(Gradient gradient)
		{
		}

		public MinMaxGradient(Color min, Color max)
		{
		}

		public static implicit operator MinMaxGradient(Color color)
		{
			return default;
		}
	}

	public struct EmitParams
	{
		[NativeName("particle")]
		private Particle m_Particle;

		[NativeName("positionSet")]
		private bool m_PositionSet;

		[NativeName("velocitySet")]
		private bool m_VelocitySet;

		[NativeName("axisOfRotationSet")]
		private bool m_AxisOfRotationSet;

		[NativeName("rotationSet")]
		private bool m_RotationSet;

		[NativeName("rotationalSpeedSet")]
		private bool m_AngularVelocitySet;

		[NativeName("startSizeSet")]
		private bool m_StartSizeSet;

		[NativeName("startColorSet")]
		private bool m_StartColorSet;

		[NativeName("randomSeedSet")]
		private bool m_RandomSeedSet;

		[NativeName("startLifetimeSet")]
		private bool m_StartLifetimeSet;

		[NativeName("meshIndexSet")]
		private bool m_MeshIndexSet;

		[NativeName("applyShapeToPosition")]
		private bool m_ApplyShapeToPosition;
	}

	public struct PlaybackState
	{
		internal struct Seed
		{
			public uint x;

			public uint y;

			public uint z;

			public uint w;
		}

		internal struct Seed4
		{
			public Seed x;

			public Seed y;

			public Seed z;

			public Seed w;
		}

		internal struct Emission
		{
			public float m_ParticleSpacing;

			public float m_ToEmitAccumulator;

			public Seed m_Random;
		}

		internal struct Initial
		{
			public Seed4 m_Random;
		}

		internal struct Shape
		{
			public Seed4 m_Random;

			public float m_RadiusTimer;

			public float m_RadiusTimerPrev;

			public float m_ArcTimer;

			public float m_ArcTimerPrev;

			public float m_MeshSpawnTimer;

			public float m_MeshSpawnTimerPrev;

			public int m_OrderedMeshVertexIndex;
		}

		internal struct Force
		{
			public Seed4 m_Random;
		}

		internal struct Collision
		{
			public Seed4 m_Random;
		}

		internal struct Noise
		{
			public float m_ScrollOffset;
		}

		internal struct Lights
		{
			public Seed m_Random;

			public float m_ParticleEmissionCounter;
		}

		internal struct Trail
		{
			public float m_Timer;
		}

		internal float m_AccumulatedDt;

		internal float m_StartDelay;

		internal float m_PlaybackTime;

		internal int m_RingBufferIndex;

		internal Emission m_Emission;

		internal Initial m_Initial;

		internal Shape m_Shape;

		internal Force m_Force;

		internal Collision m_Collision;

		internal Noise m_Noise;

		internal Lights m_Lights;

		internal Trail m_Trail;
	}

	[NativeType(CodegenOptions.Custom, "MonoParticleTrails")]
	public struct Trails
	{
		internal List<Vector4> positions;

		internal List<int> frontPositions;

		internal List<int> backPositions;

		internal List<int> positionCounts;

		internal List<float> textureOffsets;

		internal int maxTrailCount;

		internal int maxPositionsPerTrailCount;

		internal void Allocate()
		{
		}
	}

	public struct VelocityOverLifetimeModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal VelocityOverLifetimeModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct LimitVelocityOverLifetimeModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal LimitVelocityOverLifetimeModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct InheritVelocityModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal InheritVelocityModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct LifetimeByEmitterSpeedModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal LifetimeByEmitterSpeedModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct ForceOverLifetimeModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal ForceOverLifetimeModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct ColorOverLifetimeModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal ColorOverLifetimeModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct ColorBySpeedModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal ColorBySpeedModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct SizeOverLifetimeModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal SizeOverLifetimeModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct SizeBySpeedModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal SizeBySpeedModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct RotationOverLifetimeModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal RotationOverLifetimeModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct RotationBySpeedModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal RotationBySpeedModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct ExternalForcesModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal ExternalForcesModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct NoiseModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal NoiseModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct LightsModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal LightsModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct TrailModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		public bool enabled => false;

		public bool worldSpace => false;

		internal TrailModule(ParticleSystem particleSystem)
		{
		}

		[SpecialName]
		private static bool get_enabled_Injected(ref TrailModule _unity_self)
		{
			return false;
		}

		[SpecialName]
		private static bool get_worldSpace_Injected(ref TrailModule _unity_self)
		{
			return false;
		}
	}

	public struct CustomDataModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal CustomDataModule(ParticleSystem particleSystem)
		{
		}
	}

	[Obsolete("startDelay property is deprecated. Use main.startDelay or main.startDelayMultiplier instead.", false)]
	public float startDelay
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete("loop property is deprecated. Use main.loop instead.", false)]
	public bool loop
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Obsolete("playOnAwake property is deprecated. Use main.playOnAwake instead.", false)]
	public bool playOnAwake
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Obsolete("duration property is deprecated. Use main.duration instead.", false)]
	public float duration => 0f;

	[Obsolete("playbackSpeed property is deprecated. Use main.simulationSpeed instead.", false)]
	public float playbackSpeed
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete("enableEmission property is deprecated. Use emission.enabled instead.", false)]
	public bool enableEmission
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Obsolete("emissionRate property is deprecated. Use emission.rateOverTime, emission.rateOverDistance, emission.rateOverTimeMultiplier or emission.rateOverDistanceMultiplier instead.", false)]
	public float emissionRate
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete("startSpeed property is deprecated. Use main.startSpeed or main.startSpeedMultiplier instead.", false)]
	public float startSpeed
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete("startSize property is deprecated. Use main.startSize or main.startSizeMultiplier instead.", false)]
	public float startSize
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete("startColor property is deprecated. Use main.startColor instead.", false)]
	public Color startColor
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	[Obsolete("startRotation property is deprecated. Use main.startRotation or main.startRotationMultiplier instead.", false)]
	public float startRotation
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete("startRotation3D property is deprecated. Use main.startRotationX, main.startRotationY and main.startRotationZ instead. (Or main.startRotationXMultiplier, main.startRotationYMultiplier and main.startRotationZMultiplier).", false)]
	public Vector3 startRotation3D
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	[Obsolete("startLifetime property is deprecated. Use main.startLifetime or main.startLifetimeMultiplier instead.", false)]
	public float startLifetime
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete("gravityModifier property is deprecated. Use main.gravityModifier or main.gravityModifierMultiplier instead.", false)]
	public float gravityModifier
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete("maxParticles property is deprecated. Use main.maxParticles instead.", false)]
	public int maxParticles
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[Obsolete("simulationSpace property is deprecated. Use main.simulationSpace instead.", false)]
	public ParticleSystemSimulationSpace simulationSpace
	{
		get
		{
			return ParticleSystemSimulationSpace.Local;
		}
		set
		{
		}
	}

	[Obsolete("scalingMode property is deprecated. Use main.scalingMode instead.", false)]
	public ParticleSystemScalingMode scalingMode
	{
		get
		{
			return ParticleSystemScalingMode.Hierarchy;
		}
		set
		{
		}
	}

	[Obsolete("automaticCullingEnabled property is deprecated. Use proceduralSimulationSupported instead (UnityUpgradable) -> proceduralSimulationSupported", true)]
	public bool automaticCullingEnabled => false;

	public bool isPlaying
	{
		[NativeName("SyncJobs(false)->IsPlaying")]
		get
		{
			return false;
		}
	}

	public bool isEmitting
	{
		[NativeName("SyncJobs(false)->IsEmitting")]
		get
		{
			return false;
		}
	}

	public bool isStopped
	{
		[NativeName("SyncJobs(false)->IsStopped")]
		get
		{
			return false;
		}
	}

	public bool isPaused
	{
		[NativeName("SyncJobs(false)->IsPaused")]
		get
		{
			return false;
		}
	}

	public int particleCount
	{
		[NativeName("SyncJobs(false)->GetParticleCount")]
		get
		{
			return 0;
		}
	}

	public float time
	{
		[NativeName("SyncJobs(false)->GetSecPosition")]
		get
		{
			return 0f;
		}
		[NativeName("SyncJobs(false)->SetSecPosition")]
		set
		{
		}
	}

	public float totalTime
	{
		[NativeName("SyncJobs(false)->GetTotalSecPosition")]
		get
		{
			return 0f;
		}
	}

	public uint randomSeed
	{
		[NativeName("GetRandomSeed")]
		get
		{
			return 0u;
		}
		[NativeName("SyncJobs(false)->SetRandomSeed")]
		set
		{
		}
	}

	public bool useAutoRandomSeed
	{
		[NativeName("GetAutoRandomSeed")]
		get
		{
			return false;
		}
		[NativeName("SyncJobs(false)->SetAutoRandomSeed")]
		set
		{
		}
	}

	public bool proceduralSimulationSupported => false;

	public bool has3DParticleRotations
	{
		[NativeName("Has3DParticleRotations")]
		get
		{
			return false;
		}
	}

	public bool hasNonUniformParticleSizes
	{
		[NativeName("HasNonUniformParticleSizes")]
		get
		{
			return false;
		}
	}

	public MainModule main => default;

	public EmissionModule emission => default;

	public ShapeModule shape => default;

	public VelocityOverLifetimeModule velocityOverLifetime => default;

	public LimitVelocityOverLifetimeModule limitVelocityOverLifetime => default;

	public InheritVelocityModule inheritVelocity => default;

	public LifetimeByEmitterSpeedModule lifetimeByEmitterSpeed => default;

	public ForceOverLifetimeModule forceOverLifetime => default;

	public ColorOverLifetimeModule colorOverLifetime => default;

	public ColorBySpeedModule colorBySpeed => default;

	public SizeOverLifetimeModule sizeOverLifetime => default;

	public SizeBySpeedModule sizeBySpeed => default;

	public RotationOverLifetimeModule rotationOverLifetime => default;

	public RotationBySpeedModule rotationBySpeed => default;

	public ExternalForcesModule externalForces => default;

	public NoiseModule noise => default;

	public CollisionModule collision => default;

	public TriggerModule trigger => default;

	public SubEmittersModule subEmitters => default;

	public TextureSheetAnimationModule textureSheetAnimation => default;

	public LightsModule lights => default;

	public TrailModule trails => default;

	public CustomDataModule customData => default;

	[Obsolete("Emit with specific parameters is deprecated. Pass a ParticleSystem.EmitParams parameter instead, which allows you to override some/all of the emission properties", false)]
	public void Emit(Vector3 position, Vector3 velocity, float size, float lifetime, Color32 color)
	{
	}

	[Obsolete("Emit with a single particle structure is deprecated. Pass a ParticleSystem.EmitParams parameter instead, which allows you to override some/all of the emission properties", false)]
	public void Emit(Particle particle)
	{
	}

	[FreeFunction(Name = "ParticleSystemScriptBindings::GetParticleCurrentSize", HasExplicitThis = true)]
	internal float GetParticleCurrentSize(ref Particle particle)
	{
		return 0f;
	}

	[FreeFunction(Name = "ParticleSystemScriptBindings::GetParticleCurrentSize3D", HasExplicitThis = true)]
	internal Vector3 GetParticleCurrentSize3D(ref Particle particle)
	{
		return default;
	}

	[FreeFunction(Name = "ParticleSystemScriptBindings::GetParticleCurrentColor", HasExplicitThis = true)]
	internal Color32 GetParticleCurrentColor(ref Particle particle)
	{
		return default;
	}

	[FreeFunction(Name = "ParticleSystemScriptBindings::GetParticleMeshIndex", HasExplicitThis = true)]
	internal int GetParticleMeshIndex(ref Particle particle)
	{
		return 0;
	}

	[FreeFunction(Name = "ParticleSystemScriptBindings::SetParticles", HasExplicitThis = true, ThrowsException = true)]
	public void SetParticles([Out] Particle[] particles, int size, int offset)
	{
	}

	public void SetParticles([Out] Particle[] particles, int size)
	{
	}

	public void SetParticles([Out] Particle[] particles)
	{
	}

	[FreeFunction(Name = "ParticleSystemScriptBindings::SetParticlesWithNativeArray", HasExplicitThis = true, ThrowsException = true)]
	private void SetParticlesWithNativeArray(IntPtr particles, int particlesLength, int size, int offset)
	{
	}

	public void SetParticles([Out] NativeArray<Particle> particles, int size, int offset)
	{
	}

	public void SetParticles([Out] NativeArray<Particle> particles, int size)
	{
	}

	public void SetParticles([Out] NativeArray<Particle> particles)
	{
	}

	[FreeFunction(Name = "ParticleSystemScriptBindings::GetParticles", HasExplicitThis = true, ThrowsException = true)]
	public int GetParticles([Out][NotNull("ArgumentNullException")] Particle[] particles, int size, int offset)
	{
		return 0;
	}

	public int GetParticles([Out] Particle[] particles, int size)
	{
		return 0;
	}

	public int GetParticles([Out] Particle[] particles)
	{
		return 0;
	}

	[FreeFunction(Name = "ParticleSystemScriptBindings::GetParticlesWithNativeArray", HasExplicitThis = true, ThrowsException = true)]
	private int GetParticlesWithNativeArray(IntPtr particles, int particlesLength, int size, int offset)
	{
		return 0;
	}

	public int GetParticles([Out] NativeArray<Particle> particles, int size, int offset)
	{
		return 0;
	}

	public int GetParticles([Out] NativeArray<Particle> particles, int size)
	{
		return 0;
	}

	public int GetParticles([Out] NativeArray<Particle> particles)
	{
		return 0;
	}

	[FreeFunction(Name = "ParticleSystemScriptBindings::SetCustomParticleData", HasExplicitThis = true, ThrowsException = true)]
	public void SetCustomParticleData([NotNull("ArgumentNullException")] List<Vector4> customData, ParticleSystemCustomData streamIndex)
	{
	}

	[FreeFunction(Name = "ParticleSystemScriptBindings::GetCustomParticleData", HasExplicitThis = true, ThrowsException = true)]
	public int GetCustomParticleData([NotNull("ArgumentNullException")] List<Vector4> customData, ParticleSystemCustomData streamIndex)
	{
		return 0;
	}

	public PlaybackState GetPlaybackState()
	{
		return default;
	}

	public void SetPlaybackState(PlaybackState playbackState)
	{
	}

	[FreeFunction(Name = "ParticleSystemScriptBindings::GetTrailData", HasExplicitThis = true)]
	private void GetTrailDataInternal(ref Trails trailData)
	{
	}

	public Trails GetTrails()
	{
		return default;
	}

	public int GetTrails(ref Trails trailData)
	{
		return 0;
	}

	[FreeFunction(Name = "ParticleSystemScriptBindings::SetTrailData", HasExplicitThis = true)]
	public void SetTrails(Trails trailData)
	{
	}

	[FreeFunction(Name = "ParticleSystemScriptBindings::Simulate", HasExplicitThis = true)]
	public void Simulate(float t, [DefaultValue("true")] bool withChildren, [DefaultValue("true")] bool restart, [DefaultValue("true")] bool fixedTimeStep)
	{
	}

	public void Simulate(float t, [DefaultValue("true")] bool withChildren, [DefaultValue("true")] bool restart)
	{
	}

	public void Simulate(float t, [DefaultValue("true")] bool withChildren)
	{
	}

	public void Simulate(float t)
	{
	}

	[FreeFunction(Name = "ParticleSystemScriptBindings::Play", HasExplicitThis = true)]
	public void Play([DefaultValue("true")] bool withChildren)
	{
	}

	public void Play()
	{
	}

	[FreeFunction(Name = "ParticleSystemScriptBindings::Pause", HasExplicitThis = true)]
	public void Pause([DefaultValue("true")] bool withChildren)
	{
	}

	public void Pause()
	{
	}

	[FreeFunction(Name = "ParticleSystemScriptBindings::Stop", HasExplicitThis = true)]
	public void Stop([DefaultValue("true")] bool withChildren, [DefaultValue("ParticleSystemStopBehavior.StopEmitting")] ParticleSystemStopBehavior stopBehavior)
	{
	}

	public void Stop([DefaultValue("true")] bool withChildren)
	{
	}

	public void Stop()
	{
	}

	[FreeFunction(Name = "ParticleSystemScriptBindings::Clear", HasExplicitThis = true)]
	public void Clear([DefaultValue("true")] bool withChildren)
	{
	}

	public void Clear()
	{
	}

	[FreeFunction(Name = "ParticleSystemScriptBindings::IsAlive", HasExplicitThis = true)]
	public bool IsAlive([DefaultValue("true")] bool withChildren)
	{
		return false;
	}

	public bool IsAlive()
	{
		return false;
	}

	[RequiredByNativeCode]
	public void Emit(int count)
	{
	}

	[NativeName("SyncJobs()->Emit")]
	private void Emit_Internal(int count)
	{
	}

	[NativeName("SyncJobs()->EmitParticlesExternal")]
	public void Emit(EmitParams emitParams, int count)
	{
	}

	[NativeName("SyncJobs()->EmitParticleExternal")]
	private void EmitOld_Internal(ref Particle particle)
	{
	}

	public void TriggerSubEmitter(int subEmitterIndex)
	{
	}

	public void TriggerSubEmitter(int subEmitterIndex, ref Particle particle)
	{
	}

	[FreeFunction(Name = "ParticleSystemScriptBindings::TriggerSubEmitterForParticle", HasExplicitThis = true)]
	internal void TriggerSubEmitterForParticle(int subEmitterIndex, Particle particle)
	{
	}

	[FreeFunction(Name = "ParticleSystemScriptBindings::TriggerSubEmitter", HasExplicitThis = true)]
	public void TriggerSubEmitter(int subEmitterIndex, List<Particle> particles)
	{
	}

	[FreeFunction(Name = "ParticleSystemGeometryJob::ResetPreMappedBufferMemory")]
	public static void ResetPreMappedBufferMemory()
	{
	}

	[FreeFunction(Name = "ParticleSystemGeometryJob::SetMaximumPreMappedBufferCounts")]
	public static void SetMaximumPreMappedBufferCounts(int vertexBuffersCount, int indexBuffersCount)
	{
	}

	[NativeName("SetUsesAxisOfRotation")]
	public void AllocateAxisOfRotationAttribute()
	{
	}

	[NativeName("SetUsesMeshIndex")]
	public void AllocateMeshIndexAttribute()
	{
	}

	[NativeName("SetUsesCustomData")]
	public void AllocateCustomDataAttribute(ParticleSystemCustomData stream)
	{
	}

	internal unsafe void* GetManagedJobData()
	{
		return null;
	}

	internal JobHandle GetManagedJobHandle()
	{
		return default;
	}

	internal void SetManagedJobHandle(JobHandle handle)
	{
	}

	[FreeFunction("ScheduleManagedJob", ThrowsException = true)]
	internal unsafe static JobHandle ScheduleManagedJob(ref JobsUtility.JobScheduleParameters parameters, void* additionalData)
	{
		return default;
	}

	[ThreadSafe]
	internal unsafe static void CopyManagedJobData(void* systemPtr, out NativeParticleData particleData)
	{
		particleData = default;
	}

	internal static bool UserJobCanBeScheduled()
	{
		return false;
	}

	private void GetParticleCurrentSize3D_Injected(ref Particle particle, out Vector3 ret)
	{
		ret = default;
	}

	private void GetParticleCurrentColor_Injected(ref Particle particle, out Color32 ret)
	{
		ret = default;
	}

	private void GetPlaybackState_Injected(out PlaybackState ret)
	{
		ret = default;
	}

	private void SetPlaybackState_Injected(ref PlaybackState playbackState)
	{
	}

	private void SetTrails_Injected(ref Trails trailData)
	{
	}

	private void Emit_Injected(ref EmitParams emitParams, int count)
	{
	}

	private void TriggerSubEmitterForParticle_Injected(int subEmitterIndex, ref Particle particle)
	{
	}

	private void GetManagedJobHandle_Injected(out JobHandle ret)
	{
		ret = default;
	}

	private void SetManagedJobHandle_Injected(ref JobHandle handle)
	{
	}

	private unsafe static void ScheduleManagedJob_Injected(ref JobsUtility.JobScheduleParameters parameters, void* additionalData, out JobHandle ret)
	{
		ret = default;
	}
}

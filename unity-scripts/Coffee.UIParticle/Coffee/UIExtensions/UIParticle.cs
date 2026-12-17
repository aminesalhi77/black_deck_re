using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Coffee.UIExtensions;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasRenderer))]
public class UIParticle : MaskableGraphic
{
	[CompilerGenerated]
	private sealed class _003CStart_003Ed__64 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UIParticle _003C_003E4__this;

		object IEnumerator<object>.Current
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
		public _003CStart_003Ed__64(int _003C_003E1__state)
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
	}

	[SerializeField]
	[HideInInspector]
	internal bool m_IsTrail;

	[FormerlySerializedAs("m_IgnoreParent")]
	[Tooltip("Ignore canvas scaler")]
	[SerializeField]
	private bool m_IgnoreCanvasScaler;

	[Tooltip("Particle effect scale")]
	[SerializeField]
	private float m_Scale;

	[SerializeField]
	[Tooltip("Particle effect scale")]
	private Vector3 m_Scale3D;

	[SerializeField]
	[Tooltip("Animatable material properties. If you want to change the material properties of the ParticleSystem in Animation, enable it.")]
	internal AnimatableProperty[] m_AnimatableProperties;

	[SerializeField]
	[Tooltip("Particles")]
	private List<ParticleSystem> m_Particles;

	[Tooltip("Shrink rendering by material on refresh.\nNOTE: Performance will be improved, but in some cases the rendering is not correct.")]
	[SerializeField]
	private bool m_ShrinkByMaterial;

	private bool _shouldBeRemoved;

	private DrivenRectTransformTracker _tracker;

	private Mesh _bakedMesh;

	private readonly List<Material> _modifiedMaterials;

	private readonly List<Material> _maskMaterials;

	private readonly List<bool> _activeMeshIndices;

	private Vector3 _cachedPosition;

	private static readonly List<Material> s_TempMaterials;

	private static MaterialPropertyBlock s_Mpb;

	private static readonly List<Material> s_PrevMaskMaterials;

	private static readonly List<Material> s_PrevModifiedMaterials;

	private static readonly List<Component> s_Components;

	private static readonly List<ParticleSystem> s_ParticleSystems;

	public override bool raycastTarget
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool ignoreCanvasScaler
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool shrinkByMaterial
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public float scale
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Vector3 scale3D
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	internal Mesh bakedMesh => null;

	public List<ParticleSystem> particles => null;

	public IEnumerable<Material> materials => null;

	public override Material materialForRendering => null;

	public List<bool> activeMeshIndices
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal Vector3 cachedPosition
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public void Play()
	{
	}

	public void Pause()
	{
	}

	public void Stop()
	{
	}

	public void Clear()
	{
	}

	public void SetParticleSystemInstance(GameObject instance)
	{
	}

	public void SetParticleSystemInstance(GameObject instance, bool destroyOldParticles)
	{
	}

	public void SetParticleSystemPrefab(GameObject prefab)
	{
	}

	public void RefreshParticles()
	{
	}

	public void RefreshParticles(GameObject root)
	{
	}

	protected override void UpdateMaterial()
	{
	}

	private void ClearPreviousMaterials()
	{
	}

	private Material GetModifiedMaterial(Material baseMaterial, Texture2D texture)
	{
		return null;
	}

	internal void UpdateMaterialProperties()
	{
	}

	internal void UpdateMaterialProperties(Renderer r, int index)
	{
	}

	protected override void OnEnable()
	{
	}

	[IteratorStateMachine(typeof(_003CStart_003Ed__64))]
	private new IEnumerator Start()
	{
		return null;
	}

	protected override void OnDisable()
	{
	}

	protected override void UpdateGeometry()
	{
	}

	protected override void OnDidApplyAnimationProperties()
	{
	}

	private void InitializeIfNeeded()
	{
	}
}

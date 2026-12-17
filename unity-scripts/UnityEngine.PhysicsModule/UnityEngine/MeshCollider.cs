using System;
using System.ComponentModel;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[RequiredByNativeCode]
[NativeHeader("Modules/Physics/MeshCollider.h")]
[NativeHeader("Runtime/Graphics/Mesh/Mesh.h")]
public class MeshCollider : Collider
{
	public Mesh sharedMesh
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool convex
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public MeshColliderCookingOptions cookingOptions
	{
		get
		{
			return MeshColliderCookingOptions.None;
		}
		set
		{
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("Configuring smooth sphere collisions is no longer needed.", true)]
	public bool smoothSphereCollisions
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Obsolete("MeshCollider.skinWidth is no longer used.")]
	public float skinWidth
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete("MeshCollider.inflateMesh is no longer supported. The new cooking algorithm doesn't need inflation to be used.")]
	public bool inflateMesh
	{
		get
		{
			return false;
		}
		set
		{
		}
	}
}

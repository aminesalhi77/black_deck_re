using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

public abstract class AtlasAssetBase : ScriptableObject
{
	public enum LoadingMode
	{
		Normal = 0,
		OnDemand = 1
	}

	[SerializeField]
	protected LoadingMode textureLoadingMode;

	[SerializeField]
	protected OnDemandTextureLoader onDemandTextureLoader;

	public abstract Material PrimaryMaterial { get; }

	public abstract IEnumerable<Material> Materials { get; }

	public abstract int MaterialCount { get; }

	public abstract bool IsLoaded { get; }

	public virtual LoadingMode TextureLoadingMode
	{
		get
		{
			return LoadingMode.Normal;
		}
		set
		{
		}
	}

	public OnDemandTextureLoader OnDemandTextureLoader
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public abstract void Clear();

	public abstract Atlas GetAtlas(bool onlyMetaData = false);

	public virtual void BeginCustomTextureLoading()
	{
	}

	public virtual void EndCustomTextureLoading()
	{
	}

	public virtual void RequireTexturesLoaded(Material material, ref Material overrideMaterial)
	{
	}

	public virtual void RequireTextureLoaded(Texture placeholderTexture, ref Texture replacementTexture, Action<Texture> onTextureLoaded)
	{
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Spine.Unity;

public abstract class OnDemandTextureLoader : ScriptableObject
{
	public delegate void TextureLoadDelegate(OnDemandTextureLoader loader, Material material, int textureIndex);

	public AtlasAssetBase atlasAsset;

	[CompilerGenerated]
	private TextureLoadDelegate m_onTextureRequested;

	[CompilerGenerated]
	private TextureLoadDelegate m_onTextureLoaded;

	[CompilerGenerated]
	private TextureLoadDelegate m_onTextureUnloaded;

	protected event TextureLoadDelegate onTextureRequested
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	protected event TextureLoadDelegate onTextureLoaded
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	protected event TextureLoadDelegate onTextureUnloaded
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event TextureLoadDelegate TextureRequested
	{
		add
		{
		}
		remove
		{
		}
	}

	public event TextureLoadDelegate TextureLoaded
	{
		add
		{
		}
		remove
		{
		}
	}

	public event TextureLoadDelegate TextureUnloaded
	{
		add
		{
		}
		remove
		{
		}
	}

	public abstract string GetPlaceholderTextureName(string originalTextureName);

	public abstract bool AssignPlaceholderTextures(out IEnumerable<Material> modifiedMaterials);

	public abstract bool HasPlaceholderTexturesAssigned(out List<Material> placeholderMaterials);

	public virtual bool HasNullMainTexturesAssigned(out List<Material> nullTextureMaterials)
	{
		nullTextureMaterials = null;
		return false;
	}

	public abstract bool AssignTargetTextures(out IEnumerable<Material> modifiedMaterials);

	public abstract void BeginCustomTextureLoading();

	public abstract void EndCustomTextureLoading();

	public abstract bool HasPlaceholderAssigned(Material material);

	public abstract void RequestLoadMaterialTextures(Material material, ref Material overrideMaterial);

	public abstract void RequestLoadTexture(Texture placeholderTexture, ref Texture replacementTexture, Action<Texture> onTextureLoaded = null);

	public abstract void Clear(bool clearAtlasAsset = false);

	protected void OnTextureRequested(Material material, int textureIndex)
	{
	}

	protected void OnTextureLoaded(Material material, int textureIndex)
	{
	}

	protected void OnTextureUnloaded(Material material, int textureIndex)
	{
	}
}

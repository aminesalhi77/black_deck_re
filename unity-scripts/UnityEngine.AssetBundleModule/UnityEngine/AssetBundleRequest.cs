using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[RequiredByNativeCode]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleLoadAssetOperation.h")]
public class AssetBundleRequest : ResourceRequest
{
	public new Object asset => null;

	public Object[] allAssets
	{
		[NativeMethod("GetAllLoadedAssets")]
		get
		{
			return null;
		}
	}

	[NativeMethod("GetLoadedAsset")]
	protected override Object GetResult()
	{
		return null;
	}
}

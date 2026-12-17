using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.U2D;

namespace BlackDeck.Assets;

[Serializable]
public class ConfigDownloadGroup : IConfigDownloadGroup
{
	[SerializeField]
	private string tag;

	[SerializeField]
	private bool isNotDownload;

	[SerializeField]
	private int priority;

	[SerializeField]
	private int openRank;

	[SerializeField]
	private string? language;

	[SerializeField]
	private bool isDynamic;

	[SerializeField]
	private List<AssetReferenceT<SpriteAtlas>> atlases;

	[SerializeField]
	private AssetReferenceT<TMP_SpriteAsset> fontSprite;

	[SerializeField]
	private AssetReferenceT<TMP_FontAsset> font;

	public string Tag => null;

	public bool IsNotDownload => false;

	public int Priority => 0;

	public int OpenRank => 0;

	public string? Language => null;

	public bool IsDynamic => false;

	public IReadOnlyList<AssetReferenceT<SpriteAtlas>> Atlases => null;

	public AssetReferenceT<TMP_SpriteAsset> FontSprite => null;

	public AssetReferenceT<TMP_FontAsset> Font => null;

	public ConfigDownloadGroup(string tag, int priority, int openRank)
	{
	}
}

using System;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class DownloadImage : BaseElement
{
	[SerializeField]
	private Image image;

	[SerializeField]
	private GameObject loadingUniversalState;

	private IAssets _assets;

	private IFeatureDownloadManager _featureDownloadManager;

	private string _spriteName;

	private string _group;

	private bool _isSubscribe;

	private Action _onSetupCallback;

	public Image Image => null;

	public Material Material => null;

	public override void OnCreate()
	{
	}

	public void Setup(string spriteName, Action onSetupCallback = null)
	{
	}

	public void SetMaterial(Material material)
	{
	}

	public void SetColor(Color color)
	{
	}

	private void OnDownloadCompleteGroup(string group)
	{
	}

	private void OnDownloadComplete(string spriteName)
	{
	}

	public void SetSizeDelta(Vector2 vector2)
	{
	}

	public void UpdateSizeDelta()
	{
	}

	public void SetNativeSize()
	{
	}

	public override void ResetElement()
	{
	}
}

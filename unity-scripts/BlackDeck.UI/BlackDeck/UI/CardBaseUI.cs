using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

[ExecuteInEditMode]
public abstract class CardBaseUI : PoolElement
{
	[SerializeField]
	private RectTransform transformRect;

	[SerializeField]
	[Space]
	private RectTransform shadow;

	[SerializeField]
	private CanvasGroup shadowCanvas;

	[SerializeField]
	[Space]
	private Shadow shadowEffect;

	[Space]
	[SerializeField]
	protected DownloadImage image;

	[SerializeField]
	private float originWight;

	[SerializeField]
	private float originHeight;

	private bool _isInitShadowShow;

	private bool _isShadowShow;

	private Tween _shadowTween;

	public override void ResetElement()
	{
	}

	protected virtual void SetupImage(string cardID)
	{
	}

	protected void SetupImageMaterial(Material material)
	{
	}

	protected abstract bool RarityFrameVisible();

	protected void SetStateShadow(bool state, bool fast = true)
	{
	}

	protected void SetStateShadowEffect(bool state)
	{
	}

	public void UpdateUI()
	{
	}
}

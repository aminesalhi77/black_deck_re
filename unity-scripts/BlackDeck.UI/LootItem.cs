using System;
using System.Collections.Generic;
using BlackDeck;
using BlackDeck.UI;
using Coffee.UIExtensions;
using DG.Tweening;
using UnityEngine;

public class LootItem : GameItem
{
	[SerializeField]
	protected ParticlePlay appendFx;

	[SerializeField]
	protected UIParticle[] appendFxParticles;

	[SerializeField]
	protected ButtonController button;

	[SerializeField]
	protected GameObject checkState;

	[SerializeField]
	protected bool startWithZeroScale;

	private readonly DisabledState _disabledState;

	private Sequence _startAnimation;

	private int _order;

	private Action<int> _onStartAnimation;

	private bool _isAppendFxNotNull;

	private bool _isAppendParticlesFxNotNull;

	private readonly List<float> _appendFxParticlesScales;

	private bool _isCheckStateNotNull;

	private bool _isButtonNotNull;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureApplication _featureApplication;

	private IFeatureFragmentSummon _featureFragmentSummon;

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	public void SetCard(string cardId, int amount)
	{
	}

	public void SetItem(IDataModelItem inItem)
	{
	}

	public void ResetAnimation()
	{
	}

	public void StartAnimation(float delay, int order, Action<int> onStartAnimation = null)
	{
	}

	public void SetScaleFxParticles(float scale = 1f)
	{
	}

	public void ShowInstantly()
	{
	}

	private void EffectTask(float delay, int order)
	{
	}

	public void SetDisabledState(bool isDisabledState)
	{
	}

	public override void ShowInfo(ConfigEnums.CardInfoPage page = ConfigEnums.CardInfoPage.None)
	{
	}

	public new void ShowInfo()
	{
	}

	private void OnStartAnimation()
	{
	}

	private void OnCompleteAnimation()
	{
	}
}

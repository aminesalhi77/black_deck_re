using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public abstract class BaseBattleAutoCloseWindow<TData> : BaseWindowWithData<TData> where TData : notnull, WindowData
{
	[SerializeField]
	private CanvasGroup mainGroup;

	protected IFeatureBattle FeatureBattle;

	private bool _isClose;

	private Tween _autoClose;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override ConfigEnums.SoundName SoundClose => ConfigEnums.SoundName.MusicGame;

	public bool IsOpen { get; private set; }

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void Show(bool animated = true, bool noUseTimeScale = false)
	{
	}

	protected virtual void AfterShow()
	{
	}

	public override void Hide(bool animated = true)
	{
	}

	protected virtual void AfterHide()
	{
	}

	public void Close()
	{
	}
}

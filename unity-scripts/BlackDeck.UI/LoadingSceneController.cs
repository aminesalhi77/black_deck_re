using System.Collections.Generic;
using BlackDeck;
using BlackDeck.UI;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadingSceneController : BaseWindow
{
	[Space]
	[SerializeField]
	private TextMeshProUGUI downloadText;

	[SerializeField]
	private TextMeshProUGUI playerID;

	[Space]
	[SerializeField]
	private Slider loadBar;

	[SerializeField]
	private TextMeshProUGUI versionText;

	[SerializeField]
	private TMP_Text progressLabel;

	[SerializeField]
	private TMP_Text loadingLabel;

	private Tween? canvasTween;

	private Tween? loadBarTween;

	private string? _buildInfo;

	private string? _textDownload;

	private string? _playerId;

	private int _lastTasksExecute;

	private int _lastTasksComplete;

	private readonly List<ILoadingTask> _tasksExecuted;

	private readonly List<ILoadingTask> _tasksCompleted;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	public override void OnBack()
	{
	}

	public void CopyPlayerID()
	{
	}

	public void OnSupportTap()
	{
	}

	private void UpdateLoadBar(float pos)
	{
	}

	private static void GetCompleteTasks(IFeatureLoading loading, List<ILoadingTask> executed, List<ILoadingTask> completed)
	{
	}

	public void Update()
	{
	}
}

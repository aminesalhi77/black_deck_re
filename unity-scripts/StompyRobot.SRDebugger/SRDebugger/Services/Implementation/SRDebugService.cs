using System.Runtime.CompilerServices;
using SRF.Service;
using UnityEngine;

namespace SRDebugger.Services.Implementation;

[Service(typeof(IDebugService))]
public class SRDebugService : IDebugService
{
	[CompilerGenerated]
	private VisibilityChangedDelegate m_PanelVisibilityChanged;

	[CompilerGenerated]
	private PinnedUiCanvasCreated m_PinnedUiCanvasCreated;

	private readonly IDebugPanelService _debugPanelService;

	private readonly IDebugTriggerService _debugTrigger;

	private readonly ISystemInformationService _informationService;

	private readonly IOptionsService _optionsService;

	private readonly IPinnedUIService _pinnedUiService;

	private IConsoleFilterState _consoleFilterState;

	private EntryCode? _entryCode;

	private bool _hasAuthorised;

	private DefaultTabs? _queuedTab;

	private RectTransform _worldSpaceTransform;

	private DynamicOptionContainer _looseOptionContainer;

	public IDockConsoleService DockConsole => null;

	public IConsoleFilterState ConsoleFilter => null;

	public Settings Settings => null;

	public bool IsDebugPanelVisible => false;

	public bool IsTriggerEnabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsTriggerErrorNotificationEnabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsProfilerDocked
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public event VisibilityChangedDelegate PanelVisibilityChanged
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

	public event PinnedUiCanvasCreated PinnedUiCanvasCreated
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

	public void AddSystemInfo(InfoEntry entry, string category = "Default")
	{
	}

	public void ShowDebugPanel(bool requireEntryCode = true)
	{
	}

	public void ShowDebugPanel(DefaultTabs tab, bool requireEntryCode = true)
	{
	}

	public void HideDebugPanel()
	{
	}

	public void SetEntryCode(EntryCode newCode)
	{
	}

	public void DisableEntryCode()
	{
	}

	public void DestroyDebugPanel()
	{
	}

	public void AddOptionContainer(object container)
	{
	}

	public void RemoveOptionContainer(object container)
	{
	}

	public void AddOption(OptionDefinition option)
	{
	}

	public bool RemoveOption(OptionDefinition option)
	{
		return false;
	}

	public void PinAllOptions(string category)
	{
	}

	public void UnpinAllOptions(string category)
	{
	}

	public void PinOption(string name)
	{
	}

	public void UnpinOption(string name)
	{
	}

	public void ClearPinnedOptions()
	{
	}

	public void ShowBugReportSheet(ActionCompleteCallback onComplete = null, bool takeScreenshot = true, string descriptionContent = null)
	{
	}

	private void DebugPanelServiceOnVisibilityChanged(IDebugPanelService debugPanelService, bool b)
	{
	}

	private void PromptEntryCode()
	{
	}

	public RectTransform EnableWorldSpaceMode()
	{
		return null;
	}

	public void SetBugReporterHandler(IBugReporterHandler bugReporterHandler)
	{
	}
}

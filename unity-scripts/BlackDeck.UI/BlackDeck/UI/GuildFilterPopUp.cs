using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildFilterPopUp : BasePopUp
{
	public enum FilterGuildType
	{
		All = 0,
		Open = 1,
		Private = 2
	}

	[CompilerGenerated]
	private Action<FilterGuildType, string> m_OnChanged;

	[SerializeField]
	private TabsPanel typeTabs;

	[SerializeField]
	private TMP_Text languageText;

	[SerializeField]
	private GameObject disableFilterState;

	private bool _ignoreChanged;

	private string _language;

	private IBaseWindow _languageSelectionPopUp;

	public bool IsFilterActive => false;

	public FilterGuildType Type
	{
		get
		{
			return FilterGuildType.All;
		}
		set
		{
		}
	}

	public string Language
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public event Action<FilterGuildType, string> OnChanged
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

	public override void OnCreate()
	{
	}

	public virtual void Setup()
	{
	}

	public void Setup(FilterGuildType type, string language)
	{
	}

	public void OnLanguageTap()
	{
	}

	protected void OnTabSelected(TabInfo tabInfo)
	{
	}

	private void Changed()
	{
	}

	protected virtual void OnChangedInvoke()
	{
	}

	protected virtual void SilentResetFilters()
	{
	}

	public override void ResetElement()
	{
	}

	private void OnAfterCloseWindow(IBaseWindow window)
	{
	}

	protected override List<GameObject> GetTapGameObjects()
	{
		return null;
	}
}

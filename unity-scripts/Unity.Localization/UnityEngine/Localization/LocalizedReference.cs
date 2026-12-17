using System;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

namespace UnityEngine.Localization;

[Serializable]
public abstract class LocalizedReference : ISerializationCallbackReceiver
{
	[SerializeField]
	private TableReference m_TableReference;

	[SerializeField]
	private TableEntryReference m_TableEntryReference;

	[SerializeField]
	private FallbackBehavior m_FallbackState;

	[SerializeField]
	private bool m_WaitForCompletion;

	internal Locale m_LocaleOverride;

	public TableReference TableReference
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public TableEntryReference TableEntryReference
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public FallbackBehavior FallbackState
	{
		get
		{
			return FallbackBehavior.UseProjectSettings;
		}
		set
		{
		}
	}

	public Locale LocaleOverride
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual bool WaitForCompletion
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal abstract bool ForceSynchronous { get; }

	public bool IsEmpty => false;

	public void SetReference(TableReference table, TableEntryReference entry)
	{
	}

	public override string ToString()
	{
		return null;
	}

	protected internal abstract void ForceUpdate();

	protected abstract void Reset();

	public virtual void OnBeforeSerialize()
	{
	}

	public virtual void OnAfterDeserialize()
	{
	}
}

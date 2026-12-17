using System;
using System.Runtime.CompilerServices;
using UnityEngine.Localization.SmartFormat.Core.Extensions;

namespace UnityEngine.Localization.SmartFormat.PersistentVariables;

[Serializable]
public class Variable<T> : IVariableValueChanged, IVariable where T : notnull
{
	[SerializeField]
	private T m_Value;

	[CompilerGenerated]
	private Action<IVariable> m_ValueChanged;

	public T Value
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public event Action<IVariable> ValueChanged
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

	public object GetSourceValue(ISelectorInfo _)
	{
		return null;
	}

	private void SendValueChangedEvent()
	{
	}

	public override string ToString()
	{
		return null;
	}
}

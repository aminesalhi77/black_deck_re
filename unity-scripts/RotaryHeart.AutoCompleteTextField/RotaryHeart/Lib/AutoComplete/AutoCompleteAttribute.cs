using UnityEngine;

namespace RotaryHeart.Lib.AutoComplete;

public class AutoCompleteAttribute : PropertyAttribute
{
	private string[] m_entries;

	public string[] Entries => null;

	public AutoCompleteAttribute(string[] entries)
	{
	}
}

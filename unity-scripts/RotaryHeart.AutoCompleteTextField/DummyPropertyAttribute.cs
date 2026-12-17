using UnityEngine;

public class DummyPropertyAttribute : PropertyAttribute
{
	private bool m_drawName;

	private bool m_allowCustom;

	public bool DrawName => false;

	public bool AllowCustom => false;

	public DummyPropertyAttribute(bool drawName)
	{
	}

	public DummyPropertyAttribute(bool drawName, bool allowCustom)
	{
	}
}

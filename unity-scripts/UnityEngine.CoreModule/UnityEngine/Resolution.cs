using System;
using System.ComponentModel;
using UnityEngine.Scripting;

namespace UnityEngine;

[RequiredByNativeCode]
public struct Resolution
{
	private int m_Width;

	private int m_Height;

	private RefreshRate m_RefreshRate;

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("Resolution.refreshRate is obsolete. Use refreshRateRatio instead.", false)]
	public int refreshRate => 0;

	public override string ToString()
	{
		return null;
	}
}

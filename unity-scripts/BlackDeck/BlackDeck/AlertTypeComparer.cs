using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace BlackDeck;

[StructLayout((LayoutKind)0, Size = 1)]
public struct AlertTypeComparer : IEqualityComparer<AlertType>
{
	public bool Equals(AlertType x, AlertType y)
	{
		return false;
	}

	public int GetHashCode(AlertType obj)
	{
		return 0;
	}
}

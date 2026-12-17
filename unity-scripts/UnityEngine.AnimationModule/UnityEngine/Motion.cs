using System.Diagnostics;
using UnityEngine.Bindings;

namespace UnityEngine;

[NativeHeader("Modules/Animation/Motion.h")]
public class Motion : Object
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly bool isAnimatorMotion;

	public bool isLooping
	{
		[NativeMethod("IsLooping")]
		get
		{
			return false;
		}
	}

	protected Motion()
	{
	}
}

using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[RequiredByNativeCode(Optional = true)]
[NativeHeader("Modules/Physics2D/Public/Collider2D.h")]
[RequireComponent(typeof(Transform))]
public class Collider2D : Behaviour
{
	public bool isTrigger
	{
		set
		{
		}
	}

	public bool usedByEffector
	{
		set
		{
		}
	}

	public bool usedByComposite
	{
		set
		{
		}
	}
}

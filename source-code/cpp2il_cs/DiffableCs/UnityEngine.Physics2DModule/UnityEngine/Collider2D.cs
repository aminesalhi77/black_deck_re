namespace UnityEngine;

[NativeHeader("Modules/Physics2D/Public/Collider2D.h")]
[RequireComponent(typeof(Transform))]
[RequiredByNativeCode(Optional = True)]
public class Collider2D : Behaviour
{

	public bool isTrigger
	{
		 set { } //Length: 68
	}

	public bool usedByComposite
	{
		 set { } //Length: 68
	}

	public bool usedByEffector
	{
		 set { } //Length: 68
	}

	public Collider2D() { }

	public void set_isTrigger(bool value) { }

	public void set_usedByComposite(bool value) { }

	public void set_usedByEffector(bool value) { }

}


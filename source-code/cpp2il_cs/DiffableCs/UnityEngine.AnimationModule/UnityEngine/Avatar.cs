namespace UnityEngine;

[NativeHeader("Modules/Animation/Avatar.h")]
[UsedByNativeCode]
public class Avatar : object
{

	public bool isHuman
	{
		[NativeMethod("IsHuman")]
		 get { } //Length: 60
	}

	public bool isValid
	{
		[NativeMethod("IsValid")]
		 get { } //Length: 60
	}

	private Avatar() { }

	[NativeMethod("IsHuman")]
	public bool get_isHuman() { }

	[NativeMethod("IsValid")]
	public bool get_isValid() { }

}


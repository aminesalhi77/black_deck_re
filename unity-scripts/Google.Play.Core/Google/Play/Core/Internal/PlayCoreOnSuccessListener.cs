using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Google.Play.Core.Internal;

public class PlayCoreOnSuccessListener<TAndroidJava> : AndroidJavaProxy where TAndroidJava : notnull
{
	[CompilerGenerated]
	private Action<TAndroidJava> m_OnTaskSucceeded;

	public event Action<TAndroidJava> OnTaskSucceeded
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

	public PlayCoreOnSuccessListener()
		: base((string)null)
	{
	}

	public void onSuccess(TAndroidJava result)
	{
	}
}

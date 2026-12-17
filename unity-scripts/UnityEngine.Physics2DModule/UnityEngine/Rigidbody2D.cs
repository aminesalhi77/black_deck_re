using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine;

[NativeHeader("Modules/Physics2D/Public/Rigidbody2D.h")]
[RequireComponent(typeof(Transform))]
public sealed class Rigidbody2D : Component
{
	public Vector2 position
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public float rotation
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Vector2 velocity
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public float gravityScale
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public RigidbodyType2D bodyType
	{
		[NativeMethod("SetBodyType_Binding")]
		set
		{
		}
	}

	public bool isKinematic
	{
		set
		{
		}
	}

	public void MovePosition(Vector2 position)
	{
	}

	public void MoveRotation(float angle)
	{
	}

	[NativeMethod("MoveRotation")]
	private void MoveRotation_Angle(float angle)
	{
	}

	[SpecialName]
	private void get_position_Injected(out Vector2 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_position_Injected(ref Vector2 value)
	{
	}

	private void MovePosition_Injected(ref Vector2 position)
	{
	}

	[SpecialName]
	private void get_velocity_Injected(out Vector2 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_velocity_Injected(ref Vector2 value)
	{
	}
}

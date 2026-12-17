using UnityEngine;

namespace Spine.Unity;

[RequireComponent(typeof(Rigidbody2D))]
public class FollowLocationRigidbody2D : MonoBehaviour
{
	public Transform reference;

	public bool followFlippedX;

	private Rigidbody2D ownRigidbody;

	private void Awake()
	{
	}

	private void FixedUpdate()
	{
	}
}

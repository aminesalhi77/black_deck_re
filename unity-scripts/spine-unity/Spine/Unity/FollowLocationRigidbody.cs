using UnityEngine;

namespace Spine.Unity;

[RequireComponent(typeof(Rigidbody))]
public class FollowLocationRigidbody : MonoBehaviour
{
	public Transform reference;

	private Rigidbody ownRigidbody;

	private void Awake()
	{
	}

	private void FixedUpdate()
	{
	}
}

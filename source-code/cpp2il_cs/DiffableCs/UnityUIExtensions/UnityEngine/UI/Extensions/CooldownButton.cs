namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Cooldown Button")]
[Nullable(0)]
[NullableContext(1)]
public class CooldownButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
	[NullableContext(0)]
	internal class CooldownButtonEvent : UnityEvent<InputButton>
	{

		public CooldownButtonEvent() { }

	}

	[SerializeField]
	private float cooldownTimeout; //Field offset: 0x20
	[SerializeField]
	private float cooldownSpeed; //Field offset: 0x24
	[ReadOnly]
	[SerializeField]
	private bool cooldownActive; //Field offset: 0x28
	[ReadOnly]
	[SerializeField]
	private bool cooldownInEffect; //Field offset: 0x29
	[ReadOnly]
	[SerializeField]
	private float cooldownTimeElapsed; //Field offset: 0x2C
	[ReadOnly]
	[SerializeField]
	private float cooldownTimeRemaining; //Field offset: 0x30
	[ReadOnly]
	[SerializeField]
	private int cooldownPercentRemaining; //Field offset: 0x34
	[ReadOnly]
	[SerializeField]
	private int cooldownPercentComplete; //Field offset: 0x38
	private PointerEventData buttonSource; //Field offset: 0x40
	[Tooltip("Event that fires when a button is initially pressed down")]
	public CooldownButtonEvent OnCooldownStart; //Field offset: 0x48
	[Tooltip("Event that fires when a button is released")]
	public CooldownButtonEvent OnButtonClickDuringCooldown; //Field offset: 0x50
	[Tooltip("Event that continually fires while a button is held down")]
	public CooldownButtonEvent OnCoolDownFinish; //Field offset: 0x58

	public bool CooldownActive
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public bool CooldownInEffect
	{
		 get { } //Length: 8
	}

	public int CooldownPercentComplete
	{
		 get { } //Length: 8
	}

	public int CooldownPercentRemaining
	{
		 get { } //Length: 8
	}

	public float CooldownSpeed
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float CooldownTimeElapsed
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float CooldownTimeout
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float CooldownTimeRemaining
	{
		 get { } //Length: 8
	}

	public CooldownButton() { }

	public void CancelCooldown() { }

	public bool get_CooldownActive() { }

	public bool get_CooldownInEffect() { }

	public int get_CooldownPercentComplete() { }

	public int get_CooldownPercentRemaining() { }

	public float get_CooldownSpeed() { }

	public float get_CooldownTimeElapsed() { }

	public float get_CooldownTimeout() { }

	public float get_CooldownTimeRemaining() { }

	public void PauseCooldown() { }

	public void RestartCooldown() { }

	public void set_CooldownActive(bool value) { }

	public void set_CooldownSpeed(float value) { }

	public void set_CooldownTimeElapsed(float value) { }

	public void set_CooldownTimeout(float value) { }

	public void StartCooldown() { }

	public void StopCooldown() { }

	private override void UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(PointerEventData eventData) { }

	private void Update() { }

}


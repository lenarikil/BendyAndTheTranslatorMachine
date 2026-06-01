using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x0200012E RID: 302
public class BorisAi : TMGMonoBehaviour, IHittable
{
	// Token: 0x14000060 RID: 96
	// (add) Token: 0x06000E5B RID: 3675 RVA: 0x000552A0 File Offset: 0x000534A0
	// (remove) Token: 0x06000E5C RID: 3676 RVA: 0x000552D8 File Offset: 0x000534D8
	public event EventHandler OnToolboxPlaced;

	// Token: 0x14000061 RID: 97
	// (add) Token: 0x06000E5D RID: 3677 RVA: 0x00055310 File Offset: 0x00053510
	// (remove) Token: 0x06000E5E RID: 3678 RVA: 0x00055348 File Offset: 0x00053548
	public event EventHandler OnGetUp;

	// Token: 0x14000062 RID: 98
	// (add) Token: 0x06000E5F RID: 3679 RVA: 0x00055380 File Offset: 0x00053580
	// (remove) Token: 0x06000E60 RID: 3680 RVA: 0x000553B8 File Offset: 0x000535B8
	public event EventHandler OnWaypointComplete;

	// Token: 0x1700010F RID: 271
	// (get) Token: 0x06000E61 RID: 3681 RVA: 0x000553ED File Offset: 0x000535ED
	public Transform FlashlightHand
	{
		get
		{
			return this.m_FlashlightHand;
		}
	}

	// Token: 0x17000110 RID: 272
	// (get) Token: 0x06000E62 RID: 3682 RVA: 0x000553F5 File Offset: 0x000535F5
	public Transform ToolboxHand
	{
		get
		{
			return this.m_ToolboxHand;
		}
	}

	// Token: 0x17000111 RID: 273
	// (get) Token: 0x06000E63 RID: 3683 RVA: 0x000553FD File Offset: 0x000535FD
	public Transform PipeHand
	{
		get
		{
			return this.m_PipeHand;
		}
	}

	// Token: 0x17000112 RID: 274
	// (get) Token: 0x06000E64 RID: 3684 RVA: 0x00055405 File Offset: 0x00053605
	public Transform Mouth
	{
		get
		{
			return this.m_Mouth;
		}
	}

	// Token: 0x17000113 RID: 275
	// (get) Token: 0x06000E65 RID: 3685 RVA: 0x0005540D File Offset: 0x0005360D
	public Interactable Interact
	{
		get
		{
			return this.m_Interact;
		}
	}

	// Token: 0x06000E66 RID: 3686 RVA: 0x00055415 File Offset: 0x00053615
	public override void Init()
	{
		base.Init();
		GameManager.Instance.CharacterManager.Boris = this;
	}

	// Token: 0x06000E67 RID: 3687 RVA: 0x00055430 File Offset: 0x00053630
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_CharacterController = base.GetComponent<CharacterController>();
		this.m_CharacterController.enabled = false;
		this.LookAtPlayer();
		this.m_OriginWalkSpeed = this.m_WalkSpeed;
		this.m_OriginRunSpeed = this.m_RunSpeed;
		if (this.m_LookAroundClip)
		{
			this.m_AnimationController.gameObject.AddComponent<AnimationEventController>();
			AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_LookAroundClip.name, "ResetMovement", 76);
		}
		if (this.m_AudioProxy)
		{
			this.m_AudioSwitch = this.m_AudioProxy.GetComponentInChildren<S13Switch>();
		}
	}

	// Token: 0x06000E68 RID: 3688 RVA: 0x000554D4 File Offset: 0x000536D4
	protected void Update()
	{
		if (this.m_WaitTimer <= 0f)
		{
			if (this.m_WaitCallback != null)
			{
				this.m_WaitCallback();
				this.m_WaitCallback = null;
			}
		}
		else
		{
			this.m_WaitTimer -= Time.deltaTime;
		}
		this.m_AnimatedHeadPosition = this.m_HeadLookForward.forward;
	}

	// Token: 0x06000E69 RID: 3689 RVA: 0x00055530 File Offset: 0x00053730
	protected void LateUpdate()
	{
		if (this.m_WaitTimer <= 0f)
		{
			this.SolveMovement();
		}
		if (this.m_IsCowering || this.m_IsInVent || this.m_IsAnimating)
		{
			return;
		}
		object obj = this.m_Target && this.m_AnimationController.GetInteger("MovementMode") < 1;
		float num = 0f;
		object obj2 = obj;
		if (obj2 != null && this.m_Target)
		{
			num = Vector3.Angle(base.transform.forward, this.m_Target.position - base.transform.position);
		}
		if (obj2 != null && this.m_Target && Vector3.Distance(this.m_Target.position, base.transform.position) < 15f && num < 70f)
		{
			Quaternion quaternion = Quaternion.LookRotation(this.m_Target.position - this.m_Head.position) * Quaternion.Euler(this.m_HeadOffset);
			this.m_Head.rotation = Quaternion.Slerp(this.m_LastLookRotation, quaternion, 5f * Time.deltaTime);
		}
		else
		{
			Quaternion quaternion2 = Quaternion.LookRotation(this.m_AnimatedHeadPosition) * Quaternion.Euler(this.m_HeadOffset);
			this.m_Head.rotation = Quaternion.Slerp(this.m_LastLookRotation, quaternion2, 5f * Time.deltaTime);
		}
		this.m_LastLookRotation = this.m_Head.rotation;
	}

	// Token: 0x06000E6A RID: 3690 RVA: 0x000556AE File Offset: 0x000538AE
	public void UpdateWaypointList(List<WaypointNode> waypointList, bool isRunning = false)
	{
		this.m_CurrentWaypointList.Clear();
		this.m_UseRun = isRunning;
		this.m_WaypointIndex = 0;
		this.m_CurrentWaypointList = waypointList;
	}

	// Token: 0x06000E6B RID: 3691 RVA: 0x000556D0 File Offset: 0x000538D0
	public void AddToWaypointList(List<WaypointNode> waypointList, bool isRunning = false)
	{
		this.m_UseRun = isRunning;
		for (int i = 0; i < waypointList.Count; i++)
		{
			this.m_CurrentWaypointList.Add(waypointList[i]);
		}
	}

	// Token: 0x06000E6C RID: 3692 RVA: 0x00055707 File Offset: 0x00053907
	private void PauseForAnimation(float AnimLength)
	{
		this.m_IsAnimating = true;
		DOTween.Sequence().InsertCallback(AnimLength, delegate
		{
			if (this.m_IsCowering)
			{
				this.m_AnimationController.SetBool("Cower", true);
			}
			this.m_IsAnimating = false;
		});
	}

	// Token: 0x06000E6D RID: 3693 RVA: 0x00055728 File Offset: 0x00053928
	private void SolveMovement()
	{
		if (this.m_CurrentWaypointList == null || this.m_CurrentWaypointList.Count == 0)
		{
			return;
		}
		if (this.m_IsAnimating || this.m_IsSitting)
		{
			return;
		}
		if (this.m_IsSlow)
		{
			if (Vector3.Distance(base.transform.position, GameManager.Instance.Player.transform.position) > this.m_CowerApproachDistance)
			{
				this.SetCower(true);
				this.m_CowerApproachDistance = 7f;
				return;
			}
			this.SetCower(false);
			this.m_CowerApproachDistance = 10f;
		}
		if (this.m_WaypointIndex >= this.m_CurrentWaypointList.Count)
		{
			if (this.m_CurrentWaypointList.Count > 0)
			{
				base.transform.rotation = Quaternion.Slerp(base.transform.rotation, this.m_CurrentWaypointList[this.m_CurrentWaypointList.Count - 1].transform.rotation, 6f * Time.deltaTime);
				base.transform.position = Vector3.MoveTowards(base.transform.position, this.m_CurrentWaypointList[this.m_CurrentWaypointList.Count - 1].transform.position, this.m_WalkSpeed * Time.deltaTime);
			}
			if (Vector3.Distance(base.transform.position, this.m_CurrentWaypointList[this.m_CurrentWaypointList.Count - 1].transform.position) < 0.2f)
			{
				this.m_AnimationController.SetInteger("MovementMode", 0);
				this.SendOnWaypointComplete();
			}
			return;
		}
		if (!this.m_IsSlow && !this.m_UseRun && Vector3.Distance(base.transform.position, GameManager.Instance.Player.transform.position) < 4f)
		{
			this.m_AnimationController.SetInteger("MovementMode", 0);
			return;
		}
		if (Vector3.Distance(base.transform.position, this.m_CurrentWaypointList[this.m_WaypointIndex].transform.position) > 1.5f)
		{
			float num = this.m_WalkSpeed;
			if (this.m_IsSlow)
			{
				this.m_AnimationController.SetInteger("MovementMode", 2);
			}
			else if (this.m_UseRun)
			{
				this.m_AnimationController.SetInteger("MovementMode", 3);
				num = this.m_RunSpeed;
			}
			else
			{
				this.m_AnimationController.SetInteger("MovementMode", 1);
			}
			Vector3 vector = this.m_CurrentWaypointList[this.m_WaypointIndex].transform.position - base.transform.position;
			vector.y = 0f;
			Quaternion quaternion = Quaternion.LookRotation(vector);
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, quaternion, 3f * Time.deltaTime);
			this.m_CharacterController.Move(base.transform.forward * num * Time.deltaTime);
			if (this.m_CharacterController.velocity.magnitude < 2f)
			{
				this.m_AnimationController.SetInteger("MovementMode", 0);
			}
			this.m_CharacterController.Move(Vector3.down * 10f * Time.fixedDeltaTime);
			return;
		}
		this.m_WaypointIndex++;
	}

	// Token: 0x06000E6E RID: 3694 RVA: 0x00055A84 File Offset: 0x00053C84
	public void Hit(RaycastHit hit, WeaponInfo weaponInfo = null)
	{
		if (!this.m_IsCowering)
		{
			this.m_AnimationController.SetTrigger("Hit");
		}
		this.m_AudioSwitch.Play("hit");
		GameObject fromPool = GameManager.Instance.PoolingManager.GetFromPool("GamePlay/Particles/InkHit");
		fromPool.transform.position = hit.point;
		fromPool.transform.localScale = Vector3.one * 0.2f;
		this.DoWait(0.5f, null);
	}

	// Token: 0x06000E6F RID: 3695 RVA: 0x00055B04 File Offset: 0x00053D04
	protected void SendOnWaypointComplete()
	{
		this.m_CurrentWaypointList.Clear();
		this.m_WaypointIndex = 0;
		this.OnWaypointComplete.Send(this);
	}

	// Token: 0x06000E70 RID: 3696 RVA: 0x00055B24 File Offset: 0x00053D24
	protected void DoWait(float timer, Action callback = null)
	{
		this.m_WaitCallback = callback;
		this.m_WaitTimer = timer;
	}

	// Token: 0x06000E71 RID: 3697 RVA: 0x00055B34 File Offset: 0x00053D34
	public void SetDancing(bool active)
	{
		this.m_AnimationController.SetBool("IsDancing", active);
	}

	// Token: 0x06000E72 RID: 3698 RVA: 0x00055B48 File Offset: 0x00053D48
	public void SetCower(bool active)
	{
		int num = (active ? 2 : 0);
		this.m_IsCowering = active;
		this.m_AnimationController.SetBool("Cower", active);
		this.m_AnimationController.SetInteger("AnimationMode", num);
	}

	// Token: 0x06000E73 RID: 3699 RVA: 0x00055B86 File Offset: 0x00053D86
	public void LookAround()
	{
		this.m_IsAnimating = true;
		this.m_AnimationController.SetBool("Cower", false);
		this.m_AnimationController.SetTrigger("LookAround");
		this.PauseForAnimation(this.m_LookAroundClip.length);
	}

	// Token: 0x06000E74 RID: 3700 RVA: 0x00055BC1 File Offset: 0x00053DC1
	public void ResetMovement()
	{
		this.m_IsAnimating = false;
		this.m_AnimationController.SetTrigger("Reset");
	}

	// Token: 0x06000E75 RID: 3701 RVA: 0x00055BDA File Offset: 0x00053DDA
	public void SlowSpeeds()
	{
		this.m_IsSlow = true;
		this.m_RunSpeed = 6f;
		this.m_WalkSpeed = 3f;
	}

	// Token: 0x06000E76 RID: 3702 RVA: 0x00055BF9 File Offset: 0x00053DF9
	public void ResetSpeeds()
	{
		this.m_IsSlow = false;
		this.m_RunSpeed = this.m_OriginRunSpeed;
		this.m_WalkSpeed = this.m_OriginWalkSpeed;
	}

	// Token: 0x06000E77 RID: 3703 RVA: 0x00055C1A File Offset: 0x00053E1A
	public void EnableInteract()
	{
		this.m_Interact.SetActive(true);
	}

	// Token: 0x06000E78 RID: 3704 RVA: 0x00055C28 File Offset: 0x00053E28
	public void EnterVent()
	{
		this.StopLooking();
		this.m_IsInVent = true;
		this.m_CharacterController.enabled = false;
		this.m_AnimationController.SetInteger("AnimationMode", 3);
	}

	// Token: 0x06000E79 RID: 3705 RVA: 0x00055C54 File Offset: 0x00053E54
	public void ResetAll()
	{
		this.m_IsInVent = false;
		this.m_CharacterController.enabled = true;
		this.m_AnimationController.SetInteger("AnimationMode", 0);
	}

	// Token: 0x06000E7A RID: 3706 RVA: 0x00055C7A File Offset: 0x00053E7A
	public void IsAlreadyActive()
	{
		this.m_AnimationController.SetBool("IsActive", true);
	}

	// Token: 0x06000E7B RID: 3707 RVA: 0x00055C90 File Offset: 0x00053E90
	public void GetToolbox()
	{
		this.StopLooking();
		this.m_AnimationController.SetTrigger("GetToolbox");
		AnimationClip animationClip = null;
		for (int i = 0; i < this.m_AnimationController.runtimeAnimatorController.animationClips.Length; i++)
		{
			if (this.m_AnimationController.runtimeAnimatorController.animationClips[i].name.Contains("toolbox"))
			{
				animationClip = this.m_AnimationController.runtimeAnimatorController.animationClips[i];
			}
		}
		if (animationClip != null)
		{
			animationClip.AddEvent(this.AddEvent("GrabToolbox", 0.6666667f));
			animationClip.AddEvent(this.AddEvent("PlaceToolboxEvent", 2.3666666f));
			animationClip.AddEvent(this.AddEvent("LookAtPlayer", 3.5f));
		}
	}

	// Token: 0x06000E7C RID: 3708 RVA: 0x00055D53 File Offset: 0x00053F53
	private AnimationEvent AddEvent(string functionName, float time)
	{
		return new AnimationEvent
		{
			functionName = functionName,
			time = time,
			objectReferenceParameter = this
		};
	}

	// Token: 0x06000E7D RID: 3709 RVA: 0x00055D6F File Offset: 0x00053F6F
	public void GrabToolbox()
	{
		this.m_Toolbox.SetParent(this.m_Hand);
		this.m_Toolbox.localPosition = Vector3.zero;
		this.m_Toolbox.localEulerAngles = Vector3.zero;
	}

	// Token: 0x06000E7E RID: 3710 RVA: 0x00055DA2 File Offset: 0x00053FA2
	public void PlaceToolboxEvent()
	{
		this.PlaceToolbox(false);
	}

	// Token: 0x06000E7F RID: 3711 RVA: 0x00055DAC File Offset: 0x00053FAC
	public void PlaceToolbox(bool isSilent = false)
	{
		this.m_Toolbox.SetParent(this.m_ToolboxParent);
		this.m_Toolbox.position = this.m_Table.position;
		this.m_Toolbox.eulerAngles = this.m_Table.eulerAngles;
		if (!isSilent)
		{
			GameManager.Instance.AudioManager.PlayAtPosition("Audio/SFX/CH3/SFX_CH3_borisplacetoolbox", this.m_Toolbox.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
			this.OnToolboxPlaced.Send(this);
		}
	}

	// Token: 0x06000E80 RID: 3712 RVA: 0x00055E29 File Offset: 0x00054029
	public void ForceStand()
	{
		this.m_AnimationController.SetBool("IsActive", true);
		this.m_IsSitting = false;
		this.m_CharacterController.enabled = true;
	}

	// Token: 0x06000E81 RID: 3713 RVA: 0x00055E50 File Offset: 0x00054050
	public void GetUp()
	{
		this.m_AnimationController.SetBool("IsSitting", false);
		AnimationClip animationClip = null;
		for (int i = 0; i < this.m_AnimationController.runtimeAnimatorController.animationClips.Length; i++)
		{
			if (this.m_AnimationController.runtimeAnimatorController.animationClips[i].name.Contains("getup"))
			{
				animationClip = this.m_AnimationController.runtimeAnimatorController.animationClips[i];
			}
		}
		if (animationClip != null)
		{
			animationClip.AddEvent(this.AddEvent("EnableBorisPathing", 2f));
		}
	}

	// Token: 0x06000E82 RID: 3714 RVA: 0x00055EE2 File Offset: 0x000540E2
	private void EnableBorisPathing()
	{
		this.EnableWaypointPathing();
		base.transform.position = this.m_GetUp.position;
		this.OnGetUp.Send(this);
	}

	// Token: 0x06000E83 RID: 3715 RVA: 0x00055F0C File Offset: 0x0005410C
	public void EnableWaypointPathing()
	{
		this.m_IsSitting = false;
		this.m_CharacterController.enabled = true;
	}

	// Token: 0x06000E84 RID: 3716 RVA: 0x00055F21 File Offset: 0x00054121
	public void StopWaypointPathing()
	{
		this.UpdateWaypointList(new List<WaypointNode>(), false);
		this.m_AnimationController.SetInteger("MovementMode", 0);
	}

	// Token: 0x06000E85 RID: 3717 RVA: 0x00055F40 File Offset: 0x00054140
	public void LookAtTarget(Transform target)
	{
		this.m_Target = target;
	}

	// Token: 0x06000E86 RID: 3718 RVA: 0x00055F49 File Offset: 0x00054149
	public void LookAtPlayer()
	{
		this.LookAtTarget(GameManager.Instance.GameCamera.transform);
	}

	// Token: 0x06000E87 RID: 3719 RVA: 0x00055F60 File Offset: 0x00054160
	public void StopLooking()
	{
		this.m_Target = null;
	}

	// Token: 0x06000E88 RID: 3720 RVA: 0x00055F6C File Offset: 0x0005416C
	private AudioObject PlayAudio(ref AudioClip[] audioClips, bool is2D = false)
	{
		if (audioClips == null || audioClips.Length == 0)
		{
			return null;
		}
		int num = Random.Range(0, audioClips.Length);
		AudioClip audioClip = audioClips[num];
		AudioObject audioObject;
		if (is2D)
		{
			audioObject = GameManager.Instance.AudioManager.Play(audioClip, AudioObjectType.SOUND_EFFECT, 0, false);
		}
		else
		{
			audioObject = GameManager.Instance.AudioManager.PlayAtPosition(audioClip, base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		}
		audioClips[num] = audioClips[0];
		audioClips[0] = audioClip;
		return audioObject;
	}

	// Token: 0x04000C53 RID: 3155
	[Header("<< Boris Options >>")]
	[SerializeField]
	private Interactable m_Interact;

	// Token: 0x04000C54 RID: 3156
	[SerializeField]
	private Transform m_Head;

	// Token: 0x04000C55 RID: 3157
	[SerializeField]
	private Transform m_HeadLookForward;

	// Token: 0x04000C56 RID: 3158
	[SerializeField]
	private Vector3 m_HeadOffset;

	// Token: 0x04000C57 RID: 3159
	[SerializeField]
	private Transform m_ToolboxParent;

	// Token: 0x04000C58 RID: 3160
	[SerializeField]
	private Transform m_Toolbox;

	// Token: 0x04000C59 RID: 3161
	[SerializeField]
	private Transform m_Hand;

	// Token: 0x04000C5A RID: 3162
	[SerializeField]
	private Transform m_Table;

	// Token: 0x04000C5B RID: 3163
	[SerializeField]
	private Transform m_GetUp;

	// Token: 0x04000C5C RID: 3164
	[SerializeField]
	private Animator m_AnimationController;

	// Token: 0x04000C5D RID: 3165
	[SerializeField]
	private Transform m_AudioProxy;

	// Token: 0x04000C5E RID: 3166
	[SerializeField]
	private AnimationClip m_LookAroundClip;

	// Token: 0x04000C5F RID: 3167
	[Header("<< Boris Moement Options >>")]
	[SerializeField]
	private float m_WalkSpeed;

	// Token: 0x04000C60 RID: 3168
	[SerializeField]
	private float m_RunSpeed;

	// Token: 0x04000C61 RID: 3169
	[Header("Hand Holders")]
	[SerializeField]
	private Transform m_FlashlightHand;

	// Token: 0x04000C62 RID: 3170
	[SerializeField]
	private Transform m_ToolboxHand;

	// Token: 0x04000C63 RID: 3171
	[SerializeField]
	private Transform m_PipeHand;

	// Token: 0x04000C64 RID: 3172
	[Header("Mouth")]
	[SerializeField]
	private Transform m_Mouth;

	// Token: 0x04000C65 RID: 3173
	private Transform m_Target;

	// Token: 0x04000C66 RID: 3174
	private List<WaypointNode> m_CurrentWaypointList = new List<WaypointNode>();

	// Token: 0x04000C67 RID: 3175
	private int m_WaypointIndex;

	// Token: 0x04000C68 RID: 3176
	private bool m_UseRun;

	// Token: 0x04000C69 RID: 3177
	protected float m_WaitTimer;

	// Token: 0x04000C6A RID: 3178
	private S13Switch m_AudioSwitch;

	// Token: 0x04000C6B RID: 3179
	private bool m_IsInVent;

	// Token: 0x04000C6C RID: 3180
	private bool m_IsSitting = true;

	// Token: 0x04000C6D RID: 3181
	private Quaternion SnapRotation;

	// Token: 0x04000C6E RID: 3182
	private Vector3 SnapPosition;

	// Token: 0x04000C6F RID: 3183
	private Vector3 m_AnimatedHeadPosition;

	// Token: 0x04000C70 RID: 3184
	private bool m_IsCowering;

	// Token: 0x04000C71 RID: 3185
	private bool m_IsSlow;

	// Token: 0x04000C72 RID: 3186
	private bool m_IsAnimating;

	// Token: 0x04000C73 RID: 3187
	private float m_OriginWalkSpeed;

	// Token: 0x04000C74 RID: 3188
	private float m_OriginRunSpeed;

	// Token: 0x04000C75 RID: 3189
	private float m_CowerApproachDistance = 10f;

	// Token: 0x04000C76 RID: 3190
	private CharacterController m_CharacterController;

	// Token: 0x04000C77 RID: 3191
	protected Action m_WaitCallback;

	// Token: 0x04000C78 RID: 3192
	private Quaternion m_LastLookRotation;
}

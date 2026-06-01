using System;
using UnityEngine;

// Token: 0x02000221 RID: 545
[RequireComponent(typeof(CapsuleCollider))]
public class AI_DangerRoom_AI_Controller : MonoBehaviour
{
	// Token: 0x060016B1 RID: 5809 RVA: 0x00079B70 File Offset: 0x00077D70
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.P))
		{
			this.activationMode = DangerRoom_Zapper.ActivationMode.FROZEN;
		}
		if (this.currentAction - 1 <= this.animatorToUse.runtimeAnimatorController.animationClips.Length && this.activationMode == DangerRoom_Zapper.ActivationMode.MOVE)
		{
			if (this.MoveTowardThis != null)
			{
				Quaternion quaternion = Quaternion.LookRotation(new Vector3(this.MoveTowardThis.position.x, base.transform.position.y, this.MoveTowardThis.position.z) - base.transform.position);
				base.transform.rotation = Quaternion.Slerp(base.transform.rotation, quaternion, this.speeds[this.currentAction - 1] * Time.deltaTime);
				if (Vector3.Distance(base.transform.position, this.MoveTowardThis.position) > 5f)
				{
					base.transform.Translate(0f, 0f, this.speeds[this.currentAction - 1] * Time.deltaTime);
					return;
				}
			}
			else
			{
				base.transform.Translate(0f, 0f, this.speeds[this.currentAction - 1] * Time.deltaTime);
			}
		}
	}

	// Token: 0x060016B2 RID: 5810 RVA: 0x00079CBC File Offset: 0x00077EBC
	public void SetActivationMode(DangerRoom_Zapper.ActionInfo info)
	{
		if (info.animIndex - 1 <= this.animatorToUse.runtimeAnimatorController.animationClips.Length || this.animatorToUse.runtimeAnimatorController.animationClips.Length == 10)
		{
			this.activationMode = info.sendMode;
			this.currentAction = info.animIndex;
			this.animatorToUse.Play(info.animIndex.ToString(), -1, 0f);
			MonoBehaviour.print(string.Concat(new string[]
			{
				"SETTING ",
				base.gameObject.name,
				" ANIM: ",
				this.currentAction.ToString(),
				" MODE: ",
				this.activationMode.ToString()
			}));
			return;
		}
		this.activationMode = DangerRoom_Zapper.ActivationMode.STOP;
		this.currentAction = 1;
		this.animatorToUse.Play(info.animIndex.ToString());
		MonoBehaviour.print("NO ANIMATION FOR " + base.gameObject.name + " AT: " + info.animIndex.ToString());
	}

	// Token: 0x040014E0 RID: 5344
	[Header("Target Setup")]
	public Transform MoveTowardThis;

	// Token: 0x040014E1 RID: 5345
	public Animator animatorToUse;

	// Token: 0x040014E2 RID: 5346
	private int currentAction = 1;

	// Token: 0x040014E3 RID: 5347
	private bool changeAction;

	// Token: 0x040014E4 RID: 5348
	private DangerRoom_Zapper.ActivationMode activationMode;

	// Token: 0x040014E5 RID: 5349
	[HideInInspector]
	public float[] speeds = new float[10];

	// Token: 0x040014E6 RID: 5350
	[HideInInspector]
	public string[] speedLabels = new string[10];
}

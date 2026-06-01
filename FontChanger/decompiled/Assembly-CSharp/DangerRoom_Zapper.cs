using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000222 RID: 546
public class DangerRoom_Zapper : MonoBehaviour
{
	// Token: 0x060016B4 RID: 5812 RVA: 0x00079E02 File Offset: 0x00078002
	private void Start()
	{
		this.PlayAinmation(false);
		GameManager.Instance.Player.SetLock(false, false);
	}

	// Token: 0x060016B5 RID: 5813 RVA: 0x00079E1C File Offset: 0x0007801C
	private void Update()
	{
		for (int i = 0; i < 10; i++)
		{
			if (Input.GetKeyDown(i.ToString()))
			{
				this.currentAction = i;
				if (this.currentAction == 0)
				{
					this.currentAction = 10;
				}
				this.AnimIndex.text = "ANIM: " + this.currentAction.ToString() + "\n";
				Text animIndex = this.AnimIndex;
				animIndex.text = animIndex.text + "MODE: " + this.currentZapper.ToString();
			}
		}
		RaycastHit raycastHit;
		if (Physics.Raycast(this.MainCamera.position, this.MainCamera.forward, out raycastHit, 1000f))
		{
			if (raycastHit.transform != null && raycastHit.transform.GetComponent<AI_DangerRoom_AI_Controller>())
			{
				this.DisplayAnimationInfo(raycastHit);
			}
			else
			{
				this.AnimationList.text = "";
			}
		}
		if (Input.GetMouseButtonDown(0))
		{
			this.ShootEnemy(raycastHit);
			return;
		}
		if (Input.GetMouseButtonDown(1))
		{
			this.SwitchZapper();
		}
	}

	// Token: 0x060016B6 RID: 5814 RVA: 0x00079F2C File Offset: 0x0007812C
	private void DisplayAnimationInfo(RaycastHit _hitObj)
	{
		AI_DangerRoom_AI_Controller component = _hitObj.transform.GetComponent<AI_DangerRoom_AI_Controller>();
		this.AnimationList.text = component.gameObject.name + "\n\n";
		for (int i = 0; i < 10; i++)
		{
			Text animationList = this.AnimationList;
			animationList.text = string.Concat(new string[]
			{
				animationList.text,
				(i + 1).ToString(),
				" : ",
				component.speedLabels[i],
				"\n"
			});
		}
	}

	// Token: 0x060016B7 RID: 5815 RVA: 0x00079FC0 File Offset: 0x000781C0
	private void SwitchZapper()
	{
		this.currentZapper++;
		if (this.currentZapper == DangerRoom_Zapper.ActivationMode.COUNT)
		{
			this.currentZapper = DangerRoom_Zapper.ActivationMode.MOVE;
		}
		this.PlayAinmation(false);
		this.AnimIndex.text = "ANIM: " + this.currentAction.ToString() + "\n";
		Text animIndex = this.AnimIndex;
		animIndex.text = animIndex.text + "MODE: " + this.currentZapper.ToString();
	}

	// Token: 0x060016B8 RID: 5816 RVA: 0x0007A044 File Offset: 0x00078244
	private void ShootEnemy(RaycastHit _hitObj)
	{
		if (_hitObj.transform != null && _hitObj.transform.GetComponent<AI_DangerRoom_AI_Controller>())
		{
			if (this.currentZapper == DangerRoom_Zapper.ActivationMode.STOP)
			{
				_hitObj.transform.BroadcastMessage("SetActivationMode", new DangerRoom_Zapper.ActionInfo(this.currentZapper, 1), SendMessageOptions.DontRequireReceiver);
			}
			else
			{
				_hitObj.transform.BroadcastMessage("SetActivationMode", new DangerRoom_Zapper.ActionInfo(this.currentZapper, this.currentAction), SendMessageOptions.DontRequireReceiver);
			}
		}
		this.PlayAinmation(true);
	}

	// Token: 0x060016B9 RID: 5817 RVA: 0x0007A0C8 File Offset: 0x000782C8
	private void PlayAinmation(bool fire)
	{
		string text = "_Idle";
		if (fire)
		{
			text = "";
		}
		switch (this.currentZapper)
		{
		case DangerRoom_Zapper.ActivationMode.MOVE:
			this.ZapperAnim.Play("DangerRoom_GreenRay" + text);
			this.Crosshair.color = Color.green;
			return;
		case DangerRoom_Zapper.ActivationMode.FROZEN:
			this.ZapperAnim.Play("DangerRoom_YellowRay" + text);
			this.Crosshair.color = Color.yellow;
			return;
		case DangerRoom_Zapper.ActivationMode.STOP:
			this.ZapperAnim.Play("DangerRoom_RedRay" + text);
			this.Crosshair.color = Color.red;
			return;
		default:
			return;
		}
	}

	// Token: 0x040014E7 RID: 5351
	public DangerRoom_Zapper.ActivationMode currentZapper;

	// Token: 0x040014E8 RID: 5352
	public Transform MainCamera;

	// Token: 0x040014E9 RID: 5353
	public Animator ZapperAnim;

	// Token: 0x040014EA RID: 5354
	public Image Crosshair;

	// Token: 0x040014EB RID: 5355
	public Text AnimIndex;

	// Token: 0x040014EC RID: 5356
	public Text AnimationList;

	// Token: 0x040014ED RID: 5357
	private int currentAction = 1;

	// Token: 0x020005B1 RID: 1457
	[Serializable]
	public class ActionInfo
	{
		// Token: 0x06002B74 RID: 11124 RVA: 0x0010621B File Offset: 0x0010441B
		public ActionInfo(DangerRoom_Zapper.ActivationMode _Mode, int _animIndex)
		{
			this.sendMode = _Mode;
			this.animIndex = _animIndex;
		}

		// Token: 0x040022AA RID: 8874
		public DangerRoom_Zapper.ActivationMode sendMode;

		// Token: 0x040022AB RID: 8875
		public int animIndex;
	}

	// Token: 0x020005B2 RID: 1458
	public enum ActivationMode
	{
		// Token: 0x040022AD RID: 8877
		MOVE,
		// Token: 0x040022AE RID: 8878
		FROZEN,
		// Token: 0x040022AF RID: 8879
		STOP,
		// Token: 0x040022B0 RID: 8880
		COUNT
	}
}

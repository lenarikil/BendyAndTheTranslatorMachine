using System;
using TMG.Core;
using UnityEngine;

// Token: 0x0200014E RID: 334
public class CharacterHeadController : TMGMonoBehaviour
{
	// Token: 0x0600104A RID: 4170 RVA: 0x0005D912 File Offset: 0x0005BB12
	public override void Init()
	{
		base.Init();
		this.m_CanLook = this.m_OnAwake;
	}

	// Token: 0x0600104B RID: 4171 RVA: 0x0005D926 File Offset: 0x0005BB26
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Target = GameManager.Instance.Player.transform;
	}

	// Token: 0x0600104C RID: 4172 RVA: 0x0005D943 File Offset: 0x0005BB43
	public void Activate()
	{
		this.m_CanLook = true;
	}

	// Token: 0x0600104D RID: 4173 RVA: 0x0005D94C File Offset: 0x0005BB4C
	private void LateUpdate()
	{
		if (this.m_Target == null || !this.m_CanLook)
		{
			return;
		}
		this.m_Head.LookAt(this.m_Target);
		Vector3 localEulerAngles = this.m_Head.localEulerAngles;
		localEulerAngles.z = 0f;
		if (this.m_EnableClamp)
		{
			localEulerAngles.x = Mathf.Clamp(localEulerAngles.x, this.m_MinClamp.x, this.m_MaxClamp.x);
			localEulerAngles.y = Mathf.Clamp(localEulerAngles.y, this.m_MinClamp.y, this.m_MaxClamp.y);
		}
		this.m_Head.localEulerAngles = localEulerAngles;
	}

	// Token: 0x0600104E RID: 4174 RVA: 0x0005D9FD File Offset: 0x0005BBFD
	protected override void OnDisposed()
	{
		this.m_Target = null;
		base.OnDisposed();
	}

	// Token: 0x04000DA9 RID: 3497
	[Header("Transforms")]
	[SerializeField]
	private Transform m_Head;

	// Token: 0x04000DAA RID: 3498
	[Header("Options")]
	[SerializeField]
	private bool m_OnAwake = true;

	// Token: 0x04000DAB RID: 3499
	[Header("Clamp Options")]
	[SerializeField]
	private bool m_EnableClamp;

	// Token: 0x04000DAC RID: 3500
	[SerializeField]
	private Vector2 m_MinClamp;

	// Token: 0x04000DAD RID: 3501
	[SerializeField]
	private Vector2 m_MaxClamp;

	// Token: 0x04000DAE RID: 3502
	private bool m_CanLook;

	// Token: 0x04000DAF RID: 3503
	private Transform m_Target;
}

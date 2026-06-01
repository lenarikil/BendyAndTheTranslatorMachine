using System;
using TMG.Core;
using UnityEngine;

// Token: 0x02000142 RID: 322
public class CharacterHeadTracking : TMGMonoBehaviour
{
	// Token: 0x06000FB0 RID: 4016 RVA: 0x0005B54D File Offset: 0x0005974D
	public override void Init()
	{
		base.Init();
		this.m_LastLookRotation = this.m_Head.rotation;
	}

	// Token: 0x06000FB1 RID: 4017 RVA: 0x0005B566 File Offset: 0x00059766
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Target = GameManager.Instance.GameCamera.transform;
	}

	// Token: 0x06000FB2 RID: 4018 RVA: 0x0005B584 File Offset: 0x00059784
	private void LateUpdate()
	{
		if (this.m_Target == null)
		{
			return;
		}
		Vector3 position = base.transform.position;
		position.y = this.m_Target.position.y;
		float num = Vector3.Angle(this.m_HeadLookForward.forward, this.m_Target.position - position);
		if (Vector3.Distance(this.m_Target.position, position) < this.m_VisionDistance && num < this.m_VisionCone)
		{
			Quaternion quaternion = Quaternion.LookRotation(this.m_Target.position - this.m_Head.position) * Quaternion.Euler(this.m_HeadOffset);
			this.m_Head.rotation = Quaternion.Slerp(this.m_LastLookRotation, quaternion, 2f * Time.deltaTime);
		}
		else
		{
			Quaternion quaternion2 = Quaternion.LookRotation(this.m_HeadLookForward.forward) * Quaternion.Euler(this.m_HeadOffset);
			this.m_Head.rotation = Quaternion.Slerp(this.m_LastLookRotation, quaternion2, 2f * Time.deltaTime);
		}
		this.m_LastLookRotation = this.m_Head.rotation;
	}

	// Token: 0x04000D48 RID: 3400
	[SerializeField]
	private Transform m_Head;

	// Token: 0x04000D49 RID: 3401
	[SerializeField]
	private Transform m_HeadLookForward;

	// Token: 0x04000D4A RID: 3402
	[SerializeField]
	private Vector3 m_HeadOffset = new Vector3(0f, -90f, -90f);

	// Token: 0x04000D4B RID: 3403
	[SerializeField]
	private float m_VisionDistance = 5f;

	// Token: 0x04000D4C RID: 3404
	[SerializeField]
	private float m_VisionCone = 70f;

	// Token: 0x04000D4D RID: 3405
	private Transform m_Target;

	// Token: 0x04000D4E RID: 3406
	private Quaternion m_LastLookRotation;
}

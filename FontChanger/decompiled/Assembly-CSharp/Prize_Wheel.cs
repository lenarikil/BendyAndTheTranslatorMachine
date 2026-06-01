using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020001BC RID: 444
public class Prize_Wheel : TMGMonoBehaviour
{
	// Token: 0x0600137D RID: 4989 RVA: 0x0006B82B File Offset: 0x00069A2B
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Interaction.OnInteracted += this.HandleOnInteraction;
	}

	// Token: 0x0600137E RID: 4990 RVA: 0x0006B84C File Offset: 0x00069A4C
	private void HandleOnInteraction(object sender, EventArgs e)
	{
		this.m_Interaction.OnInteracted -= this.HandleOnInteraction;
		this.m_Interaction.SetActive(false);
		this.m_CurrentSpeed = this.m_SpinSpeed + Random.Range(-2f, 2f);
		this.m_IsSpinning = true;
	}

	// Token: 0x0600137F RID: 4991 RVA: 0x0006B8A0 File Offset: 0x00069AA0
	private void Update()
	{
		if (this.m_IsSpinning)
		{
			if (Vector3.Angle(this.m_PreviousAngle, this.m_WheelParent.up) > this.m_PostAngle)
			{
				this.m_PreviousAngle = this.m_WheelParent.up;
				this.m_CurrentSpeed -= this.m_SpeedLossPerPost;
			}
			if (this.m_CurrentSpeed > this.m_SpeedLossPerPost)
			{
				this.m_WheelParent.Rotate(0f, 0f, this.m_CurrentSpeed * Time.deltaTime);
				this.m_CurrentSpeed -= this.m_SpeedLossPerPost / 2f * Time.deltaTime;
				return;
			}
			this.m_IsSpinning = false;
			this.m_CurrentSpeed = 0f;
			this.m_Interaction.OnInteracted += this.HandleOnInteraction;
			this.m_Interaction.SetActive(true);
		}
	}

	// Token: 0x04001267 RID: 4711
	[SerializeField]
	private Interactable m_Interaction;

	// Token: 0x04001268 RID: 4712
	[SerializeField]
	private float m_PostAngle;

	// Token: 0x04001269 RID: 4713
	[SerializeField]
	private float m_SpinSpeed;

	// Token: 0x0400126A RID: 4714
	[SerializeField]
	private float m_SpeedLossPerPost;

	// Token: 0x0400126B RID: 4715
	[SerializeField]
	private Transform m_WheelParent;

	// Token: 0x0400126C RID: 4716
	private Vector3 m_PreviousAngle = Vector3.up;

	// Token: 0x0400126D RID: 4717
	private float m_CurrentSpeed;

	// Token: 0x0400126E RID: 4718
	private bool m_IsSpinning;
}

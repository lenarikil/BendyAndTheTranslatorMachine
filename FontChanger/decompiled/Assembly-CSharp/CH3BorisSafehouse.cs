using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020000A0 RID: 160
public class CH3BorisSafehouse : TMGMonoBehaviour
{
	// Token: 0x14000011 RID: 17
	// (add) Token: 0x06000767 RID: 1895 RVA: 0x0003085C File Offset: 0x0002EA5C
	// (remove) Token: 0x06000768 RID: 1896 RVA: 0x00030894 File Offset: 0x0002EA94
	public event EventHandler OnToolboxPlaced;

	// Token: 0x06000769 RID: 1897 RVA: 0x000308C9 File Offset: 0x0002EAC9
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_ToolboxParent = this.m_Toolbox.parent;
		this.m_Animator.Play("Chair_Idle");
		this.m_Target = GameManager.Instance.Player.transform;
	}

	// Token: 0x0600076A RID: 1898 RVA: 0x00030908 File Offset: 0x0002EB08
	private void LateUpdate()
	{
		if (this.m_Target == null)
		{
			return;
		}
		if (Vector3.Distance(this.m_Target.position, base.transform.position) > 10f)
		{
			return;
		}
		this.m_Head.LookAt(this.m_Target);
		Quaternion quaternion = (this.m_Head.rotation *= Quaternion.Euler(this.m_HeadOffset));
		this.m_Head.rotation = Quaternion.Lerp(this.m_Head.rotation, quaternion, 0.1f * Time.deltaTime);
	}

	// Token: 0x0600076B RID: 1899 RVA: 0x000309A4 File Offset: 0x0002EBA4
	public void GetToolbox()
	{
		this.m_Animator.Play("Chair_GetToolbox");
		AnimationClip animationClip = this.m_Animator.runtimeAnimatorController.animationClips[1];
		animationClip.AddEvent(this.AddEvent("GrabToolbox", 0.6666667f));
		animationClip.AddEvent(this.AddEvent("PlaceToolbox", 2.3666666f));
	}

	// Token: 0x0600076C RID: 1900 RVA: 0x000309FE File Offset: 0x0002EBFE
	private AnimationEvent AddEvent(string functionName, float time)
	{
		return new AnimationEvent
		{
			functionName = functionName,
			time = time,
			objectReferenceParameter = this
		};
	}

	// Token: 0x0600076D RID: 1901 RVA: 0x00030A1A File Offset: 0x0002EC1A
	public void GrabToolbox()
	{
		this.m_Toolbox.SetParent(this.m_Hand);
		this.m_Toolbox.localPosition = Vector3.zero;
		this.m_Toolbox.localEulerAngles = Vector3.zero;
	}

	// Token: 0x0600076E RID: 1902 RVA: 0x00030A50 File Offset: 0x0002EC50
	public void PlaceToolbox()
	{
		this.m_Toolbox.SetParent(this.m_ToolboxParent);
		this.m_Toolbox.position = this.m_Table.position;
		this.m_Toolbox.eulerAngles = this.m_Table.eulerAngles;
		this.OnToolboxPlaced.Send(this);
	}

	// Token: 0x0600076F RID: 1903 RVA: 0x00030AA6 File Offset: 0x0002ECA6
	public void GetUp()
	{
		this.m_Animator.Play("Chair_GetUp");
		this.m_Animator.runtimeAnimatorController.animationClips[2].AddEvent(this.AddEvent("EnableBorisPathing", 2f));
	}

	// Token: 0x06000770 RID: 1904 RVA: 0x00030ADF File Offset: 0x0002ECDF
	private void EnableBorisPathing()
	{
		base.transform.position = this.m_GetUp.position;
	}

	// Token: 0x06000771 RID: 1905 RVA: 0x00030AF7 File Offset: 0x0002ECF7
	protected override void OnDisposed()
	{
		this.OnToolboxPlaced = null;
		base.OnDisposed();
	}

	// Token: 0x040006AC RID: 1708
	private const string CHAIR_GET_TOOLBOX = "Chair_GetToolbox";

	// Token: 0x040006AD RID: 1709
	private const string CHAIR_GET_UP = "Chair_GetUp";

	// Token: 0x040006AE RID: 1710
	private const string CHAIR_IDLE = "Chair_Idle";

	// Token: 0x040006AF RID: 1711
	[Header("Transforms")]
	[SerializeField]
	private Transform m_Head;

	// Token: 0x040006B0 RID: 1712
	[SerializeField]
	private Vector3 m_HeadOffset;

	// Token: 0x040006B1 RID: 1713
	[SerializeField]
	private Animator m_Animator;

	// Token: 0x040006B2 RID: 1714
	[SerializeField]
	private Transform m_Toolbox;

	// Token: 0x040006B3 RID: 1715
	[SerializeField]
	private Transform m_Hand;

	// Token: 0x040006B4 RID: 1716
	[SerializeField]
	private Transform m_Table;

	// Token: 0x040006B5 RID: 1717
	[SerializeField]
	private Transform m_GetUp;

	// Token: 0x040006B6 RID: 1718
	private Transform m_ToolboxParent;

	// Token: 0x040006B7 RID: 1719
	private Transform m_Target;

	// Token: 0x040006B8 RID: 1720
	private bool m_IsLooking;
}

using System;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x020001BB RID: 443
public class PoolBall : TMGMonoBehaviour
{
	// Token: 0x06001378 RID: 4984 RVA: 0x0006B712 File Offset: 0x00069912
	public override void Init()
	{
		base.Init();
		this.m_RigidBody = base.GetComponent<Rigidbody>();
		this.m_Interactable = base.GetComponent<Interactable>();
		this.m_Interactable.OnInteracted += this.HandleBallInteracted;
	}

	// Token: 0x06001379 RID: 4985 RVA: 0x0006B749 File Offset: 0x00069949
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_AudioSwitch = base.GetComponentInChildren<S13ObjectSimple>();
	}

	// Token: 0x0600137A RID: 4986 RVA: 0x0006B760 File Offset: 0x00069960
	public void HandleBallInteracted(object sender, EventArgs e)
	{
		this.m_RigidBody.AddForce(GameManager.Instance.Player.transform.forward * 1200f);
		this.m_RigidBody.AddRelativeTorque(GameManager.Instance.Player.transform.forward);
		this.m_AudioSwitch.Play();
	}

	// Token: 0x0600137B RID: 4987 RVA: 0x0006B7C0 File Offset: 0x000699C0
	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.tag == "Pocket")
		{
			base.gameObject.SetActive(false);
			return;
		}
		if (collision.gameObject.GetComponent<PoolBall>() && collision.relativeVelocity.magnitude > 15f)
		{
			this.m_AudioSwitch.Play();
		}
	}

	// Token: 0x04001264 RID: 4708
	private Rigidbody m_RigidBody;

	// Token: 0x04001265 RID: 4709
	private Interactable m_Interactable;

	// Token: 0x04001266 RID: 4710
	private S13ObjectSimple m_AudioSwitch;
}

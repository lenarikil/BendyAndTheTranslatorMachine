using System;
using System.Collections;
using TMG.Core;
using UnityEngine;

// Token: 0x0200010B RID: 267
public class CH5SoupBowl : TMGMonoBehaviour
{
	// Token: 0x06000CEB RID: 3307 RVA: 0x000507EF File Offset: 0x0004E9EF
	public override void Init()
	{
		base.Init();
		this.m_Full.SetActive(true);
		this.m_Empty.SetActive(false);
		this.m_Rigidbody = base.GetComponent<Rigidbody>();
	}

	// Token: 0x06000CEC RID: 3308 RVA: 0x0005081C File Offset: 0x0004EA1C
	public void AddForce()
	{
		Vector3 vector = (-base.transform.forward + -base.transform.right) * 10f;
		this.m_Rigidbody.AddForce(vector, ForceMode.Impulse);
	}

	// Token: 0x06000CED RID: 3309 RVA: 0x00050866 File Offset: 0x0004EA66
	private IEnumerator EmptyBowl()
	{
		yield return new WaitForSeconds(1f);
		while (GameManager.Instance.isPaused)
		{
			yield return null;
		}
		if (base.IsDisposed)
		{
			yield break;
		}
		this.m_Full.SetActive(false);
		this.m_Empty.SetActive(true);
		yield break;
	}

	// Token: 0x06000CEE RID: 3310 RVA: 0x00050875 File Offset: 0x0004EA75
	protected override void OnDisposed()
	{
		this.m_Rigidbody = null;
		base.OnDisposed();
	}

	// Token: 0x04000B5E RID: 2910
	[SerializeField]
	private GameObject m_Full;

	// Token: 0x04000B5F RID: 2911
	[SerializeField]
	private GameObject m_Empty;

	// Token: 0x04000B60 RID: 2912
	private Rigidbody m_Rigidbody;
}

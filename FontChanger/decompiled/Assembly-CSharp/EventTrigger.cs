using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020001DB RID: 475
[RequireComponent(typeof(BoxCollider))]
public class EventTrigger : TMGMonoBehaviour
{
	// Token: 0x140000A1 RID: 161
	// (add) Token: 0x06001427 RID: 5159 RVA: 0x0006DCE4 File Offset: 0x0006BEE4
	// (remove) Token: 0x06001428 RID: 5160 RVA: 0x0006DD1C File Offset: 0x0006BF1C
	public event EventHandler OnEnter;

	// Token: 0x140000A2 RID: 162
	// (add) Token: 0x06001429 RID: 5161 RVA: 0x0006DD54 File Offset: 0x0006BF54
	// (remove) Token: 0x0600142A RID: 5162 RVA: 0x0006DD8C File Offset: 0x0006BF8C
	public event EventHandler OnExit;

	// Token: 0x17000172 RID: 370
	// (get) Token: 0x0600142B RID: 5163 RVA: 0x0006DDC1 File Offset: 0x0006BFC1
	// (set) Token: 0x0600142C RID: 5164 RVA: 0x0006DDC9 File Offset: 0x0006BFC9
	public bool IsTriggered { get; private set; }

	// Token: 0x0600142D RID: 5165 RVA: 0x0006DDD2 File Offset: 0x0006BFD2
	public override void Init()
	{
		base.Init();
		base.gameObject.layer = LayerMask.NameToLayer("EventTrigger");
		this.ActualGetCollider();
	}

	// Token: 0x0600142E RID: 5166 RVA: 0x0006DDF5 File Offset: 0x0006BFF5
	private void GetCollider()
	{
		this.ActualGetCollider();
		if (this.m_Collider)
		{
			this.m_Collider.isTrigger = true;
		}
	}

	// Token: 0x0600142F RID: 5167 RVA: 0x0006DE16 File Offset: 0x0006C016
	private void ActualGetCollider()
	{
		this.m_Collider = base.GetComponent<Collider>();
		if (this.m_Collider)
		{
			this.m_Collider.enabled = this.m_IsActive;
		}
	}

	// Token: 0x06001430 RID: 5168 RVA: 0x0006DE44 File Offset: 0x0006C044
	public void SetActive(bool active)
	{
		if (this.m_Collider)
		{
			Collider collider = this.m_Collider;
			this.m_IsActive = active;
			collider.enabled = active;
		}
	}

	// Token: 0x06001431 RID: 5169 RVA: 0x0006DE73 File Offset: 0x0006C073
	public void ResetTrigger()
	{
		this.IsTriggered = false;
	}

	// Token: 0x06001432 RID: 5170 RVA: 0x0006DE7C File Offset: 0x0006C07C
	private void OnTriggerEnter(Collider col)
	{
		if (!this.m_OnEnter || !this.m_IsActive || this.IsTriggered)
		{
			return;
		}
		this.ActualTriggerEnter(col);
	}

	// Token: 0x06001433 RID: 5171 RVA: 0x0006DE9E File Offset: 0x0006C09E
	private void OnTriggerStay(Collider col)
	{
		if (!this.m_OnStay || !this.m_IsActive || this.IsTriggered)
		{
			return;
		}
		this.ActualTriggerEnter(col);
	}

	// Token: 0x06001434 RID: 5172 RVA: 0x0006DEC0 File Offset: 0x0006C0C0
	private void ActualTriggerEnter(Collider col)
	{
		string text = (this.m_UseAi ? "Ai" : "Player");
		if (col.CompareTag(text))
		{
			this.IsTriggered = true;
			this.OnEnter.Send(this);
			if (this.m_IsSingleTrigger)
			{
				base.Dispose();
			}
		}
	}

	// Token: 0x06001435 RID: 5173 RVA: 0x0006DF0C File Offset: 0x0006C10C
	private void OnTriggerExit(Collider col)
	{
		if (!this.m_OnExit || !this.m_IsActive || !this.IsTriggered)
		{
			return;
		}
		string text = (this.m_UseAi ? "Ai" : "Player");
		if (col.CompareTag(text))
		{
			this.IsTriggered = false;
			this.OnExit.Send(this);
		}
	}

	// Token: 0x06001436 RID: 5174 RVA: 0x0006DF63 File Offset: 0x0006C163
	public override void OnDisable()
	{
		base.OnDisable();
	}

	// Token: 0x040012DF RID: 4831
	[Header("Trigger Type")]
	[SerializeField]
	private bool m_OnStay = true;

	// Token: 0x040012E0 RID: 4832
	[SerializeField]
	private bool m_OnEnter;

	// Token: 0x040012E1 RID: 4833
	[Header("Trigger Options")]
	[SerializeField]
	private bool m_IsActive = true;

	// Token: 0x040012E2 RID: 4834
	[SerializeField]
	private bool m_IsSingleTrigger = true;

	// Token: 0x040012E3 RID: 4835
	[SerializeField]
	private bool m_OnExit;

	// Token: 0x040012E4 RID: 4836
	[Header("Collider Type")]
	[SerializeField]
	private bool m_UseAi;

	// Token: 0x040012E6 RID: 4838
	private Collider m_Collider;
}

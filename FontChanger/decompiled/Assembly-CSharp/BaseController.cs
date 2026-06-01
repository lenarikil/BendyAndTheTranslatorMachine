using System;
using TMG.Core;

// Token: 0x0200014B RID: 331
public abstract class BaseController : TMGMonoBehaviour
{
	// Token: 0x14000074 RID: 116
	// (add) Token: 0x06001033 RID: 4147 RVA: 0x0005D590 File Offset: 0x0005B790
	// (remove) Token: 0x06001034 RID: 4148 RVA: 0x0005D5C8 File Offset: 0x0005B7C8
	public event EventHandler OnComplete;

	// Token: 0x1700013D RID: 317
	// (get) Token: 0x06001035 RID: 4149 RVA: 0x0005D5FD File Offset: 0x0005B7FD
	// (set) Token: 0x06001036 RID: 4150 RVA: 0x0005D605 File Offset: 0x0005B805
	public bool IsComplete { get; private set; }

	// Token: 0x06001037 RID: 4151 RVA: 0x0005D60E File Offset: 0x0005B80E
	public virtual void Activate()
	{
	}

	// Token: 0x06001038 RID: 4152 RVA: 0x0005D610 File Offset: 0x0005B810
	public override void Init()
	{
		base.Init();
		this.m_IsComponent = true;
	}

	// Token: 0x06001039 RID: 4153 RVA: 0x0005D61F File Offset: 0x0005B81F
	protected void SendOnComplete()
	{
		this.IsComplete = true;
		this.OnComplete.Send(this);
	}

	// Token: 0x0600103A RID: 4154 RVA: 0x0005D634 File Offset: 0x0005B834
	protected override void OnDisposed()
	{
		this.OnComplete = null;
		base.OnDisposed();
	}

	// Token: 0x04000DA3 RID: 3491
	protected bool m_IsActive;
}

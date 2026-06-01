using System;
using Ai;
using TMG.Core;

// Token: 0x02000140 RID: 320
public class AnimationEventController : TMGMonoBehaviour
{
	// Token: 0x17000124 RID: 292
	// (get) Token: 0x06000F93 RID: 3987 RVA: 0x0005B25C File Offset: 0x0005945C
	// (set) Token: 0x06000F94 RID: 3988 RVA: 0x0005B264 File Offset: 0x00059464
	public BaseAiController BaseAi { get; private set; }

	// Token: 0x17000125 RID: 293
	// (get) Token: 0x06000F95 RID: 3989 RVA: 0x0005B26D File Offset: 0x0005946D
	// (set) Token: 0x06000F96 RID: 3990 RVA: 0x0005B275 File Offset: 0x00059475
	public SwollenSearcherAi swollenAI { get; private set; }

	// Token: 0x17000126 RID: 294
	// (get) Token: 0x06000F97 RID: 3991 RVA: 0x0005B27E File Offset: 0x0005947E
	// (set) Token: 0x06000F98 RID: 3992 RVA: 0x0005B286 File Offset: 0x00059486
	public CH5BendyHandChase BendyHand { get; private set; }

	// Token: 0x06000F99 RID: 3993 RVA: 0x0005B28F File Offset: 0x0005948F
	public void SetReference(SwollenSearcherAi reference)
	{
		this.swollenAI = reference;
	}

	// Token: 0x06000F9A RID: 3994 RVA: 0x0005B298 File Offset: 0x00059498
	public void SetReference(BaseAiController reference)
	{
		this.BaseAi = reference;
	}

	// Token: 0x06000F9B RID: 3995 RVA: 0x0005B2A1 File Offset: 0x000594A1
	public void SetReference(CH5BendyHandChase reference)
	{
		this.BendyHand = reference;
	}

	// Token: 0x06000F9C RID: 3996 RVA: 0x0005B2AA File Offset: 0x000594AA
	public void Init(BaseAiController baseAi)
	{
		this.BaseAi = baseAi;
	}

	// Token: 0x06000F9D RID: 3997 RVA: 0x0005B2B3 File Offset: 0x000594B3
	public void AttackTarget()
	{
		this.BaseAi.AttackTarget();
	}

	// Token: 0x06000F9E RID: 3998 RVA: 0x0005B2C0 File Offset: 0x000594C0
	public void ResetBorisMovement()
	{
		GameManager.Instance.CharacterManager.Boris.ResetMovement();
	}

	// Token: 0x06000F9F RID: 3999 RVA: 0x0005B2D6 File Offset: 0x000594D6
	public void SwollenSearcherHide()
	{
		this.swollenAI.HideOnComplete();
	}

	// Token: 0x06000FA0 RID: 4000 RVA: 0x0005B2E3 File Offset: 0x000594E3
	public void BendyHandSlap()
	{
		this.BendyHand.CheckForAndKillPlayer();
	}

	// Token: 0x06000FA1 RID: 4001 RVA: 0x0005B2F0 File Offset: 0x000594F0
	public void BendyHandSlapOnComplete()
	{
		this.BendyHand.BendyHandSlapOnComplete();
	}
}

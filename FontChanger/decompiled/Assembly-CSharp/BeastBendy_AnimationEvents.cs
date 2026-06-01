using System;
using UnityEngine;

// Token: 0x0200012B RID: 299
public class BeastBendy_AnimationEvents : MonoBehaviour
{
	// Token: 0x06000E46 RID: 3654 RVA: 0x00054FC1 File Offset: 0x000531C1
	public void Stomp()
	{
		if (this.BeastBendy)
		{
			this.BeastBendy.ApplyShake(1f);
		}
	}

	// Token: 0x06000E47 RID: 3655 RVA: 0x00054FE0 File Offset: 0x000531E0
	public void DoAttack()
	{
		if (this.BeastBendy)
		{
			this.BeastBendy.AttackTarget(this.BeastBendy.transform.forward * 5f, 4f, false);
		}
	}

	// Token: 0x06000E48 RID: 3656 RVA: 0x0005501A File Offset: 0x0005321A
	public void ChargeStomp()
	{
		if (this.ChargeBendy)
		{
			this.ChargeBendy.ApplyShake(1f);
		}
	}

	// Token: 0x04000C47 RID: 3143
	public BeastBendy_Ai BeastBendy;

	// Token: 0x04000C48 RID: 3144
	public Ch5BeastBendyChargeController ChargeBendy;
}

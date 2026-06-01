using System;
using UnityEngine;

namespace Ai
{
	// Token: 0x0200022E RID: 558
	public class FisherAi : ButcherGangAi
	{
		// Token: 0x0600178F RID: 6031 RVA: 0x0007D5A3 File Offset: 0x0007B7A3
		public void ThickInkSetActive(bool active)
		{
			this.m_ThickInk.SetActive(active);
		}

		// Token: 0x06001790 RID: 6032 RVA: 0x0007D5B1 File Offset: 0x0007B7B1
		public override void Activate()
		{
			base.Activate();
		}

		// Token: 0x06001791 RID: 6033 RVA: 0x0007D5B9 File Offset: 0x0007B7B9
		protected override void T_Inactive()
		{
			base.T_Inactive();
		}

		// Token: 0x06001792 RID: 6034 RVA: 0x0007D5C1 File Offset: 0x0007B7C1
		protected override void T_DistanceActivation()
		{
			base.T_DistanceActivation();
		}

		// Token: 0x06001793 RID: 6035 RVA: 0x0007D5C9 File Offset: 0x0007B7C9
		protected override void T_EnterActivate()
		{
			base.T_EnterActivate();
		}

		// Token: 0x06001794 RID: 6036 RVA: 0x0007D5D1 File Offset: 0x0007B7D1
		protected override void T_Activate()
		{
			base.T_Activate();
		}

		// Token: 0x06001795 RID: 6037 RVA: 0x0007D5D9 File Offset: 0x0007B7D9
		protected override void T_Idle()
		{
			base.T_Idle();
		}

		// Token: 0x06001796 RID: 6038 RVA: 0x0007D5E1 File Offset: 0x0007B7E1
		protected override void T_UseWaypoints()
		{
			base.T_UseWaypoints();
		}

		// Token: 0x06001797 RID: 6039 RVA: 0x0007D5E9 File Offset: 0x0007B7E9
		protected override void T_MoveToPoint()
		{
			base.T_MoveToPoint();
		}

		// Token: 0x06001798 RID: 6040 RVA: 0x0007D5F1 File Offset: 0x0007B7F1
		protected override void T_Hit()
		{
			base.T_Hit();
		}

		// Token: 0x06001799 RID: 6041 RVA: 0x0007D5F9 File Offset: 0x0007B7F9
		protected override void T_Retreat()
		{
			base.T_Retreat();
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x0007D601 File Offset: 0x0007B801
		protected override void T_EnterDie()
		{
			base.T_EnterDie();
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x0007D609 File Offset: 0x0007B809
		protected override void T_Die()
		{
			base.T_Die();
		}

		// Token: 0x0600179C RID: 6044 RVA: 0x0007D611 File Offset: 0x0007B811
		protected override void T_PlaySingleAnimation()
		{
			base.T_PlaySingleAnimation();
		}

		// Token: 0x0600179D RID: 6045 RVA: 0x0007D619 File Offset: 0x0007B819
		protected override void T_EnterAttack()
		{
			base.T_EnterAttack();
		}

		// Token: 0x0600179E RID: 6046 RVA: 0x0007D621 File Offset: 0x0007B821
		public override void AttackTarget()
		{
			base.AttackTarget();
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x0007D629 File Offset: 0x0007B829
		protected override void T_Attack()
		{
			base.T_Attack();
		}

		// Token: 0x060017A0 RID: 6048 RVA: 0x0007D631 File Offset: 0x0007B831
		protected override void T_Wait()
		{
			base.T_Wait();
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x0007D639 File Offset: 0x0007B839
		protected override void T_Follow()
		{
			base.T_Follow();
		}

		// Token: 0x04001575 RID: 5493
		[Header("<== PIPER OPTIONS ==>")]
		[SerializeField]
		private GameObject m_ThickInk;
	}
}

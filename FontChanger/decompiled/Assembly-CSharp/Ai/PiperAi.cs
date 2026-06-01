using System;
using UnityEngine;

namespace Ai
{
	// Token: 0x0200022F RID: 559
	public class PiperAi : ButcherGangAi
	{
		// Token: 0x060017A3 RID: 6051 RVA: 0x0007D649 File Offset: 0x0007B849
		public void GearSetActive(bool active)
		{
			this.m_Gear.SetActive(active);
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x0007D657 File Offset: 0x0007B857
		public override void Activate()
		{
			base.Activate();
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x0007D65F File Offset: 0x0007B85F
		protected override void T_Inactive()
		{
			base.T_Inactive();
		}

		// Token: 0x060017A6 RID: 6054 RVA: 0x0007D667 File Offset: 0x0007B867
		protected override void T_DistanceActivation()
		{
			base.T_DistanceActivation();
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x0007D66F File Offset: 0x0007B86F
		protected override void T_EnterActivate()
		{
			base.T_EnterActivate();
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x0007D677 File Offset: 0x0007B877
		protected override void T_Activate()
		{
			base.T_Activate();
		}

		// Token: 0x060017A9 RID: 6057 RVA: 0x0007D67F File Offset: 0x0007B87F
		protected override void T_Idle()
		{
			base.T_Idle();
		}

		// Token: 0x060017AA RID: 6058 RVA: 0x0007D687 File Offset: 0x0007B887
		protected override void T_UseWaypoints()
		{
			base.T_UseWaypoints();
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x0007D68F File Offset: 0x0007B88F
		protected override void T_MoveToPoint()
		{
			base.T_MoveToPoint();
		}

		// Token: 0x060017AC RID: 6060 RVA: 0x0007D697 File Offset: 0x0007B897
		protected override void T_Hit()
		{
			base.T_Hit();
		}

		// Token: 0x060017AD RID: 6061 RVA: 0x0007D69F File Offset: 0x0007B89F
		protected override void T_Retreat()
		{
			base.T_Retreat();
		}

		// Token: 0x060017AE RID: 6062 RVA: 0x0007D6A7 File Offset: 0x0007B8A7
		protected override void T_EnterDie()
		{
			base.T_EnterDie();
		}

		// Token: 0x060017AF RID: 6063 RVA: 0x0007D6AF File Offset: 0x0007B8AF
		protected override void T_Die()
		{
			base.T_Die();
		}

		// Token: 0x060017B0 RID: 6064 RVA: 0x0007D6B7 File Offset: 0x0007B8B7
		protected override void T_PlaySingleAnimation()
		{
			base.T_PlaySingleAnimation();
		}

		// Token: 0x060017B1 RID: 6065 RVA: 0x0007D6BF File Offset: 0x0007B8BF
		protected override void T_EnterAttack()
		{
			base.T_EnterAttack();
		}

		// Token: 0x060017B2 RID: 6066 RVA: 0x0007D6C7 File Offset: 0x0007B8C7
		public override void AttackTarget()
		{
			base.AttackTarget();
		}

		// Token: 0x060017B3 RID: 6067 RVA: 0x0007D6CF File Offset: 0x0007B8CF
		protected override void T_Attack()
		{
			base.T_Attack();
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x0007D6D7 File Offset: 0x0007B8D7
		protected override void T_Wait()
		{
			base.T_Wait();
		}

		// Token: 0x060017B5 RID: 6069 RVA: 0x0007D6DF File Offset: 0x0007B8DF
		protected override void T_Follow()
		{
			base.T_Follow();
		}

		// Token: 0x04001576 RID: 5494
		[Header("<== PIPER OPTIONS ==>")]
		[SerializeField]
		private GameObject m_Gear;
	}
}

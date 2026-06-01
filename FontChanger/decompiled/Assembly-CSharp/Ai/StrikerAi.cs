using System;
using UnityEngine;

namespace Ai
{
	// Token: 0x02000232 RID: 562
	public class StrikerAi : ButcherGangAi
	{
		// Token: 0x060017D5 RID: 6101 RVA: 0x0007E19C File Offset: 0x0007C39C
		public void PowerCoreSetActive(bool active)
		{
			this.m_PowerCore.SetActive(active);
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x0007E1AA File Offset: 0x0007C3AA
		public override void Activate()
		{
			base.Activate();
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x0007E1B2 File Offset: 0x0007C3B2
		protected override void T_Inactive()
		{
			base.T_Inactive();
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x0007E1BA File Offset: 0x0007C3BA
		protected override void T_DistanceActivation()
		{
			base.T_DistanceActivation();
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x0007E1C2 File Offset: 0x0007C3C2
		protected override void T_EnterActivate()
		{
			base.T_EnterActivate();
		}

		// Token: 0x060017DA RID: 6106 RVA: 0x0007E1CA File Offset: 0x0007C3CA
		protected override void T_Activate()
		{
			base.T_Activate();
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x0007E1D2 File Offset: 0x0007C3D2
		protected override void T_Idle()
		{
			base.T_Idle();
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x0007E1DA File Offset: 0x0007C3DA
		protected override void T_UseWaypoints()
		{
			base.T_UseWaypoints();
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x0007E1E2 File Offset: 0x0007C3E2
		protected override void T_MoveToPoint()
		{
			base.T_MoveToPoint();
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x0007E1EA File Offset: 0x0007C3EA
		protected override void T_Hit()
		{
			base.T_Hit();
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x0007E1F2 File Offset: 0x0007C3F2
		protected override void T_Retreat()
		{
			base.T_Retreat();
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x0007E1FA File Offset: 0x0007C3FA
		protected override void T_EnterDie()
		{
			base.T_EnterDie();
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x0007E202 File Offset: 0x0007C402
		protected override void T_Die()
		{
			base.T_Die();
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x0007E20A File Offset: 0x0007C40A
		protected override void T_PlaySingleAnimation()
		{
			base.T_PlaySingleAnimation();
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x0007E212 File Offset: 0x0007C412
		protected override void T_EnterAttack()
		{
			base.T_EnterAttack();
		}

		// Token: 0x060017E4 RID: 6116 RVA: 0x0007E21A File Offset: 0x0007C41A
		public override void AttackTarget()
		{
			base.AttackTarget();
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x0007E222 File Offset: 0x0007C422
		protected override void T_Attack()
		{
			base.T_Attack();
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x0007E22A File Offset: 0x0007C42A
		protected override void T_Wait()
		{
			base.T_Wait();
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x0007E232 File Offset: 0x0007C432
		protected override void T_Follow()
		{
			base.T_Follow();
		}

		// Token: 0x04001593 RID: 5523
		[Header("<== STRIKER OPTIONS ==>")]
		[SerializeField]
		private GameObject m_PowerCore;
	}
}

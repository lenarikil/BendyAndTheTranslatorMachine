using System;
using TMG.Core;

namespace Ai
{
	// Token: 0x0200022B RID: 555
	public abstract class AiThoughtMachineBehaviour : TMGMonoBehaviour
	{
		// Token: 0x06001702 RID: 5890 RVA: 0x0007AD99 File Offset: 0x00078F99
		public virtual void Activate()
		{
		}

		// Token: 0x06001703 RID: 5891 RVA: 0x0007AD9B File Offset: 0x00078F9B
		protected virtual void T_EnterInactive()
		{
		}

		// Token: 0x06001704 RID: 5892 RVA: 0x0007AD9D File Offset: 0x00078F9D
		protected virtual void T_Inactive()
		{
		}

		// Token: 0x06001705 RID: 5893 RVA: 0x0007AD9F File Offset: 0x00078F9F
		protected virtual void T_EnterDistanceActivation()
		{
		}

		// Token: 0x06001706 RID: 5894 RVA: 0x0007ADA1 File Offset: 0x00078FA1
		protected virtual void T_DistanceActivation()
		{
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x0007ADA3 File Offset: 0x00078FA3
		protected virtual void T_EnterActivate()
		{
		}

		// Token: 0x06001708 RID: 5896 RVA: 0x0007ADA5 File Offset: 0x00078FA5
		protected virtual void T_Activate()
		{
		}

		// Token: 0x06001709 RID: 5897 RVA: 0x0007ADA7 File Offset: 0x00078FA7
		protected virtual void T_EnterIdle()
		{
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x0007ADA9 File Offset: 0x00078FA9
		protected virtual void T_Idle()
		{
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x0007ADAB File Offset: 0x00078FAB
		protected virtual void T_EnterUseWaypoints()
		{
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x0007ADAD File Offset: 0x00078FAD
		protected virtual void T_UseWaypoints()
		{
		}

		// Token: 0x0600170D RID: 5901 RVA: 0x0007ADAF File Offset: 0x00078FAF
		protected virtual void T_EnterMoveToPoint()
		{
		}

		// Token: 0x0600170E RID: 5902 RVA: 0x0007ADB1 File Offset: 0x00078FB1
		protected virtual void T_MoveToPoint()
		{
		}

		// Token: 0x0600170F RID: 5903 RVA: 0x0007ADB3 File Offset: 0x00078FB3
		protected virtual void T_EnterHit()
		{
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x0007ADB5 File Offset: 0x00078FB5
		protected virtual void T_Hit()
		{
		}

		// Token: 0x06001711 RID: 5905 RVA: 0x0007ADB7 File Offset: 0x00078FB7
		protected virtual void T_EnterRetreat()
		{
		}

		// Token: 0x06001712 RID: 5906 RVA: 0x0007ADB9 File Offset: 0x00078FB9
		protected virtual void T_Retreat()
		{
		}

		// Token: 0x06001713 RID: 5907 RVA: 0x0007ADBB File Offset: 0x00078FBB
		protected virtual void T_EnterDie()
		{
		}

		// Token: 0x06001714 RID: 5908 RVA: 0x0007ADBD File Offset: 0x00078FBD
		protected virtual void T_Die()
		{
		}

		// Token: 0x06001715 RID: 5909 RVA: 0x0007ADBF File Offset: 0x00078FBF
		protected virtual void T_EnterPlaySingleAnimation()
		{
		}

		// Token: 0x06001716 RID: 5910 RVA: 0x0007ADC1 File Offset: 0x00078FC1
		protected virtual void T_PlaySingleAnimation()
		{
		}

		// Token: 0x06001717 RID: 5911 RVA: 0x0007ADC3 File Offset: 0x00078FC3
		protected virtual void T_EnterAttack()
		{
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x0007ADC5 File Offset: 0x00078FC5
		protected virtual void T_Attack()
		{
		}

		// Token: 0x06001719 RID: 5913 RVA: 0x0007ADC7 File Offset: 0x00078FC7
		protected virtual void T_EnterWait()
		{
		}

		// Token: 0x0600171A RID: 5914 RVA: 0x0007ADC9 File Offset: 0x00078FC9
		protected virtual void T_Wait()
		{
		}

		// Token: 0x0600171B RID: 5915 RVA: 0x0007ADCB File Offset: 0x00078FCB
		protected virtual void T_EnterFollow()
		{
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x0007ADCD File Offset: 0x00078FCD
		protected virtual void T_Follow()
		{
		}

		// Token: 0x0600171D RID: 5917 RVA: 0x0007ADCF File Offset: 0x00078FCF
		protected override void OnDisposed()
		{
			base.OnDisposed();
		}
	}
}

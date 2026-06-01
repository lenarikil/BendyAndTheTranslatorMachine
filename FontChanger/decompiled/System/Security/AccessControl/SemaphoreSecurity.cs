using System;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x02000291 RID: 657
	[ComVisible(false)]
	public sealed class SemaphoreSecurity : NativeObjectSecurity
	{
		// Token: 0x060014B3 RID: 5299 RVA: 0x00054402 File Offset: 0x00052602
		public SemaphoreSecurity()
			: base(false, ResourceType.KernelObject)
		{
		}

		// Token: 0x060014B4 RID: 5300 RVA: 0x0005440C File Offset: 0x0005260C
		public SemaphoreSecurity(string name, AccessControlSections includeSections)
			: base(false, ResourceType.KernelObject, name, includeSections)
		{
		}

		// Token: 0x060014B5 RID: 5301 RVA: 0x00054418 File Offset: 0x00052618
		internal SemaphoreSecurity(SafeHandle handle, AccessControlSections includeSections)
			: base(false, ResourceType.KernelObject, handle, includeSections)
		{
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x060014B6 RID: 5302 RVA: 0x00054424 File Offset: 0x00052624
		public override Type AccessRightType
		{
			get
			{
				return typeof(SemaphoreRights);
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x060014B7 RID: 5303 RVA: 0x00054430 File Offset: 0x00052630
		public override Type AccessRuleType
		{
			get
			{
				return typeof(SemaphoreAccessRule);
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x060014B8 RID: 5304 RVA: 0x0005443C File Offset: 0x0005263C
		public override Type AuditRuleType
		{
			get
			{
				return typeof(SemaphoreAuditRule);
			}
		}

		// Token: 0x060014B9 RID: 5305 RVA: 0x00054448 File Offset: 0x00052648
		public override AccessRule AccessRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
		{
			return new SemaphoreAccessRule(identityReference, (SemaphoreRights)accessMask, type);
		}

		// Token: 0x060014BA RID: 5306 RVA: 0x00054453 File Offset: 0x00052653
		public void AddAccessRule(SemaphoreAccessRule rule)
		{
			base.AddAccessRule(rule);
		}

		// Token: 0x060014BB RID: 5307 RVA: 0x0005445C File Offset: 0x0005265C
		public bool RemoveAccessRule(SemaphoreAccessRule rule)
		{
			return base.RemoveAccessRule(rule);
		}

		// Token: 0x060014BC RID: 5308 RVA: 0x00054465 File Offset: 0x00052665
		public void RemoveAccessRuleAll(SemaphoreAccessRule rule)
		{
			base.RemoveAccessRuleAll(rule);
		}

		// Token: 0x060014BD RID: 5309 RVA: 0x0005446E File Offset: 0x0005266E
		public void RemoveAccessRuleSpecific(SemaphoreAccessRule rule)
		{
			base.RemoveAccessRuleSpecific(rule);
		}

		// Token: 0x060014BE RID: 5310 RVA: 0x00054477 File Offset: 0x00052677
		public void ResetAccessRule(SemaphoreAccessRule rule)
		{
			base.ResetAccessRule(rule);
		}

		// Token: 0x060014BF RID: 5311 RVA: 0x00054480 File Offset: 0x00052680
		public void SetAccessRule(SemaphoreAccessRule rule)
		{
			base.SetAccessRule(rule);
		}

		// Token: 0x060014C0 RID: 5312 RVA: 0x00054489 File Offset: 0x00052689
		public override AuditRule AuditRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
		{
			return new SemaphoreAuditRule(identityReference, (SemaphoreRights)accessMask, flags);
		}

		// Token: 0x060014C1 RID: 5313 RVA: 0x00054494 File Offset: 0x00052694
		public void AddAuditRule(SemaphoreAuditRule rule)
		{
			base.AddAuditRule(rule);
		}

		// Token: 0x060014C2 RID: 5314 RVA: 0x0005449D File Offset: 0x0005269D
		public bool RemoveAuditRule(SemaphoreAuditRule rule)
		{
			return base.RemoveAuditRule(rule);
		}

		// Token: 0x060014C3 RID: 5315 RVA: 0x000544A6 File Offset: 0x000526A6
		public void RemoveAuditRuleAll(SemaphoreAuditRule rule)
		{
			base.RemoveAuditRuleAll(rule);
		}

		// Token: 0x060014C4 RID: 5316 RVA: 0x000544AF File Offset: 0x000526AF
		public void RemoveAuditRuleSpecific(SemaphoreAuditRule rule)
		{
			base.RemoveAuditRuleSpecific(rule);
		}

		// Token: 0x060014C5 RID: 5317 RVA: 0x000544B8 File Offset: 0x000526B8
		public void SetAuditRule(SemaphoreAuditRule rule)
		{
			base.SetAuditRule(rule);
		}

		// Token: 0x060014C6 RID: 5318 RVA: 0x000544C4 File Offset: 0x000526C4
		internal void Persist(SafeHandle handle)
		{
			base.WriteLock();
			try
			{
				base.Persist(handle, (base.AccessRulesModified ? AccessControlSections.Access : AccessControlSections.None) | (base.AuditRulesModified ? AccessControlSections.Audit : AccessControlSections.None) | (base.OwnerModified ? AccessControlSections.Owner : AccessControlSections.None) | (base.GroupModified ? AccessControlSections.Group : AccessControlSections.None), null);
			}
			finally
			{
				base.WriteUnlock();
			}
		}
	}
}

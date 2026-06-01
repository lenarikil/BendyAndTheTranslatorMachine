using System;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x0200048F RID: 1167
	public readonly struct MemberRelationship
	{
		// Token: 0x06002546 RID: 9542 RVA: 0x0008318E File Offset: 0x0008138E
		public MemberRelationship(object owner, MemberDescriptor member)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			if (member == null)
			{
				throw new ArgumentNullException("member");
			}
			this.Owner = owner;
			this.Member = member;
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06002547 RID: 9543 RVA: 0x000831BA File Offset: 0x000813BA
		public bool IsEmpty
		{
			get
			{
				return this.Owner == null;
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06002548 RID: 9544 RVA: 0x000831C5 File Offset: 0x000813C5
		public MemberDescriptor Member { get; }

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06002549 RID: 9545 RVA: 0x000831CD File Offset: 0x000813CD
		public object Owner { get; }

		// Token: 0x0600254A RID: 9546 RVA: 0x000831D8 File Offset: 0x000813D8
		public override bool Equals(object obj)
		{
			if (!(obj is MemberRelationship))
			{
				return false;
			}
			MemberRelationship memberRelationship = (MemberRelationship)obj;
			return memberRelationship.Owner == this.Owner && memberRelationship.Member == this.Member;
		}

		// Token: 0x0600254B RID: 9547 RVA: 0x00083216 File Offset: 0x00081416
		public override int GetHashCode()
		{
			if (this.Owner == null)
			{
				return base.GetHashCode();
			}
			return this.Owner.GetHashCode() ^ this.Member.GetHashCode();
		}

		// Token: 0x0600254C RID: 9548 RVA: 0x00083248 File Offset: 0x00081448
		public static bool operator ==(MemberRelationship left, MemberRelationship right)
		{
			return left.Owner == right.Owner && left.Member == right.Member;
		}

		// Token: 0x0600254D RID: 9549 RVA: 0x0008326C File Offset: 0x0008146C
		public static bool operator !=(MemberRelationship left, MemberRelationship right)
		{
			return !(left == right);
		}

		// Token: 0x0400149E RID: 5278
		public static readonly MemberRelationship Empty;
	}
}

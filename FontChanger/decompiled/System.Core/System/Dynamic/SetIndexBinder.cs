using System;
using System.Dynamic.Utils;

namespace System.Dynamic
{
	// Token: 0x0200031F RID: 799
	public abstract class SetIndexBinder : DynamicMetaObjectBinder
	{
		// Token: 0x0600180A RID: 6154 RVA: 0x0004FA7D File Offset: 0x0004DC7D
		protected SetIndexBinder(CallInfo callInfo)
		{
			ContractUtils.RequiresNotNull(callInfo, "callInfo");
			this.CallInfo = callInfo;
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x0600180B RID: 6155 RVA: 0x000374E6 File Offset: 0x000356E6
		public sealed override Type ReturnType
		{
			get
			{
				return typeof(object);
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x0600180C RID: 6156 RVA: 0x0004FA97 File Offset: 0x0004DC97
		public CallInfo CallInfo { get; }

		// Token: 0x0600180D RID: 6157 RVA: 0x0004FAA0 File Offset: 0x0004DCA0
		public sealed override DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args)
		{
			ContractUtils.RequiresNotNull(target, "target");
			ContractUtils.RequiresNotNull(args, "args");
			ContractUtils.Requires(args.Length >= 2, "args");
			DynamicMetaObject dynamicMetaObject = args[args.Length - 1];
			DynamicMetaObject[] array = args.RemoveLast<DynamicMetaObject>();
			ContractUtils.RequiresNotNull(dynamicMetaObject, "args");
			ContractUtils.RequiresNotNullItems<DynamicMetaObject>(array, "args");
			return target.BindSetIndex(this, array, dynamicMetaObject);
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x0600180E RID: 6158 RVA: 0x00007E1D File Offset: 0x0000601D
		internal sealed override bool IsStandardBinder
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x0004FB04 File Offset: 0x0004DD04
		public DynamicMetaObject FallbackSetIndex(DynamicMetaObject target, DynamicMetaObject[] indexes, DynamicMetaObject value)
		{
			return this.FallbackSetIndex(target, indexes, value, null);
		}

		// Token: 0x06001810 RID: 6160
		public abstract DynamicMetaObject FallbackSetIndex(DynamicMetaObject target, DynamicMetaObject[] indexes, DynamicMetaObject value, DynamicMetaObject errorSuggestion);
	}
}

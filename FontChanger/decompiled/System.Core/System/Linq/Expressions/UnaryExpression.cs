using System;
using System.Diagnostics;
using System.Dynamic.Utils;
using System.Reflection;
using System.Runtime.CompilerServices;
using Unity;

namespace System.Linq.Expressions
{
	// Token: 0x020002A2 RID: 674
	[DebuggerTypeProxy(typeof(Expression.UnaryExpressionProxy))]
	public sealed class UnaryExpression : Expression
	{
		// Token: 0x06001408 RID: 5128 RVA: 0x0003D659 File Offset: 0x0003B859
		internal UnaryExpression(ExpressionType nodeType, Expression expression, Type type, MethodInfo method)
		{
			this.Operand = expression;
			this.Method = method;
			this.NodeType = nodeType;
			this.Type = type;
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06001409 RID: 5129 RVA: 0x0003D67E File Offset: 0x0003B87E
		public sealed override Type Type { get; }

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x0600140A RID: 5130 RVA: 0x0003D686 File Offset: 0x0003B886
		public sealed override ExpressionType NodeType { get; }

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x0600140B RID: 5131 RVA: 0x0003D68E File Offset: 0x0003B88E
		public Expression Operand { get; }

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x0600140C RID: 5132 RVA: 0x0003D696 File Offset: 0x0003B896
		public MethodInfo Method { get; }

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x0600140D RID: 5133 RVA: 0x0003D6A0 File Offset: 0x0003B8A0
		public bool IsLifted
		{
			get
			{
				if (this.NodeType == ExpressionType.TypeAs || this.NodeType == ExpressionType.Quote || this.NodeType == ExpressionType.Throw)
				{
					return false;
				}
				bool flag = this.Operand.Type.IsNullableType();
				bool flag2 = this.Type.IsNullableType();
				if (this.Method != null)
				{
					return (flag && !TypeUtils.AreEquivalent(this.Method.GetParametersCached()[0].ParameterType, this.Operand.Type)) || (flag2 && !TypeUtils.AreEquivalent(this.Method.ReturnType, this.Type));
				}
				return flag || flag2;
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x0600140E RID: 5134 RVA: 0x0003D743 File Offset: 0x0003B943
		public bool IsLiftedToNull
		{
			get
			{
				return this.IsLifted && this.Type.IsNullableType();
			}
		}

		// Token: 0x0600140F RID: 5135 RVA: 0x0003D75A File Offset: 0x0003B95A
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return visitor.VisitUnary(this);
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06001410 RID: 5136 RVA: 0x0003D764 File Offset: 0x0003B964
		public override bool CanReduce
		{
			get
			{
				ExpressionType nodeType = this.NodeType;
				return nodeType - ExpressionType.PreIncrementAssign <= 3;
			}
		}

		// Token: 0x06001411 RID: 5137 RVA: 0x0003D784 File Offset: 0x0003B984
		public override Expression Reduce()
		{
			if (!this.CanReduce)
			{
				return this;
			}
			ExpressionType nodeType = this.Operand.NodeType;
			if (nodeType == ExpressionType.MemberAccess)
			{
				return this.ReduceMember();
			}
			if (nodeType == ExpressionType.Index)
			{
				return this.ReduceIndex();
			}
			return this.ReduceVariable();
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06001412 RID: 5138 RVA: 0x0003D7C5 File Offset: 0x0003B9C5
		private bool IsPrefix
		{
			get
			{
				return this.NodeType == ExpressionType.PreIncrementAssign || this.NodeType == ExpressionType.PreDecrementAssign;
			}
		}

		// Token: 0x06001413 RID: 5139 RVA: 0x0003D7E0 File Offset: 0x0003B9E0
		private UnaryExpression FunctionalOp(Expression operand)
		{
			ExpressionType expressionType;
			if (this.NodeType == ExpressionType.PreIncrementAssign || this.NodeType == ExpressionType.PostIncrementAssign)
			{
				expressionType = ExpressionType.Increment;
			}
			else
			{
				expressionType = ExpressionType.Decrement;
			}
			return new UnaryExpression(expressionType, operand, operand.Type, this.Method);
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x0003D81C File Offset: 0x0003BA1C
		private Expression ReduceVariable()
		{
			if (this.IsPrefix)
			{
				return Expression.Assign(this.Operand, this.FunctionalOp(this.Operand));
			}
			ParameterExpression parameterExpression = Expression.Parameter(this.Operand.Type, null);
			return Expression.Block(new TrueReadOnlyCollection<ParameterExpression>(new ParameterExpression[] { parameterExpression }), new TrueReadOnlyCollection<Expression>(new Expression[]
			{
				Expression.Assign(parameterExpression, this.Operand),
				Expression.Assign(this.Operand, this.FunctionalOp(parameterExpression)),
				parameterExpression
			}));
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x0003D8A4 File Offset: 0x0003BAA4
		private Expression ReduceMember()
		{
			MemberExpression memberExpression = (MemberExpression)this.Operand;
			if (memberExpression.Expression == null)
			{
				return this.ReduceVariable();
			}
			ParameterExpression parameterExpression = Expression.Parameter(memberExpression.Expression.Type, null);
			BinaryExpression binaryExpression = Expression.Assign(parameterExpression, memberExpression.Expression);
			memberExpression = Expression.MakeMemberAccess(parameterExpression, memberExpression.Member);
			if (this.IsPrefix)
			{
				return Expression.Block(new TrueReadOnlyCollection<ParameterExpression>(new ParameterExpression[] { parameterExpression }), new TrueReadOnlyCollection<Expression>(new Expression[]
				{
					binaryExpression,
					Expression.Assign(memberExpression, this.FunctionalOp(memberExpression))
				}));
			}
			ParameterExpression parameterExpression2 = Expression.Parameter(memberExpression.Type, null);
			return Expression.Block(new TrueReadOnlyCollection<ParameterExpression>(new ParameterExpression[] { parameterExpression, parameterExpression2 }), new TrueReadOnlyCollection<Expression>(new Expression[]
			{
				binaryExpression,
				Expression.Assign(parameterExpression2, memberExpression),
				Expression.Assign(memberExpression, this.FunctionalOp(parameterExpression2)),
				parameterExpression2
			}));
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x0003D988 File Offset: 0x0003BB88
		private Expression ReduceIndex()
		{
			bool isPrefix = this.IsPrefix;
			IndexExpression indexExpression = (IndexExpression)this.Operand;
			int argumentCount = indexExpression.ArgumentCount;
			Expression[] array = new Expression[argumentCount + (isPrefix ? 2 : 4)];
			ParameterExpression[] array2 = new ParameterExpression[argumentCount + (isPrefix ? 1 : 2)];
			ParameterExpression[] array3 = new ParameterExpression[argumentCount];
			int i = 0;
			array2[i] = Expression.Parameter(indexExpression.Object.Type, null);
			array[i] = Expression.Assign(array2[i], indexExpression.Object);
			for (i++; i <= argumentCount; i++)
			{
				Expression argument = indexExpression.GetArgument(i - 1);
				array3[i - 1] = (array2[i] = Expression.Parameter(argument.Type, null));
				array[i] = Expression.Assign(array2[i], argument);
			}
			Expression expression = array2[0];
			PropertyInfo indexer = indexExpression.Indexer;
			Expression[] array4 = array3;
			indexExpression = Expression.MakeIndex(expression, indexer, new TrueReadOnlyCollection<Expression>(array4));
			if (!isPrefix)
			{
				ParameterExpression parameterExpression = (array2[i] = Expression.Parameter(indexExpression.Type, null));
				array[i] = Expression.Assign(array2[i], indexExpression);
				i++;
				array[i++] = Expression.Assign(indexExpression, this.FunctionalOp(parameterExpression));
				array[i++] = parameterExpression;
			}
			else
			{
				array[i++] = Expression.Assign(indexExpression, this.FunctionalOp(indexExpression));
			}
			return Expression.Block(new TrueReadOnlyCollection<ParameterExpression>(array2), new TrueReadOnlyCollection<Expression>(array));
		}

		// Token: 0x06001417 RID: 5143 RVA: 0x0003DAE7 File Offset: 0x0003BCE7
		public UnaryExpression Update(Expression operand)
		{
			if (operand == this.Operand)
			{
				return this;
			}
			return Expression.MakeUnary(this.NodeType, operand, this.Type, this.Method);
		}

		// Token: 0x06001418 RID: 5144 RVA: 0x0000235B File Offset: 0x0000055B
		internal UnaryExpression()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}

using System;
using System.Collections;

namespace System.ComponentModel
{
	// Token: 0x020003F3 RID: 1011
	public abstract class TypeDescriptionProvider
	{
		// Token: 0x06002102 RID: 8450 RVA: 0x0000219B File Offset: 0x0000039B
		protected TypeDescriptionProvider()
		{
		}

		// Token: 0x06002103 RID: 8451 RVA: 0x00071C33 File Offset: 0x0006FE33
		protected TypeDescriptionProvider(TypeDescriptionProvider parent)
		{
			this._parent = parent;
		}

		// Token: 0x06002104 RID: 8452 RVA: 0x00071C42 File Offset: 0x0006FE42
		public virtual object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, object[] args)
		{
			if (this._parent != null)
			{
				return this._parent.CreateInstance(provider, objectType, argTypes, args);
			}
			if (objectType == null)
			{
				throw new ArgumentNullException("objectType");
			}
			return Activator.CreateInstance(objectType, args);
		}

		// Token: 0x06002105 RID: 8453 RVA: 0x00071C79 File Offset: 0x0006FE79
		public virtual IDictionary GetCache(object instance)
		{
			TypeDescriptionProvider parent = this._parent;
			if (parent == null)
			{
				return null;
			}
			return parent.GetCache(instance);
		}

		// Token: 0x06002106 RID: 8454 RVA: 0x00071C90 File Offset: 0x0006FE90
		public virtual ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance)
		{
			if (this._parent != null)
			{
				return this._parent.GetExtendedTypeDescriptor(instance);
			}
			TypeDescriptionProvider.EmptyCustomTypeDescriptor emptyCustomTypeDescriptor;
			if ((emptyCustomTypeDescriptor = this._emptyDescriptor) == null)
			{
				emptyCustomTypeDescriptor = (this._emptyDescriptor = new TypeDescriptionProvider.EmptyCustomTypeDescriptor());
			}
			return emptyCustomTypeDescriptor;
		}

		// Token: 0x06002107 RID: 8455 RVA: 0x00071CCA File Offset: 0x0006FECA
		protected internal virtual IExtenderProvider[] GetExtenderProviders(object instance)
		{
			if (this._parent != null)
			{
				return this._parent.GetExtenderProviders(instance);
			}
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			return Array.Empty<IExtenderProvider>();
		}

		// Token: 0x06002108 RID: 8456 RVA: 0x00071CF4 File Offset: 0x0006FEF4
		public virtual string GetFullComponentName(object component)
		{
			if (this._parent != null)
			{
				return this._parent.GetFullComponentName(component);
			}
			return this.GetTypeDescriptor(component).GetComponentName();
		}

		// Token: 0x06002109 RID: 8457 RVA: 0x00071D17 File Offset: 0x0006FF17
		public Type GetReflectionType(Type objectType)
		{
			return this.GetReflectionType(objectType, null);
		}

		// Token: 0x0600210A RID: 8458 RVA: 0x00071D21 File Offset: 0x0006FF21
		public Type GetReflectionType(object instance)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			return this.GetReflectionType(instance.GetType(), instance);
		}

		// Token: 0x0600210B RID: 8459 RVA: 0x00071D3E File Offset: 0x0006FF3E
		public virtual Type GetReflectionType(Type objectType, object instance)
		{
			if (this._parent != null)
			{
				return this._parent.GetReflectionType(objectType, instance);
			}
			return objectType;
		}

		// Token: 0x0600210C RID: 8460 RVA: 0x00071D58 File Offset: 0x0006FF58
		public virtual Type GetRuntimeType(Type reflectionType)
		{
			if (this._parent != null)
			{
				return this._parent.GetRuntimeType(reflectionType);
			}
			if (reflectionType == null)
			{
				throw new ArgumentNullException("reflectionType");
			}
			if (reflectionType.GetType().Assembly == typeof(object).Assembly)
			{
				return reflectionType;
			}
			return reflectionType.UnderlyingSystemType;
		}

		// Token: 0x0600210D RID: 8461 RVA: 0x00071DB7 File Offset: 0x0006FFB7
		public ICustomTypeDescriptor GetTypeDescriptor(Type objectType)
		{
			return this.GetTypeDescriptor(objectType, null);
		}

		// Token: 0x0600210E RID: 8462 RVA: 0x00071DC1 File Offset: 0x0006FFC1
		public ICustomTypeDescriptor GetTypeDescriptor(object instance)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			return this.GetTypeDescriptor(instance.GetType(), instance);
		}

		// Token: 0x0600210F RID: 8463 RVA: 0x00071DE0 File Offset: 0x0006FFE0
		public virtual ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance)
		{
			if (this._parent != null)
			{
				return this._parent.GetTypeDescriptor(objectType, instance);
			}
			TypeDescriptionProvider.EmptyCustomTypeDescriptor emptyCustomTypeDescriptor;
			if ((emptyCustomTypeDescriptor = this._emptyDescriptor) == null)
			{
				emptyCustomTypeDescriptor = (this._emptyDescriptor = new TypeDescriptionProvider.EmptyCustomTypeDescriptor());
			}
			return emptyCustomTypeDescriptor;
		}

		// Token: 0x06002110 RID: 8464 RVA: 0x00071E1B File Offset: 0x0007001B
		public virtual bool IsSupportedType(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return this._parent == null || this._parent.IsSupportedType(type);
		}

		// Token: 0x04000FF3 RID: 4083
		private readonly TypeDescriptionProvider _parent;

		// Token: 0x04000FF4 RID: 4084
		private TypeDescriptionProvider.EmptyCustomTypeDescriptor _emptyDescriptor;

		// Token: 0x020003F4 RID: 1012
		private sealed class EmptyCustomTypeDescriptor : CustomTypeDescriptor
		{
		}
	}
}

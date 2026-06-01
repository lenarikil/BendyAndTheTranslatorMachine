using System;

namespace System.Net.Sockets
{
	// Token: 0x020007A6 RID: 1958
	public enum IOControlCode : long
	{
		// Token: 0x040024B2 RID: 9394
		AsyncIO = 2147772029L,
		// Token: 0x040024B3 RID: 9395
		NonBlockingIO,
		// Token: 0x040024B4 RID: 9396
		DataToRead = 1074030207L,
		// Token: 0x040024B5 RID: 9397
		OobDataRead = 1074033415L,
		// Token: 0x040024B6 RID: 9398
		AssociateHandle = 2281701377L,
		// Token: 0x040024B7 RID: 9399
		EnableCircularQueuing = 671088642L,
		// Token: 0x040024B8 RID: 9400
		Flush = 671088644L,
		// Token: 0x040024B9 RID: 9401
		GetBroadcastAddress = 1207959557L,
		// Token: 0x040024BA RID: 9402
		GetExtensionFunctionPointer = 3355443206L,
		// Token: 0x040024BB RID: 9403
		GetQos,
		// Token: 0x040024BC RID: 9404
		GetGroupQos,
		// Token: 0x040024BD RID: 9405
		MultipointLoopback = 2281701385L,
		// Token: 0x040024BE RID: 9406
		MulticastScope,
		// Token: 0x040024BF RID: 9407
		SetQos,
		// Token: 0x040024C0 RID: 9408
		SetGroupQos,
		// Token: 0x040024C1 RID: 9409
		TranslateHandle = 3355443213L,
		// Token: 0x040024C2 RID: 9410
		RoutingInterfaceQuery = 3355443220L,
		// Token: 0x040024C3 RID: 9411
		RoutingInterfaceChange = 2281701397L,
		// Token: 0x040024C4 RID: 9412
		AddressListQuery = 1207959574L,
		// Token: 0x040024C5 RID: 9413
		AddressListChange = 671088663L,
		// Token: 0x040024C6 RID: 9414
		QueryTargetPnpHandle = 1207959576L,
		// Token: 0x040024C7 RID: 9415
		NamespaceChange = 2281701401L,
		// Token: 0x040024C8 RID: 9416
		AddressListSort = 3355443225L,
		// Token: 0x040024C9 RID: 9417
		ReceiveAll = 2550136833L,
		// Token: 0x040024CA RID: 9418
		ReceiveAllMulticast,
		// Token: 0x040024CB RID: 9419
		ReceiveAllIgmpMulticast,
		// Token: 0x040024CC RID: 9420
		KeepAliveValues,
		// Token: 0x040024CD RID: 9421
		AbsorbRouterAlert,
		// Token: 0x040024CE RID: 9422
		UnicastInterface,
		// Token: 0x040024CF RID: 9423
		LimitBroadcasts,
		// Token: 0x040024D0 RID: 9424
		BindToInterface,
		// Token: 0x040024D1 RID: 9425
		MulticastInterface,
		// Token: 0x040024D2 RID: 9426
		AddMulticastGroupOnInterface,
		// Token: 0x040024D3 RID: 9427
		DeleteMulticastGroupFromInterface
	}
}

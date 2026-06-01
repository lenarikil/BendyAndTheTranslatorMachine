using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Configuration.Internal
{
	// Token: 0x02000081 RID: 129
	[ComVisible(false)]
	public interface IInternalConfigHost
	{
		// Token: 0x06000440 RID: 1088
		object CreateConfigurationContext(string configPath, string locationSubPath);

		// Token: 0x06000441 RID: 1089
		object CreateDeprecatedConfigContext(string configPath);

		// Token: 0x06000442 RID: 1090
		string DecryptSection(string encryptedXml, ProtectedConfigurationProvider protectionProvider, ProtectedConfigurationSection protectedConfigSection);

		// Token: 0x06000443 RID: 1091
		void DeleteStream(string streamName);

		// Token: 0x06000444 RID: 1092
		string EncryptSection(string clearTextXml, ProtectedConfigurationProvider protectionProvider, ProtectedConfigurationSection protectedConfigSection);

		// Token: 0x06000445 RID: 1093
		string GetConfigPathFromLocationSubPath(string configPath, string locationSubPath);

		// Token: 0x06000446 RID: 1094
		Type GetConfigType(string typeName, bool throwOnError);

		// Token: 0x06000447 RID: 1095
		string GetConfigTypeName(Type t);

		// Token: 0x06000448 RID: 1096
		void GetRestrictedPermissions(IInternalConfigRecord configRecord, out PermissionSet permissionSet, out bool isHostReady);

		// Token: 0x06000449 RID: 1097
		string GetStreamName(string configPath);

		// Token: 0x0600044A RID: 1098
		string GetStreamNameForConfigSource(string streamName, string configSource);

		// Token: 0x0600044B RID: 1099
		object GetStreamVersion(string streamName);

		// Token: 0x0600044C RID: 1100
		IDisposable Impersonate();

		// Token: 0x0600044D RID: 1101
		void Init(IInternalConfigRoot configRoot, params object[] hostInitParams);

		// Token: 0x0600044E RID: 1102
		void InitForConfiguration(ref string locationSubPath, out string configPath, out string locationConfigPath, IInternalConfigRoot configRoot, params object[] hostInitConfigurationParams);

		// Token: 0x0600044F RID: 1103
		bool IsAboveApplication(string configPath);

		// Token: 0x06000450 RID: 1104
		bool IsConfigRecordRequired(string configPath);

		// Token: 0x06000451 RID: 1105
		bool IsDefinitionAllowed(string configPath, ConfigurationAllowDefinition allowDefinition, ConfigurationAllowExeDefinition allowExeDefinition);

		// Token: 0x06000452 RID: 1106
		bool IsFile(string streamName);

		// Token: 0x06000453 RID: 1107
		bool IsFullTrustSectionWithoutAptcaAllowed(IInternalConfigRecord configRecord);

		// Token: 0x06000454 RID: 1108
		bool IsInitDelayed(IInternalConfigRecord configRecord);

		// Token: 0x06000455 RID: 1109
		bool IsLocationApplicable(string configPath);

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000456 RID: 1110
		bool IsRemote { get; }

		// Token: 0x06000457 RID: 1111
		bool IsSecondaryRoot(string configPath);

		// Token: 0x06000458 RID: 1112
		bool IsTrustedConfigPath(string configPath);

		// Token: 0x06000459 RID: 1113
		Stream OpenStreamForRead(string streamName);

		// Token: 0x0600045A RID: 1114
		Stream OpenStreamForRead(string streamName, bool assertPermissions);

		// Token: 0x0600045B RID: 1115
		Stream OpenStreamForWrite(string streamName, string templateStreamName, ref object writeContext);

		// Token: 0x0600045C RID: 1116
		Stream OpenStreamForWrite(string streamName, string templateStreamName, ref object writeContext, bool assertPermissions);

		// Token: 0x0600045D RID: 1117
		bool PrefetchAll(string configPath, string streamName);

		// Token: 0x0600045E RID: 1118
		bool PrefetchSection(string sectionGroupName, string sectionName);

		// Token: 0x0600045F RID: 1119
		void RequireCompleteInit(IInternalConfigRecord configRecord);

		// Token: 0x06000460 RID: 1120
		object StartMonitoringStreamForChanges(string streamName, StreamChangeCallback callback);

		// Token: 0x06000461 RID: 1121
		void StopMonitoringStreamForChanges(string streamName, StreamChangeCallback callback);

		// Token: 0x06000462 RID: 1122
		void VerifyDefinitionAllowed(string configPath, ConfigurationAllowDefinition allowDefinition, ConfigurationAllowExeDefinition allowExeDefinition, IConfigErrorInfo errorInfo);

		// Token: 0x06000463 RID: 1123
		void WriteCompleted(string streamName, bool success, object writeContext);

		// Token: 0x06000464 RID: 1124
		void WriteCompleted(string streamName, bool success, object writeContext, bool assertPermissions);

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000465 RID: 1125
		bool SupportsChangeNotifications { get; }

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000466 RID: 1126
		bool SupportsLocation { get; }

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000467 RID: 1127
		bool SupportsPath { get; }

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000468 RID: 1128
		bool SupportsRefresh { get; }
	}
}

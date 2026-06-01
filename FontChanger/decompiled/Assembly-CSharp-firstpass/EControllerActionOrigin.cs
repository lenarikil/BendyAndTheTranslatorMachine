using System;

namespace Steamworks
{
	// Token: 0x020000D3 RID: 211
	public enum EControllerActionOrigin
	{
		// Token: 0x04000335 RID: 821
		k_EControllerActionOrigin_None,
		// Token: 0x04000336 RID: 822
		k_EControllerActionOrigin_A,
		// Token: 0x04000337 RID: 823
		k_EControllerActionOrigin_B,
		// Token: 0x04000338 RID: 824
		k_EControllerActionOrigin_X,
		// Token: 0x04000339 RID: 825
		k_EControllerActionOrigin_Y,
		// Token: 0x0400033A RID: 826
		k_EControllerActionOrigin_LeftBumper,
		// Token: 0x0400033B RID: 827
		k_EControllerActionOrigin_RightBumper,
		// Token: 0x0400033C RID: 828
		k_EControllerActionOrigin_LeftGrip,
		// Token: 0x0400033D RID: 829
		k_EControllerActionOrigin_RightGrip,
		// Token: 0x0400033E RID: 830
		k_EControllerActionOrigin_Start,
		// Token: 0x0400033F RID: 831
		k_EControllerActionOrigin_Back,
		// Token: 0x04000340 RID: 832
		k_EControllerActionOrigin_LeftPad_Touch,
		// Token: 0x04000341 RID: 833
		k_EControllerActionOrigin_LeftPad_Swipe,
		// Token: 0x04000342 RID: 834
		k_EControllerActionOrigin_LeftPad_Click,
		// Token: 0x04000343 RID: 835
		k_EControllerActionOrigin_LeftPad_DPadNorth,
		// Token: 0x04000344 RID: 836
		k_EControllerActionOrigin_LeftPad_DPadSouth,
		// Token: 0x04000345 RID: 837
		k_EControllerActionOrigin_LeftPad_DPadWest,
		// Token: 0x04000346 RID: 838
		k_EControllerActionOrigin_LeftPad_DPadEast,
		// Token: 0x04000347 RID: 839
		k_EControllerActionOrigin_RightPad_Touch,
		// Token: 0x04000348 RID: 840
		k_EControllerActionOrigin_RightPad_Swipe,
		// Token: 0x04000349 RID: 841
		k_EControllerActionOrigin_RightPad_Click,
		// Token: 0x0400034A RID: 842
		k_EControllerActionOrigin_RightPad_DPadNorth,
		// Token: 0x0400034B RID: 843
		k_EControllerActionOrigin_RightPad_DPadSouth,
		// Token: 0x0400034C RID: 844
		k_EControllerActionOrigin_RightPad_DPadWest,
		// Token: 0x0400034D RID: 845
		k_EControllerActionOrigin_RightPad_DPadEast,
		// Token: 0x0400034E RID: 846
		k_EControllerActionOrigin_LeftTrigger_Pull,
		// Token: 0x0400034F RID: 847
		k_EControllerActionOrigin_LeftTrigger_Click,
		// Token: 0x04000350 RID: 848
		k_EControllerActionOrigin_RightTrigger_Pull,
		// Token: 0x04000351 RID: 849
		k_EControllerActionOrigin_RightTrigger_Click,
		// Token: 0x04000352 RID: 850
		k_EControllerActionOrigin_LeftStick_Move,
		// Token: 0x04000353 RID: 851
		k_EControllerActionOrigin_LeftStick_Click,
		// Token: 0x04000354 RID: 852
		k_EControllerActionOrigin_LeftStick_DPadNorth,
		// Token: 0x04000355 RID: 853
		k_EControllerActionOrigin_LeftStick_DPadSouth,
		// Token: 0x04000356 RID: 854
		k_EControllerActionOrigin_LeftStick_DPadWest,
		// Token: 0x04000357 RID: 855
		k_EControllerActionOrigin_LeftStick_DPadEast,
		// Token: 0x04000358 RID: 856
		k_EControllerActionOrigin_Gyro_Move,
		// Token: 0x04000359 RID: 857
		k_EControllerActionOrigin_Gyro_Pitch,
		// Token: 0x0400035A RID: 858
		k_EControllerActionOrigin_Gyro_Yaw,
		// Token: 0x0400035B RID: 859
		k_EControllerActionOrigin_Gyro_Roll,
		// Token: 0x0400035C RID: 860
		k_EControllerActionOrigin_PS4_X,
		// Token: 0x0400035D RID: 861
		k_EControllerActionOrigin_PS4_Circle,
		// Token: 0x0400035E RID: 862
		k_EControllerActionOrigin_PS4_Triangle,
		// Token: 0x0400035F RID: 863
		k_EControllerActionOrigin_PS4_Square,
		// Token: 0x04000360 RID: 864
		k_EControllerActionOrigin_PS4_LeftBumper,
		// Token: 0x04000361 RID: 865
		k_EControllerActionOrigin_PS4_RightBumper,
		// Token: 0x04000362 RID: 866
		k_EControllerActionOrigin_PS4_Options,
		// Token: 0x04000363 RID: 867
		k_EControllerActionOrigin_PS4_Share,
		// Token: 0x04000364 RID: 868
		k_EControllerActionOrigin_PS4_LeftPad_Touch,
		// Token: 0x04000365 RID: 869
		k_EControllerActionOrigin_PS4_LeftPad_Swipe,
		// Token: 0x04000366 RID: 870
		k_EControllerActionOrigin_PS4_LeftPad_Click,
		// Token: 0x04000367 RID: 871
		k_EControllerActionOrigin_PS4_LeftPad_DPadNorth,
		// Token: 0x04000368 RID: 872
		k_EControllerActionOrigin_PS4_LeftPad_DPadSouth,
		// Token: 0x04000369 RID: 873
		k_EControllerActionOrigin_PS4_LeftPad_DPadWest,
		// Token: 0x0400036A RID: 874
		k_EControllerActionOrigin_PS4_LeftPad_DPadEast,
		// Token: 0x0400036B RID: 875
		k_EControllerActionOrigin_PS4_RightPad_Touch,
		// Token: 0x0400036C RID: 876
		k_EControllerActionOrigin_PS4_RightPad_Swipe,
		// Token: 0x0400036D RID: 877
		k_EControllerActionOrigin_PS4_RightPad_Click,
		// Token: 0x0400036E RID: 878
		k_EControllerActionOrigin_PS4_RightPad_DPadNorth,
		// Token: 0x0400036F RID: 879
		k_EControllerActionOrigin_PS4_RightPad_DPadSouth,
		// Token: 0x04000370 RID: 880
		k_EControllerActionOrigin_PS4_RightPad_DPadWest,
		// Token: 0x04000371 RID: 881
		k_EControllerActionOrigin_PS4_RightPad_DPadEast,
		// Token: 0x04000372 RID: 882
		k_EControllerActionOrigin_PS4_CenterPad_Touch,
		// Token: 0x04000373 RID: 883
		k_EControllerActionOrigin_PS4_CenterPad_Swipe,
		// Token: 0x04000374 RID: 884
		k_EControllerActionOrigin_PS4_CenterPad_Click,
		// Token: 0x04000375 RID: 885
		k_EControllerActionOrigin_PS4_CenterPad_DPadNorth,
		// Token: 0x04000376 RID: 886
		k_EControllerActionOrigin_PS4_CenterPad_DPadSouth,
		// Token: 0x04000377 RID: 887
		k_EControllerActionOrigin_PS4_CenterPad_DPadWest,
		// Token: 0x04000378 RID: 888
		k_EControllerActionOrigin_PS4_CenterPad_DPadEast,
		// Token: 0x04000379 RID: 889
		k_EControllerActionOrigin_PS4_LeftTrigger_Pull,
		// Token: 0x0400037A RID: 890
		k_EControllerActionOrigin_PS4_LeftTrigger_Click,
		// Token: 0x0400037B RID: 891
		k_EControllerActionOrigin_PS4_RightTrigger_Pull,
		// Token: 0x0400037C RID: 892
		k_EControllerActionOrigin_PS4_RightTrigger_Click,
		// Token: 0x0400037D RID: 893
		k_EControllerActionOrigin_PS4_LeftStick_Move,
		// Token: 0x0400037E RID: 894
		k_EControllerActionOrigin_PS4_LeftStick_Click,
		// Token: 0x0400037F RID: 895
		k_EControllerActionOrigin_PS4_LeftStick_DPadNorth,
		// Token: 0x04000380 RID: 896
		k_EControllerActionOrigin_PS4_LeftStick_DPadSouth,
		// Token: 0x04000381 RID: 897
		k_EControllerActionOrigin_PS4_LeftStick_DPadWest,
		// Token: 0x04000382 RID: 898
		k_EControllerActionOrigin_PS4_LeftStick_DPadEast,
		// Token: 0x04000383 RID: 899
		k_EControllerActionOrigin_PS4_RightStick_Move,
		// Token: 0x04000384 RID: 900
		k_EControllerActionOrigin_PS4_RightStick_Click,
		// Token: 0x04000385 RID: 901
		k_EControllerActionOrigin_PS4_RightStick_DPadNorth,
		// Token: 0x04000386 RID: 902
		k_EControllerActionOrigin_PS4_RightStick_DPadSouth,
		// Token: 0x04000387 RID: 903
		k_EControllerActionOrigin_PS4_RightStick_DPadWest,
		// Token: 0x04000388 RID: 904
		k_EControllerActionOrigin_PS4_RightStick_DPadEast,
		// Token: 0x04000389 RID: 905
		k_EControllerActionOrigin_PS4_DPad_North,
		// Token: 0x0400038A RID: 906
		k_EControllerActionOrigin_PS4_DPad_South,
		// Token: 0x0400038B RID: 907
		k_EControllerActionOrigin_PS4_DPad_West,
		// Token: 0x0400038C RID: 908
		k_EControllerActionOrigin_PS4_DPad_East,
		// Token: 0x0400038D RID: 909
		k_EControllerActionOrigin_PS4_Gyro_Move,
		// Token: 0x0400038E RID: 910
		k_EControllerActionOrigin_PS4_Gyro_Pitch,
		// Token: 0x0400038F RID: 911
		k_EControllerActionOrigin_PS4_Gyro_Yaw,
		// Token: 0x04000390 RID: 912
		k_EControllerActionOrigin_PS4_Gyro_Roll,
		// Token: 0x04000391 RID: 913
		k_EControllerActionOrigin_XBoxOne_A,
		// Token: 0x04000392 RID: 914
		k_EControllerActionOrigin_XBoxOne_B,
		// Token: 0x04000393 RID: 915
		k_EControllerActionOrigin_XBoxOne_X,
		// Token: 0x04000394 RID: 916
		k_EControllerActionOrigin_XBoxOne_Y,
		// Token: 0x04000395 RID: 917
		k_EControllerActionOrigin_XBoxOne_LeftBumper,
		// Token: 0x04000396 RID: 918
		k_EControllerActionOrigin_XBoxOne_RightBumper,
		// Token: 0x04000397 RID: 919
		k_EControllerActionOrigin_XBoxOne_Menu,
		// Token: 0x04000398 RID: 920
		k_EControllerActionOrigin_XBoxOne_View,
		// Token: 0x04000399 RID: 921
		k_EControllerActionOrigin_XBoxOne_LeftTrigger_Pull,
		// Token: 0x0400039A RID: 922
		k_EControllerActionOrigin_XBoxOne_LeftTrigger_Click,
		// Token: 0x0400039B RID: 923
		k_EControllerActionOrigin_XBoxOne_RightTrigger_Pull,
		// Token: 0x0400039C RID: 924
		k_EControllerActionOrigin_XBoxOne_RightTrigger_Click,
		// Token: 0x0400039D RID: 925
		k_EControllerActionOrigin_XBoxOne_LeftStick_Move,
		// Token: 0x0400039E RID: 926
		k_EControllerActionOrigin_XBoxOne_LeftStick_Click,
		// Token: 0x0400039F RID: 927
		k_EControllerActionOrigin_XBoxOne_LeftStick_DPadNorth,
		// Token: 0x040003A0 RID: 928
		k_EControllerActionOrigin_XBoxOne_LeftStick_DPadSouth,
		// Token: 0x040003A1 RID: 929
		k_EControllerActionOrigin_XBoxOne_LeftStick_DPadWest,
		// Token: 0x040003A2 RID: 930
		k_EControllerActionOrigin_XBoxOne_LeftStick_DPadEast,
		// Token: 0x040003A3 RID: 931
		k_EControllerActionOrigin_XBoxOne_RightStick_Move,
		// Token: 0x040003A4 RID: 932
		k_EControllerActionOrigin_XBoxOne_RightStick_Click,
		// Token: 0x040003A5 RID: 933
		k_EControllerActionOrigin_XBoxOne_RightStick_DPadNorth,
		// Token: 0x040003A6 RID: 934
		k_EControllerActionOrigin_XBoxOne_RightStick_DPadSouth,
		// Token: 0x040003A7 RID: 935
		k_EControllerActionOrigin_XBoxOne_RightStick_DPadWest,
		// Token: 0x040003A8 RID: 936
		k_EControllerActionOrigin_XBoxOne_RightStick_DPadEast,
		// Token: 0x040003A9 RID: 937
		k_EControllerActionOrigin_XBoxOne_DPad_North,
		// Token: 0x040003AA RID: 938
		k_EControllerActionOrigin_XBoxOne_DPad_South,
		// Token: 0x040003AB RID: 939
		k_EControllerActionOrigin_XBoxOne_DPad_West,
		// Token: 0x040003AC RID: 940
		k_EControllerActionOrigin_XBoxOne_DPad_East,
		// Token: 0x040003AD RID: 941
		k_EControllerActionOrigin_XBox360_A,
		// Token: 0x040003AE RID: 942
		k_EControllerActionOrigin_XBox360_B,
		// Token: 0x040003AF RID: 943
		k_EControllerActionOrigin_XBox360_X,
		// Token: 0x040003B0 RID: 944
		k_EControllerActionOrigin_XBox360_Y,
		// Token: 0x040003B1 RID: 945
		k_EControllerActionOrigin_XBox360_LeftBumper,
		// Token: 0x040003B2 RID: 946
		k_EControllerActionOrigin_XBox360_RightBumper,
		// Token: 0x040003B3 RID: 947
		k_EControllerActionOrigin_XBox360_Start,
		// Token: 0x040003B4 RID: 948
		k_EControllerActionOrigin_XBox360_Back,
		// Token: 0x040003B5 RID: 949
		k_EControllerActionOrigin_XBox360_LeftTrigger_Pull,
		// Token: 0x040003B6 RID: 950
		k_EControllerActionOrigin_XBox360_LeftTrigger_Click,
		// Token: 0x040003B7 RID: 951
		k_EControllerActionOrigin_XBox360_RightTrigger_Pull,
		// Token: 0x040003B8 RID: 952
		k_EControllerActionOrigin_XBox360_RightTrigger_Click,
		// Token: 0x040003B9 RID: 953
		k_EControllerActionOrigin_XBox360_LeftStick_Move,
		// Token: 0x040003BA RID: 954
		k_EControllerActionOrigin_XBox360_LeftStick_Click,
		// Token: 0x040003BB RID: 955
		k_EControllerActionOrigin_XBox360_LeftStick_DPadNorth,
		// Token: 0x040003BC RID: 956
		k_EControllerActionOrigin_XBox360_LeftStick_DPadSouth,
		// Token: 0x040003BD RID: 957
		k_EControllerActionOrigin_XBox360_LeftStick_DPadWest,
		// Token: 0x040003BE RID: 958
		k_EControllerActionOrigin_XBox360_LeftStick_DPadEast,
		// Token: 0x040003BF RID: 959
		k_EControllerActionOrigin_XBox360_RightStick_Move,
		// Token: 0x040003C0 RID: 960
		k_EControllerActionOrigin_XBox360_RightStick_Click,
		// Token: 0x040003C1 RID: 961
		k_EControllerActionOrigin_XBox360_RightStick_DPadNorth,
		// Token: 0x040003C2 RID: 962
		k_EControllerActionOrigin_XBox360_RightStick_DPadSouth,
		// Token: 0x040003C3 RID: 963
		k_EControllerActionOrigin_XBox360_RightStick_DPadWest,
		// Token: 0x040003C4 RID: 964
		k_EControllerActionOrigin_XBox360_RightStick_DPadEast,
		// Token: 0x040003C5 RID: 965
		k_EControllerActionOrigin_XBox360_DPad_North,
		// Token: 0x040003C6 RID: 966
		k_EControllerActionOrigin_XBox360_DPad_South,
		// Token: 0x040003C7 RID: 967
		k_EControllerActionOrigin_XBox360_DPad_West,
		// Token: 0x040003C8 RID: 968
		k_EControllerActionOrigin_XBox360_DPad_East,
		// Token: 0x040003C9 RID: 969
		k_EControllerActionOrigin_SteamV2_A,
		// Token: 0x040003CA RID: 970
		k_EControllerActionOrigin_SteamV2_B,
		// Token: 0x040003CB RID: 971
		k_EControllerActionOrigin_SteamV2_X,
		// Token: 0x040003CC RID: 972
		k_EControllerActionOrigin_SteamV2_Y,
		// Token: 0x040003CD RID: 973
		k_EControllerActionOrigin_SteamV2_LeftBumper,
		// Token: 0x040003CE RID: 974
		k_EControllerActionOrigin_SteamV2_RightBumper,
		// Token: 0x040003CF RID: 975
		k_EControllerActionOrigin_SteamV2_LeftGrip,
		// Token: 0x040003D0 RID: 976
		k_EControllerActionOrigin_SteamV2_RightGrip,
		// Token: 0x040003D1 RID: 977
		k_EControllerActionOrigin_SteamV2_Start,
		// Token: 0x040003D2 RID: 978
		k_EControllerActionOrigin_SteamV2_Back,
		// Token: 0x040003D3 RID: 979
		k_EControllerActionOrigin_SteamV2_LeftPad_Touch,
		// Token: 0x040003D4 RID: 980
		k_EControllerActionOrigin_SteamV2_LeftPad_Swipe,
		// Token: 0x040003D5 RID: 981
		k_EControllerActionOrigin_SteamV2_LeftPad_Click,
		// Token: 0x040003D6 RID: 982
		k_EControllerActionOrigin_SteamV2_LeftPad_DPadNorth,
		// Token: 0x040003D7 RID: 983
		k_EControllerActionOrigin_SteamV2_LeftPad_DPadSouth,
		// Token: 0x040003D8 RID: 984
		k_EControllerActionOrigin_SteamV2_LeftPad_DPadWest,
		// Token: 0x040003D9 RID: 985
		k_EControllerActionOrigin_SteamV2_LeftPad_DPadEast,
		// Token: 0x040003DA RID: 986
		k_EControllerActionOrigin_SteamV2_RightPad_Touch,
		// Token: 0x040003DB RID: 987
		k_EControllerActionOrigin_SteamV2_RightPad_Swipe,
		// Token: 0x040003DC RID: 988
		k_EControllerActionOrigin_SteamV2_RightPad_Click,
		// Token: 0x040003DD RID: 989
		k_EControllerActionOrigin_SteamV2_RightPad_DPadNorth,
		// Token: 0x040003DE RID: 990
		k_EControllerActionOrigin_SteamV2_RightPad_DPadSouth,
		// Token: 0x040003DF RID: 991
		k_EControllerActionOrigin_SteamV2_RightPad_DPadWest,
		// Token: 0x040003E0 RID: 992
		k_EControllerActionOrigin_SteamV2_RightPad_DPadEast,
		// Token: 0x040003E1 RID: 993
		k_EControllerActionOrigin_SteamV2_LeftTrigger_Pull,
		// Token: 0x040003E2 RID: 994
		k_EControllerActionOrigin_SteamV2_LeftTrigger_Click,
		// Token: 0x040003E3 RID: 995
		k_EControllerActionOrigin_SteamV2_RightTrigger_Pull,
		// Token: 0x040003E4 RID: 996
		k_EControllerActionOrigin_SteamV2_RightTrigger_Click,
		// Token: 0x040003E5 RID: 997
		k_EControllerActionOrigin_SteamV2_LeftStick_Move,
		// Token: 0x040003E6 RID: 998
		k_EControllerActionOrigin_SteamV2_LeftStick_Click,
		// Token: 0x040003E7 RID: 999
		k_EControllerActionOrigin_SteamV2_LeftStick_DPadNorth,
		// Token: 0x040003E8 RID: 1000
		k_EControllerActionOrigin_SteamV2_LeftStick_DPadSouth,
		// Token: 0x040003E9 RID: 1001
		k_EControllerActionOrigin_SteamV2_LeftStick_DPadWest,
		// Token: 0x040003EA RID: 1002
		k_EControllerActionOrigin_SteamV2_LeftStick_DPadEast,
		// Token: 0x040003EB RID: 1003
		k_EControllerActionOrigin_SteamV2_Gyro_Move,
		// Token: 0x040003EC RID: 1004
		k_EControllerActionOrigin_SteamV2_Gyro_Pitch,
		// Token: 0x040003ED RID: 1005
		k_EControllerActionOrigin_SteamV2_Gyro_Yaw,
		// Token: 0x040003EE RID: 1006
		k_EControllerActionOrigin_SteamV2_Gyro_Roll,
		// Token: 0x040003EF RID: 1007
		k_EControllerActionOrigin_Count
	}
}

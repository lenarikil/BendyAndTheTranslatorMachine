using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

namespace Ai
{
	// Token: 0x02000227 RID: 551
	public class AiGlobalNetwork : TMGAbstractDisposable
	{
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060016C2 RID: 5826 RVA: 0x0007A29E File Offset: 0x0007849E
		public float NodeNearbyDistance
		{
			get
			{
				return 10f;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060016C3 RID: 5827 RVA: 0x0007A2A5 File Offset: 0x000784A5
		// (set) Token: 0x060016C4 RID: 5828 RVA: 0x0007A2AD File Offset: 0x000784AD
		public List<BaseAiController> ConnectedAi { get; private set; }

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060016C5 RID: 5829 RVA: 0x0007A2B6 File Offset: 0x000784B6
		// (set) Token: 0x060016C6 RID: 5830 RVA: 0x0007A2BE File Offset: 0x000784BE
		public List<PathfinderNode> GlobalPathNodeList { get; private set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060016C7 RID: 5831 RVA: 0x0007A2C7 File Offset: 0x000784C7
		// (set) Token: 0x060016C8 RID: 5832 RVA: 0x0007A2CF File Offset: 0x000784CF
		public List<Ch4_SoundBasedAI> ListeningAi { get; private set; }

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060016C9 RID: 5833 RVA: 0x0007A2D8 File Offset: 0x000784D8
		// (set) Token: 0x060016CA RID: 5834 RVA: 0x0007A2E0 File Offset: 0x000784E0
		public List<Transform> AllyTargets { get; private set; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060016CB RID: 5835 RVA: 0x0007A2E9 File Offset: 0x000784E9
		// (set) Token: 0x060016CC RID: 5836 RVA: 0x0007A2F1 File Offset: 0x000784F1
		public Vector3 SoundLocation { get; private set; }

		// Token: 0x060016CD RID: 5837 RVA: 0x0007A2FA File Offset: 0x000784FA
		public static AiGlobalNetwork Create()
		{
			AiGlobalNetwork aiGlobalNetwork = new AiGlobalNetwork();
			aiGlobalNetwork.ResetConnectedAi();
			aiGlobalNetwork.ResetNodeList();
			aiGlobalNetwork.ResetSoundAi();
			aiGlobalNetwork.ResetAllyTargets();
			return aiGlobalNetwork;
		}

		// Token: 0x060016CE RID: 5838 RVA: 0x0007A319 File Offset: 0x00078519
		public void RebuildPathing()
		{
			this.m_IsBuilt = false;
			this.BuildPathing();
		}

		// Token: 0x060016CF RID: 5839 RVA: 0x0007A328 File Offset: 0x00078528
		public void BuildPathing()
		{
			if (this.m_IsBuilt)
			{
				return;
			}
			this.ResetNodeList();
			foreach (PathfinderNode pathfinderNode in Resources.FindObjectsOfTypeAll<PathfinderNode>())
			{
				this.GlobalPathNodeList.Add(pathfinderNode);
			}
			bool flag = false;
			for (int j = 0; j < this.GlobalPathNodeList.Count; j++)
			{
				PathfinderNode pathfinderNode2 = this.GlobalPathNodeList[j];
				if (!flag)
				{
					pathfinderNode2.Init(j);
					if (j >= this.GlobalPathNodeList.Count - 1)
					{
						j = -1;
						flag = true;
					}
				}
				else
				{
					pathfinderNode2.RegisterNearbyNodes(this.GlobalPathNodeList);
				}
			}
			this.m_IsBuilt = true;
		}

		// Token: 0x060016D0 RID: 5840 RVA: 0x0007A3CC File Offset: 0x000785CC
		public List<PathfinderNode> SolvePath(Vector3 currentPosition, Vector3 targetPosition)
		{
			PathfinderNode pathfinderNode = this.FindStartNode(currentPosition);
			PathfinderNode pathfinderNode2 = this.FindEndNode(targetPosition);
			if (!pathfinderNode)
			{
				Debug.LogWarning("[UNABLE TO SOLVE PATH] - Pathfinding needs to be rebuilt!");
				return null;
			}
			if (!pathfinderNode2)
			{
				return null;
			}
			List<PathfinderNode> list = new List<PathfinderNode>();
			List<PathfinderNode> list2 = new List<PathfinderNode>();
			List<PathfinderNode> list3 = new List<PathfinderNode>();
			List<int> list4 = new List<int>();
			list2.Add(pathfinderNode);
			int num = 0;
			bool flag = false;
			bool flag2 = false;
			while (!flag)
			{
				if (list2.Count > 0)
				{
					for (int i = 0; i < list2.Count; i++)
					{
						PathfinderNode pathfinderNode3 = list2[i];
						pathfinderNode3.NodeScore = num;
						list3.Add(pathfinderNode3);
						list4.Add(pathfinderNode3.ID);
						if (pathfinderNode3.ID == pathfinderNode2.ID)
						{
							flag = true;
						}
					}
					if (!flag)
					{
						num++;
						if (num > 1000)
						{
							flag = true;
							flag2 = true;
						}
						list2 = this.FindClosestNearNodes(list2, list4);
					}
				}
				else
				{
					flag = true;
					flag2 = true;
				}
			}
			if (!flag2)
			{
				bool flag3 = false;
				PathfinderNode pathfinderNode4 = pathfinderNode2;
				list.Add(pathfinderNode2);
				while (!flag3)
				{
					if (list3.Count == 0)
					{
						flag3 = true;
					}
					else
					{
						bool flag4 = false;
						if (pathfinderNode2 == pathfinderNode)
						{
							flag4 = true;
							flag3 = true;
						}
						else
						{
							for (int j = 0; j < list3.Count; j++)
							{
								PathfinderNode pathfinderNode5 = list3[j];
								if (pathfinderNode4.ConnectedNodeIDs.Contains(pathfinderNode5.ID) && pathfinderNode5.NodeScore == pathfinderNode4.NodeScore - 1)
								{
									list.Add(pathfinderNode5);
									pathfinderNode4 = pathfinderNode5;
									flag4 = true;
									if (pathfinderNode5 == pathfinderNode)
									{
										flag3 = true;
									}
								}
							}
						}
						if (!flag4 && !flag3)
						{
							Debug.LogWarning(string.Concat(new string[]
							{
								"[UNABLE TO SOLVE PATH] - Path found, but somehow un-solveable? Node: ",
								pathfinderNode2.name,
								"|",
								pathfinderNode.name,
								"C:",
								flag4.ToString(),
								"S:",
								flag3.ToString()
							}));
							flag3 = true;
						}
					}
				}
				list.Reverse();
			}
			else
			{
				Debug.LogWarning("[UNABLE TO SOLVE PATH] - No path to end node " + pathfinderNode2.name);
			}
			return list;
		}

		// Token: 0x060016D1 RID: 5841 RVA: 0x0007A5EC File Offset: 0x000787EC
		private PathfinderNode FindStartNode(Vector3 currentPosition)
		{
			PathfinderNode pathfinderNode = null;
			float num = -1f;
			for (int i = 0; i < this.GlobalPathNodeList.Count; i++)
			{
				PathfinderNode pathfinderNode2 = this.GlobalPathNodeList[i];
				if (pathfinderNode2 && pathfinderNode2.ConnectedNodes.Count != 0)
				{
					float num2 = Vector3.Distance(pathfinderNode2.Position, currentPosition);
					if (num2 < num || num < 0f)
					{
						pathfinderNode = pathfinderNode2;
						num = num2;
					}
				}
			}
			return pathfinderNode;
		}

		// Token: 0x060016D2 RID: 5842 RVA: 0x0007A664 File Offset: 0x00078864
		public PathfinderNode FindEndNode(Vector3 targetPosition)
		{
			PathfinderNode pathfinderNode = null;
			float num = -1f;
			for (int i = 0; i < this.GlobalPathNodeList.Count; i++)
			{
				PathfinderNode pathfinderNode2 = this.GlobalPathNodeList[i];
				if (pathfinderNode2 && pathfinderNode2.ConnectedNodes.Count != 0)
				{
					float num2 = Vector3.Distance(pathfinderNode2.Position, targetPosition);
					Vector3 vector = targetPosition + Vector3.up * 2f;
					Vector3 vector2 = pathfinderNode2.Position + Vector3.up * 2f;
					if (!Physics.Linecast(vector, vector2, LayerMask.GetMask(new string[] { "Default" }), QueryTriggerInteraction.Ignore) && (num2 < num || num < 0f))
					{
						pathfinderNode = pathfinderNode2;
						num = num2;
					}
				}
			}
			return pathfinderNode;
		}

		// Token: 0x060016D3 RID: 5843 RVA: 0x0007A730 File Offset: 0x00078930
		private List<PathfinderNode> FindClosestNearNodes(List<PathfinderNode> OpenNodes, List<int> ScoredNodes)
		{
			List<PathfinderNode> list = new List<PathfinderNode>();
			for (int i = 0; i < OpenNodes.Count; i++)
			{
				for (int j = 0; j < OpenNodes[i].ConnectedNodes.Count; j++)
				{
					if (!list.Contains(OpenNodes[i].ConnectedNodes[j]) && !ScoredNodes.Contains(OpenNodes[i].ConnectedNodes[j].ID))
					{
						list.Add(OpenNodes[i].ConnectedNodes[j]);
					}
				}
			}
			return list;
		}

		// Token: 0x060016D4 RID: 5844 RVA: 0x0007A7C4 File Offset: 0x000789C4
		public void CheckCombatStatus()
		{
			CombatStatus combatStatus = CombatStatus.Idle;
			if (GameManager.Instance.Player.CurrentStatus == CombatStatus.Hiding)
			{
				combatStatus = CombatStatus.Hiding;
			}
			for (int i = 0; i < this.ConnectedAi.Count; i++)
			{
				if (this.ConnectedAi[i].CurrentTarget && GameManager.Instance.Player.CurrentStatus != CombatStatus.Hiding)
				{
					combatStatus = CombatStatus.InCombat;
				}
			}
			GameManager.Instance.Player.SetCombatStatus(combatStatus);
		}

		// Token: 0x060016D5 RID: 5845 RVA: 0x0007A83C File Offset: 0x00078A3C
		public void RemoveNode(PathfinderNode node)
		{
			for (int i = 0; i < this.GlobalPathNodeList.Count; i++)
			{
				PathfinderNode pathfinderNode = this.GlobalPathNodeList[i];
				for (int j = pathfinderNode.ConnectedNodes.Count - 1; j > -1; j--)
				{
					PathfinderNode pathfinderNode2 = pathfinderNode.ConnectedNodes[j];
					if (pathfinderNode2.Equals(node))
					{
						pathfinderNode.ConnectedNodes.Remove(pathfinderNode2);
					}
				}
			}
			if (this.GlobalPathNodeList.Contains(node))
			{
				this.GlobalPathNodeList.Remove(node);
			}
		}

		// Token: 0x060016D6 RID: 5846 RVA: 0x0007A8C4 File Offset: 0x00078AC4
		public void SetNoiseLocation(Vector3 position)
		{
			this.SoundLocation = position;
			if (this.ListeningAi != null)
			{
				for (int i = 0; i < this.ListeningAi.Count; i++)
				{
					this.ListeningAi[i].SetNoiseLocation(this.SoundLocation);
				}
			}
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x0007A90D File Offset: 0x00078B0D
		public void AddSoundAi(Ch4_SoundBasedAI ai)
		{
			if (this.ListeningAi != null && !this.ListeningAi.Contains(ai))
			{
				this.ListeningAi.Add(ai);
			}
		}

		// Token: 0x060016D8 RID: 5848 RVA: 0x0007A931 File Offset: 0x00078B31
		public void RemoveSoundAi(Ch4_SoundBasedAI ai)
		{
			if (this.ListeningAi != null && this.ListeningAi.Contains(ai))
			{
				this.ListeningAi.Remove(ai);
			}
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x0007A956 File Offset: 0x00078B56
		public void ClearSoundAi()
		{
			if (this.ListeningAi != null)
			{
				this.ListeningAi.Clear();
				this.ListeningAi = null;
			}
		}

		// Token: 0x060016DA RID: 5850 RVA: 0x0007A974 File Offset: 0x00078B74
		public void ClearAndDisposeSoundAi()
		{
			if (this.ListeningAi != null)
			{
				for (int i = 0; i < this.ListeningAi.Count; i++)
				{
					Ch4_SoundBasedAI ch4_SoundBasedAI = this.ListeningAi[i];
					if (ch4_SoundBasedAI)
					{
						ch4_SoundBasedAI.Dispose();
					}
				}
				this.ListeningAi.Clear();
				this.ListeningAi = null;
			}
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x0007A9CC File Offset: 0x00078BCC
		private void ResetSoundAi()
		{
			this.ClearSoundAi();
			this.ListeningAi = new List<Ch4_SoundBasedAI>();
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x0007A9DF File Offset: 0x00078BDF
		public void AddAi(BaseAiController ai)
		{
			if (!this.ConnectedAi.Contains(ai))
			{
				this.ConnectedAi.Add(ai);
			}
		}

		// Token: 0x060016DD RID: 5853 RVA: 0x0007A9FB File Offset: 0x00078BFB
		public void RemoveAi(BaseAiController ai)
		{
			if (this.ConnectedAi.Contains(ai))
			{
				this.ConnectedAi.Remove(ai);
			}
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x0007AA18 File Offset: 0x00078C18
		public void ClearAllAi()
		{
			List<BaseAiController> list = new List<BaseAiController>(this.ConnectedAi);
			for (int i = 0; i < list.Count; i++)
			{
				list[i].Dispose();
			}
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x0007AA4E File Offset: 0x00078C4E
		private void ResetConnectedAi()
		{
			this.ClearConnectedAi();
			this.ConnectedAi = new List<BaseAiController>();
		}

		// Token: 0x060016E0 RID: 5856 RVA: 0x0007AA61 File Offset: 0x00078C61
		private void ClearConnectedAi()
		{
			if (this.ConnectedAi != null)
			{
				this.ConnectedAi.Clear();
				this.ConnectedAi = null;
			}
		}

		// Token: 0x060016E1 RID: 5857 RVA: 0x0007AA7D File Offset: 0x00078C7D
		private void ResetNodeList()
		{
			this.ClearNodeList();
			this.GlobalPathNodeList = new List<PathfinderNode>();
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x0007AA90 File Offset: 0x00078C90
		private void ClearNodeList()
		{
			if (this.GlobalPathNodeList != null)
			{
				this.GlobalPathNodeList.Clear();
				this.GlobalPathNodeList = null;
			}
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x0007AAAC File Offset: 0x00078CAC
		public void AddAllyTarget(Transform target)
		{
			if (this.AllyTargets == null)
			{
				this.ResetAllyTargets();
			}
			if (!this.AllyTargets.Contains(target))
			{
				this.AllyTargets.Add(target);
			}
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x0007AAD6 File Offset: 0x00078CD6
		public void RemoveAllyTarget(Transform target)
		{
			if (this.AllyTargets.Contains(target))
			{
				this.AllyTargets.Remove(target);
			}
		}

		// Token: 0x060016E5 RID: 5861 RVA: 0x0007AAF3 File Offset: 0x00078CF3
		public bool CheckAllyTarget(Transform target)
		{
			return this.AllyTargets != null && this.AllyTargets.Contains(target);
		}

		// Token: 0x060016E6 RID: 5862 RVA: 0x0007AB10 File Offset: 0x00078D10
		public void CleanAllyTargets()
		{
			if (this.AllyTargets != null)
			{
				for (int i = this.AllyTargets.Count - 1; i >= 0; i--)
				{
					if (this.AllyTargets[i] == null)
					{
						this.AllyTargets.RemoveAt(i);
					}
				}
			}
		}

		// Token: 0x060016E7 RID: 5863 RVA: 0x0007AB5D File Offset: 0x00078D5D
		private void ResetAllyTargets()
		{
			this.AllyTargets = new List<Transform>();
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x0007AB6A File Offset: 0x00078D6A
		protected override void OnDisposed()
		{
			this.ClearConnectedAi();
			this.ClearNodeList();
			base.OnDisposed();
		}

		// Token: 0x040014F9 RID: 5369
		private bool m_IsBuilt;
	}
}

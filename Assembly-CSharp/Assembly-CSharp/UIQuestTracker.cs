using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020006CA RID: 1738
public class UIQuestTracker : MonoBehaviour
{
	// Token: 0x06003262 RID: 12898 RVA: 0x0016304A File Offset: 0x0016124A
	private void Start()
	{
		this.Init(Entities.Instance.me.wrapper.transform, Game.Instance.cam.transform);
		this.UpdateTracker();
	}

	// Token: 0x06003263 RID: 12899 RVA: 0x0016307C File Offset: 0x0016127C
	public void InitCompass()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/QuestCompass"));
		gameObject.transform.SetParent(Game.Instance.transform, false);
		this.Compass = gameObject.GetComponent<QuestCompass>();
		this.sprQuest.gameObject.SetActive(true);
		this.Compass.gameObject.SetActive(false);
		this.sprCompass.gameObject.SetActive(false);
		this.lblDistance.gameObject.SetActive(false);
	}

	// Token: 0x06003264 RID: 12900 RVA: 0x001630FF File Offset: 0x001612FF
	private void Init(Transform player, Transform camera)
	{
		this.InitCompass();
		this.playerTform = player;
		this.Compass.Setup(player, camera);
		this.isInitialized = true;
	}

	// Token: 0x06003265 RID: 12901 RVA: 0x00163124 File Offset: 0x00161324
	public void OnEnable()
	{
		Session.MyPlayerData.QuestObjectiveUpdated += this.OnQuestObjectiveUpdated;
		this.current = Session.MyPlayerData.CurrentlyTrackedQuest;
		ApopDownloader.LoadEnd += this.OnApopLoaded;
		InteractiveMachine.AnyMachineActiveUpdated += this.OnAnyMachineActiveUpdated;
		NPC.AnyNPCStateUpdated += this.OnAnyNPCStateUpdated;
	}

	// Token: 0x06003266 RID: 12902 RVA: 0x0016318C File Offset: 0x0016138C
	public void OnDisable()
	{
		this.current = null;
		this.SetTarget(null, IndicatorFX.None);
		Session.MyPlayerData.QuestObjectiveUpdated -= this.OnQuestObjectiveUpdated;
		ApopDownloader.LoadEnd -= this.OnApopLoaded;
		InteractiveMachine.AnyMachineActiveUpdated -= this.OnAnyMachineActiveUpdated;
		NPC.AnyNPCStateUpdated -= this.OnAnyNPCStateUpdated;
	}

	// Token: 0x06003267 RID: 12903 RVA: 0x001631F4 File Offset: 0x001613F4
	private void Update()
	{
		this.timeElapsed += Time.deltaTime;
		if (this.timeElapsed >= 1f)
		{
			this.timeElapsed = 0f;
			this.UpdateTracker();
		}
		if (!this.target.IsNull())
		{
			if (this.target.TrackedTransform == null)
			{
				return;
			}
			int num = (int)(this.target.TrackedTransform.position - this.playerTform.position).magnitude;
			if (num != this.lastDistance)
			{
				this.lblDistance.text = num.ToString();
				this.lastDistance = num;
			}
		}
	}

	// Token: 0x06003268 RID: 12904 RVA: 0x0016329E File Offset: 0x0016149E
	private void OnAnyNPCStateUpdated()
	{
		this.UpdateTracker();
	}

	// Token: 0x06003269 RID: 12905 RVA: 0x001632A6 File Offset: 0x001614A6
	private void OnAnyMachineActiveUpdated(InteractiveMachine machine)
	{
		this.UpdateTracker();
	}

	// Token: 0x0600326A RID: 12906 RVA: 0x001632AE File Offset: 0x001614AE
	private void OnAnyNPCSpawnActiveUpdated(NPCSpawn spawn)
	{
		this.UpdateTracker();
	}

	// Token: 0x0600326B RID: 12907 RVA: 0x001632B8 File Offset: 0x001614B8
	private void SetTarget(ITrackable value, IndicatorFX indicatorFX = IndicatorFX.None)
	{
		if (this.target == value)
		{
			return;
		}
		if (!this.target.IsNull())
		{
			this.target.Untrack();
		}
		this.target = value;
		if (!this.target.IsNull())
		{
			this.target.Track(indicatorFX);
		}
	}

	// Token: 0x0600326C RID: 12908 RVA: 0x00163307 File Offset: 0x00161507
	private void OnActiveUpdated(bool obj)
	{
		this.UpdateTracker();
	}

	// Token: 0x0600326D RID: 12909 RVA: 0x0016330F File Offset: 0x0016150F
	private void OnQuestObjectiveUpdated(int questID, int qoid)
	{
		if (this.current != null && this.current.ID == questID)
		{
			this.UpdateTracker();
		}
	}

	// Token: 0x170004EC RID: 1260
	// (get) Token: 0x0600326E RID: 12910 RVA: 0x0016332D File Offset: 0x0016152D
	// (set) Token: 0x0600326F RID: 12911 RVA: 0x00163335 File Offset: 0x00161535
	public bool Visible
	{
		get
		{
			return this.visible;
		}
		set
		{
			if (this.visible != value)
			{
				this.visible = value;
				base.gameObject.SetActive(this.visible);
			}
		}
	}

	// Token: 0x06003270 RID: 12912 RVA: 0x00163358 File Offset: 0x00161558
	public void ShowQuest(Quest quest)
	{
		this.current = quest;
		if (this.current == null)
		{
			this.Visible = false;
			return;
		}
		this.Visible = true;
		this.UpdateTracker();
	}

	// Token: 0x06003271 RID: 12913 RVA: 0x0016337E File Offset: 0x0016157E
	private IEnumerator blinkRoutine()
	{
		DateTime endTime = DateTime.UtcNow.AddSeconds(5.0);
		this.bgPulse.enabled = true;
		while (DateTime.UtcNow < endTime)
		{
			yield return null;
		}
		this.bgPulse.enabled = this.IsPulsing;
		yield break;
	}

	// Token: 0x06003272 RID: 12914 RVA: 0x0016338D File Offset: 0x0016158D
	public void Blink()
	{
		base.StartCoroutine(this.blinkRoutine());
	}

	// Token: 0x06003273 RID: 12915 RVA: 0x0016339C File Offset: 0x0016159C
	private void UpdateTracker()
	{
		if (this.current == null || !this.isInitialized)
		{
			return;
		}
		ITrackable trackable = null;
		IndicatorFX indicatorFX = IndicatorFX.None;
		this.sprCheck.gameObject.SetActive(false);
		this.IsCompassVisible = false;
		this.IsPulsing = false;
		this.ShortText.text = this.current.Name;
		this.ObjectiveText.text = "";
		if (Session.MyPlayerData.IsQuestComplete(this.current.ID))
		{
			this.ObjectiveText.text = "Quest Ready for Turn In!";
			if (this.current.TurnInType == QuestTurnInType.QuestGiver)
			{
				if (this.current.HideTurnIn)
				{
					trackable = null;
					indicatorFX = IndicatorFX.None;
				}
				else if (Game.Instance.AreaData != null && Game.Instance.AreaData.id == this.current.MapEndID)
				{
					if (Game.Instance.AreaData.currentCellID == this.current.TurnInNpcCellId)
					{
						NPC npcBySpawnId = Entities.Instance.GetNpcBySpawnId(this.current.TurnInNpcSpawnId);
						if (npcBySpawnId != null && npcBySpawnId.wrapper != null)
						{
							trackable = npcBySpawnId;
							indicatorFX = IndicatorFX.Beam;
						}
					}
				}
				else
				{
					NPC npc = this.FindNPCWithQuest(this.current.ID);
					if (npc != null)
					{
						trackable = npc;
						indicatorFX = IndicatorFX.Beam;
					}
					else
					{
						this.ObjectiveText.text = "Travel to " + this.current.EndMapName;
						int num;
						Game.Instance.GetWaypointByTargetMapIDs(new List<int>
						{
							this.current.MapEndID
						}, out trackable, out num);
						indicatorFX = IndicatorFX.Beam;
					}
				}
				if (trackable == null)
				{
					NPC npc2 = this.FindNPCWithTransfer(this.current.MapEndID, this.current.TurnInNpcCellId);
					if (npc2 != null)
					{
						trackable = npc2;
						indicatorFX = IndicatorFX.Beam;
					}
				}
			}
			else
			{
				this.ObjectiveText.text = "Quest Complete!";
				this.IsPulsing = true;
			}
		}
		else
		{
			QuestObjective curObj = null;
			string str = (this.current.Objectives.Count > 1) ? " ..." : "";
			foreach (QuestObjective questObjective in this.current.Objectives)
			{
				if (Session.MyPlayerData.IsQuestObjectiveInProgress(this.current.ID, questObjective.ID))
				{
					curObj = questObjective;
					break;
				}
			}
			if (curObj != null)
			{
				this.ObjectiveText.text = Session.MyPlayerData.GetQuestObjectiveProgressText(curObj) + str;
				if (curObj.IsMapHidden || (Game.Instance.AreaData != null && Game.Instance.AreaData.id == curObj.MapID))
				{
					if (curObj.Type == QuestObjectiveType.Interact)
					{
						trackable = this.FindMachineByQOID(curObj.ID);
						indicatorFX = curObj.IndicatorFX;
					}
					else if ((curObj.Type == QuestObjectiveType.Talk || curObj.Type == QuestObjectiveType.Escort) && Game.Instance.AreaData.currentCellID == curObj.CellID)
					{
						if (curObj.RefIDs != null)
						{
							NPC npcBySpawnId2 = Entities.Instance.GetNpcBySpawnId(curObj.RefID);
							if (npcBySpawnId2 != null && npcBySpawnId2.wrapper != null)
							{
								trackable = npcBySpawnId2;
								indicatorFX = curObj.IndicatorFX;
							}
						}
						else if (AccessLevels.CanReceiveErrorMessages(Entities.Instance.me))
						{
							this.DisplayNullNPCIDError(curObj);
						}
					}
					else if (curObj.Type == QuestObjectiveType.Killcount)
					{
						float num2 = (this.target.IsNull() || this.target.TrackedTransform == null) ? 2.1474836E+09f : Vector3.Distance(this.target.TrackedTransform.position, this.playerTform.position);
						if (curObj.RefIDs != null)
						{
							List<NPC> activeNpcsByNpcIds = Entities.Instance.GetActiveNpcsByNpcIds(curObj.RefIDs);
							if (activeNpcsByNpcIds.Count > 0)
							{
								using (List<NPC>.Enumerator enumerator2 = activeNpcsByNpcIds.GetEnumerator())
								{
									while (enumerator2.MoveNext())
									{
										NPC npc3 = enumerator2.Current;
										float num3 = Vector3.Distance(npc3.position, this.playerTform.position);
										if ((num3 + 10f < num2 || (trackable == null && this.target == npc3)) && npc3.wrapper != null)
										{
											num2 = num3;
											trackable = npc3;
										}
									}
									goto IL_952;
								}
							}
							IEnumerable<KeyValuePair<int, List<int>>> npcSpawnInfos = Game.Instance.AreaData.NpcSpawnInfos;
							Func<KeyValuePair<int, List<int>>, bool> predicate;
							Func<KeyValuePair<int, List<int>>, bool> <>9__0;
							if ((predicate = <>9__0) == null)
							{
								Func<int, bool> <>9__1;
								predicate = (<>9__0 = delegate(KeyValuePair<int, List<int>> x)
								{
									IEnumerable<int> value = x.Value;
									Func<int, bool> predicate2;
									if ((predicate2 = <>9__1) == null)
									{
										predicate2 = (<>9__1 = ((int y) => curObj.RefIDs.Contains(y)));
									}
									return value.Any(predicate2);
								});
							}
							using (IEnumerator<KeyValuePair<int, List<int>>> enumerator3 = npcSpawnInfos.Where(predicate).GetEnumerator())
							{
								while (enumerator3.MoveNext())
								{
									KeyValuePair<int, List<int>> keyValuePair = enumerator3.Current;
									NPCSpawn npcSpawn = Game.Instance.GetNpcSpawn(keyValuePair.Key);
									if (!(npcSpawn == null))
									{
										NPC npcBySpawnId3 = Entities.Instance.GetNpcBySpawnId(npcSpawn.ID);
										if (npcBySpawnId3 != null && npcBySpawnId3.wrapper != null)
										{
											float num4 = Vector3.Distance(npcSpawn.transform.position, this.playerTform.position);
											if (num4 + 10f < num2 || (trackable == null && this.target == npcBySpawnId3))
											{
												num2 = num4;
												trackable = npcBySpawnId3;
											}
										}
									}
								}
								goto IL_952;
							}
						}
						if (AccessLevels.CanReceiveErrorMessages(Entities.Instance.me))
						{
							this.DisplayNullNPCIDError(curObj);
						}
					}
					else if (curObj.Type == QuestObjectiveType.Turnin)
					{
						if (curObj.RefIDs != null)
						{
							float num5 = (this.target.IsNull() || this.target.TrackedTransform == null) ? 2.1474836E+09f : Vector3.Distance(this.target.TrackedTransform.position, this.playerTform.position);
							foreach (NPC npc4 in Entities.Instance.GetActiveNPCs())
							{
								if (npc4.questObjectiveItems != null)
								{
									foreach (int num6 in npc4.questObjectiveItems.Keys)
									{
										if (num6 == curObj.ID)
										{
											using (List<int>.Enumerator enumerator5 = npc4.questObjectiveItems[num6].GetEnumerator())
											{
												while (enumerator5.MoveNext())
												{
													int item = enumerator5.Current;
													if (curObj.RefIDs.Contains(item))
													{
														float num7 = Vector3.Distance(npc4.position, this.playerTform.position);
														if ((num7 + 10f < num5 || (trackable == null && this.target == npc4)) && npc4.wrapper != null)
														{
															num5 = num7;
															trackable = npc4;
															break;
														}
														break;
													}
												}
												break;
											}
										}
									}
								}
							}
							using (List<BaseMachine>.Enumerator enumerator6 = (from x in BaseMachine.Map.Values
							where x is ResourceMachine
							select x).ToList<BaseMachine>().GetEnumerator())
							{
								while (enumerator6.MoveNext())
								{
									BaseMachine baseMachine = enumerator6.Current;
									ResourceMachine resourceMachine = baseMachine as ResourceMachine;
									foreach (int itemID in curObj.RefIDs)
									{
										if (resourceMachine.ContainsItem(itemID))
										{
											float num8 = Vector3.Distance(resourceMachine.transform.position, this.playerTform.position);
											if (num8 + 10f < num5 || (trackable == null && this.target == resourceMachine))
											{
												num5 = num8;
												trackable = resourceMachine;
											}
										}
									}
								}
								goto IL_952;
							}
						}
						if (AccessLevels.CanReceiveErrorMessages(Entities.Instance.me))
						{
							this.DisplayNullItemIDError(curObj);
						}
					}
				}
				else
				{
					ITrackable trackable2 = null;
					if (curObj.Type == QuestObjectiveType.Interact)
					{
						trackable2 = this.FindMachineByQOID(curObj.ID);
					}
					if (trackable2 != null)
					{
						trackable = trackable2;
						indicatorFX = curObj.IndicatorFX;
					}
					else
					{
						int index;
						Game.Instance.GetWaypointByTargetMapIDs(curObj.MapIDs, out trackable, out index);
						if (curObj.MapNames.Count > 0)
						{
							this.ObjectiveText.text = "Travel to " + curObj.MapNames[index];
						}
						else if (AccessLevels.CanReceiveErrorMessages(Entities.Instance.me))
						{
							this.DisplayNullMapIDError(curObj);
						}
						indicatorFX = IndicatorFX.Beam;
					}
				}
				IL_952:
				if (trackable == null)
				{
					NPC npc5 = this.FindNPCWithTransfer(curObj.MapID, curObj.CellID);
					if (npc5 != null)
					{
						trackable = npc5;
						indicatorFX = curObj.IndicatorFX;
					}
				}
				if (curObj.HideArrow)
				{
					trackable = null;
					indicatorFX = IndicatorFX.None;
				}
			}
		}
		this.SetTarget(trackable, indicatorFX);
		this.Compass.target = ((!this.target.IsNull()) ? this.target.TrackedTransform : null);
		this.IsCompassVisible = !this.target.IsNull();
	}

	// Token: 0x06003274 RID: 12916 RVA: 0x00163E4C File Offset: 0x0016204C
	private void OnApopLoaded(List<NPCIA> apops)
	{
		if (apops == null || this.current == null || !Session.MyPlayerData.IsQuestComplete(this.current.ID))
		{
			return;
		}
		this.UpdateTracker();
	}

	// Token: 0x06003275 RID: 12917 RVA: 0x00163E78 File Offset: 0x00162078
	private NPC FindNPCWithQuest(int questID)
	{
		foreach (NPCIA npcia in ApopMap.GetAllApops())
		{
			if (this.RecursiveSearchApops(npcia, this.current.ID))
			{
				return this.GetNPCByApopID(npcia.ID);
			}
		}
		return null;
	}

	// Token: 0x06003276 RID: 12918 RVA: 0x00163EE4 File Offset: 0x001620E4
	private NPC FindNPCWithTransfer(int mapID, int cellID)
	{
		foreach (NPCIA npcia in ApopMap.GetAllApops())
		{
			if (this.RecursiveSearchApopsTransfer(npcia, mapID, cellID))
			{
				return this.GetNPCByApopID(npcia.ID);
			}
		}
		return null;
	}

	// Token: 0x06003277 RID: 12919 RVA: 0x00163F48 File Offset: 0x00162148
	private NPC GetNPCByApopID(int apopID)
	{
		foreach (NPC npc in Entities.Instance.NpcList)
		{
			if (npc.ApopIDs != null && npc.ApopIDs.Contains(apopID))
			{
				return npc;
			}
		}
		return null;
	}

	// Token: 0x06003278 RID: 12920 RVA: 0x00163FB8 File Offset: 0x001621B8
	private bool RecursiveSearchApops(NPCIA npcia, int questID)
	{
		if (npcia is NPCIAAction)
		{
			NPCIAAction npciaaction = (NPCIAAction)npcia;
			if (npciaaction.Action is CTAQuestLoadCore)
			{
				return ((CTAQuestLoadCore)npciaaction.Action).TurnInQuestIDs.Contains(questID);
			}
		}
		if (npcia is NPCIAQuest)
		{
			return ((NPCIAQuest)npcia).QuestIDs.Contains(questID);
		}
		foreach (NPCIA npcia2 in npcia.children)
		{
			if (this.RecursiveSearchApops(npcia2, questID))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003279 RID: 12921 RVA: 0x00164064 File Offset: 0x00162264
	private bool RecursiveSearchApopsTransfer(NPCIA npcia, int mapID, int cellID)
	{
		NPCIAAction npciaaction = npcia as NPCIAAction;
		if (npciaaction != null)
		{
			CTATransferMapCore ctatransferMapCore = npciaaction.Action as CTATransferMapCore;
			if (ctatransferMapCore != null)
			{
				return ctatransferMapCore.MapID == mapID && ctatransferMapCore.CellID == cellID;
			}
		}
		foreach (NPCIA npcia2 in npcia.children)
		{
			if (this.RecursiveSearchApopsTransfer(npcia2, mapID, cellID))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600327A RID: 12922 RVA: 0x001640F4 File Offset: 0x001622F4
	public void OnClick()
	{
		UIQuest.ShowLog(this.current);
	}

	// Token: 0x0600327B RID: 12923 RVA: 0x00164104 File Offset: 0x00162304
	private ITrackable FindMachineByQOID(int qoid)
	{
		List<BaseMachine> list = new List<BaseMachine>();
		foreach (BaseMachine baseMachine in BaseMachine.Map.Values)
		{
			if (baseMachine.IsActive)
			{
				InteractiveMachine interactiveMachine = baseMachine as InteractiveMachine;
				if (interactiveMachine != null && interactiveMachine.HasQuestObjective(qoid))
				{
					list.Add(interactiveMachine);
				}
			}
		}
		if (list.Count == 1)
		{
			return list[0];
		}
		if (list.Count > 1)
		{
			BaseMachine result = null;
			float num = float.MaxValue;
			foreach (BaseMachine baseMachine2 in list)
			{
				float num2 = Vector3.Distance(baseMachine2.transform.position, this.playerTform.position);
				if (num2 < num)
				{
					result = baseMachine2;
					num = num2;
				}
			}
			return result;
		}
		return null;
	}

	// Token: 0x170004ED RID: 1261
	// (get) Token: 0x0600327C RID: 12924 RVA: 0x00164208 File Offset: 0x00162408
	// (set) Token: 0x0600327D RID: 12925 RVA: 0x00164210 File Offset: 0x00162410
	public bool IsPulsing
	{
		get
		{
			return this.isPulsing;
		}
		set
		{
			if (this.isPulsing != value)
			{
				this.isPulsing = value;
				this.bgPulse.enabled = this.isPulsing;
			}
		}
	}

	// Token: 0x170004EE RID: 1262
	// (get) Token: 0x0600327E RID: 12926 RVA: 0x00164233 File Offset: 0x00162433
	// (set) Token: 0x0600327F RID: 12927 RVA: 0x0016423C File Offset: 0x0016243C
	public bool IsCompassVisible
	{
		get
		{
			return this.isCompassVisible;
		}
		set
		{
			if (this.isCompassVisible != value)
			{
				this.isCompassVisible = value;
				if (this.isCompassVisible)
				{
					this.sprQuest.gameObject.SetActive(false);
					this.Compass.gameObject.SetActive(true);
					this.sprCompass.gameObject.SetActive(true);
					this.lblDistance.gameObject.SetActive(true);
					return;
				}
				this.sprQuest.gameObject.SetActive(true);
				this.Compass.gameObject.SetActive(false);
				this.sprCompass.gameObject.SetActive(false);
				this.lblDistance.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06003280 RID: 12928 RVA: 0x001642F0 File Offset: 0x001624F0
	private void DisplayNullNPCIDError(QuestObjective curObj)
	{
		this.ObjectiveText.text = "Quest Objective Error";
		Chat.SendAdminMessage(string.Concat(new string[]
		{
			"Error on Quest ID ",
			curObj.QuestID.ToString(),
			" - Objective ID ",
			curObj.ID.ToString(),
			" does not have at least one NPC ID assigned."
		}), "[FF0000]", Chat.FilterType.Notification);
	}

	// Token: 0x06003281 RID: 12929 RVA: 0x00164358 File Offset: 0x00162558
	private void DisplayNullItemIDError(QuestObjective curObj)
	{
		this.ObjectiveText.text = "Quest Objective Error";
		Chat.SendAdminMessage(string.Concat(new string[]
		{
			"Error on Quest ID ",
			curObj.QuestID.ToString(),
			" - Objective ID ",
			curObj.ID.ToString(),
			" does not have at least one item ID assigned."
		}), "[FF0000]", Chat.FilterType.Notification);
	}

	// Token: 0x06003282 RID: 12930 RVA: 0x001643C0 File Offset: 0x001625C0
	private void DisplayNullMapIDError(QuestObjective curObj)
	{
		this.ObjectiveText.text = "Quest Objective Error";
		Chat.SendAdminMessage(string.Concat(new string[]
		{
			"Error on Quest ID ",
			curObj.QuestID.ToString(),
			" - Objective ID ",
			curObj.ID.ToString(),
			" does not have at least one map ID assigned."
		}), "[FF0000]", Chat.FilterType.Notification);
	}

	// Token: 0x0400306F RID: 12399
	public UILabel ShortText;

	// Token: 0x04003070 RID: 12400
	public UILabel ObjectiveText;

	// Token: 0x04003071 RID: 12401
	public UISprite sprQuest;

	// Token: 0x04003072 RID: 12402
	public UISprite sprCheck;

	// Token: 0x04003073 RID: 12403
	public QuestCompass Compass;

	// Token: 0x04003074 RID: 12404
	public UITexture sprCompass;

	// Token: 0x04003075 RID: 12405
	public PulseColor bgPulse;

	// Token: 0x04003076 RID: 12406
	public UILabel lblDistance;

	// Token: 0x04003077 RID: 12407
	private Quest current;

	// Token: 0x04003078 RID: 12408
	private Transform playerTform;

	// Token: 0x04003079 RID: 12409
	private bool isInitialized;

	// Token: 0x0400307A RID: 12410
	private float timeElapsed;

	// Token: 0x0400307B RID: 12411
	private int lastDistance;

	// Token: 0x0400307C RID: 12412
	private ITrackable target;

	// Token: 0x0400307D RID: 12413
	private bool visible = true;

	// Token: 0x0400307E RID: 12414
	private bool isPulsing;

	// Token: 0x0400307F RID: 12415
	private bool isCompassVisible;
}

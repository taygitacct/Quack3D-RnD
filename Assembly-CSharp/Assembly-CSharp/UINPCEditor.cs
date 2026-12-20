using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using StatCurves;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020006AE RID: 1710
public class UINPCEditor : UIWindow
{
	// Token: 0x170004E0 RID: 1248
	// (get) Token: 0x0600308D RID: 12429 RVA: 0x0014E2D1 File Offset: 0x0014C4D1
	// (set) Token: 0x0600308E RID: 12430 RVA: 0x0014E2D8 File Offset: 0x0014C4D8
	public static UINPCEditor Instance { get; private set; }

	// Token: 0x0600308F RID: 12431 RVA: 0x0014E2E0 File Offset: 0x0014C4E0
	public static void Load()
	{
		if (UINPCEditor.Instance == null)
		{
			UIWindow.ClearWindows();
			UINPCEditor.Instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/NPCEditor"), UIManager.Instance.transform).GetComponent<UINPCEditor>();
			UINPCEditor.Instance.Init();
		}
		UINPCEditor.Instance.Refresh();
	}

	// Token: 0x06003090 RID: 12432 RVA: 0x0014E336 File Offset: 0x0014C536
	public static void Toggle()
	{
		if (UINPCEditor.Instance == null)
		{
			UINPCEditor.Load();
			return;
		}
		UINPCEditor.Instance.Close();
	}

	// Token: 0x06003091 RID: 12433 RVA: 0x0014E355 File Offset: 0x0014C555
	public void GotoMapEditor()
	{
		this.Close();
		UIMapEditor.Toggle();
	}

	// Token: 0x06003092 RID: 12434 RVA: 0x0014E364 File Offset: 0x0014C564
	public static void DeleteSpawner(int SpawnID)
	{
		NPCSpawn.SwapToActive(SpawnID);
		List<GameObject> list = new List<GameObject>();
		foreach (KeyValuePair<GameObject, int> keyValuePair in Game.Instance.AreaData.npcPathNodes)
		{
			GameObject key = keyValuePair.Key;
			if (keyValuePair.Value == SpawnID)
			{
				list.Add(key);
				UnityEngine.Object.Destroy(key);
			}
		}
		foreach (GameObject key2 in list)
		{
			Game.Instance.AreaData.npcPathNodes.Remove(key2);
		}
	}

	// Token: 0x06003093 RID: 12435 RVA: 0x0014E434 File Offset: 0x0014C634
	public static void DeletePathNode(int PathID)
	{
		List<GameObject> list = new List<GameObject>();
		foreach (KeyValuePair<GameObject, int> keyValuePair in Game.Instance.AreaData.npcPathNodes)
		{
			GameObject key = keyValuePair.Key;
			if (key.GetComponent<SpawnEditorPathNode>().PathID == PathID)
			{
				list.Add(key);
				UnityEngine.Object.Destroy(key);
			}
		}
		foreach (GameObject key2 in list)
		{
			Game.Instance.AreaData.npcPathNodes.Remove(key2);
		}
	}

	// Token: 0x06003094 RID: 12436 RVA: 0x0014E504 File Offset: 0x0014C704
	public static void CreateRequirements(int SpawnID, string Requirements)
	{
		if (string.IsNullOrEmpty(Requirements))
		{
			return;
		}
		NPCSpawn npcspawn = NPCSpawn.Map[SpawnID];
		foreach (JToken jtoken in JArray.Parse(Requirements))
		{
			string text = (string)jtoken["$type"];
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 2639157379U)
			{
				if (num <= 1023156667U)
				{
					if (num <= 117362506U)
					{
						if (num != 85639793U)
						{
							if (num == 117362506U)
							{
								if (text == "IAMapRequired")
								{
									IAMapRequired iamapRequired = npcspawn.gameObject.AddComponent<IAMapRequired>();
									int.TryParse((string)jtoken["MapID"], out iamapRequired.MapID);
									int num2 = 0;
									if (jtoken["Not"] != null)
									{
										int.TryParse((string)jtoken["Not"], out num2);
									}
									iamapRequired.Not = (num2 > 0);
									npcspawn.AddRequirement(iamapRequired);
								}
							}
						}
						else if (text == "IAItemRequired")
						{
							IAItemRequired iaitemRequired = npcspawn.gameObject.AddComponent<IAItemRequired>();
							int.TryParse((string)jtoken["ItemID"], out iaitemRequired.ItemID);
							int.TryParse((string)jtoken["Quantity"], out iaitemRequired.Quantity);
							iaitemRequired.Comparison = Util.GetComparison((string)jtoken["Comparison"]);
							npcspawn.AddRequirement(iaitemRequired);
						}
					}
					else if (num != 232590528U)
					{
						if (num == 1023156667U)
						{
							if (text == "IAAllMonstersCleared")
							{
								IAAllMonstersCleared requirement = npcspawn.gameObject.AddComponent<IAAllMonstersCleared>();
								npcspawn.AddRequirement(requirement);
							}
						}
					}
					else if (text == "IAItemEquippedRequired")
					{
						IAItemEquippedRequired iaitemEquippedRequired = npcspawn.gameObject.AddComponent<IAItemEquippedRequired>();
						int.TryParse((string)jtoken["ItemID"], out iaitemEquippedRequired.ItemID);
						bool.TryParse((string)jtoken["Not"], out iaitemEquippedRequired.Not);
						npcspawn.AddRequirement(iaitemEquippedRequired);
					}
				}
				else if (num <= 1132177544U)
				{
					if (num != 1048016269U)
					{
						if (num == 1132177544U)
						{
							if (text == "IABitFlagValueRequired")
							{
								IABitFlagValueRequired iabitFlagValueRequired = npcspawn.gameObject.AddComponent<IABitFlagValueRequired>();
								iabitFlagValueRequired.BitFlagName = (string)jtoken["BitFlagName"];
								byte.TryParse((string)jtoken["BitFlagIndex"], out iabitFlagValueRequired.BitFlagIndex);
								int num3;
								int.TryParse((string)jtoken["Value"], out num3);
								iabitFlagValueRequired.Value = (num3 != 0);
								npcspawn.AddRequirement(iabitFlagValueRequired);
							}
						}
					}
					else if (text == "IABitFlagRequired")
					{
						IABitFlagRequired iabitFlagRequired = npcspawn.gameObject.AddComponent<IABitFlagRequired>();
						iabitFlagRequired.BitFlagName = (string)jtoken["BitFlagName"];
						byte.TryParse((string)jtoken["BitFlagIndex"], out iabitFlagRequired.BitFlagIndex);
						npcspawn.AddRequirement(iabitFlagRequired);
					}
				}
				else if (num != 2099546229U)
				{
					if (num != 2241122860U)
					{
						if (num == 2639157379U)
						{
							if (text == "IAQuestObjectiveRequired")
							{
								IAQuestObjectiveRequired iaquestObjectiveRequired = npcspawn.gameObject.AddComponent<IAQuestObjectiveRequired>();
								int.TryParse((string)jtoken["QuestID"], out iaquestObjectiveRequired.QuestID);
								int.TryParse((string)jtoken["QOID"], out iaquestObjectiveRequired.QOID);
								bool.TryParse((string)jtoken["Not"], out iaquestObjectiveRequired.Not);
								npcspawn.AddRequirement(iaquestObjectiveRequired);
							}
						}
					}
					else if (text == "IAMachineStateRequired")
					{
						IAMachineStateRequired iamachineStateRequired = npcspawn.gameObject.AddComponent<IAMachineStateRequired>();
						byte.TryParse((string)jtoken["State"], out iamachineStateRequired.State);
						iamachineStateRequired.Not = (int.Parse((string)jtoken["Not"]) > 0);
						iamachineStateRequired.MachineID = int.Parse((string)jtoken["MachineID"]);
						npcspawn.AddRequirement(iamachineStateRequired);
					}
				}
				else if (text == "IAClassEquippedRequired")
				{
					IAClassEquippedRequired iaclassEquippedRequired = npcspawn.gameObject.AddComponent<IAClassEquippedRequired>();
					int.TryParse((string)jtoken["ClassID"], out iaclassEquippedRequired.ClassID);
					bool.TryParse((string)jtoken["Not"], out iaclassEquippedRequired.Not);
					npcspawn.AddRequirement(iaclassEquippedRequired);
				}
			}
			else if (num <= 3110607759U)
			{
				if (num <= 2814334373U)
				{
					if (num != 2781027166U)
					{
						if (num == 2814334373U)
						{
							if (text == "IAUserRequired")
							{
								IAUserRequired iauserRequired = npcspawn.gameObject.AddComponent<IAUserRequired>();
								int.TryParse((string)jtoken["UserID"], out iauserRequired.UserID);
								int num4 = 0;
								if (jtoken["Not"] != null)
								{
									int.TryParse((string)jtoken["Not"], out num4);
								}
								iauserRequired.Not = (num4 > 0);
								npcspawn.AddRequirement(iauserRequired);
							}
						}
					}
					else if (text == "IANPCStateRequired")
					{
						IANPCStateRequired ianpcstateRequired = npcspawn.gameObject.AddComponent<IANPCStateRequired>();
						NPCSpawn[] array = UnityEngine.Object.FindObjectsOfType<NPCSpawn>(true);
						int num5;
						int.TryParse((string)jtoken["SpawnID"], out num5);
						int num6 = 0;
						if (jtoken["Not"] != null)
						{
							int.TryParse((string)jtoken["Not"], out num6);
						}
						ianpcstateRequired.Not = (num6 > 0);
						foreach (NPCSpawn npcspawn2 in array)
						{
							if (npcspawn2.ID == num5)
							{
								ianpcstateRequired.Spawn = npcspawn2;
								break;
							}
						}
						byte.TryParse((string)jtoken["State"], out ianpcstateRequired.State);
						npcspawn.AddRequirement(ianpcstateRequired);
					}
				}
				else if (num != 2953798835U)
				{
					if (num == 3110607759U)
					{
						if (text == "IAQuestObjectiveCompleted")
						{
							IAQuestObjectiveCompleted iaquestObjectiveCompleted = npcspawn.gameObject.AddComponent<IAQuestObjectiveCompleted>();
							int.TryParse((string)jtoken["QuestID"], out iaquestObjectiveCompleted.QuestID);
							int.TryParse((string)jtoken["QOID"], out iaquestObjectiveCompleted.QOID);
							int num7 = 0;
							if (jtoken["Not"] != null)
							{
								int.TryParse((string)jtoken["Not"], out num7);
							}
							iaquestObjectiveCompleted.Not = (num7 > 0);
							npcspawn.AddRequirement(iaquestObjectiveCompleted);
						}
					}
				}
				else if (text == "IAQuestStringRequired")
				{
					IAQuestStringRequired iaquestStringRequired = npcspawn.gameObject.AddComponent<IAQuestStringRequired>();
					int.TryParse((string)jtoken["QSIndex"], out iaquestStringRequired.QSIndex);
					int.TryParse((string)jtoken["QSValue"], out iaquestStringRequired.QSValue);
					iaquestStringRequired.Comparison = Util.GetComparison((string)jtoken["Comparison"]);
					npcspawn.AddRequirement(iaquestStringRequired);
				}
			}
			else if (num <= 3520960106U)
			{
				if (num != 3286275343U)
				{
					if (num == 3520960106U)
					{
						if (text == "IAQuestRequired")
						{
							IAQuestRequired iaquestRequired = npcspawn.gameObject.AddComponent<IAQuestRequired>();
							int.TryParse((string)jtoken["QuestID"], out iaquestRequired.QuestID);
							bool.TryParse((string)jtoken["Not"], out iaquestRequired.Not);
							npcspawn.AddRequirement(iaquestRequired);
						}
					}
				}
				else if (text == "IATradeSkillLevelRequired")
				{
					IATradeSkillLevelRequired iatradeSkillLevelRequired = npcspawn.gameObject.AddComponent<IATradeSkillLevelRequired>();
					int.TryParse((string)jtoken["Level"], out iatradeSkillLevelRequired.level);
					int tradeSkillType = 0;
					int.TryParse((string)jtoken["Type"], out tradeSkillType);
					iatradeSkillLevelRequired.tradeSkillType = (TradeSkillType)tradeSkillType;
					iatradeSkillLevelRequired.comparison = Util.GetComparison((string)jtoken["Comparison"]);
					npcspawn.AddRequirement(iatradeSkillLevelRequired);
				}
			}
			else if (num != 3648439818U)
			{
				if (num != 4048132504U)
				{
					if (num == 4099548541U)
					{
						if (text == "IAWarProgressRequired")
						{
							IAWarProgressRequired iawarProgressRequired = npcspawn.gameObject.AddComponent<IAWarProgressRequired>();
							int.TryParse((string)jtoken["WarID"], out iawarProgressRequired.WarID);
							float.TryParse((string)jtoken["WarProgress"], out iawarProgressRequired.WarProgress);
							iawarProgressRequired.Comparison = Util.GetComparison((string)jtoken["Comparison"]);
							npcspawn.AddRequirement(iawarProgressRequired);
						}
					}
				}
				else if (text == "IAQuestCompleted")
				{
					IAQuestCompleted iaquestCompleted = npcspawn.gameObject.AddComponent<IAQuestCompleted>();
					int.TryParse((string)jtoken["QuestID"], out iaquestCompleted.QuestID);
					int num8 = 0;
					if (jtoken["Not"] != null)
					{
						int.TryParse((string)jtoken["Not"], out num8);
					}
					iaquestCompleted.Not = (num8 > 0);
					npcspawn.AddRequirement(iaquestCompleted);
				}
			}
			else if (text == "IALevelRequired")
			{
				IALevelRequired ialevelRequired = npcspawn.gameObject.AddComponent<IALevelRequired>();
				int.TryParse((string)jtoken["Level"], out ialevelRequired.Level);
				ialevelRequired.Comparison = Util.GetComparison((string)jtoken["Comparison"]);
				npcspawn.AddRequirement(ialevelRequired);
			}
		}
	}

	// Token: 0x06003095 RID: 12437 RVA: 0x0014EF98 File Offset: 0x0014D198
	public static void AddNpcSpawnerPlatformMesh(GameObject parent)
	{
		UnityEngine.Object.Instantiate<GameObject>(Resources.Load("UIElements/NPCEditor/NPC_Spawner_mesh") as GameObject, parent.transform);
	}

	// Token: 0x06003096 RID: 12438 RVA: 0x0014EFB8 File Offset: 0x0014D1B8
	public static void CreateSpawner(int SpawnID, Vector3 Path, int RotationY, bool AutoSpawn)
	{
		NPCSpawn.SwapToInactive(SpawnID);
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load("UIElements/NPCEditor/NPC_Spawner") as GameObject, Game.Instance.AreaData.dbSpawns.transform, true);
		gameObject.layer = 20;
		NPCSpawn component = gameObject.GetComponent<NPCSpawn>();
		component.AutoSpawn = AutoSpawn;
		NPCSpawn.Map[SpawnID] = component;
		component.ID = SpawnID;
		component.TargetTransform.position = Path;
		component.TargetTransform.rotation = Quaternion.Euler(0f, (float)RotationY, 0f);
	}

	// Token: 0x06003097 RID: 12439 RVA: 0x0014F044 File Offset: 0x0014D244
	public static void CreatePathNode(int SpawnID, int PathID, Vector3 Path)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load("UIElements/NPCEditor/NPC_Path_Node") as GameObject, Game.Instance.AreaData.dbSpawns.transform, true);
		gameObject.layer = 20;
		gameObject.transform.position = Path;
		gameObject.AddComponent<SpawnEditorPathNode>().PathID = PathID;
		TextMesh textMesh = new GameObject("ID Label").AddComponent<TextMesh>();
		textMesh.transform.SetParent(gameObject.transform);
		textMesh.text = SpawnID.ToString() + ": " + PathID.ToString();
		textMesh.transform.localPosition = new Vector3(0f, 0f, 2f);
		textMesh.characterSize = 0.1f;
		textMesh.anchor = TextAnchor.MiddleCenter;
		textMesh.alignment = TextAlignment.Center;
		textMesh.fontStyle = FontStyle.Bold;
		textMesh.fontSize = 25;
		textMesh.color = new Color(1f, 0.7764706f, 0f, 1f);
		textMesh.gameObject.AddComponent<simpleBillboard>().Flip = true;
		textMesh.gameObject.layer = 20;
		MeshCollider meshCollider = gameObject.AddComponent<MeshCollider>();
		meshCollider.convex = true;
		meshCollider.isTrigger = true;
		Game.Instance.AreaData.npcPathNodes.Add(gameObject, SpawnID);
	}

	// Token: 0x06003098 RID: 12440 RVA: 0x0014F188 File Offset: 0x0014D388
	public static void LinkPaths(int SpawnID)
	{
		List<GameObject> list = new List<GameObject>();
		foreach (KeyValuePair<GameObject, int> keyValuePair in Game.Instance.AreaData.npcPathNodes)
		{
			if (keyValuePair.Value == SpawnID)
			{
				list.Add(keyValuePair.Key);
			}
		}
		foreach (GameObject gameObject in list)
		{
			if (gameObject.GetComponent<LineRenderer>() != null)
			{
				UnityEngine.Object.Destroy(gameObject.GetComponent<LineRenderer>());
			}
			gameObject.AddComponent<LineRenderer>();
			LineRenderer component = gameObject.GetComponent<LineRenderer>();
			component.material.SetColor("_Color", Color.blue);
			component.widthMultiplier = 0.2f;
			component.SetPosition(0, NPCSpawn.GetSpawn(SpawnID).TargetTransform.position);
			component.SetPosition(1, gameObject.transform.position);
			int num = 2;
			foreach (GameObject gameObject2 in list)
			{
				if (!(gameObject2 == gameObject))
				{
					LineRenderer lineRenderer = component;
					int positionCount = lineRenderer.positionCount;
					lineRenderer.positionCount = positionCount + 1;
					component.SetPosition(num, gameObject2.transform.position);
					num++;
				}
			}
		}
	}

	// Token: 0x06003099 RID: 12441 RVA: 0x0014F328 File Offset: 0x0014D528
	public void OpenSpawnID(int SpawnID)
	{
		this.lastSpawnID = SpawnID;
		this.ClearSearch();
	}

	// Token: 0x0600309A RID: 12442 RVA: 0x0014F337 File Offset: 0x0014D537
	public void OpenPath(int SpawnID)
	{
		this.lastSpawnID = SpawnID;
		this.showPath = true;
		this.ClearSearch();
	}

	// Token: 0x0600309B RID: 12443 RVA: 0x0014F34D File Offset: 0x0014D54D
	public void HelloTest()
	{
		Chat.Notify("Hello!", "[FFB71C]", Chat.FilterType.Notification);
	}

	// Token: 0x0600309C RID: 12444 RVA: 0x0014F360 File Offset: 0x0014D560
	public void HideLeftPane()
	{
		this.LeftPanel.SetActive(false);
		this.Paths.SetActive(false);
		this.Details.SetActive(false);
		this.Edit.SetActive(false);
		this.AddNPC.SetActive(false);
		this.Requirements.SetActive(false);
		this.selectedNPC = null;
		this.selectedMeta = null;
		this.selectedPath = null;
	}

	// Token: 0x0600309D RID: 12445 RVA: 0x0014F3CC File Offset: 0x0014D5CC
	private void ShowLeftPane(int tab)
	{
		Gizmo.Disable(this.gizmoTarget);
		this.LeftPanel.SetActive(true);
		this.Paths.SetActive(false);
		this.Details.SetActive(false);
		this.Edit.SetActive(false);
		this.AddNPC.SetActive(false);
		this.Requirements.SetActive(false);
		if (this.Events != null)
		{
			this.Events.SetActive(false);
		}
		this.DetailsTab.SetActive(false);
		this.EditTab.SetActive(false);
		this.PathsTab.SetActive(false);
		this.ReqsTab.SetActive(false);
		if (this.EventsTab != null)
		{
			this.EventsTab.SetActive(false);
		}
		switch (tab)
		{
		case 0:
			this.Details.SetActive(true);
			this.DetailsTab.SetActive(true);
			return;
		case 1:
			this.Edit.SetActive(true);
			this.EditTab.SetActive(true);
			return;
		case 2:
			this.Paths.SetActive(true);
			this.PathsTab.SetActive(true);
			return;
		case 3:
			this.LeftPanel.SetActive(false);
			this.AddNPC.SetActive(true);
			return;
		case 4:
			this.Requirements.SetActive(true);
			this.ExistingRequirements.SetActive(true);
			this.RequirementAdder.SetActive(false);
			this.ReqsTab.SetActive(true);
			return;
		case 5:
			this.Events.SetActive(true);
			this.ExistingEvents.SetActive(true);
			this.EventAdder.SetActive(false);
			this.ExistingEventActions.SetActive(false);
			this.EventActionAdder.SetActive(false);
			this.EventsTab.SetActive(true);
			return;
		default:
			return;
		}
	}

	// Token: 0x0600309E RID: 12446 RVA: 0x0014F58C File Offset: 0x0014D78C
	public void showDetails()
	{
		this.ShowLeftPane(0);
		if (this.selectedMeta != null)
		{
			this.D_UpdatePos.SetActive(this.selectedMeta.IsDB);
			if (this.DetailsNeedSetup)
			{
				this.setupDetails();
				this.DetailsNeedSetup = false;
			}
		}
		UINPCEditor.LastTabState = 0;
	}

	// Token: 0x0600309F RID: 12447 RVA: 0x0014F5DC File Offset: 0x0014D7DC
	private void EnableGizmo()
	{
		if (this.selectedMeta != null)
		{
			if (this.gizmoTarget != null)
			{
				Gizmo.Disable(this.gizmoTarget);
			}
			NPCSpawn spawn = NPCSpawn.GetSpawn(this.selectedMeta.SpawnID);
			this.gizmoTarget = spawn.transform;
			Gizmo.Enable(this.gizmoTarget, delegate(Transform onUpdate)
			{
				UIInput posX = this.PosX;
				Vector3 position = onUpdate.position;
				posX.value = position.x.ToString();
				this.selectedMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.x = float.Parse(this.PosX.value);
				UIInput posY = this.PosY;
				position = onUpdate.position;
				posY.value = position.y.ToString();
				this.selectedMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.y = float.Parse(this.PosY.value);
				UIInput posZ = this.PosZ;
				position = onUpdate.position;
				posZ.value = position.z.ToString();
				this.selectedMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.z = float.Parse(this.PosZ.value);
				this.RotY.value = ((int)onUpdate.rotation.eulerAngles.y).ToString();
				int key = this.selectedMeta.RotationY.First<KeyValuePair<int, int>>().Key;
				this.selectedMeta.RotationY[key] = int.Parse(this.RotY.value);
			}, false, true, false);
		}
	}

	// Token: 0x060030A0 RID: 12448 RVA: 0x0014F644 File Offset: 0x0014D844
	public void showEdit()
	{
		if (!this.selectedMeta.IsDB)
		{
			return;
		}
		this.ShowLeftPane(1);
		this.EmptyEditList();
		this.EnableGizmo();
		if (this.selectedMeta != null)
		{
			foreach (KeyValuePair<string, int> keyValuePair in this.editItemProps)
			{
				GameObject gameObject = this.editPool.Get();
				gameObject.transform.SetParent(this.editListPrefab.transform.parent, false);
				gameObject.SetActive(true);
				UINPCEditItem component = gameObject.GetComponent<UINPCEditItem>();
				List<string> dropOptions = new List<string>();
				float num = 0f;
				float num2 = 0f;
				float num3 = 0f;
				float num4 = 0f;
				if (this.selectedMeta.Path.Count > 0)
				{
					num = this.selectedMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.x;
					num2 = this.selectedMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.y;
					num3 = this.selectedMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.z;
				}
				if (this.selectedMeta.RotationY.Count > 0)
				{
					num4 = (float)this.selectedMeta.RotationY.First<KeyValuePair<int, int>>().Value;
				}
				string key = keyValuePair.Key;
				uint num5 = <PrivateImplementationDetails>.ComputeStringHash(key);
				object value;
				if (num5 <= 2173414754U)
				{
					if (num5 <= 1096112509U)
					{
						if (num5 <= 174817312U)
						{
							if (num5 != 114219604U)
							{
								if (num5 != 146715820U)
								{
									if (num5 != 174817312U)
									{
										goto IL_9F9;
									}
									if (!(key == "Speed"))
									{
										goto IL_9F9;
									}
									dropOptions = new List<string>
									{
										"Walk",
										"Run"
									};
									int speed = this.selectedMeta.Speed;
									value = this.selectedMeta.Speed;
								}
								else
								{
									if (!(key == "Leash Radius"))
									{
										goto IL_9F9;
									}
									value = this.selectedMeta.LeashRadius.ToString();
								}
							}
							else
							{
								if (!(key == "Min Time"))
								{
									goto IL_9F9;
								}
								value = this.selectedMeta.MinTime.ToString();
							}
						}
						else if (num5 <= 791478185U)
						{
							if (num5 != 266367750U)
							{
								if (num5 != 791478185U)
								{
									goto IL_9F9;
								}
								if (!(key == "Auto Spawn"))
								{
									goto IL_9F9;
								}
								value = this.selectedMeta.AutoSpawn;
							}
							else
							{
								if (!(key == "Name"))
								{
									goto IL_9F9;
								}
								value = (string.IsNullOrEmpty(this.selectedNPC.NameOverride) ? "" : this.selectedNPC.NameOverride.ToString());
							}
						}
						else if (num5 != 1049596684U)
						{
							if (num5 != 1096112509U)
							{
								goto IL_9F9;
							}
							if (!(key == "Level"))
							{
								goto IL_9F9;
							}
							value = this.selectedNPC.Level.ToString();
						}
						else
						{
							if (!(key == "Respawn Time"))
							{
								goto IL_9F9;
							}
							value = this.selectedMeta.RespawnTime.ToString();
						}
					}
					else if (num5 <= 1254563644U)
					{
						if (num5 != 1129622460U)
						{
							if (num5 != 1194429066U)
							{
								if (num5 != 1254563644U)
								{
									goto IL_9F9;
								}
								if (!(key == "Apop ID"))
								{
									goto IL_9F9;
								}
								value = ((this.selectedNPC.ApopIDs != null) ? string.Join<int>(",", this.selectedNPC.ApopIDs) : "");
							}
							else
							{
								if (!(key == "Animations"))
								{
									goto IL_9F9;
								}
								value = this.selectedMeta.Animations;
							}
						}
						else
						{
							if (!(key == "Rotation Y"))
							{
								goto IL_9F9;
							}
							value = num4.ToString();
							this.RotY = component.textField;
						}
					}
					else if (num5 <= 1571571189U)
					{
						if (num5 != 1551512922U)
						{
							if (num5 != 1571571189U)
							{
								goto IL_9F9;
							}
							if (!(key == "Spawn ID"))
							{
								goto IL_9F9;
							}
							value = this.selectedMeta.SpawnID.ToString();
						}
						else
						{
							if (!(key == "Use Rotation"))
							{
								goto IL_9F9;
							}
							value = this.selectedMeta.UseRotation;
						}
					}
					else if (num5 != 1645452522U)
					{
						if (num5 != 2173414754U)
						{
							goto IL_9F9;
						}
						if (!(key == "Despawn Time"))
						{
							goto IL_9F9;
						}
						value = this.selectedMeta.DespawnTime.ToString();
					}
					else
					{
						if (!(key == "Spawn Rate"))
						{
							goto IL_9F9;
						}
						value = this.selectedNPC.Rate.ToString();
					}
				}
				else if (num5 <= 2798567088U)
				{
					if (num5 <= 2433571602U)
					{
						if (num5 != 2357768897U)
						{
							if (num5 != 2400016364U)
							{
								if (num5 != 2433571602U)
								{
									goto IL_9F9;
								}
								if (!(key == "Position X"))
								{
									goto IL_9F9;
								}
								value = num.ToString();
								this.PosX = component.textField;
							}
							else
							{
								if (!(key == "Position Z"))
								{
									goto IL_9F9;
								}
								value = num3.ToString();
								this.PosZ = component.textField;
							}
						}
						else
						{
							if (!(key == "Sequential Animations"))
							{
								goto IL_9F9;
							}
							value = this.selectedMeta.SequentialAnimations;
						}
					}
					else if (num5 <= 2531502189U)
					{
						if (num5 != 2450349221U)
						{
							if (num5 != 2531502189U)
							{
								goto IL_9F9;
							}
							if (!(key == "NPC ID"))
							{
								goto IL_9F9;
							}
							value = this.selectedNPC.NPCID.ToString();
						}
						else
						{
							if (!(key == "Position Y"))
							{
								goto IL_9F9;
							}
							value = num2.ToString();
							this.PosY = component.textField;
						}
					}
					else if (num5 != 2733068641U)
					{
						if (num5 != 2798567088U)
						{
							goto IL_9F9;
						}
						if (!(key == "Chain Radius"))
						{
							goto IL_9F9;
						}
						value = this.selectedMeta.ChainRadius.ToString();
					}
					else
					{
						if (!(key == "TeamID"))
						{
							goto IL_9F9;
						}
						value = this.selectedNPC.TeamID.ToString();
					}
				}
				else if (num5 <= 3362201823U)
				{
					if (num5 != 2995409669U)
					{
						if (num5 != 3305294724U)
						{
							if (num5 != 3362201823U)
							{
								goto IL_9F9;
							}
							if (!(key == "Allow Health Regeneration"))
							{
								goto IL_9F9;
							}
							value = this.selectedMeta.AllowRegeneration;
						}
						else
						{
							if (!(key == "Move Override"))
							{
								goto IL_9F9;
							}
							dropOptions = new List<string>
							{
								"None",
								"Wander",
								"Loop",
								"Pingpong",
								"OneWay"
							};
							int moveOverride = this.selectedMeta.MoveOverride;
							value = this.selectedMeta.MoveOverride;
						}
					}
					else
					{
						if (!(key == "Aggro Radius"))
						{
							goto IL_9F9;
						}
						value = this.selectedMeta.AggroRadius.ToString();
					}
				}
				else if (num5 <= 3890680946U)
				{
					if (num5 != 3583276990U)
					{
						if (num5 != 3890680946U)
						{
							goto IL_9F9;
						}
						if (!(key == "Max Time"))
						{
							goto IL_9F9;
						}
						value = this.selectedMeta.MaxTime.ToString();
					}
					else
					{
						if (!(key == "Reaction Override"))
						{
							goto IL_9F9;
						}
						dropOptions = new List<string>
						{
							"None",
							"Friendly",
							"Hostile",
							"Neutral",
							"Passive",
							"PassiveAggressive",
							"AgroAll",
							"AgroOtherKind",
							"AgroIgnore"
						};
						value = ((this.selectedNPC.ReactionOverride == null) ? new int?(0) : (this.selectedNPC.ReactionOverride + 1));
					}
				}
				else if (num5 != 4013882595U)
				{
					if (num5 != 4220257964U)
					{
						goto IL_9F9;
					}
					if (!(key == "Animation Overrides"))
					{
						goto IL_9F9;
					}
					string text = "";
					if (this.selectedNPC.AnimationOverrides != null && this.selectedNPC.AnimationOverrides.Count > 0)
					{
						foreach (KeyValuePair<string, string> keyValuePair2 in this.selectedNPC.AnimationOverrides)
						{
							text = string.Concat(new string[]
							{
								text,
								keyValuePair2.Key,
								":",
								keyValuePair2.Value,
								","
							});
						}
						text = text.Substring(0, text.Length - 1);
					}
					value = text;
				}
				else
				{
					if (!(key == "AutoChain"))
					{
						goto IL_9F9;
					}
					value = this.selectedMeta.AutoChain;
				}
				IL_A40:
				component.ConfigurePropertyInputUI(keyValuePair.Key, keyValuePair.Value, value, dropOptions);
				this.editList.Add(component);
				continue;
				IL_9F9:
				if (keyValuePair.Value == 0 || keyValuePair.Value == 3)
				{
					value = "";
					goto IL_A40;
				}
				if (keyValuePair.Value == 1)
				{
					value = false;
					goto IL_A40;
				}
				dropOptions = new List<string>
				{
					"None"
				};
				value = 0;
				goto IL_A40;
			}
		}
		this.editListPrefab.transform.parent.parent.GetComponent<UIScrollView>().UpdatePosition();
		UINPCEditor.LastTabState = 1;
	}

	// Token: 0x060030A1 RID: 12449 RVA: 0x0015012C File Offset: 0x0014E32C
	public void ClearEmptyTextEntry()
	{
		UIButton.current.transform.parent.GetComponent<UIInput>().text = "";
	}

	// Token: 0x060030A2 RID: 12450 RVA: 0x0015014C File Offset: 0x0014E34C
	private void EmptyEditList()
	{
		foreach (UINPCEditItem uinpceditItem in this.editList)
		{
			this.editPool.Release(uinpceditItem.gameObject);
		}
		this.editList.Clear();
	}

	// Token: 0x060030A3 RID: 12451 RVA: 0x001501B4 File Offset: 0x0014E3B4
	public void showPaths()
	{
		if (!this.selectedMeta.IsDB)
		{
			return;
		}
		this.ShowLeftPane(2);
		this.EmptyPathList();
		this.P_SelectedLabel.text = "Select a Path";
		if (this.selectedMeta != null)
		{
			bool flag = false;
			foreach (KeyValuePair<int, ComVector3> keyValuePair in this.selectedMeta.Path)
			{
				if (!flag)
				{
					flag = true;
				}
				else
				{
					GameObject gameObject = this.pathPool.Get();
					gameObject.transform.SetParent(this.pathListPrefab.transform.parent, false);
					gameObject.SetActive(true);
					UINPCPathItem component = gameObject.GetComponent<UINPCPathItem>();
					component.Load(keyValuePair.Key, new Vector3(keyValuePair.Value.x, keyValuePair.Value.y, keyValuePair.Value.z), this.selectedMeta.RotationY[keyValuePair.Key]);
					this.pathList.Add(component);
				}
			}
			this.PathsGrid.Reposition();
		}
		this.P_TrashBtn.GetComponent<UISprite>().gradientTop = Color.black;
		this.P_TrashBtn.GetComponent<UISprite>().gradientBottom = Color.black;
		this.selectedPath = null;
		this.P_UpdatePath.text = "Add Path";
		this.pathListPrefab.transform.parent.parent.parent.GetComponent<UIScrollView>().UpdatePosition();
		UINPCEditor.LastTabState = 2;
	}

	// Token: 0x060030A4 RID: 12452 RVA: 0x00150350 File Offset: 0x0014E550
	private void EmptyPathList()
	{
		foreach (UINPCPathItem uinpcpathItem in this.pathList)
		{
			this.pathPool.Release(uinpcpathItem.gameObject);
		}
		this.pathList.Clear();
		this.PathsGrid.Reposition();
	}

	// Token: 0x060030A5 RID: 12453 RVA: 0x001503C4 File Offset: 0x0014E5C4
	public void showAddNPC()
	{
		this.A_SpawnID.text = this.latestSpawnId.ToString();
		this.selectedMeta = null;
		this.selectedNPC = null;
		this.selectedPath = null;
		this.ShowLeftPane(3);
	}

	// Token: 0x060030A6 RID: 12454 RVA: 0x001503F8 File Offset: 0x0014E5F8
	public void showRequirements()
	{
		if (!this.selectedMeta.IsDB)
		{
			return;
		}
		this.ShowLeftPane(4);
		this.EmptyReqsMainList();
		this.PopulateExistingRequirementsDropdown();
		UINPCEditor.LastTabState = 4;
	}

	// Token: 0x060030A7 RID: 12455 RVA: 0x00150424 File Offset: 0x0014E624
	private void PopulateExistingRequirementsDropdown()
	{
		this.ExistingRequirementsDropdown.Clear();
		this.ExistingRequirementCountLabel.text = "";
		if (this.selectedMeta != null && !string.IsNullOrEmpty(this.selectedMeta.Requirements))
		{
			JArray jarray = JArray.Parse(this.selectedMeta.Requirements);
			for (int i = 0; i < jarray.Count; i++)
			{
				JToken value = jarray[i]["$type"];
				this.ExistingRequirementsDropdown.AddItem((i + 1).ToString() + ". " + this.GetMaskedName((string)value));
			}
			this.ExistingRequirementsDropdown.AddItem("Add Requirement");
			this.ExistingRequirementsDropdown.value = this.ExistingRequirementsDropdown.items[0];
			this.ExistingRequirementCountLabel.text = ((jarray.Count > 0) ? (jarray.Count.ToString() + " REQUIREMENT(S)") : "NO REQUIREMENTS");
		}
	}

	// Token: 0x060030A8 RID: 12456 RVA: 0x0015052C File Offset: 0x0014E72C
	private Dictionary<string, int> GetRequirementProps(string type)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(type);
		if (num <= 2639157379U)
		{
			if (num <= 1048016269U)
			{
				if (num <= 117362506U)
				{
					if (num != 85639793U)
					{
						if (num == 117362506U)
						{
							if (type == "IAMapRequired")
							{
								return new Dictionary<string, int>
								{
									{
										"MapID",
										0
									},
									{
										"Not",
										1
									}
								};
							}
						}
					}
					else if (type == "IAItemRequired")
					{
						return new Dictionary<string, int>
						{
							{
								"ItemID",
								0
							},
							{
								"Comparison",
								2
							},
							{
								"Quantity",
								0
							}
						};
					}
				}
				else if (num != 232590528U)
				{
					if (num == 1048016269U)
					{
						if (type == "IABitFlagRequired")
						{
							return new Dictionary<string, int>
							{
								{
									"BitFlagName",
									0
								},
								{
									"BitFlagIndex",
									0
								}
							};
						}
					}
				}
				else if (type == "IAItemEquippedRequired")
				{
					return new Dictionary<string, int>
					{
						{
							"ItemID",
							0
						},
						{
							"Not",
							1
						}
					};
				}
			}
			else if (num <= 2099546229U)
			{
				if (num != 1132177544U)
				{
					if (num == 2099546229U)
					{
						if (type == "IAClassEquippedRequired")
						{
							return new Dictionary<string, int>
							{
								{
									"ClassID",
									0
								},
								{
									"Not",
									1
								}
							};
						}
					}
				}
				else if (type == "IABitFlagValueRequired")
				{
					return new Dictionary<string, int>
					{
						{
							"BitFlagName",
							0
						},
						{
							"BitFlagIndex",
							0
						},
						{
							"Value",
							1
						}
					};
				}
			}
			else if (num != 2241122860U)
			{
				if (num == 2639157379U)
				{
					if (type == "IAQuestObjectiveRequired")
					{
						return new Dictionary<string, int>
						{
							{
								"QuestID",
								0
							},
							{
								"QOID",
								0
							},
							{
								"Not",
								1
							}
						};
					}
				}
			}
			else if (type == "IAMachineStateRequired")
			{
				return new Dictionary<string, int>
				{
					{
						"MachineID",
						0
					},
					{
						"State",
						0
					},
					{
						"Not",
						1
					}
				};
			}
		}
		else if (num <= 3110607759U)
		{
			if (num <= 2814334373U)
			{
				if (num != 2781027166U)
				{
					if (num == 2814334373U)
					{
						if (type == "IAUserRequired")
						{
							return new Dictionary<string, int>
							{
								{
									"UserID",
									0
								},
								{
									"Not",
									1
								}
							};
						}
					}
				}
				else if (type == "IANPCStateRequired")
				{
					return new Dictionary<string, int>
					{
						{
							"SpawnID",
							0
						},
						{
							"State",
							0
						},
						{
							"Not",
							1
						}
					};
				}
			}
			else if (num != 2953798835U)
			{
				if (num == 3110607759U)
				{
					if (type == "IAQuestObjectiveCompleted")
					{
						return new Dictionary<string, int>
						{
							{
								"QuestID",
								0
							},
							{
								"QOID",
								0
							},
							{
								"Not",
								1
							}
						};
					}
				}
			}
			else if (type == "IAQuestStringRequired")
			{
				return new Dictionary<string, int>
				{
					{
						"QSIndex",
						0
					},
					{
						"Comparison",
						2
					},
					{
						"QSValue",
						0
					}
				};
			}
		}
		else if (num <= 3520960106U)
		{
			if (num != 3286275343U)
			{
				if (num == 3520960106U)
				{
					if (type == "IAQuestRequired")
					{
						return new Dictionary<string, int>
						{
							{
								"QuestID",
								0
							},
							{
								"Not",
								1
							}
						};
					}
				}
			}
			else if (type == "IATradeSkillLevelRequired")
			{
				return new Dictionary<string, int>
				{
					{
						"Level",
						0
					},
					{
						"Comparison",
						2
					},
					{
						"Type",
						0
					}
				};
			}
		}
		else if (num != 3648439818U)
		{
			if (num != 4048132504U)
			{
				if (num == 4099548541U)
				{
					if (type == "IAWarProgressRequired")
					{
						return new Dictionary<string, int>
						{
							{
								"WarID",
								0
							},
							{
								"Comparison",
								2
							},
							{
								"WarProgress",
								0
							}
						};
					}
				}
			}
			else if (type == "IAQuestCompleted")
			{
				return new Dictionary<string, int>
				{
					{
						"QuestID",
						0
					},
					{
						"Not",
						1
					}
				};
			}
		}
		else if (type == "IALevelRequired")
		{
			return new Dictionary<string, int>
			{
				{
					"Level",
					0
				},
				{
					"Comparison",
					2
				}
			};
		}
		return new Dictionary<string, int>();
	}

	// Token: 0x060030A9 RID: 12457 RVA: 0x00150A80 File Offset: 0x0014EC80
	public void BuildDynamicReqs(JObject jData, Dictionary<string, int> props, int mode)
	{
		((mode == 0) ? this.ExistingRequirementsItemPrefab : this.RequirementAdderItemsPrefab).transform.parent.parent.GetComponent<UIScrollView>().ResetPosition();
		foreach (KeyValuePair<string, int> keyValuePair in props)
		{
			GameObject gameObject = ((mode == 0) ? this.ExistingRequirmentsObjectPool : this.RequirementAdderObjectPool).Get();
			gameObject.transform.SetParent(((mode == 0) ? this.ExistingRequirementsItemPrefab : this.RequirementAdderItemsPrefab).transform.parent, false);
			gameObject.SetActive(true);
			UINPCEditItem component = gameObject.GetComponent<UINPCEditItem>();
			List<string> list = new List<string>();
			object value;
			if (mode == 0 && jData != null)
			{
				string key = keyValuePair.Key;
				uint num = <PrivateImplementationDetails>.ComputeStringHash(key);
				if (num <= 1096112509U)
				{
					if (num <= 547132127U)
					{
						if (num <= 369888997U)
						{
							if (num != 208968104U)
							{
								if (num != 369888997U)
								{
									goto IL_505;
								}
								if (!(key == "SpawnID"))
								{
									goto IL_505;
								}
							}
							else if (!(key == "QuestID"))
							{
								goto IL_505;
							}
						}
						else if (num != 469446022U)
						{
							if (num != 502047894U)
							{
								if (num != 547132127U)
								{
									goto IL_505;
								}
								if (!(key == "UserID"))
								{
									goto IL_505;
								}
							}
							else if (!(key == "State"))
							{
								goto IL_505;
							}
						}
						else if (!(key == "WarProgress"))
						{
							goto IL_505;
						}
					}
					else if (num <= 737620728U)
					{
						if (num != 656736995U)
						{
							if (num != 737620728U)
							{
								goto IL_505;
							}
							if (!(key == "Quantity"))
							{
								goto IL_505;
							}
						}
						else if (!(key == "QSIndex"))
						{
							goto IL_505;
						}
					}
					else if (num != 905420992U)
					{
						if (num != 1006361435U)
						{
							if (num != 1096112509U)
							{
								goto IL_505;
							}
							if (!(key == "Level"))
							{
								goto IL_505;
							}
						}
						else if (!(key == "ItemID"))
						{
							goto IL_505;
						}
					}
					else if (!(key == "WarID"))
					{
						goto IL_505;
					}
				}
				else
				{
					if (num <= 2352858922U)
					{
						if (num <= 1573582050U)
						{
							if (num != 1110865427U)
							{
								if (num != 1573582050U)
								{
									goto IL_505;
								}
								if (!(key == "QSValue"))
								{
									goto IL_505;
								}
								goto IL_414;
							}
							else
							{
								if (!(key == "MachineID"))
								{
									goto IL_505;
								}
								int id;
								if (int.TryParse((string)jData[keyValuePair.Key], out id))
								{
									value = BaseMachine.GetMachineIDByID(id).ToString();
									goto IL_5C7;
								}
								value = "0";
								goto IL_5C7;
							}
						}
						else if (num != 1702660964U)
						{
							if (num != 1889551756U)
							{
								if (num != 2352858922U)
								{
									goto IL_505;
								}
								if (!(key == "Not"))
								{
									goto IL_505;
								}
							}
							else
							{
								if (!(key == "QOID"))
								{
									goto IL_505;
								}
								goto IL_414;
							}
						}
						else
						{
							if (!(key == "MapID"))
							{
								goto IL_505;
							}
							goto IL_414;
						}
					}
					else if (num <= 2745760854U)
					{
						if (num != 2496907785U)
						{
							if (num != 2683845202U)
							{
								if (num != 2745760854U)
								{
									goto IL_505;
								}
								if (!(key == "BitFlagIndex"))
								{
									goto IL_505;
								}
								goto IL_414;
							}
							else
							{
								if (!(key == "ClassID"))
								{
									goto IL_505;
								}
								goto IL_414;
							}
						}
						else
						{
							if (!(key == "BitFlagName"))
							{
								goto IL_505;
							}
							goto IL_414;
						}
					}
					else if (num != 3511155050U)
					{
						if (num != 3512062061U)
						{
							if (num != 3983265124U)
							{
								goto IL_505;
							}
							if (!(key == "Comparison"))
							{
								goto IL_505;
							}
							list = new List<string>
							{
								"=",
								">=",
								"<=",
								">",
								"<"
							};
							if (jData[keyValuePair.Key] != null)
							{
								value = list.IndexOf((string)jData[keyValuePair.Key]);
								goto IL_5C7;
							}
							value = 0;
							goto IL_5C7;
						}
						else
						{
							if (!(key == "Type"))
							{
								goto IL_505;
							}
							goto IL_414;
						}
					}
					else if (!(key == "Value"))
					{
						goto IL_505;
					}
					if (jData[keyValuePair.Key] != null)
					{
						value = ((string)jData[keyValuePair.Key] == "1");
						goto IL_5C7;
					}
					value = false;
					goto IL_5C7;
				}
				IL_414:
				if (jData[keyValuePair.Key] != null)
				{
					value = (string)jData[keyValuePair.Key];
					goto IL_5C7;
				}
				value = "";
				goto IL_5C7;
				IL_505:
				if (keyValuePair.Value == 0 || keyValuePair.Value == 3)
				{
					value = "";
				}
				else if (keyValuePair.Value == 1)
				{
					value = false;
				}
				else
				{
					list = new List<string>
					{
						"None"
					};
					value = 0;
				}
			}
			else if (keyValuePair.Value == 0 || keyValuePair.Value == 3)
			{
				value = "";
			}
			else if (keyValuePair.Value == 1)
			{
				value = false;
			}
			else
			{
				list = new List<string>
				{
					"=",
					">=",
					"<=",
					">",
					"<"
				};
				value = 0;
			}
			IL_5C7:
			component.ConfigurePropertyInputUI(keyValuePair.Key, keyValuePair.Value, value, list);
			((mode == 0) ? this.ExistingRequirmentsEditItemList : this.RequirementAdderEditItemList).Add(component);
		}
		((mode == 0) ? this.ExistingRequirementsTable : this.RequirementAdderTable).Reposition();
		((mode == 0) ? this.ExistingRequirementsItemPrefab : this.RequirementAdderItemsPrefab).transform.parent.parent.GetComponent<UIScrollView>().ResetPosition();
	}

	// Token: 0x060030AA RID: 12458 RVA: 0x001510FC File Offset: 0x0014F2FC
	public void OnMainReqPress()
	{
		if (this.ExistingRequirementsDropdown.items.Count <= 1)
		{
			this.showReqsSecondary();
		}
	}

	// Token: 0x060030AB RID: 12459 RVA: 0x00151118 File Offset: 0x0014F318
	public void OnExistingRequirementSelected()
	{
		this.EmptyReqsMainList();
		if (UIPopupList.current.value == "Add Requirement")
		{
			this.selectedExistingRequiermentIndex = int.MaxValue;
			this.showReqsSecondary();
			return;
		}
		if (string.IsNullOrEmpty(this.selectedMeta.Requirements))
		{
			return;
		}
		JArray jarray = JArray.Parse(this.selectedMeta.Requirements);
		this.selectedExistingRequiermentIndex = UIPopupList.current.items.IndexOf(UIPopupList.current.value);
		this.selectedExistingRequirementClassName = this.GetRealName(UIPopupList.current.value.Substring(UIPopupList.current.value.IndexOf(". ") + 2));
		this.BuildDynamicReqs((JObject)jarray[this.selectedExistingRequiermentIndex], this.GetRequirementProps(this.selectedExistingRequirementClassName), 0);
	}

	// Token: 0x060030AC RID: 12460 RVA: 0x001511EC File Offset: 0x0014F3EC
	private void EmptyReqsMainList()
	{
		foreach (UINPCEditItem uinpceditItem in this.ExistingRequirmentsEditItemList)
		{
			this.ExistingRequirmentsObjectPool.Release(uinpceditItem.gameObject);
		}
		this.ExistingRequirmentsEditItemList.Clear();
	}

	// Token: 0x060030AD RID: 12461 RVA: 0x00151254 File Offset: 0x0014F454
	public void showReqsSecondary()
	{
		this.ExistingRequirements.SetActive(false);
		this.RequirementAdder.SetActive(true);
		this.EmptyReqsSecondaryList();
		this.RequirementAdderDropdown.items = new List<string>
		{
			"Bit Flag Required",
			"Bit Flag Value Required",
			"Class Equipped Required",
			"Item Equipped Required",
			"Item Required",
			"Level Required",
			"Machine State Required",
			"Map Required",
			"NPC State Required",
			"Quest Completed",
			"Quest Objective Completed",
			"Quest Objective Required",
			"Quest Required",
			"Quest String Required",
			"Trade Skill Level Required",
			"User Required",
			"War Progress Required",
			"All Monsters Cleared"
		};
		this.RequirementAdderDropdown.value = null;
		this.RequirementAdderDropdown.value = this.RequirementAdderDropdown.items[13];
	}

	// Token: 0x060030AE RID: 12462 RVA: 0x0015137E File Offset: 0x0014F57E
	public void OnSecondaryReqChange()
	{
		this.EmptyReqsSecondaryList();
		this.BuildDynamicReqs(null, this.GetRequirementProps(this.GetRealName(UIPopupList.current.value)), 1);
	}

	// Token: 0x060030AF RID: 12463 RVA: 0x001513A4 File Offset: 0x0014F5A4
	private void EmptyReqsSecondaryList()
	{
		foreach (UINPCEditItem uinpceditItem in this.RequirementAdderEditItemList)
		{
			this.RequirementAdderObjectPool.Release(uinpceditItem.gameObject);
		}
		this.RequirementAdderEditItemList.Clear();
	}

	// Token: 0x060030B0 RID: 12464 RVA: 0x0015140C File Offset: 0x0014F60C
	protected override void Init()
	{
		base.Init();
		EventDelegate.Add(this.SearchInput.onChange, new EventDelegate.Callback(this.UpdateSearch));
		this.SpawnTemplate.SetActive(false);
		this.npcListPrefab.SetActive(false);
		this.spawnCats = new List<GameObject>();
		this.spawnPool = new ObjectPool<GameObject>(this.SpawnTemplate, 0);
		this.spawnDropDownListTemplate = this.SpawnTemplate.GetComponent<SpawnDropDown>().NPCPrefab;
		this.SpawnDropDownPool = new ObjectPool<GameObject>(this.spawnDropDownListTemplate, 0);
		this.pathListPrefab.SetActive(false);
		this.pathList = new List<UINPCPathItem>();
		this.pathPool = new ObjectPool<GameObject>(this.pathListPrefab, 0);
		this.editListPrefab.SetActive(false);
		this.editList = new List<UINPCEditItem>();
		this.editPool = new ObjectPool<GameObject>(this.editListPrefab, 0);
		this.ExistingRequirementsItemPrefab.SetActive(false);
		this.ExistingRequirmentsEditItemList = new List<UINPCEditItem>();
		this.ExistingRequirmentsObjectPool = new ObjectPool<GameObject>(this.ExistingRequirementsItemPrefab, 0);
		this.RequirementAdderItemsPrefab.SetActive(false);
		this.RequirementAdderEditItemList = new List<UINPCEditItem>();
		this.RequirementAdderObjectPool = new ObjectPool<GameObject>(this.RequirementAdderItemsPrefab, 0);
		this.ExistingEventsEditItemList = new List<UINPCEditItem>();
		this.EventAdderEditItemList = new List<UINPCEditItem>();
		this.ExistingEventActionsEditItemList = new List<UINPCEditItem>();
		this.EventActionAdderEditItemList = new List<UINPCEditItem>();
		if (this.ExistingEventsItemPrefab != null)
		{
			this.ExistingEventsItemPrefab.SetActive(false);
			this.ExistingEventsObjectPool = new ObjectPool<GameObject>(this.ExistingEventsItemPrefab, 0);
		}
		if (this.EventAdderItemsPrefab != null)
		{
			this.EventAdderItemsPrefab.SetActive(false);
			this.EventAdderObjectPool = new ObjectPool<GameObject>(this.EventAdderItemsPrefab, 0);
		}
		if (this.ExistingEventActionsItemPrefab != null)
		{
			this.ExistingEventActionsItemPrefab.SetActive(false);
			this.ExistingEventActionsObjectPool = new ObjectPool<GameObject>(this.ExistingEventActionsItemPrefab, 0);
		}
		if (this.EventActionAdderItemsPrefab != null)
		{
			this.EventActionAdderItemsPrefab.SetActive(false);
			this.EventActionAdderObjectPool = new ObjectPool<GameObject>(this.EventActionAdderItemsPrefab, 0);
		}
		this.HideLeftPane();
		AudioManager.PlaySfx("UI_Bag_Open");
	}

	// Token: 0x060030B1 RID: 12465 RVA: 0x0015162C File Offset: 0x0014F82C
	private void AddNPCs()
	{
		List<ComSpawnMeta> list = Game.Instance.AreaData.spawnMetas;
		new List<SpawnDropDown>();
		if (!string.IsNullOrEmpty(this.searchText))
		{
			list = (from npc in list
			where this.DoesNPCContainText(npc, this.searchText)
			select npc).ToList<ComSpawnMeta>();
		}
		list = (from npc in list
		orderby npc.SpawnID
		select npc).ToList<ComSpawnMeta>();
		foreach (ComSpawnMeta comSpawnMeta in list)
		{
			GameObject gameObject = this.spawnPool.Get();
			gameObject.transform.SetParent(this.SpawnTemplate.transform.parent, false);
			gameObject.SetActive(true);
			gameObject.transform.SetAsLastSibling();
			SpawnDropDown component = gameObject.GetComponent<SpawnDropDown>();
			component.SpawnID = (this.latestSpawnId = comSpawnMeta.SpawnID);
			component.IsDB = comSpawnMeta.IsDB;
			component.BuildList(comSpawnMeta.Spawns, this.SpawnDropDownPool, this.searchText);
			this.spawnCats.Add(gameObject);
		}
		this.ListSizeLabel.text = "(" + this.spawnCats.Count.ToString() + " Spawns)";
		if (this.lastSpawnID != -1)
		{
			foreach (GameObject gameObject2 in this.spawnCats)
			{
				SpawnDropDown component2 = gameObject2.GetComponent<SpawnDropDown>();
				if (component2.SpawnID == this.lastSpawnID)
				{
					if (component2.Contents.Count < 1)
					{
						break;
					}
					int? num = new int?((from x in Game.Instance.entities.NpcList
					where x.SpawnID == this.lastSpawnID
					select x.NPCID).FirstOrDefault<int>());
					bool flag = false;
					if (num != null)
					{
						int? num2 = num;
						int num3 = 0;
						if (num2.GetValueOrDefault() > num3 & num2 != null)
						{
							foreach (GameObject gameObject3 in component2.Contents)
							{
								UINPCItem component3 = gameObject3.GetComponent<UINPCItem>();
								int npcid = component3.npc.NPCID;
								num2 = num;
								if (npcid == num2.GetValueOrDefault() & num2 != null)
								{
									this.OnNpcClicked(component3);
									flag = true;
									break;
								}
							}
						}
					}
					if (!flag)
					{
						this.OnNpcClicked(component2.Contents.FirstOrDefault<GameObject>().GetComponent<UINPCItem>());
						break;
					}
					break;
				}
			}
			this.lastSpawnID = -1;
			return;
		}
		if (this.lastNPC != -1)
		{
			bool flag2 = false;
			foreach (GameObject gameObject4 in this.spawnCats)
			{
				foreach (GameObject gameObject5 in gameObject4.GetComponent<SpawnDropDown>().Contents)
				{
					UINPCItem component4 = gameObject5.GetComponent<UINPCItem>();
					if (component4.npc.SpawnListNpcID == this.lastNPC)
					{
						this.OnNpcClicked(component4);
						flag2 = true;
						break;
					}
				}
				if (flag2)
				{
					break;
				}
			}
			this.lastNPC = -1;
		}
	}

	// Token: 0x060030B2 RID: 12466 RVA: 0x00151A1C File Offset: 0x0014FC1C
	public void ShowPosText()
	{
		this.D_Position.text = string.Concat(new string[]
		{
			"X: ",
			this.selectedMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.x.ToString(),
			"\nY: ",
			this.selectedMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.y.ToString(),
			"\nZ: ",
			this.selectedMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.z.ToString(),
			"\nRotation Y: ",
			this.selectedMeta.RotationY.First<KeyValuePair<int, int>>().Value.ToString()
		});
		this.D_Position.gameObject.SetActive(true);
	}

	// Token: 0x060030B3 RID: 12467 RVA: 0x00151B04 File Offset: 0x0014FD04
	public void OnNpcClickedInScene(NPC npc)
	{
		if (this.spawnCats == null)
		{
			return;
		}
		foreach (GameObject gameObject in this.spawnCats)
		{
			SpawnDropDown component = gameObject.GetComponent<SpawnDropDown>();
			if (component.SpawnID == npc.SpawnID)
			{
				foreach (GameObject gameObject2 in component.Contents)
				{
					UINPCItem component2 = gameObject2.GetComponent<UINPCItem>();
					if (component2.npc.NPCID == npc.NPCID)
					{
						this.OnNpcClicked(component2);
					}
				}
			}
		}
	}

	// Token: 0x060030B4 RID: 12468 RVA: 0x00151BC8 File Offset: 0x0014FDC8
	public void OnNpcClicked(UINPCItem selected)
	{
		Gizmo.Disable(this.gizmoTarget);
		if (this.selectedNPCItem != null)
		{
			this.selectedNPCItem.Highlight.SetActive(false);
		}
		this.selectedNPCItem = selected;
		this.selectedNPC = selected.npc;
		this.selectedMeta = (from x in Game.Instance.AreaData.spawnMetas
		where x.SpawnID == selected.SpawnID
		select x).FirstOrDefault<ComSpawnMeta>();
		selected.Highlight.SetActive(true);
		this.MonsterName.color = (this.selectedNPCItem.reqReload ? Color.red : Color.white);
		this.MonsterName.text = this.selectedNPCItem.npc.NameOverride;
		this.PadIdLabel.text = "ID #" + selected.SpawnID.ToString();
		if (this.lastTab > 0)
		{
			this.DetailsNeedSetup = true;
			switch (this.lastTab)
			{
			case 1:
				this.showEdit();
				break;
			case 2:
				this.showPaths();
				break;
			case 3:
				this.showRequirements();
				break;
			case 5:
				this.showNPCEvents();
				break;
			}
			this.lastTab = -1;
			return;
		}
		if (this.showPath)
		{
			this.DetailsNeedSetup = true;
			this.showPath = false;
			this.showPaths();
			return;
		}
		if (UINPCEditor.LastTabState <= 0)
		{
			this.lastTab = -1;
			this.ShowLeftPane(0);
			this.setupDetails();
			return;
		}
		this.DetailsNeedSetup = true;
		if (!this.selectedMeta.IsDB)
		{
			this.showDetails();
			return;
		}
		switch (UINPCEditor.LastTabState)
		{
		case 1:
			this.showEdit();
			return;
		case 2:
			this.showPaths();
			return;
		case 3:
			break;
		case 4:
			this.showRequirements();
			return;
		case 5:
			this.showNPCEvents();
			break;
		default:
			return;
		}
	}

	// Token: 0x060030B5 RID: 12469 RVA: 0x00151DB8 File Offset: 0x0014FFB8
	private void setupDetails()
	{
		this.D_ApopAdmin.SetActive(this.selectedNPC.ApopIDs != null && this.selectedNPC.ApopIDs.Count > 0);
		this.D_Signify.text = (this.selectedNPCItem.IsDB ? "Database" : "Map");
		this.D_UpdatePos.SetActive(this.selectedMeta.IsDB);
		this.D_UpdateLabel.text = (this.selectedNPCItem.IsDB ? "Remove from DB" : "Change Map to DB");
		if (this.selectedNPCItem.IsDB && NPCSpawn.InactiveMap.ContainsKey(this.selectedMeta.SpawnID))
		{
			this.D_UpdateLabel.text = "Change DB to Map";
		}
		this.selectedPath = null;
		this.D_Position.gameObject.SetActive(false);
		base.StartCoroutine(this.SetupModel(this.selectedNPCItem.npc.NPCID));
	}

	// Token: 0x060030B6 RID: 12470 RVA: 0x00151EBA File Offset: 0x001500BA
	public IEnumerator SetupModel(int npcID)
	{
		this.initShadowPosX = this.modelShadow.transform.position.x;
		this.initShadowPosY = this.modelShadow.transform.position.y;
		using (UnityWebRequest www = UnityWebRequest.Get(Main.WebServiceURL + "/Utilities/GetAllNPCAssetData?idtosplit=" + npcID.ToString()))
		{
			string errorTitle = "Failed to Load NPC";
			string friendlyMsg = "Unable to communicate with the server.";
			string customContext = "npcID: " + npcID.ToString();
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				this.ShowPosText();
				yield break;
			}
			if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				this.ShowPosText();
				yield break;
			}
			if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				this.ShowPosText();
				yield break;
			}
			try
			{
				Dictionary<int, EntityAsset> dictionary = JsonConvert.DeserializeObject<Dictionary<int, EntityAsset>>(www.downloadHandler.text);
				if (dictionary.ContainsKey(npcID))
				{
					this.preview.ShowWithMarkers(dictionary[npcID], false, null);
				}
				this.ShowPosText();
			}
			catch (Exception ex)
			{
				customContext = "Invalid NPC Data: " + customContext;
				friendlyMsg = "Unable to process response from the server.";
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				this.ShowPosText();
				yield break;
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x060030B7 RID: 12471 RVA: 0x00151ED0 File Offset: 0x001500D0
	public void UpdateAndRefresh(int SpawnID)
	{
		this.lastTab = -1;
		if (this.Details.activeSelf)
		{
			this.lastTab = 0;
		}
		if (this.Edit.activeSelf)
		{
			this.lastTab = 1;
		}
		if (this.Paths.activeSelf)
		{
			this.lastTab = 2;
		}
		if (this.Requirements.activeSelf)
		{
			this.lastTab = 3;
		}
		if (this.Events.activeSelf)
		{
			this.lastTab = 5;
		}
		if (this.lastTab != -1)
		{
			this.lastNPC = this.selectedNPC.SpawnListNpcID;
		}
		if (this.selectedMeta != null && this.selectedMeta.SpawnID != SpawnID)
		{
			this.lastTab = -1;
			this.lastNPC = -1;
		}
		this.wasResponseUpdate = true;
		this.Refresh();
	}

	// Token: 0x060030B8 RID: 12472 RVA: 0x00151F94 File Offset: 0x00150194
	protected void Refresh()
	{
		this.EmptyList();
		this.AddNPCs();
		this.SpawnTable.Reposition();
		if (this.wasResponseUpdate)
		{
			this.wasResponseUpdate = false;
			this.ScrollView.GetComponent<UIScrollView>().UpdatePosition();
			return;
		}
		this.ScrollView.GetComponent<UIScrollView>().ResetPosition();
	}

	// Token: 0x060030B9 RID: 12473 RVA: 0x00151FE8 File Offset: 0x001501E8
	public void ClearSearch()
	{
		this.searchText = "";
		this.SearchInput.value = "";
		this.Refresh();
	}

	// Token: 0x060030BA RID: 12474 RVA: 0x0015200B File Offset: 0x0015020B
	private void UpdateSearch()
	{
		this.searchText = this.SearchInput.value.ToLower();
		this.Refresh();
	}

	// Token: 0x060030BB RID: 12475 RVA: 0x0015202C File Offset: 0x0015022C
	private bool DoesNPCContainText(ComSpawnMeta npc, string text)
	{
		text = text.ToLower();
		if (text == "db" && npc.IsDB)
		{
			return true;
		}
		if (npc.Spawns == null)
		{
			return false;
		}
		foreach (ComNPCMeta comNPCMeta in npc.Spawns)
		{
			if (comNPCMeta.NameOverride.ToLower().Contains(text) || npc.SpawnID.ToString().Contains(text) || comNPCMeta.NPCID.ToString().Contains(text))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060030BC RID: 12476 RVA: 0x001520E4 File Offset: 0x001502E4
	private void EmptyList()
	{
		foreach (GameObject gameObject in this.spawnCats)
		{
			gameObject.GetComponent<SpawnDropDown>().Clear(this.SpawnDropDownPool);
			this.spawnPool.Release(gameObject);
		}
		this.spawnCats.Clear();
		Gizmo.Disable(this.gizmoTarget);
	}

	// Token: 0x060030BD RID: 12477 RVA: 0x00152164 File Offset: 0x00150364
	public void AddSpawn()
	{
		AEC.getInstance().sendRequest(new RequestAddSpawn());
	}

	// Token: 0x060030BE RID: 12478 RVA: 0x00152178 File Offset: 0x00150378
	public void TeleToSpawner()
	{
		AEC.getInstance().sendRequest(new RequestTeleport(this.selectedMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.x, this.selectedMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.y, this.selectedMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.z, this.selectedMeta.RotationY.First<KeyValuePair<int, int>>().Value, GameTime.realtimeSinceServerStartup));
		Player me = Entities.Instance.me;
		me.position = new Vector3(this.selectedMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.x, this.selectedMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.y, this.selectedMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.z);
		me.rotation = Quaternion.Euler(0f, (float)this.selectedMeta.RotationY.First<KeyValuePair<int, int>>().Value, 0f);
		me.wrapper.transform.SetPositionAndRotation(me.position, me.rotation);
	}

	// Token: 0x060030BF RID: 12479 RVA: 0x001522BF File Offset: 0x001504BF
	public void ReloadDB()
	{
		ChatCommands.ProcessCommand(new List<string>
		{
			"reloaddata"
		});
	}

	// Token: 0x060030C0 RID: 12480 RVA: 0x001522D6 File Offset: 0x001504D6
	public void ReloadMap()
	{
		ChatCommands.ProcessCommand(new List<string>
		{
			"reloadmap"
		});
	}

	// Token: 0x060030C1 RID: 12481 RVA: 0x001522F0 File Offset: 0x001504F0
	public void UpdateToPlayerPos()
	{
		if (!this.selectedMeta.IsDB || this.selectedMeta.Path.FirstOrDefault<KeyValuePair<int, ComVector3>>().Key < 0)
		{
			return;
		}
		AEC.getInstance().sendRequest(new RequestUpdatePosSpawn(this.selectedMeta.SpawnID, new Vector3(Entities.Instance.me.position.x, Entities.Instance.me.position.y, Entities.Instance.me.position.z), (int)Entities.Instance.me.rotation.eulerAngles.y, this.selectedMeta.Path.FirstOrDefault<KeyValuePair<int, ComVector3>>().Key));
	}

	// Token: 0x060030C2 RID: 12482 RVA: 0x001523B8 File Offset: 0x001505B8
	public void ToggleSpawnerVis()
	{
		Game.Instance.DeveloperModeToggle();
	}

	// Token: 0x060030C3 RID: 12483 RVA: 0x001523C4 File Offset: 0x001505C4
	public void OpenInAdmin()
	{
		AEC.getInstance().sendRequest(new RequestOpenInAdmin(this.selectedNPC.NPCID));
	}

	// Token: 0x060030C4 RID: 12484 RVA: 0x001523E0 File Offset: 0x001505E0
	public void ApopInAdmin()
	{
		AEC.getInstance().sendRequest(new RequestOpenApopAdmin(this.selectedNPC.ApopIDs));
	}

	// Token: 0x060030C5 RID: 12485 RVA: 0x001523FC File Offset: 0x001505FC
	public void Hijack()
	{
		if (!this.selectedMeta.IsDB)
		{
			Confirmation.Show("Spawn Editor", "Are you sure you want to Convert to DB on SpawnID#" + this.selectedMeta.SpawnID.ToString() + "?", delegate(bool b)
			{
				if (b)
				{
					AEC.getInstance().sendRequest(new RequestHijackSpawn(this.selectedMeta.SpawnID, NPCSpawn.GetSpawn(this.selectedMeta.SpawnID).TargetTransform.position.x, NPCSpawn.GetSpawn(this.selectedMeta.SpawnID).TargetTransform.position.y, NPCSpawn.GetSpawn(this.selectedMeta.SpawnID).TargetTransform.position.z, (int)NPCSpawn.GetSpawn(this.selectedMeta.SpawnID).TargetTransform.rotation.eulerAngles.y));
				}
			}, false, true, false);
			return;
		}
		string message = "Are you sure you want to Remove SpawnID#" + this.selectedMeta.SpawnID.ToString() + "?";
		if (this.selectedMeta.IsDB && NPCSpawn.InactiveMap.ContainsKey(this.selectedMeta.SpawnID))
		{
			message = "Are you sure you want to Convert SpawnID#" + this.selectedMeta.SpawnID.ToString() + " back to Map?";
		}
		Confirmation.Show("Spawn Editor", message, delegate(bool b)
		{
			if (b)
			{
				AEC.getInstance().sendRequest(new RequestDeleteSpawn(this.selectedMeta.SpawnID));
			}
		}, false, true, false);
	}

	// Token: 0x060030C6 RID: 12486 RVA: 0x001524D0 File Offset: 0x001506D0
	private Dictionary<string, string> formatToDictionary(string id)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string textValue = (from x in this.editList
		where x.name.text == id
		select x).FirstOrDefault<UINPCEditItem>().GetTextValue();
		if (textValue.Contains(","))
		{
			string[] array = textValue.Split(',', StringSplitOptions.None);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Contains(":"))
				{
					string[] array2 = array[i].Split(':', StringSplitOptions.None);
					dictionary.Add(array2[0], array2[1]);
				}
			}
		}
		else if (textValue.Contains(":"))
		{
			string[] array2 = textValue.Split(':', StringSplitOptions.None);
			dictionary.Add(array2[0], array2[1]);
		}
		return dictionary;
	}

	// Token: 0x060030C7 RID: 12487 RVA: 0x00152590 File Offset: 0x00150790
	private List<int> formatToIntList(string id)
	{
		string textValue = (from x in this.editList
		where x.name.text == id
		select x).FirstOrDefault<UINPCEditItem>().GetTextValue();
		if (string.IsNullOrEmpty(textValue))
		{
			return new List<int>();
		}
		return textValue.Split(',', StringSplitOptions.None).Select(new Func<string, int>(int.Parse)).ToList<int>();
	}

	// Token: 0x060030C8 RID: 12488 RVA: 0x001525FC File Offset: 0x001507FC
	private string getPropertyString(string id)
	{
		string textValue = (from x in this.editList
		where x.name.text == id
		select x).FirstOrDefault<UINPCEditItem>().GetTextValue();
		if (!string.IsNullOrEmpty(textValue))
		{
			return textValue;
		}
		return "";
	}

	// Token: 0x060030C9 RID: 12489 RVA: 0x00152648 File Offset: 0x00150848
	private int toInt(string var, int def)
	{
		int num = int.TryParse(var, out num) ? num : def;
		return num;
	}

	// Token: 0x060030CA RID: 12490 RVA: 0x00152668 File Offset: 0x00150868
	private float toFloat(string var, float def)
	{
		float num = float.TryParse(var, out num) ? num : def;
		return num;
	}

	// Token: 0x060030CB RID: 12491 RVA: 0x00152688 File Offset: 0x00150888
	private bool getCheckValue(string id)
	{
		return (from x in this.editList
		where x.name.text == id
		select x).FirstOrDefault<UINPCEditItem>().GetCheckValue();
	}

	// Token: 0x060030CC RID: 12492 RVA: 0x001526C4 File Offset: 0x001508C4
	private int getDropValue(string id)
	{
		return (from x in this.editList
		where x.name.text == id
		select x).FirstOrDefault<UINPCEditItem>().GetDropIndex();
	}

	// Token: 0x060030CD RID: 12493 RVA: 0x00152700 File Offset: 0x00150900
	public void UpdateNPCProperties()
	{
		if (this.selectedMeta == null || this.selectedNPC == null)
		{
			return;
		}
		int num = this.toInt(this.getPropertyString("Spawn ID"), -1);
		int num2 = this.toInt(this.getPropertyString("NPC ID"), -1);
		float respawn = this.toFloat(this.getPropertyString("Respawn Time"), 15f);
		if (num == -1 || num2 == -1)
		{
			MessageBox.Show("Error", "NpcID must be valid", "OK", delegate()
			{
			});
			return;
		}
		AEC.getInstance().sendRequest(new RequestEditNPC(this.selectedNPC.SpawnListNpcID, this.selectedMeta.SpawnID, this.selectedNPC.NPCID)
		{
			SpawnID = num,
			NpcID = num2,
			Name = this.getPropertyString("Name"),
			Apops = this.formatToIntList("Apop ID"),
			Level = this.toInt(this.getPropertyString("Level"), 1),
			Rate = this.toFloat(this.getPropertyString("Spawn Rate"), 100f),
			Respawn = respawn,
			Despawn = this.toFloat(this.getPropertyString("Despawn Time"), 6f),
			Aggro = this.toFloat(this.getPropertyString("Aggro Radius"), 1f),
			Leash = this.toFloat(this.getPropertyString("Leash Radius"), 40f),
			Chain = this.toFloat(this.getPropertyString("Chain Radius"), 60f),
			Animations = this.getPropertyString("Animations"),
			MinTime = this.toFloat(this.getPropertyString("Min Time"), 10f),
			MaxTime = this.toFloat(this.getPropertyString("Max Time"), 25f),
			TeamID = this.toInt(this.getPropertyString("TeamID"), -1),
			AnimationOverrides = this.formatToDictionary("Animation Overrides"),
			AllowRegen = this.getCheckValue("Allow Health Regeneration"),
			KeepPhase = this.selectedMeta.KeepPhase,
			PreloadAssets = this.selectedMeta.PreloadAssets,
			AutoChain = this.getCheckValue("AutoChain"),
			UseRotation = this.getCheckValue("Use Rotation"),
			SequentialAnimations = this.getCheckValue("Sequential Animations"),
			Speed = this.getDropValue("Speed"),
			MoveOverride = this.getDropValue("Move Override"),
			ReactionOverride = this.getDropValue("Reaction Override") - 1,
			AutoSpawn = this.getCheckValue("Auto Spawn")
		});
		this.selectedMeta.AutoSpawn = this.getCheckValue("Auto Spawn");
		if (this.selectedMeta.Path.Count > 0 && this.selectedMeta.RotationY.Count > 0)
		{
			AEC.getInstance().sendRequest(new RequestUpdatePosSpawn(this.selectedMeta.SpawnID, new Vector3(this.toFloat(this.getPropertyString("Position X"), 0f), this.toFloat(this.getPropertyString("Position Y"), 0f), this.toFloat(this.getPropertyString("Position Z"), 0f)), this.toInt(this.getPropertyString("Rotation Y"), 0), this.selectedMeta.Path.FirstOrDefault<KeyValuePair<int, ComVector3>>().Key));
		}
	}

	// Token: 0x060030CE RID: 12494 RVA: 0x00152A94 File Offset: 0x00150C94
	public void DeletePathEntry()
	{
		if (this.P_TrashBtn.GetComponent<UISprite>().gradientTop == Color.black)
		{
			return;
		}
		AEC.getInstance().sendRequest(new RequestDeletePathNPC(this.selectedMeta.SpawnID, this.selectedPath.PathID));
	}

	// Token: 0x060030CF RID: 12495 RVA: 0x00152AE4 File Offset: 0x00150CE4
	public void OnPathClicked(UINPCPathItem selected)
	{
		if (this.selectedPath == selected || selected.PathID < 0)
		{
			this.selectedPath = null;
			this.P_TrashBtn.GetComponent<UISprite>().gradientTop = Color.black;
			this.P_TrashBtn.GetComponent<UISprite>().gradientBottom = Color.black;
			this.P_SelectedLabel.text = "Select a Path";
			this.P_UpdatePath.text = "Add Path";
			return;
		}
		this.selectedPath = selected;
		this.P_TrashBtn.GetComponent<UISprite>().gradientTop = Color.white;
		this.P_TrashBtn.GetComponent<UISprite>().gradientBottom = Color.white;
		this.P_SelectedLabel.text = "Path ID: " + selected.PathID.ToString();
		this.P_XPos.text = selected.vector.x.ToString();
		this.P_YPos.text = selected.vector.y.ToString();
		this.P_ZPos.text = selected.vector.z.ToString();
		this.P_RotY.text = selected.RotationY.ToString();
		this.P_UpdatePath.text = "Update Path";
	}

	// Token: 0x060030D0 RID: 12496 RVA: 0x00152C24 File Offset: 0x00150E24
	public void GetPlayerPos()
	{
		this.P_XPos.text = Entities.Instance.me.position.x.ToString();
		this.P_YPos.text = Entities.Instance.me.position.y.ToString();
		this.P_ZPos.text = Entities.Instance.me.position.z.ToString();
		this.P_RotY.text = ((int)Entities.Instance.me.rotation.eulerAngles.y).ToString();
	}

	// Token: 0x060030D1 RID: 12497 RVA: 0x00152CCC File Offset: 0x00150ECC
	public void AddPath()
	{
		float num = float.TryParse(this.P_XPos.text, out num) ? num : this.selectedMeta.Path.FirstOrDefault<KeyValuePair<int, ComVector3>>().Value.x;
		float num2 = float.TryParse(this.P_YPos.text, out num2) ? num2 : this.selectedMeta.Path.FirstOrDefault<KeyValuePair<int, ComVector3>>().Value.y;
		float num3 = float.TryParse(this.P_ZPos.text, out num3) ? num3 : this.selectedMeta.Path.FirstOrDefault<KeyValuePair<int, ComVector3>>().Value.z;
		int num4 = int.TryParse(this.P_RotY.text, out num4) ? num4 : this.selectedMeta.RotationY.FirstOrDefault<KeyValuePair<int, int>>().Value;
		int pathID = (this.selectedPath != null) ? this.selectedPath.PathID : -1;
		AEC.getInstance().sendRequest(new RequestUpdatePathNPC(this.selectedMeta.SpawnID, pathID, new ComVector3(num, num2, num3), num4));
	}

	// Token: 0x060030D2 RID: 12498 RVA: 0x00152DF0 File Offset: 0x00150FF0
	public void CreateNPC()
	{
		int num = int.TryParse(this.A_SpawnID.text, out num) ? num : -1;
		int num2 = int.TryParse(this.A_Level.text, out num2) ? num2 : 1;
		if (num2 < 0)
		{
			num2 = 1;
		}
		string[] array = this.A_NpcID.text.Split(',', StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			int num3 = int.TryParse(array[i], out num3) ? num3 : -1;
			if (num3 == -1)
			{
				MessageBox.Show("Error", "NpcID must be valid", "OK", delegate()
				{
				});
				return;
			}
			AEC.getInstance().sendRequest(new RequestAddNPC(num, num3, num2, this.A_Name.text, this.A_Reaction.items.IndexOf(this.A_Reaction.value) - 1));
		}
	}

	// Token: 0x060030D3 RID: 12499 RVA: 0x00152EE4 File Offset: 0x001510E4
	public void OpenNPCs()
	{
		AEC.getInstance().sendRequest(new RequestOpenNPCs());
	}

	// Token: 0x060030D4 RID: 12500 RVA: 0x00152EF8 File Offset: 0x001510F8
	private string GetMaskedName(string name)
	{
		string text = "";
		int num = -1;
		foreach (char c in name)
		{
			num++;
			if (num >= 2)
			{
				if (num != 2 && char.IsUpper(c))
				{
					text += " ";
				}
				text += c.ToString();
			}
		}
		return text;
	}

	// Token: 0x060030D5 RID: 12501 RVA: 0x00152F59 File Offset: 0x00151159
	private string GetRealName(string name)
	{
		return "IA" + name.Replace(" ", "");
	}

	// Token: 0x060030D6 RID: 12502 RVA: 0x00152F78 File Offset: 0x00151178
	public void DeleteRequirementEntry()
	{
		if (string.IsNullOrEmpty(this.selectedMeta.Requirements))
		{
			return;
		}
		if (UIPopupList.current != null && UIPopupList.current.value == "Add Requirement")
		{
			return;
		}
		JArray jarray = JArray.Parse(this.selectedMeta.Requirements);
		foreach (JToken jtoken in jarray)
		{
			if ((string)jtoken["$type"] == this.selectedExistingRequirementClassName)
			{
				jarray.Remove(jtoken);
				break;
			}
		}
		AEC.getInstance().sendRequest(new RequestUpdateRequirements(this.selectedMeta.SpawnID, jarray.ToString()));
	}

	// Token: 0x060030D7 RID: 12503 RVA: 0x00153048 File Offset: 0x00151248
	public void AddRequirementEntry()
	{
		JArray jarray = new JArray();
		if (!string.IsNullOrEmpty(this.selectedMeta.Requirements))
		{
			jarray = JArray.Parse(this.selectedMeta.Requirements);
		}
		JObject jobject = new JObject(new JProperty("$type", this.GetRealName(this.RequirementAdderDropdown.value)));
		foreach (UINPCEditItem uinpceditItem in this.RequirementAdderEditItemList)
		{
			string content = "";
			switch (uinpceditItem.type)
			{
			case 0:
				content = uinpceditItem.GetTextValue();
				break;
			case 1:
				content = (uinpceditItem.GetCheckValue() ? "1" : "0");
				break;
			case 2:
				content = uinpceditItem.GetDropValue();
				break;
			}
			int machineID;
			if (uinpceditItem.name.text == "MachineID" && int.TryParse(uinpceditItem.GetTextValue(), out machineID))
			{
				content = BaseMachine.GetIDByMachineID(machineID).ToString();
			}
			jobject.Add(new JProperty(uinpceditItem.name.text, content));
		}
		jarray.Add(jobject);
		AEC.getInstance().sendRequest(new RequestUpdateRequirements(this.selectedMeta.SpawnID, jarray.ToString()));
	}

	// Token: 0x060030D8 RID: 12504 RVA: 0x001531AC File Offset: 0x001513AC
	public void UpdateRequirementEntry()
	{
		JArray jarray = new JArray();
		if (!string.IsNullOrEmpty(this.selectedMeta.Requirements))
		{
			jarray = JArray.Parse(this.selectedMeta.Requirements);
		}
		if (jarray.Count <= this.selectedExistingRequiermentIndex)
		{
			Debug.LogError("Error: Attempting to update a requirement when none is selected!");
			return;
		}
		JObject jobject = (JObject)jarray[this.selectedExistingRequiermentIndex];
		foreach (UINPCEditItem uinpceditItem in this.ExistingRequirmentsEditItemList)
		{
			string value = "";
			switch (uinpceditItem.type)
			{
			case 0:
				value = uinpceditItem.GetTextValue();
				break;
			case 1:
				value = (uinpceditItem.GetCheckValue() ? "1" : "0");
				break;
			case 2:
				value = uinpceditItem.GetDropValue();
				break;
			}
			int machineID;
			if (uinpceditItem.name.text == "MachineID" && int.TryParse(uinpceditItem.GetTextValue(), out machineID))
			{
				value = BaseMachine.GetIDByMachineID(machineID).ToString();
			}
			jobject[uinpceditItem.name.text] = value;
		}
		AEC.getInstance().sendRequest(new RequestUpdateRequirements(this.selectedMeta.SpawnID, jarray.ToString()));
	}

	// Token: 0x060030D9 RID: 12505 RVA: 0x00153310 File Offset: 0x00151510
	private JArray GetEventsArray()
	{
		if (this.selectedMeta == null || string.IsNullOrEmpty(this.selectedMeta.Events))
		{
			return new JArray();
		}
		return JArray.Parse(this.selectedMeta.Events);
	}

	// Token: 0x060030DA RID: 12506 RVA: 0x00153344 File Offset: 0x00151544
	private float ParsePercentValue(string s)
	{
		float result;
		if (!float.TryParse(s, out result))
		{
			return 0f;
		}
		return result;
	}

	// Token: 0x060030DB RID: 12507 RVA: 0x00153364 File Offset: 0x00151564
	public void showNPCEvents()
	{
		if (!this.selectedMeta.IsDB)
		{
			return;
		}
		this.ShowLeftPane(5);
		this.EmptyEventsMainList();
		this.EmptyEventAdderList();
		this.EmptyEventActionsMainList();
		this.EmptyEventActionAdderList();
		this.selectedEventActionIndex = int.MaxValue;
		this.BuildEventsList();
		int num = this.eventRestorePage;
		this.eventRestorePage = 0;
		JArray eventsArray = this.GetEventsArray();
		if (num >= 2 && this.selectedEventIndex != 2147483647 && this.selectedEventIndex >= 0 && this.selectedEventIndex < eventsArray.Count)
		{
			this.SelectEvent(this.selectedEventIndex);
			if (num >= 3)
			{
				this.GoToActionsList();
			}
		}
		else
		{
			this.selectedEventIndex = int.MaxValue;
			this.ShowEventPage(1);
		}
		UINPCEditor.LastTabState = 5;
	}

	// Token: 0x060030DC RID: 12508 RVA: 0x0015341C File Offset: 0x0015161C
	private void SetGO(GameObject go, bool on)
	{
		if (go != null)
		{
			go.SetActive(on);
		}
	}

	// Token: 0x060030DD RID: 12509 RVA: 0x0015342E File Offset: 0x0015162E
	private void SetGO(Component c, bool on)
	{
		if (c != null)
		{
			c.gameObject.SetActive(on);
		}
	}

	// Token: 0x060030DE RID: 12510 RVA: 0x00153448 File Offset: 0x00151648
	public void ShowEventPage(int page)
	{
		this.currentEventPage = page;
		GameObject go = (this.ExistingEventActions != null) ? this.ExistingEventActions.transform.parent.gameObject : null;
		this.SetGO(this.ExistingEvents, true);
		this.SetGO(this.EventListScrollView, page == 1);
		this.SetGO(this.AddEventButton, page == 1);
		this.SetGO(this.ExistingEventCountLabel, page == 1);
		this.SetGO(this.EventForm, page == 2);
		this.SetGO(this.DeleteEventButton, page == 2);
		this.SetGO(this.UpdateEventButton, page == 2);
		this.SetGO(this.EditActionsButton, page == 2);
		this.SetGO(go, page == 3 || page == 4 || page == 6);
		this.SetGO(this.ExistingEventActions, page == 3 || page == 4);
		this.SetGO(this.SelectedEventLabel, page == 3 || page == 4);
		this.SetGO(this.EventActionListScrollView, page == 3);
		this.SetGO(this.AddActionButton, page == 3);
		this.SetGO(this.ExistingEventActionCountLabel, page == 3);
		this.SetGO(this.ActionForm, page == 4);
		this.SetGO(this.DeleteActionButton, page == 4);
		this.SetGO(this.UpdateActionButton, page == 4);
		this.SetGO(this.EventAdder, page == 5);
		this.SetGO(this.EventActionAdder, page == 6);
		this.SetGO(this.EventBackButton, page >= 2 && page <= 4);
	}

	// Token: 0x060030DF RID: 12511 RVA: 0x001535E0 File Offset: 0x001517E0
	public void GoBackEventPage()
	{
		switch (this.currentEventPage)
		{
		case 3:
			this.SelectEvent(this.selectedEventIndex);
			return;
		case 4:
			this.GoToActionsList();
			return;
		case 6:
			this.GoToActionsList();
			return;
		}
		this.BuildEventsList();
		this.ShowEventPage(1);
	}

	// Token: 0x060030E0 RID: 12512 RVA: 0x0015363C File Offset: 0x0015183C
	private void UpdateSelectedEventLabel()
	{
		if (this.SelectedEventLabel == null)
		{
			return;
		}
		JArray eventsArray = this.GetEventsArray();
		if (this.selectedEventIndex != 2147483647 && this.selectedEventIndex >= 0 && this.selectedEventIndex < eventsArray.Count)
		{
			int num = (eventsArray[this.selectedEventIndex]["Type"] != null) ? ((int)eventsArray[this.selectedEventIndex]["Type"]) : 0;
			string text = (num >= 0 && num < UINPCEditor.EventTypeOptions.Count) ? UINPCEditor.EventTypeOptions[num] : ("Type " + num.ToString());
			this.SelectedEventLabel.text = string.Concat(new string[]
			{
				"Event #",
				(this.selectedEventIndex + 1).ToString(),
				" (",
				text,
				")"
			});
		}
	}

	// Token: 0x060030E1 RID: 12513 RVA: 0x00153738 File Offset: 0x00151938
	private Dictionary<string, int> GetEventProps()
	{
		return new Dictionary<string, int>
		{
			{
				"Type",
				2
			},
			{
				"ActionID",
				0
			},
			{
				"PercentValue",
				0
			}
		};
	}

	// Token: 0x060030E2 RID: 12514 RVA: 0x00153764 File Offset: 0x00151964
	private void BuildEventsList()
	{
		this.ClearEventRows();
		this.ExistingEventCountLabel.text = "";
		JArray eventsArray = this.GetEventsArray();
		for (int i = 0; i < eventsArray.Count; i++)
		{
			int num = (eventsArray[i]["Type"] != null) ? ((int)eventsArray[i]["Type"]) : 0;
			string text = (num >= 0 && num < UINPCEditor.EventTypeOptions.Count) ? UINPCEditor.EventTypeOptions[num] : ("Type " + num.ToString());
			string text2 = (eventsArray[i]["ActionID"] != null) ? ((string)eventsArray[i]["ActionID"]) : "0";
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.EventRowPrefab, this.EventListTableObject.transform);
			gameObject.SetActive(true);
			this.EnsureDragScroll(gameObject, this.EventListScrollView);
			UINPCEventItem component = gameObject.GetComponent<UINPCEventItem>();
			component.index = i;
			if (component.LabelTitle != null)
			{
				component.LabelTitle.text = string.Concat(new string[]
				{
					(i + 1).ToString(),
					". ",
					text,
					" (#",
					text2,
					")"
				});
			}
			if (component.Highlight != null)
			{
				component.Highlight.SetActive(i == this.selectedEventIndex);
			}
			this.EventRowItems.Add(gameObject);
		}
		this.ExistingEventCountLabel.text = ((eventsArray.Count > 0) ? (eventsArray.Count.ToString() + " EVENT(S)") : "NO EVENTS");
		this.RepositionContainer(this.EventListTableObject);
		if (this.EventListScrollView != null)
		{
			this.EventListScrollView.ResetPosition();
		}
	}

	// Token: 0x060030E3 RID: 12515 RVA: 0x00153954 File Offset: 0x00151B54
	private void EnsureDragScroll(GameObject row, UIScrollView sv)
	{
		if (row == null || sv == null)
		{
			return;
		}
		UIDragScrollView uidragScrollView = row.GetComponent<UIDragScrollView>();
		if (uidragScrollView == null)
		{
			uidragScrollView = row.AddComponent<UIDragScrollView>();
		}
		uidragScrollView.scrollView = sv;
	}

	// Token: 0x060030E4 RID: 12516 RVA: 0x00153994 File Offset: 0x00151B94
	private void RepositionContainer(GameObject container)
	{
		if (container == null)
		{
			return;
		}
		UITable component = container.GetComponent<UITable>();
		if (component != null)
		{
			component.Reposition();
		}
		UIGrid component2 = container.GetComponent<UIGrid>();
		if (component2 != null)
		{
			component2.Reposition();
		}
	}

	// Token: 0x060030E5 RID: 12517 RVA: 0x001539D8 File Offset: 0x00151BD8
	private void ClearEventRows()
	{
		foreach (GameObject gameObject in this.EventRowItems)
		{
			if (gameObject != null)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
		this.EventRowItems.Clear();
	}

	// Token: 0x060030E6 RID: 12518 RVA: 0x00153A40 File Offset: 0x00151C40
	public void SelectEvent(int index)
	{
		JArray eventsArray = this.GetEventsArray();
		if (index < 0 || index >= eventsArray.Count)
		{
			return;
		}
		this.selectedEventIndex = index;
		this.selectedEventActionIndex = int.MaxValue;
		this.EmptyEventsMainList();
		this.BuildDynamicEvent((JObject)eventsArray[index], 0);
		this.UpdateSelectedEventLabel();
		foreach (GameObject gameObject in this.EventRowItems)
		{
			UINPCEventItem uinpceventItem = (gameObject != null) ? gameObject.GetComponent<UINPCEventItem>() : null;
			if (uinpceventItem != null && uinpceventItem.Highlight != null)
			{
				uinpceventItem.Highlight.SetActive(uinpceventItem.index == this.selectedEventIndex);
			}
		}
		this.ShowEventPage(2);
	}

	// Token: 0x060030E7 RID: 12519 RVA: 0x00153B1C File Offset: 0x00151D1C
	public void GoToActionsList()
	{
		if (this.selectedEventIndex == 2147483647)
		{
			return;
		}
		this.selectedEventActionIndex = int.MaxValue;
		this.BuildEventActionsList();
		this.ShowEventPage(3);
	}

	// Token: 0x060030E8 RID: 12520 RVA: 0x00153B44 File Offset: 0x00151D44
	public void showEventAdder()
	{
		this.EmptyEventAdderList();
		this.BuildDynamicEvent(null, 1);
		this.ShowEventPage(5);
	}

	// Token: 0x060030E9 RID: 12521 RVA: 0x00153B5C File Offset: 0x00151D5C
	public void BuildDynamicEvent(JObject jData, int mode)
	{
		GameObject gameObject = (mode == 0) ? this.ExistingEventsItemPrefab : this.EventAdderItemsPrefab;
		ObjectPool<GameObject> objectPool = (mode == 0) ? this.ExistingEventsObjectPool : this.EventAdderObjectPool;
		List<UINPCEditItem> list = (mode == 0) ? this.ExistingEventsEditItemList : this.EventAdderEditItemList;
		UITable uitable = (mode == 0) ? this.ExistingEventsTable : this.EventAdderTable;
		gameObject.transform.parent.parent.GetComponent<UIScrollView>().ResetPosition();
		foreach (KeyValuePair<string, int> keyValuePair in this.GetEventProps())
		{
			GameObject gameObject2 = objectPool.Get();
			gameObject2.transform.SetParent(gameObject.transform.parent, false);
			gameObject2.SetActive(true);
			UINPCEditItem component = gameObject2.GetComponent<UINPCEditItem>();
			List<string> dropOptions = new List<string>();
			object value;
			if (keyValuePair.Key == "Type")
			{
				dropOptions = UINPCEditor.EventTypeOptions;
				value = ((mode == 0 && jData != null && jData[keyValuePair.Key] != null) ? ((int)jData[keyValuePair.Key]) : 0);
			}
			else
			{
				value = ((mode == 0 && jData != null && jData[keyValuePair.Key] != null) ? ((string)jData[keyValuePair.Key]) : "");
			}
			component.ConfigurePropertyInputUI(keyValuePair.Key, keyValuePair.Value, value, dropOptions);
			list.Add(component);
		}
		uitable.Reposition();
		gameObject.transform.parent.parent.GetComponent<UIScrollView>().ResetPosition();
	}

	// Token: 0x060030EA RID: 12522 RVA: 0x00153D04 File Offset: 0x00151F04
	public void AddEventEntry()
	{
		JArray eventsArray = this.GetEventsArray();
		JObject jobject = this.BuildEventJObject(this.EventAdderEditItemList);
		jobject.Add(new JProperty("Actions", new JArray()));
		eventsArray.Add(jobject);
		this.eventRestorePage = 1;
		AEC.getInstance().sendRequest(new RequestUpdateNPCEvents(this.selectedMeta.SpawnID, eventsArray.ToString()));
	}

	// Token: 0x060030EB RID: 12523 RVA: 0x00153D68 File Offset: 0x00151F68
	public void UpdateEventEntry()
	{
		if (this.selectedEventIndex == 2147483647)
		{
			return;
		}
		JArray eventsArray = this.GetEventsArray();
		if (this.selectedEventIndex < 0 || this.selectedEventIndex >= eventsArray.Count)
		{
			Debug.LogError("Error: Attempting to update an event when none is selected!");
			return;
		}
		JObject jobject = (JObject)eventsArray[this.selectedEventIndex];
		foreach (UINPCEditItem uinpceditItem in this.ExistingEventsEditItemList)
		{
			string text = uinpceditItem.name.text;
			if (!(text == "Type"))
			{
				if (!(text == "PercentValue"))
				{
					int num;
					jobject["ActionID"] = (int.TryParse(uinpceditItem.GetTextValue(), out num) ? num : 0);
				}
				else
				{
					jobject["PercentValue"] = this.ParsePercentValue(uinpceditItem.GetTextValue());
				}
			}
			else
			{
				jobject["Type"] = uinpceditItem.GetDropIndex();
			}
		}
		this.eventRestorePage = 2;
		AEC.getInstance().sendRequest(new RequestUpdateNPCEvents(this.selectedMeta.SpawnID, eventsArray.ToString()));
	}

	// Token: 0x060030EC RID: 12524 RVA: 0x00153EB0 File Offset: 0x001520B0
	public void DeleteEventEntry()
	{
		if (this.selectedEventIndex == 2147483647)
		{
			return;
		}
		JArray eventsArray = this.GetEventsArray();
		if (this.selectedEventIndex < 0 || this.selectedEventIndex >= eventsArray.Count)
		{
			return;
		}
		eventsArray.RemoveAt(this.selectedEventIndex);
		this.selectedEventIndex = int.MaxValue;
		this.eventRestorePage = 1;
		AEC.getInstance().sendRequest(new RequestUpdateNPCEvents(this.selectedMeta.SpawnID, eventsArray.ToString()));
	}

	// Token: 0x060030ED RID: 12525 RVA: 0x00153F28 File Offset: 0x00152128
	private JObject BuildEventJObject(List<UINPCEditItem> items)
	{
		JObject jobject = new JObject();
		foreach (UINPCEditItem uinpceditItem in items)
		{
			string text = uinpceditItem.name.text;
			if (!(text == "Type"))
			{
				if (!(text == "PercentValue"))
				{
					int num;
					jobject.Add(new JProperty("ActionID", int.TryParse(uinpceditItem.GetTextValue(), out num) ? num : 0));
				}
				else
				{
					jobject.Add(new JProperty("PercentValue", this.ParsePercentValue(uinpceditItem.GetTextValue())));
				}
			}
			else
			{
				jobject.Add(new JProperty("Type", uinpceditItem.GetDropIndex()));
			}
		}
		return jobject;
	}

	// Token: 0x060030EE RID: 12526 RVA: 0x00154010 File Offset: 0x00152210
	private void EmptyEventsMainList()
	{
		foreach (UINPCEditItem uinpceditItem in this.ExistingEventsEditItemList)
		{
			this.ExistingEventsObjectPool.Release(uinpceditItem.gameObject);
		}
		this.ExistingEventsEditItemList.Clear();
	}

	// Token: 0x060030EF RID: 12527 RVA: 0x00154078 File Offset: 0x00152278
	private void EmptyEventAdderList()
	{
		foreach (UINPCEditItem uinpceditItem in this.EventAdderEditItemList)
		{
			this.EventAdderObjectPool.Release(uinpceditItem.gameObject);
		}
		this.EventAdderEditItemList.Clear();
	}

	// Token: 0x060030F0 RID: 12528 RVA: 0x001540E0 File Offset: 0x001522E0
	private void BuildEventActionsList()
	{
		this.ClearEventActionRows();
		this.EmptyEventActionsMainList();
		this.ExistingEventActionCountLabel.text = "";
		int num = 0;
		JArray eventsArray = this.GetEventsArray();
		if (this.selectedEventIndex != 2147483647 && this.selectedEventIndex >= 0 && this.selectedEventIndex < eventsArray.Count)
		{
			JArray jarray = ((JObject)eventsArray[this.selectedEventIndex])["Actions"] as JArray;
			if (jarray != null)
			{
				for (int i = 0; i < jarray.Count; i++)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.EventActionRowPrefab, this.EventActionListTableObject.transform);
					gameObject.SetActive(true);
					this.EnsureDragScroll(gameObject, this.EventActionListScrollView);
					UINPCEventActionItem component = gameObject.GetComponent<UINPCEventActionItem>();
					component.index = i;
					if (component.LabelTitle != null)
					{
						component.LabelTitle.text = (i + 1).ToString() + ". " + (string)jarray[i]["$type"];
					}
					if (component.Highlight != null)
					{
						component.Highlight.SetActive(i == this.selectedEventActionIndex);
					}
					this.EventActionRowItems.Add(gameObject);
				}
				num = jarray.Count;
			}
		}
		this.ExistingEventActionCountLabel.text = ((num > 0) ? (num.ToString() + " ACTION(S)") : "NO ACTIONS");
		this.RepositionContainer(this.EventActionListTableObject);
		if (this.EventActionListScrollView != null)
		{
			this.EventActionListScrollView.ResetPosition();
		}
	}

	// Token: 0x060030F1 RID: 12529 RVA: 0x00154288 File Offset: 0x00152488
	private void ClearEventActionRows()
	{
		foreach (GameObject gameObject in this.EventActionRowItems)
		{
			if (gameObject != null)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
		this.EventActionRowItems.Clear();
	}

	// Token: 0x060030F2 RID: 12530 RVA: 0x001542F0 File Offset: 0x001524F0
	public void SelectEventAction(int index)
	{
		JArray eventsArray = this.GetEventsArray();
		if (this.selectedEventIndex == 2147483647 || this.selectedEventIndex < 0 || this.selectedEventIndex >= eventsArray.Count)
		{
			return;
		}
		JArray jarray = ((JObject)eventsArray[this.selectedEventIndex])["Actions"] as JArray;
		if (jarray == null || index < 0 || index >= jarray.Count)
		{
			return;
		}
		this.selectedEventActionIndex = index;
		this.EmptyEventActionsMainList();
		JObject jobject = (JObject)jarray[index];
		this.selectedEventActionClassName = (string)jobject["$type"];
		this.BuildDynamicEventAction(jobject, 0, this.selectedEventActionClassName);
		foreach (GameObject gameObject in this.EventActionRowItems)
		{
			UINPCEventActionItem uinpceventActionItem = (gameObject != null) ? gameObject.GetComponent<UINPCEventActionItem>() : null;
			if (uinpceventActionItem != null && uinpceventActionItem.Highlight != null)
			{
				uinpceventActionItem.Highlight.SetActive(uinpceventActionItem.index == this.selectedEventActionIndex);
			}
		}
		this.ShowEventPage(4);
	}

	// Token: 0x060030F3 RID: 12531 RVA: 0x0015442C File Offset: 0x0015262C
	public void showEventActionAdder()
	{
		this.EmptyEventActionAdderList();
		this.EventActionAdderDropdown.items = new List<string>(UINPCEditor.EventActionTypeOptions);
		this.EventActionAdderDropdown.value = null;
		this.EventActionAdderDropdown.value = this.EventActionAdderDropdown.items[0];
		this.ShowEventPage(6);
	}

	// Token: 0x060030F4 RID: 12532 RVA: 0x00154483 File Offset: 0x00152683
	public void OnEventActionAdderTypeChanged()
	{
		this.EmptyEventActionAdderList();
		this.BuildDynamicEventAction(null, 1, UIPopupList.current.value);
	}

	// Token: 0x060030F5 RID: 12533 RVA: 0x001544A0 File Offset: 0x001526A0
	public void BuildDynamicEventAction(JObject actionData, int mode, string type)
	{
		GameObject gameObject = (mode == 0) ? this.ExistingEventActionsItemPrefab : this.EventActionAdderItemsPrefab;
		ObjectPool<GameObject> objectPool = (mode == 0) ? this.ExistingEventActionsObjectPool : this.EventActionAdderObjectPool;
		List<UINPCEditItem> list = (mode == 0) ? this.ExistingEventActionsEditItemList : this.EventActionAdderEditItemList;
		UITable uitable = (mode == 0) ? this.ExistingEventActionsTable : this.EventActionAdderTable;
		gameObject.transform.parent.parent.GetComponent<UIScrollView>().ResetPosition();
		foreach (KeyValuePair<string, int> keyValuePair in this.GetEventActionProperties(type))
		{
			GameObject gameObject2 = objectPool.Get();
			gameObject2.transform.SetParent(gameObject.transform.parent, false);
			gameObject2.SetActive(true);
			UINPCEditItem component = gameObject2.GetComponent<UINPCEditItem>();
			List<string> list2 = new List<string>();
			bool flag = mode == 0 && actionData != null && actionData[keyValuePair.Key] != null;
			object value;
			if (keyValuePair.Value == 2)
			{
				list2 = this.GetActionDropOptions(keyValuePair.Key);
				value = (flag ? list2.IndexOf((string)actionData[keyValuePair.Key]) : 0);
			}
			else if (keyValuePair.Value == 1)
			{
				bool flag2;
				value = (flag && bool.TryParse((string)actionData[keyValuePair.Key], out flag2) && flag2);
			}
			else if (keyValuePair.Key == "MachineID")
			{
				int id;
				value = ((flag && int.TryParse((string)actionData[keyValuePair.Key], out id)) ? BaseMachine.GetMachineIDByID(id).ToString() : "");
			}
			else if (flag)
			{
				value = (string)actionData[keyValuePair.Key];
			}
			else
			{
				value = ((keyValuePair.Key == "MinDelay" || keyValuePair.Key == "MaxDelay") ? "0" : "");
			}
			component.ConfigurePropertyInputUI(keyValuePair.Key, keyValuePair.Value, value, list2);
			list.Add(component);
		}
		uitable.Reposition();
		gameObject.transform.parent.parent.GetComponent<UIScrollView>().ResetPosition();
	}

	// Token: 0x060030F6 RID: 12534 RVA: 0x0015470C File Offset: 0x0015290C
	private List<string> GetActionDropOptions(string field)
	{
		if (field == "behavior")
		{
			return Enum.GetNames(typeof(NPCMovementBehavior)).ToList<string>();
		}
		if (field == "TargetType")
		{
			return Enum.GetNames(typeof(CombatSolver.MachineTargetType)).ToList<string>();
		}
		if (field == "SpellMode")
		{
			return Enum.GetNames(typeof(MachineSpellMode)).ToList<string>();
		}
		if (field == "Reaction")
		{
			return Enum.GetNames(typeof(Entity.Reaction)).ToList<string>();
		}
		if (!(field == "NotificationType"))
		{
			return new List<string>
			{
				"None"
			};
		}
		return new List<string>
		{
			"Standard",
			"Chat",
			"Both"
		};
	}

	// Token: 0x060030F7 RID: 12535 RVA: 0x001547E8 File Offset: 0x001529E8
	public void AddEventActionEntry()
	{
		JArray eventsArray = this.GetEventsArray();
		if (this.selectedEventIndex == 2147483647 || this.selectedEventIndex < 0 || this.selectedEventIndex >= eventsArray.Count)
		{
			return;
		}
		JObject jobject = (JObject)eventsArray[this.selectedEventIndex];
		if (jobject["Actions"] == null)
		{
			jobject["Actions"] = new JArray();
		}
		((JArray)jobject["Actions"]).Add(this.BuildActionJObject(this.EventActionAdderDropdown.value, this.EventActionAdderEditItemList));
		this.eventRestorePage = 3;
		AEC.getInstance().sendRequest(new RequestUpdateNPCEvents(this.selectedMeta.SpawnID, eventsArray.ToString()));
	}

	// Token: 0x060030F8 RID: 12536 RVA: 0x001548A4 File Offset: 0x00152AA4
	public void UpdateEventActionEntry()
	{
		if (this.selectedEventActionIndex == 2147483647)
		{
			return;
		}
		JArray eventsArray = this.GetEventsArray();
		if (this.selectedEventIndex == 2147483647 || this.selectedEventIndex < 0 || this.selectedEventIndex >= eventsArray.Count)
		{
			return;
		}
		JArray jarray = ((JObject)eventsArray[this.selectedEventIndex])["Actions"] as JArray;
		if (jarray == null || this.selectedEventActionIndex < 0 || this.selectedEventActionIndex >= jarray.Count)
		{
			return;
		}
		jarray[this.selectedEventActionIndex] = this.BuildActionJObject(this.selectedEventActionClassName, this.ExistingEventActionsEditItemList);
		this.eventRestorePage = 3;
		AEC.getInstance().sendRequest(new RequestUpdateNPCEvents(this.selectedMeta.SpawnID, eventsArray.ToString()));
	}

	// Token: 0x060030F9 RID: 12537 RVA: 0x0015496C File Offset: 0x00152B6C
	public void DeleteEventActionEntry()
	{
		if (this.selectedEventActionIndex == 2147483647)
		{
			return;
		}
		JArray eventsArray = this.GetEventsArray();
		if (this.selectedEventIndex == 2147483647 || this.selectedEventIndex < 0 || this.selectedEventIndex >= eventsArray.Count)
		{
			return;
		}
		JArray jarray = ((JObject)eventsArray[this.selectedEventIndex])["Actions"] as JArray;
		if (jarray == null || this.selectedEventActionIndex < 0 || this.selectedEventActionIndex >= jarray.Count)
		{
			return;
		}
		jarray.RemoveAt(this.selectedEventActionIndex);
		this.selectedEventActionIndex = int.MaxValue;
		this.eventRestorePage = 3;
		AEC.getInstance().sendRequest(new RequestUpdateNPCEvents(this.selectedMeta.SpawnID, eventsArray.ToString()));
	}

	// Token: 0x060030FA RID: 12538 RVA: 0x00154A30 File Offset: 0x00152C30
	public void DeleteEventByIndex(int index)
	{
		JArray eventsArray = this.GetEventsArray();
		if (index < 0 || index >= eventsArray.Count)
		{
			return;
		}
		eventsArray.RemoveAt(index);
		this.selectedEventIndex = int.MaxValue;
		this.eventRestorePage = 1;
		AEC.getInstance().sendRequest(new RequestUpdateNPCEvents(this.selectedMeta.SpawnID, eventsArray.ToString()));
	}

	// Token: 0x060030FB RID: 12539 RVA: 0x00154A8B File Offset: 0x00152C8B
	public void CloseEventAdders()
	{
		this.GoBackEventPage();
	}

	// Token: 0x060030FC RID: 12540 RVA: 0x00154A94 File Offset: 0x00152C94
	public void DeleteEventActionByIndex(int index)
	{
		JArray eventsArray = this.GetEventsArray();
		if (this.selectedEventIndex == 2147483647 || this.selectedEventIndex < 0 || this.selectedEventIndex >= eventsArray.Count)
		{
			return;
		}
		JArray jarray = ((JObject)eventsArray[this.selectedEventIndex])["Actions"] as JArray;
		if (jarray == null || index < 0 || index >= jarray.Count)
		{
			return;
		}
		jarray.RemoveAt(index);
		this.eventRestorePage = 3;
		AEC.getInstance().sendRequest(new RequestUpdateNPCEvents(this.selectedMeta.SpawnID, eventsArray.ToString()));
	}

	// Token: 0x060030FD RID: 12541 RVA: 0x00154B30 File Offset: 0x00152D30
	private JObject BuildActionJObject(string type, List<UINPCEditItem> items)
	{
		JObject jobject = new JObject(new JProperty("$type", type));
		foreach (UINPCEditItem uinpceditItem in items)
		{
			object content;
			switch (uinpceditItem.type)
			{
			case 0:
			case 3:
				content = uinpceditItem.GetTextValue();
				break;
			case 1:
				content = uinpceditItem.GetCheckValue();
				break;
			case 2:
				content = uinpceditItem.GetDropValue();
				break;
			default:
				content = "";
				break;
			}
			int machineID;
			if (uinpceditItem.name.text == "MachineID" && int.TryParse(uinpceditItem.GetTextValue(), out machineID))
			{
				content = BaseMachine.GetIDByMachineID(machineID).ToString();
			}
			jobject.Add(new JProperty(uinpceditItem.name.text, content));
		}
		return jobject;
	}

	// Token: 0x060030FE RID: 12542 RVA: 0x00154C24 File Offset: 0x00152E24
	private void EmptyEventActionsMainList()
	{
		foreach (UINPCEditItem uinpceditItem in this.ExistingEventActionsEditItemList)
		{
			this.ExistingEventActionsObjectPool.Release(uinpceditItem.gameObject);
		}
		this.ExistingEventActionsEditItemList.Clear();
	}

	// Token: 0x060030FF RID: 12543 RVA: 0x00154C8C File Offset: 0x00152E8C
	private void EmptyEventActionAdderList()
	{
		foreach (UINPCEditItem uinpceditItem in this.EventActionAdderEditItemList)
		{
			this.EventActionAdderObjectPool.Release(uinpceditItem.gameObject);
		}
		this.EventActionAdderEditItemList.Clear();
	}

	// Token: 0x06003100 RID: 12544 RVA: 0x00154CF4 File Offset: 0x00152EF4
	private Dictionary<string, int> GetEventActionProperties(string type)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(type);
		if (num <= 1693897584U)
		{
			if (num <= 940743260U)
			{
				if (num <= 261539006U)
				{
					if (num != 27633957U)
					{
						if (num != 50456113U)
						{
							if (num == 261539006U)
							{
								if (type == "MASetNPCPathingCore")
								{
									return new Dictionary<string, int>
									{
										{
											"NPCSpawnID",
											0
										},
										{
											"pathingActive",
											1
										},
										{
											"duration",
											0
										},
										{
											"MinDelay",
											0
										},
										{
											"MaxDelay",
											0
										}
									};
								}
							}
						}
						else if (type == "MANotifyCellCore")
						{
							return new Dictionary<string, int>
							{
								{
									"Message",
									3
								},
								{
									"NotificationType",
									2
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								},
								{
									"PlayerOnly",
									1
								}
							};
						}
					}
					else if (type == "MASetAreaFlagCore")
					{
						return new Dictionary<string, int>
						{
							{
								"key",
								0
							},
							{
								"value",
								0
							},
							{
								"MinDelay",
								0
							},
							{
								"MaxDelay",
								0
							}
						};
					}
				}
				else if (num <= 581831193U)
				{
					if (num != 357586156U)
					{
						if (num == 581831193U)
						{
							if (type == "MATransferMapCore")
							{
								return new Dictionary<string, int>
								{
									{
										"MapID",
										0
									},
									{
										"CellID",
										0
									},
									{
										"SpawnID",
										0
									},
									{
										"MinDelay",
										0
									},
									{
										"MaxDelay",
										0
									}
								};
							}
						}
					}
					else if (type == "MASetNPCRegenerationCore")
					{
						return new Dictionary<string, int>
						{
							{
								"NPCSpawnID",
								0
							},
							{
								"allowRegeneration",
								1
							},
							{
								"MinDelay",
								0
							},
							{
								"MaxDelay",
								0
							}
						};
					}
				}
				else if (num != 659803843U)
				{
					if (num == 940743260U)
					{
						if (type == "MASetAreaLockCore")
						{
							return new Dictionary<string, int>
							{
								{
									"lockState",
									1
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
						}
					}
				}
				else if (type == "MACompleteCellCore")
				{
					return new Dictionary<string, int>
					{
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
				}
			}
			else if (num <= 1325377522U)
			{
				if (num <= 1072340017U)
				{
					if (num != 956730431U)
					{
						if (num == 1072340017U)
						{
							if (type == "MACastSpellCore")
							{
								return new Dictionary<string, int>
								{
									{
										"SpellId",
										0
									},
									{
										"SpellMode",
										2
									},
									{
										"SpellModeValue",
										0
									},
									{
										"CastAsLevelMultiplier",
										0
									},
									{
										"IsAOE",
										1
									},
									{
										"TargetType",
										2
									},
									{
										"MinDelay",
										0
									},
									{
										"MaxDelay",
										0
									}
								};
							}
						}
					}
					else if (type == "MASetPlayerTeamIDCore")
					{
						return new Dictionary<string, int>
						{
							{
								"teamID",
								0
							},
							{
								"MinDelay",
								0
							},
							{
								"MaxDelay",
								0
							}
						};
					}
				}
				else if (num != 1304703332U)
				{
					if (num == 1325377522U)
					{
						if (type == "MAGiveItemCore")
						{
							return new Dictionary<string, int>
							{
								{
									"ItemID",
									0
								},
								{
									"Quantity",
									0
								},
								{
									"AutoEquip",
									1
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
						}
					}
				}
				else if (type == "MASetNPCReactionCore")
				{
					return new Dictionary<string, int>
					{
						{
							"NPCSpawnID",
							0
						},
						{
							"Reaction",
							2
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
				}
			}
			else if (num <= 1576760225U)
			{
				if (num != 1381992001U)
				{
					if (num == 1576760225U)
					{
						if (type == "MAAdjustScoreCore")
						{
							return new Dictionary<string, int>
							{
								{
									"teamID",
									0
								},
								{
									"adjustment",
									0
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
						}
					}
				}
				else if (type == "MAEquipItemCore")
				{
					return new Dictionary<string, int>
					{
						{
							"ItemID",
							0
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
				}
			}
			else if (num != 1604174671U)
			{
				if (num == 1693897584U)
				{
					if (type == "MANpcNotifyCellCore")
					{
						return new Dictionary<string, int>
						{
							{
								"NPCSpawnID",
								0
							},
							{
								"cellID",
								0
							},
							{
								"Message",
								3
							},
							{
								"NotificationType",
								2
							},
							{
								"MinDelay",
								0
							},
							{
								"MaxDelay",
								0
							}
						};
					}
				}
			}
			else if (type == "MARemoveItemCore")
			{
				return new Dictionary<string, int>
				{
					{
						"ItemID",
						0
					},
					{
						"Quantity",
						0
					},
					{
						"MinDelay",
						0
					},
					{
						"MaxDelay",
						0
					}
				};
			}
		}
		else if (num <= 3591593570U)
		{
			if (num <= 2182774231U)
			{
				if (num <= 2055097827U)
				{
					if (num != 2008159644U)
					{
						if (num == 2055097827U)
						{
							if (type == "MATeleportCore")
							{
								return new Dictionary<string, int>
								{
									{
										"NPCSpawnID",
										0
									},
									{
										"MinDelay",
										0
									},
									{
										"MaxDelay",
										0
									}
								};
							}
						}
					}
					else if (type == "MASetMachineStateCore")
					{
						return new Dictionary<string, int>
						{
							{
								"MachineID",
								0
							},
							{
								"State",
								0
							},
							{
								"MinDelay",
								0
							},
							{
								"MaxDelay",
								0
							}
						};
					}
				}
				else if (num != 2067580689U)
				{
					if (num == 2182774231U)
					{
						if (type == "MAExitInstanceCore")
						{
							return new Dictionary<string, int>
							{
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
						}
					}
				}
				else if (type == "MATriggerMachineCore")
				{
					return new Dictionary<string, int>
					{
						{
							"MachineID",
							0
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
				}
			}
			else if (num <= 2722749809U)
			{
				if (num != 2519048449U)
				{
					if (num == 2722749809U)
					{
						if (type == "MATransferTeamToMapCore")
						{
							return new Dictionary<string, int>
							{
								{
									"MapID",
									0
								},
								{
									"CellID",
									0
								},
								{
									"SpawnID",
									0
								},
								{
									"teamID",
									0
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
						}
					}
				}
				else if (type == "MACloseInstanceCore")
				{
					return new Dictionary<string, int>
					{
						{
							"MapID",
							0
						},
						{
							"CellID",
							0
						},
						{
							"SpawnID",
							0
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
				}
			}
			else if (num != 3413597917U)
			{
				if (num == 3591593570U)
				{
					if (type == "MASetNPCStateCore")
					{
						return new Dictionary<string, int>
						{
							{
								"NPCSpawnID",
								0
							},
							{
								"State",
								0
							},
							{
								"MinDelay",
								0
							},
							{
								"MaxDelay",
								0
							}
						};
					}
				}
			}
			else if (type == "MASetNPCLevelCore")
			{
				return new Dictionary<string, int>
				{
					{
						"NPCSpawnID",
						0
					},
					{
						"level",
						0
					},
					{
						"MinDelay",
						0
					},
					{
						"MaxDelay",
						0
					}
				};
			}
		}
		else if (num <= 3765853321U)
		{
			if (num <= 3646000768U)
			{
				if (num != 3621156571U)
				{
					if (num == 3646000768U)
					{
						if (type == "MASetPlayerSpawnCore")
						{
							return new Dictionary<string, int>
							{
								{
									"spawnID",
									0
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
						}
					}
				}
				else if (type == "MATransferCellCore")
				{
					return new Dictionary<string, int>
					{
						{
							"CellID",
							0
						},
						{
							"SpawnID",
							0
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
				}
			}
			else if (num != 3698435404U)
			{
				if (num == 3765853321U)
				{
					if (type == "MAQuestStringSetCore")
					{
						return new Dictionary<string, int>
						{
							{
								"QSIndex",
								0
							},
							{
								"QSValue",
								0
							}
						};
					}
				}
			}
			else if (type == "MAAdjustWarMeterCore")
			{
				return new Dictionary<string, int>
				{
					{
						"warID",
						0
					},
					{
						"adjustment",
						0
					},
					{
						"MinDelay",
						0
					},
					{
						"MaxDelay",
						0
					}
				};
			}
		}
		else if (num <= 3833550693U)
		{
			if (num != 3804777480U)
			{
				if (num == 3833550693U)
				{
					if (type == "MAAbandonQuestCore")
					{
						return new Dictionary<string, int>
						{
							{
								"questID",
								0
							}
						};
					}
				}
			}
			else if (type == "MANotifyTeamCellCore")
			{
				return new Dictionary<string, int>
				{
					{
						"Message",
						0
					},
					{
						"NotificationType",
						2
					},
					{
						"teamID",
						0
					},
					{
						"MinDelay",
						0
					},
					{
						"MaxDelay",
						0
					}
				};
			}
		}
		else if (num != 3937781081U)
		{
			if (num == 4174053304U)
			{
				if (type == "MASetNPCMovementBehaviorCore")
				{
					return new Dictionary<string, int>
					{
						{
							"NPCSpawnID",
							0
						},
						{
							"behavior",
							2
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
				}
			}
		}
		else if (type == "MAQuestObjectiveCore")
		{
			return new Dictionary<string, int>
			{
				{
					"QuestID",
					0
				},
				{
					"QOID",
					0
				},
				{
					"MinDelay",
					0
				},
				{
					"MaxDelay",
					0
				}
			};
		}
		return new Dictionary<string, int>();
	}

	// Token: 0x06003101 RID: 12545 RVA: 0x001558C0 File Offset: 0x00153AC0
	protected override void Destroy()
	{
		base.Destroy();
		this.EmptyList();
		this.EmptyPathList();
		UINPCEditor.Instance = null;
	}

	// Token: 0x06003102 RID: 12546 RVA: 0x001558DA File Offset: 0x00153ADA
	protected override void Resume()
	{
		base.Resume();
		this.Refresh();
	}

	// Token: 0x04002E89 RID: 11913
	public static int LastTabState = -1;

	// Token: 0x04002E8A RID: 11914
	private ComNPCMeta selectedNPC;

	// Token: 0x04002E8B RID: 11915
	private ComSpawnMeta selectedMeta;

	// Token: 0x04002E8C RID: 11916
	private UINPCItem selectedNPCItem;

	// Token: 0x04002E8D RID: 11917
	private UINPCPathItem selectedPath;

	// Token: 0x04002E8E RID: 11918
	public GameObject SpawnTemplate;

	// Token: 0x04002E8F RID: 11919
	public GameObject npcListPrefab;

	// Token: 0x04002E90 RID: 11920
	private ObjectPool<GameObject> spawnPool;

	// Token: 0x04002E91 RID: 11921
	private List<GameObject> spawnCats;

	// Token: 0x04002E92 RID: 11922
	public GameObject ScrollView;

	// Token: 0x04002E93 RID: 11923
	public UIGrid SpawnTable;

	// Token: 0x04002E94 RID: 11924
	private GameObject spawnDropDownListTemplate;

	// Token: 0x04002E95 RID: 11925
	private ObjectPool<GameObject> SpawnDropDownPool;

	// Token: 0x04002E96 RID: 11926
	public UILabel ListSizeLabel;

	// Token: 0x04002E97 RID: 11927
	public UIInput SearchInput;

	// Token: 0x04002E98 RID: 11928
	private string searchText;

	// Token: 0x04002E99 RID: 11929
	public GameObject LeftPanel;

	// Token: 0x04002E9A RID: 11930
	public UILabel MonsterName;

	// Token: 0x04002E9B RID: 11931
	public UILabel PadIdLabel;

	// Token: 0x04002E9C RID: 11932
	public GameObject DetailsTab;

	// Token: 0x04002E9D RID: 11933
	public GameObject EditTab;

	// Token: 0x04002E9E RID: 11934
	public GameObject PathsTab;

	// Token: 0x04002E9F RID: 11935
	public GameObject ReqsTab;

	// Token: 0x04002EA0 RID: 11936
	public GameObject CloseBtn;

	// Token: 0x04002EA1 RID: 11937
	public GameObject Paths;

	// Token: 0x04002EA2 RID: 11938
	public GameObject Details;

	// Token: 0x04002EA3 RID: 11939
	public GameObject Edit;

	// Token: 0x04002EA4 RID: 11940
	public GameObject AddNPC;

	// Token: 0x04002EA5 RID: 11941
	public GameObject Requirements;

	// Token: 0x04002EA6 RID: 11942
	public GameObject ExistingRequirements;

	// Token: 0x04002EA7 RID: 11943
	public GameObject RequirementAdder;

	// Token: 0x04002EA8 RID: 11944
	public UILabel D_Position;

	// Token: 0x04002EA9 RID: 11945
	public GameObject D_Container;

	// Token: 0x04002EAA RID: 11946
	public GameObject D_UpdatePos;

	// Token: 0x04002EAB RID: 11947
	public UILabel D_UpdateLabel;

	// Token: 0x04002EAC RID: 11948
	public UILabel D_Signify;

	// Token: 0x04002EAD RID: 11949
	public GameObject D_ApopAdmin;

	// Token: 0x04002EAE RID: 11950
	public PreviewGenerator preview;

	// Token: 0x04002EAF RID: 11951
	public Camera previewCam;

	// Token: 0x04002EB0 RID: 11952
	public GameObject modelShadow;

	// Token: 0x04002EB1 RID: 11953
	public float initShadowPosX;

	// Token: 0x04002EB2 RID: 11954
	public float initShadowPosY;

	// Token: 0x04002EB3 RID: 11955
	public GameObject editListPrefab;

	// Token: 0x04002EB4 RID: 11956
	private List<UINPCEditItem> editList;

	// Token: 0x04002EB5 RID: 11957
	private ObjectPool<GameObject> editPool;

	// Token: 0x04002EB6 RID: 11958
	private Dictionary<string, int> editItemProps = new Dictionary<string, int>
	{
		{
			"Spawn ID",
			0
		},
		{
			"NPC ID",
			0
		},
		{
			"Name",
			0
		},
		{
			"Apop ID",
			0
		},
		{
			"Level",
			0
		},
		{
			"Spawn Rate",
			0
		},
		{
			"Respawn Time",
			0
		},
		{
			"Despawn Time",
			0
		},
		{
			"Aggro Radius",
			0
		},
		{
			"Leash Radius",
			0
		},
		{
			"Chain Radius",
			0
		},
		{
			"Animations",
			3
		},
		{
			"Min Time",
			0
		},
		{
			"Max Time",
			0
		},
		{
			"TeamID",
			0
		},
		{
			"Animation Overrides",
			3
		},
		{
			"Allow Health Regeneration",
			1
		},
		{
			"AutoChain",
			1
		},
		{
			"Use Rotation",
			1
		},
		{
			"Sequential Animations",
			1
		},
		{
			"Speed",
			2
		},
		{
			"Move Override",
			2
		},
		{
			"Reaction Override",
			2
		},
		{
			"Position X",
			0
		},
		{
			"Position Y",
			0
		},
		{
			"Position Z",
			0
		},
		{
			"Rotation Y",
			0
		},
		{
			"Auto Spawn",
			1
		}
	};

	// Token: 0x04002EB7 RID: 11959
	public GameObject P_TrashBtn;

	// Token: 0x04002EB8 RID: 11960
	public UILabel P_SelectedLabel;

	// Token: 0x04002EB9 RID: 11961
	public UIInput P_XPos;

	// Token: 0x04002EBA RID: 11962
	public UIInput P_YPos;

	// Token: 0x04002EBB RID: 11963
	public UIInput P_ZPos;

	// Token: 0x04002EBC RID: 11964
	public UIInput P_RotY;

	// Token: 0x04002EBD RID: 11965
	public UILabel P_UpdatePath;

	// Token: 0x04002EBE RID: 11966
	public GameObject pathListPrefab;

	// Token: 0x04002EBF RID: 11967
	private List<UINPCPathItem> pathList;

	// Token: 0x04002EC0 RID: 11968
	private ObjectPool<GameObject> pathPool;

	// Token: 0x04002EC1 RID: 11969
	public UIGrid PathsGrid;

	// Token: 0x04002EC2 RID: 11970
	public UIInput A_SpawnID;

	// Token: 0x04002EC3 RID: 11971
	public UIInput A_NpcID;

	// Token: 0x04002EC4 RID: 11972
	public UIInput A_Name;

	// Token: 0x04002EC5 RID: 11973
	public UIInput A_Level;

	// Token: 0x04002EC6 RID: 11974
	public UIPopupList A_Reaction;

	// Token: 0x04002EC7 RID: 11975
	public UIPopupList ExistingRequirementsDropdown;

	// Token: 0x04002EC8 RID: 11976
	public GameObject ExistingRequirementsItemPrefab;

	// Token: 0x04002EC9 RID: 11977
	public UITable ExistingRequirementsTable;

	// Token: 0x04002ECA RID: 11978
	public UILabel ExistingRequirementCountLabel;

	// Token: 0x04002ECB RID: 11979
	private List<UINPCEditItem> ExistingRequirmentsEditItemList;

	// Token: 0x04002ECC RID: 11980
	private ObjectPool<GameObject> ExistingRequirmentsObjectPool;

	// Token: 0x04002ECD RID: 11981
	public UIPopupList RequirementAdderDropdown;

	// Token: 0x04002ECE RID: 11982
	public GameObject RequirementAdderItemsPrefab;

	// Token: 0x04002ECF RID: 11983
	public UITable RequirementAdderTable;

	// Token: 0x04002ED0 RID: 11984
	private List<UINPCEditItem> RequirementAdderEditItemList;

	// Token: 0x04002ED1 RID: 11985
	private ObjectPool<GameObject> RequirementAdderObjectPool;

	// Token: 0x04002ED2 RID: 11986
	public GameObject Events;

	// Token: 0x04002ED3 RID: 11987
	public GameObject EventsTab;

	// Token: 0x04002ED4 RID: 11988
	public GameObject ExistingEvents;

	// Token: 0x04002ED5 RID: 11989
	public GameObject EventAdder;

	// Token: 0x04002ED6 RID: 11990
	public GameObject EventRowPrefab;

	// Token: 0x04002ED7 RID: 11991
	public GameObject EventListTableObject;

	// Token: 0x04002ED8 RID: 11992
	public UIScrollView EventListScrollView;

	// Token: 0x04002ED9 RID: 11993
	public UILabel ExistingEventCountLabel;

	// Token: 0x04002EDA RID: 11994
	public GameObject AddEventButton;

	// Token: 0x04002EDB RID: 11995
	public GameObject EventBackButton;

	// Token: 0x04002EDC RID: 11996
	public GameObject DeleteEventButton;

	// Token: 0x04002EDD RID: 11997
	public GameObject EventForm;

	// Token: 0x04002EDE RID: 11998
	public GameObject UpdateEventButton;

	// Token: 0x04002EDF RID: 11999
	public GameObject EditActionsButton;

	// Token: 0x04002EE0 RID: 12000
	private List<GameObject> EventRowItems = new List<GameObject>();

	// Token: 0x04002EE1 RID: 12001
	public GameObject ExistingEventsItemPrefab;

	// Token: 0x04002EE2 RID: 12002
	public UITable ExistingEventsTable;

	// Token: 0x04002EE3 RID: 12003
	private List<UINPCEditItem> ExistingEventsEditItemList;

	// Token: 0x04002EE4 RID: 12004
	private ObjectPool<GameObject> ExistingEventsObjectPool;

	// Token: 0x04002EE5 RID: 12005
	public GameObject EventAdderItemsPrefab;

	// Token: 0x04002EE6 RID: 12006
	public UITable EventAdderTable;

	// Token: 0x04002EE7 RID: 12007
	private List<UINPCEditItem> EventAdderEditItemList;

	// Token: 0x04002EE8 RID: 12008
	private ObjectPool<GameObject> EventAdderObjectPool;

	// Token: 0x04002EE9 RID: 12009
	public GameObject ExistingEventActions;

	// Token: 0x04002EEA RID: 12010
	public GameObject EventActionAdder;

	// Token: 0x04002EEB RID: 12011
	public GameObject EventActionRowPrefab;

	// Token: 0x04002EEC RID: 12012
	public GameObject EventActionListTableObject;

	// Token: 0x04002EED RID: 12013
	public UIScrollView EventActionListScrollView;

	// Token: 0x04002EEE RID: 12014
	public UILabel ExistingEventActionCountLabel;

	// Token: 0x04002EEF RID: 12015
	public UILabel SelectedEventLabel;

	// Token: 0x04002EF0 RID: 12016
	public GameObject UpdateActionButton;

	// Token: 0x04002EF1 RID: 12017
	public GameObject DeleteActionButton;

	// Token: 0x04002EF2 RID: 12018
	public GameObject AddActionButton;

	// Token: 0x04002EF3 RID: 12019
	public GameObject ActionForm;

	// Token: 0x04002EF4 RID: 12020
	private List<GameObject> EventActionRowItems = new List<GameObject>();

	// Token: 0x04002EF5 RID: 12021
	public GameObject ExistingEventActionsItemPrefab;

	// Token: 0x04002EF6 RID: 12022
	public UITable ExistingEventActionsTable;

	// Token: 0x04002EF7 RID: 12023
	private List<UINPCEditItem> ExistingEventActionsEditItemList;

	// Token: 0x04002EF8 RID: 12024
	private ObjectPool<GameObject> ExistingEventActionsObjectPool;

	// Token: 0x04002EF9 RID: 12025
	public UIPopupList EventActionAdderDropdown;

	// Token: 0x04002EFA RID: 12026
	public GameObject EventActionAdderItemsPrefab;

	// Token: 0x04002EFB RID: 12027
	public UITable EventActionAdderTable;

	// Token: 0x04002EFC RID: 12028
	private List<UINPCEditItem> EventActionAdderEditItemList;

	// Token: 0x04002EFD RID: 12029
	private ObjectPool<GameObject> EventActionAdderObjectPool;

	// Token: 0x04002EFE RID: 12030
	private int selectedEventIndex = int.MaxValue;

	// Token: 0x04002EFF RID: 12031
	private int selectedEventActionIndex = int.MaxValue;

	// Token: 0x04002F00 RID: 12032
	private int currentEventPage = 1;

	// Token: 0x04002F01 RID: 12033
	private int eventRestorePage;

	// Token: 0x04002F02 RID: 12034
	private static readonly List<string> EventTypeOptions = new List<string>
	{
		"Death",
		"Spawn",
		"SpellCast",
		"SpellCharge",
		"PathNodeReached",
		"CombatEnter",
		"CombatExit",
		"HealthPercent",
		"CombatPhase",
		"Idle"
	};

	// Token: 0x04002F03 RID: 12035
	private static readonly List<string> EventActionTypeOptions = new List<string>
	{
		"MACastSpellCore",
		"MASetMachineStateCore",
		"MATriggerMachineCore",
		"MASetNPCStateCore",
		"MASetNPCReactionCore",
		"MASetNPCRegenerationCore",
		"MASetNPCPathingCore",
		"MASetNPCMovementBehaviorCore",
		"MASetNPCLevelCore",
		"MATeleportCore",
		"MAGiveItemCore",
		"MAEquipItemCore",
		"MARemoveItemCore",
		"MANotifyCellCore",
		"MANpcNotifyCellCore",
		"MANotifyTeamCellCore",
		"MAQuestObjectiveCore",
		"MAQuestStringSetCore",
		"MAAbandonQuestCore",
		"MAAdjustWarMeterCore",
		"MAAdjustScoreCore",
		"MASetAreaLockCore",
		"MASetAreaFlagCore",
		"MASetPlayerSpawnCore",
		"MASetPlayerTeamIDCore",
		"MATransferCellCore",
		"MATransferMapCore",
		"MATransferTeamToMapCore",
		"MACloseInstanceCore",
		"MAExitInstanceCore",
		"MACompleteCellCore"
	};

	// Token: 0x04002F04 RID: 12036
	private int latestSpawnId = -1;

	// Token: 0x04002F05 RID: 12037
	private int lastSpawnID = -1;

	// Token: 0x04002F06 RID: 12038
	private bool showPath;

	// Token: 0x04002F07 RID: 12039
	private Transform gizmoTarget;

	// Token: 0x04002F08 RID: 12040
	private UIInput PosX;

	// Token: 0x04002F09 RID: 12041
	private UIInput PosY;

	// Token: 0x04002F0A RID: 12042
	private UIInput PosZ;

	// Token: 0x04002F0B RID: 12043
	private UIInput RotY;

	// Token: 0x04002F0C RID: 12044
	private string selectedExistingRequirementClassName = "";

	// Token: 0x04002F0D RID: 12045
	private int selectedExistingRequiermentIndex = int.MaxValue;

	// Token: 0x04002F0E RID: 12046
	private bool DetailsNeedSetup;

	// Token: 0x04002F0F RID: 12047
	private bool wasResponseUpdate;

	// Token: 0x04002F10 RID: 12048
	private int lastNPC = -1;

	// Token: 0x04002F11 RID: 12049
	private int lastTab = -1;

	// Token: 0x04002F12 RID: 12050
	private string selectedEventActionClassName = "";
}

using System;
using System.Collections.Generic;
using Assets.Scripts.Game;
using UnityEngine;

// Token: 0x020001A6 RID: 422
public class NPCIATrigger : MonoBehaviour, IClickable, IInteractable
{
	// Token: 0x1400000B RID: 11
	// (add) Token: 0x060006F6 RID: 1782 RVA: 0x0002274C File Offset: 0x0002094C
	// (remove) Token: 0x060006F7 RID: 1783 RVA: 0x00022784 File Offset: 0x00020984
	public event Action Click;

	// Token: 0x1400000C RID: 12
	// (add) Token: 0x060006F8 RID: 1784 RVA: 0x000227BC File Offset: 0x000209BC
	// (remove) Token: 0x060006F9 RID: 1785 RVA: 0x000227F4 File Offset: 0x000209F4
	public event Action OnApopLoad;

	// Token: 0x060006FA RID: 1786 RVA: 0x00022829 File Offset: 0x00020A29
	private void OnRequirementUpdated()
	{
		this.SetSprite(this.CurrentApop);
	}

	// Token: 0x060006FB RID: 1787 RVA: 0x00022837 File Offset: 0x00020A37
	public void OnDestroy()
	{
		this.Clear();
	}

	// Token: 0x060006FC RID: 1788 RVA: 0x00022840 File Offset: 0x00020A40
	private void Clear()
	{
		this.myPlayerData.QuestObjectiveUpdated -= this.OnQuestObjectiveUpdated;
		this.myPlayerData.QuestAdded -= this.OnQuestUpdated;
		this.myPlayerData.QuestRemoved -= this.OnQuestUpdated;
		this.game.QuestLoaded -= this.OnQuestLoaded;
		ApopMap.Cleared -= this.OnApopMapCleared;
		NPCIA.OnInitialize -= this.TryAddApop;
		foreach (NPCIA npcia in this.RelatedApops)
		{
			npcia.RequirementUpdated -= this.OnRequirementUpdated;
		}
		this.Apops.Clear();
		this.RelatedApops.Clear();
	}

	// Token: 0x060006FD RID: 1789 RVA: 0x00022930 File Offset: 0x00020B30
	public void Init(List<int> apopIDs, string title, Transform cameraSpot, Transform focusSpot, int spawnID)
	{
		base.gameObject.SetActive(false);
		this.ApopIDs = apopIDs;
		this.SpawnID = spawnID;
		this.Title = title;
		this.MapID = Game.Instance.AreaData.id;
		this.CellID = Game.Instance.AreaData.currentCellID;
		this.CameraSpot = cameraSpot;
		this.FocusSpot = focusSpot;
		this.myPlayerData = Session.MyPlayerData;
		this.game = Game.Instance;
		this.myPlayerData.QuestObjectiveUpdated -= this.OnQuestObjectiveUpdated;
		this.myPlayerData.QuestAdded -= this.OnQuestUpdated;
		this.myPlayerData.QuestRemoved -= this.OnQuestUpdated;
		this.game.QuestLoaded -= this.OnQuestLoaded;
		ApopMap.Cleared -= this.OnApopMapCleared;
		this.myPlayerData.QuestObjectiveUpdated += this.OnQuestObjectiveUpdated;
		this.myPlayerData.QuestAdded += this.OnQuestUpdated;
		this.myPlayerData.QuestRemoved += this.OnQuestUpdated;
		this.game.QuestLoaded += this.OnQuestLoaded;
		ApopMap.Cleared += this.OnApopMapCleared;
		ApopDownloader.GetApops(this.ApopIDs, new Action<List<NPCIA>>(this.OnApopLoadEnded));
	}

	// Token: 0x060006FE RID: 1790 RVA: 0x00022A9F File Offset: 0x00020C9F
	private void OnApopMapCleared()
	{
		this.Clear();
		this.Init(this.ApopIDs, this.Title, this.CameraSpot, this.FocusSpot, this.SpawnID);
	}

	// Token: 0x060006FF RID: 1791 RVA: 0x00022ACC File Offset: 0x00020CCC
	private void OnApopLoadEnded(List<NPCIA> loadedApops)
	{
		if (this == null)
		{
			return;
		}
		if (this.ApopIDs == null)
		{
			return;
		}
		if (loadedApops == null || loadedApops.Count == 0)
		{
			return;
		}
		foreach (int id in this.ApopIDs)
		{
			this.TryAddApop(ApopMap.GetApop(id));
		}
		this.SetCameraAndFocus(this.CameraSpot, this.FocusSpot);
		Action onApopLoad = this.OnApopLoad;
		if (onApopLoad == null)
		{
			return;
		}
		onApopLoad();
	}

	// Token: 0x06000700 RID: 1792 RVA: 0x00022B68 File Offset: 0x00020D68
	public void SetCameraAndFocus(Transform cameraSpot, Transform focusSpot)
	{
		this.CameraSpot = cameraSpot;
		this.FocusSpot = focusSpot;
	}

	// Token: 0x06000701 RID: 1793 RVA: 0x00022B78 File Offset: 0x00020D78
	private void TryAddApop(NPCIA apop)
	{
		if (apop == null)
		{
			return;
		}
		if (this.Apops.Count == this.ApopIDs.Count)
		{
			return;
		}
		if (this.ApopIDs.Contains(apop.ID) && !this.Apops.Contains(apop))
		{
			this.Apops.Add(apop);
			this.RelatedApops.AddRange(apop.GetSelfAndRelated());
		}
		if (this.Apops.Count == this.ApopIDs.Count)
		{
			foreach (NPCIA npcia in this.RelatedApops)
			{
				npcia.RequirementUpdated += this.OnRequirementUpdated;
			}
			this.SetSprite(this.CurrentApop);
		}
	}

	// Token: 0x06000702 RID: 1794 RVA: 0x00022C54 File Offset: 0x00020E54
	private void OnQuestObjectiveUpdated(int qid, int qoid)
	{
		this.SetSprite(this.CurrentApop);
	}

	// Token: 0x06000703 RID: 1795 RVA: 0x00022C62 File Offset: 0x00020E62
	private void OnQuestUpdated(int id)
	{
		this.SetSprite(this.CurrentApop);
	}

	// Token: 0x06000704 RID: 1796 RVA: 0x00022C70 File Offset: 0x00020E70
	private void OnQuestLoaded()
	{
		this.SetSprite(this.CurrentApop);
	}

	// Token: 0x17000056 RID: 86
	// (get) Token: 0x06000705 RID: 1797 RVA: 0x00022C80 File Offset: 0x00020E80
	public NPCIA CurrentApop
	{
		get
		{
			if (this.Apops != null && this.Apops.Count > 0)
			{
				foreach (NPCIA npcia in this.Apops)
				{
					if (npcia.IsAvailable() || npcia.DontHideWhenLocked)
					{
						return npcia;
					}
				}
			}
			return null;
		}
	}

	// Token: 0x06000706 RID: 1798 RVA: 0x00022CFC File Offset: 0x00020EFC
	public void OnClick(Vector3 hitpoint)
	{
		if (this.Click != null)
		{
			this.Click();
			return;
		}
		this.Trigger();
	}

	// Token: 0x06000707 RID: 1799 RVA: 0x00022D18 File Offset: 0x00020F18
	public void Trigger()
	{
		UINPCDialog.Load(this.Apops, this.Title, this.CameraSpot, this.FocusSpot, true);
	}

	// Token: 0x06000708 RID: 1800 RVA: 0x00022D38 File Offset: 0x00020F38
	public void OnDoubleClick()
	{
	}

	// Token: 0x06000709 RID: 1801 RVA: 0x00022D3A File Offset: 0x00020F3A
	public void OnHover()
	{
		CursorManager.Instance.SetCursor(CursorManager.Icon.Talk);
	}

	// Token: 0x0600070A RID: 1802 RVA: 0x00022D48 File Offset: 0x00020F48
	private void SetSprite(NPCIA curApop)
	{
		if (this == null)
		{
			return;
		}
		if (this.myPlayerData != null && this.myPlayerData.HasTalkObjectiveInProgress(this.MapID, this.CellID, this.SpawnID))
		{
			base.gameObject.SetActive(true);
			base.GetComponent<MeshRenderer>().material.mainTexture = this.textures[6];
			return;
		}
		if (curApop == null)
		{
			base.gameObject.SetActive(false);
			return;
		}
		if (curApop.IsRequirementMet() && curApop.StaffAccessCheck())
		{
			base.gameObject.SetActive(true);
			base.GetComponent<MeshRenderer>().material.mainTexture = this.textures[(int)curApop.ApopState];
			return;
		}
		base.gameObject.SetActive(false);
	}

	// Token: 0x0600070B RID: 1803 RVA: 0x00022E01 File Offset: 0x00021001
	public void OnPress(Game.InteractableRaycastResult raycastResult, bool state)
	{
	}

	// Token: 0x0600070C RID: 1804 RVA: 0x00022E04 File Offset: 0x00021004
	public bool IsInteractable(Game.InteractableRaycastResult raycastResult)
	{
		return base.gameObject.activeSelf && !raycastResult.IsOccluded && raycastResult.Hit.distance <= Game.Instance.GetMaxClickDistance();
	}

	// Token: 0x0600070D RID: 1805 RVA: 0x00022E47 File Offset: 0x00021047
	public IInteractable.Priority GetPriority()
	{
		return IInteractable.Priority.NPC;
	}

	// Token: 0x0600070E RID: 1806 RVA: 0x00022E4A File Offset: 0x0002104A
	public void OnSecondTouchPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
	}

	// Token: 0x040005D7 RID: 1495
	public Texture2D[] textures;

	// Token: 0x040005D8 RID: 1496
	public List<int> ApopIDs;

	// Token: 0x040005D9 RID: 1497
	public List<NPCIA> Apops = new List<NPCIA>();

	// Token: 0x040005DA RID: 1498
	public List<NPCIA> RelatedApops = new List<NPCIA>();

	// Token: 0x040005DB RID: 1499
	public Transform CameraSpot;

	// Token: 0x040005DC RID: 1500
	public Transform FocusSpot;

	// Token: 0x040005DD RID: 1501
	public string Title;

	// Token: 0x040005DE RID: 1502
	public int MapID;

	// Token: 0x040005DF RID: 1503
	public int CellID;

	// Token: 0x040005E0 RID: 1504
	public int SpawnID;

	// Token: 0x040005E1 RID: 1505
	private MyPlayerData myPlayerData;

	// Token: 0x040005E2 RID: 1506
	private Game game;
}

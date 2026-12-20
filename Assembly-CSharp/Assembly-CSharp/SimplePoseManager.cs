using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000599 RID: 1433
public class SimplePoseManager : MonoBehaviour
{
	// Token: 0x060023DE RID: 9182 RVA: 0x000D42FC File Offset: 0x000D24FC
	public bool HasPose(string name)
	{
		return this.poses.Any((SimplePoseObject.SimplePoseData p) => p.name == name);
	}

	// Token: 0x060023DF RID: 9183 RVA: 0x000D432D File Offset: 0x000D252D
	public void AddPose()
	{
		this.poses.Add(new SimplePoseObject.SimplePoseData("New Emote"));
	}

	// Token: 0x060023E0 RID: 9184 RVA: 0x000D4344 File Offset: 0x000D2544
	public void LoadPose(SimplePoseObject.SimplePoseData pose)
	{
		if (this.targetObject != null && pose != null)
		{
			this.targetObject.MatchPose(pose);
		}
	}

	// Token: 0x060023E1 RID: 9185 RVA: 0x000D4364 File Offset: 0x000D2564
	public SimplePoseObject.SimplePoseData GetPoseData(string name)
	{
		return this.poses.FirstOrDefault((SimplePoseObject.SimplePoseData p) => p.name == name);
	}

	// Token: 0x060023E2 RID: 9186 RVA: 0x000D4398 File Offset: 0x000D2598
	public void SavePose(SimplePoseObject.SimplePoseData pose)
	{
		if (this.targetObject != null && pose != null)
		{
			int num = this.poses.IndexOf(this.poses.FirstOrDefault((SimplePoseObject.SimplePoseData p) => p.name == pose.name));
			if (num < 0)
			{
				this.poses.Add(pose);
				return;
			}
			this.poses[num] = this.targetObject.GetCurrentPoseData("temp");
		}
	}

	// Token: 0x060023E3 RID: 9187 RVA: 0x000D441D File Offset: 0x000D261D
	public string GetPoseNameByIndex(int index)
	{
		if (index < this.poses.Count)
		{
			return this.poses[index].name;
		}
		return "";
	}

	// Token: 0x060023E4 RID: 9188 RVA: 0x000D4444 File Offset: 0x000D2644
	public void AddAsNewPose(string newName)
	{
		SimplePoseObject.SimplePoseData currentPoseData = this.targetObject.GetCurrentPoseData(newName);
		this.poses.Add(currentPoseData);
	}

	// Token: 0x060023E5 RID: 9189 RVA: 0x000D446C File Offset: 0x000D266C
	public void OverwritePoseWithCurrentState(int index)
	{
		if (index < this.poses.Count)
		{
			SimplePoseObject.SimplePoseData currentPoseData = this.targetObject.GetCurrentPoseData(this.poses[index].name);
			this.poses[index] = currentPoseData;
			return;
		}
		Debug.LogWarning("Attempted to overwrite pose but the list wasn't right.");
	}

	// Token: 0x060023E6 RID: 9190 RVA: 0x000D44BC File Offset: 0x000D26BC
	public void RemovePose(int index)
	{
		this.poses.RemoveAt(index);
	}

	// Token: 0x060023E7 RID: 9191 RVA: 0x000D44CC File Offset: 0x000D26CC
	public void SavePoseObjectHierarchyNames()
	{
		if (this.targetObject != null)
		{
			this.poseObjectHierarchyNames = this.targetObject.name;
			foreach (Transform transform in this.targetObject.posedObjects)
			{
				this.poseObjectHierarchyNames = this.poseObjectHierarchyNames + "\n" + transform.name;
			}
		}
	}

	// Token: 0x060023E8 RID: 9192 RVA: 0x000D4534 File Offset: 0x000D2734
	[ContextMenu("Normalize Stored Positions to Positional Scale Factor")]
	public void NormalizeToScaleFactor()
	{
		if (this.targetObject == null)
		{
			return;
		}
		foreach (SimplePoseObject.SimplePoseData simplePoseData in this.poses)
		{
			for (int i = 0; i < simplePoseData.position.Length; i++)
			{
				simplePoseData.position[i] /= this.targetObject.positionalScaleFactor;
			}
		}
	}

	// Token: 0x04002227 RID: 8743
	public int currentPose;

	// Token: 0x04002228 RID: 8744
	[SerializeField]
	public List<SimplePoseObject.SimplePoseData> poses;

	// Token: 0x04002229 RID: 8745
	public string poseObjectHierarchyNames;

	// Token: 0x0400222A RID: 8746
	public SimplePoseObject targetObject;
}

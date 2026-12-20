using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200059A RID: 1434
[Serializable]
public class SimplePoseObject : MonoBehaviour
{
	// Token: 0x060023EA RID: 9194 RVA: 0x000D45D4 File Offset: 0x000D27D4
	public void MatchPose(SimplePoseObject.SimplePoseData pose)
	{
		if (pose == null)
		{
			return;
		}
		int num = 0;
		while (num < this.posedObjects.Length && pose.position.Length >= num)
		{
			Transform transform = this.posedObjects[num];
			Vector3[] position = pose.position;
			transform.localPosition = pose.position[num] * this.positionalScaleFactor;
			Transform transform2 = this.posedObjects[num];
			Vector3[] rotation = pose.rotation;
			transform2.localRotation = Quaternion.Euler(pose.rotation[num]);
			this.incomingScale = Vector3.one;
			Vector3[] scale = pose.scale;
			this.incomingScale = this.baseScale * pose.scale[num];
			this.posedObjects[num].localScale = this.incomingScale;
			num++;
		}
	}

	// Token: 0x060023EB RID: 9195 RVA: 0x000D46B0 File Offset: 0x000D28B0
	public SimplePoseObject.SimplePoseData GetCurrentPoseData(string newName = "temp")
	{
		SimplePoseObject.SimplePoseData simplePoseData = new SimplePoseObject.SimplePoseData(newName);
		simplePoseData.position = new Vector3[this.posedObjects.Length];
		simplePoseData.rotation = new Vector3[this.posedObjects.Length];
		simplePoseData.scale = new Vector3[this.posedObjects.Length];
		for (int i = 0; i < this.posedObjects.Length; i++)
		{
			simplePoseData.position[i] = this.GetPosedObjectPosition(this.posedObjects[i]);
			simplePoseData.rotation[i] = this.GetPosedObjectRotation(this.posedObjects[i]);
			simplePoseData.scale[i] = this.GetPosedObjectScale(this.posedObjects[i]);
		}
		return simplePoseData;
	}

	// Token: 0x060023EC RID: 9196 RVA: 0x000D475F File Offset: 0x000D295F
	public Vector3 GetPosedObjectPosition(Transform t)
	{
		return t.localPosition / this.positionalScaleFactor;
	}

	// Token: 0x060023ED RID: 9197 RVA: 0x000D4772 File Offset: 0x000D2972
	public Vector3 GetPosedObjectRotation(Transform t)
	{
		return t.localEulerAngles;
	}

	// Token: 0x060023EE RID: 9198 RVA: 0x000D477A File Offset: 0x000D297A
	public Vector3 GetPosedObjectScale(Transform t)
	{
		return t.localScale / this.baseScale;
	}

	// Token: 0x0400222B RID: 8747
	public float positionalScaleFactor = 1f;

	// Token: 0x0400222C RID: 8748
	public float baseScale = 0.01f;

	// Token: 0x0400222D RID: 8749
	public Transform[] posedObjects;

	// Token: 0x0400222E RID: 8750
	private Vector3 incomingScale;

	// Token: 0x02000BA5 RID: 2981
	[Serializable]
	public class SimplePoseData
	{
		// Token: 0x0600467A RID: 18042 RVA: 0x001BC1BF File Offset: 0x001BA3BF
		public SimplePoseData(string _name = "")
		{
			this.name = _name;
		}

		// Token: 0x0600467B RID: 18043 RVA: 0x001BC1D0 File Offset: 0x001BA3D0
		public SimplePoseObject.SimplePoseData Clone(SimplePoseObject.SimplePoseData _poseData)
		{
			SimplePoseObject.SimplePoseData simplePoseData = new SimplePoseObject.SimplePoseData(_poseData.name);
			simplePoseData.position = new Vector3[_poseData.position.Length];
			_poseData.position.CopyTo(simplePoseData.position, 0);
			simplePoseData.rotation = new Vector3[_poseData.rotation.Length];
			_poseData.rotation.CopyTo(simplePoseData.rotation, 0);
			simplePoseData.scale = new Vector3[_poseData.scale.Length];
			_poseData.scale.CopyTo(simplePoseData.scale, 0);
			return simplePoseData;
		}

		// Token: 0x0600467C RID: 18044 RVA: 0x001BC25C File Offset: 0x001BA45C
		public void InsertData(int index, Vector3? _pos, Vector3? _rot, Vector3? _scale)
		{
			List<Vector3> list = new List<Vector3>();
			list.AddRange(this.position);
			list.Insert(index, _pos.Value);
			this.position = new Vector3[list.Count];
			list.ToArray().CopyTo(this.position, 0);
			list.Clear();
			list.AddRange(this.rotation);
			list.Insert(index, _rot.Value);
			this.rotation = new Vector3[list.Count];
			list.ToArray().CopyTo(this.rotation, 0);
			list.Clear();
			list.AddRange(this.scale);
			list.Insert(index, _scale.Value);
			this.scale = new Vector3[list.Count];
			list.ToArray().CopyTo(this.scale, 0);
			list.Clear();
		}

		// Token: 0x0600467D RID: 18045 RVA: 0x001BC338 File Offset: 0x001BA538
		public void OverwriteData(int index, Vector3? _pos, Vector3? _rot, Vector3? _scale)
		{
			this.position[index] = _pos.Value;
			this.rotation[index] = _rot.Value;
			this.scale[index] = _scale.Value;
		}

		// Token: 0x0600467E RID: 18046 RVA: 0x001BC374 File Offset: 0x001BA574
		public void MoveData(int swapper, int swappee)
		{
			Vector3 vector = this.position[swappee];
			this.position[swappee] = this.position[swapper];
			this.position[swapper] = vector;
			vector = this.rotation[swappee];
			this.rotation[swappee] = this.rotation[swapper];
			this.rotation[swapper] = vector;
			vector = this.scale[swappee];
			this.scale[swappee] = this.scale[swapper];
			this.scale[swapper] = vector;
		}

		// Token: 0x0600467F RID: 18047 RVA: 0x001BC418 File Offset: 0x001BA618
		public void ClearData(int index)
		{
			List<Vector3> list = new List<Vector3>();
			list.AddRange(this.position);
			list.RemoveAt(index);
			this.position = new Vector3[list.Count];
			list.ToArray().CopyTo(this.position, 0);
			list.Clear();
			list.AddRange(this.rotation);
			list.RemoveAt(index);
			this.rotation = new Vector3[list.Count];
			list.ToArray().CopyTo(this.rotation, 0);
			list.Clear();
			list.AddRange(this.scale);
			list.RemoveAt(index);
			this.scale = new Vector3[list.Count];
			list.ToArray().CopyTo(this.scale, 0);
			list.Clear();
		}

		// Token: 0x0400484D RID: 18509
		public string name;

		// Token: 0x0400484E RID: 18510
		public Vector3[] position;

		// Token: 0x0400484F RID: 18511
		public Vector3[] rotation;

		// Token: 0x04004850 RID: 18512
		public Vector3[] scale;

		// Token: 0x04004851 RID: 18513
		public Sprite[] spriteOverride;
	}
}

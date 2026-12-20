using System;
using UnityEngine;

// Token: 0x020006B3 RID: 1715
public class UINPCPathItem : MonoBehaviour
{
	// Token: 0x06003170 RID: 12656 RVA: 0x0015C3B0 File Offset: 0x0015A5B0
	public void Load(int pathID, Vector3 vector, int RotationY)
	{
		this.PathID = pathID;
		this.vector = vector;
		this.RotationY = RotationY;
		this.title.text = string.Concat(new string[]
		{
			vector.x.ToString(),
			", ",
			vector.y.ToString(),
			", ",
			vector.z.ToString()
		});
		this.description.text = "Path ID: " + pathID.ToString() + " - Rotation Y: " + RotationY.ToString();
	}

	// Token: 0x06003171 RID: 12657 RVA: 0x0015C44D File Offset: 0x0015A64D
	private void OnClick()
	{
		UINPCEditor.Instance.OnPathClicked(this);
	}

	// Token: 0x06003172 RID: 12658 RVA: 0x0015C45A File Offset: 0x0015A65A
	public void OnTooltip(bool show)
	{
	}

	// Token: 0x04002F66 RID: 12134
	public UILabel title;

	// Token: 0x04002F67 RID: 12135
	public UILabel description;

	// Token: 0x04002F68 RID: 12136
	public int PathID;

	// Token: 0x04002F69 RID: 12137
	public Vector3 vector;

	// Token: 0x04002F6A RID: 12138
	public int RotationY;
}

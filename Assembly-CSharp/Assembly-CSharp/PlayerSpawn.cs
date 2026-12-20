using System;
using UnityEngine;

// Token: 0x020001C3 RID: 451
[Serializable]
public class PlayerSpawn : MonoBehaviour
{
	// Token: 0x060007A7 RID: 1959 RVA: 0x00026158 File Offset: 0x00024358
	private void Start()
	{
		if (Entities.Instance.me.AccessLevel > 50 && this.display)
		{
			TextMesh textMesh = new GameObject("ID Label").AddComponent<TextMesh>();
			textMesh.transform.SetParent(base.transform);
			textMesh.text = "(Map) " + this.ID.ToString();
			textMesh.transform.localPosition = new Vector3(0f, -0.5f, 0f);
			textMesh.characterSize = 0.1f;
			textMesh.fontStyle = FontStyle.Bold;
			textMesh.fontSize = 40;
			textMesh.anchor = TextAnchor.MiddleCenter;
			textMesh.alignment = TextAlignment.Center;
			textMesh.color = new Color(0.16f, 0.71f, 0.96f, 1f);
			textMesh.gameObject.AddComponent<simpleBillboard>().Flip = true;
			textMesh.gameObject.layer = Layers.TRIGGERS;
		}
	}

	// Token: 0x0400067A RID: 1658
	public int ID;

	// Token: 0x0400067B RID: 1659
	public bool display = true;
}

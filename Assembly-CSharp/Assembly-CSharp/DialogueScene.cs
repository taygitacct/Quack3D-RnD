using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002A0 RID: 672
[SelectionBase]
public class DialogueScene : MonoBehaviour
{
	// Token: 0x0600137C RID: 4988 RVA: 0x00072FEE File Offset: 0x000711EE
	private void Awake()
	{
		if (DialogueScene.currentDialogueScene != null)
		{
			UnityEngine.Object.Destroy(DialogueScene.currentDialogueScene.gameObject);
		}
		DialogueScene.currentDialogueScene = this;
		this.SetupTransforms();
	}

	// Token: 0x0600137D RID: 4989 RVA: 0x00073018 File Offset: 0x00071218
	public void SetupTransforms()
	{
		if (this.SceneSpace == null)
		{
			this.SceneSpace = new List<Transform>();
		}
		if (this.SceneSpace.Count == 0)
		{
			if (base.transform.childCount > 0)
			{
				for (int i = 0; i < base.transform.childCount; i++)
				{
					Transform child = base.transform.GetChild(i);
					child.name = base.transform.name + " Scene " + i.ToString();
					this.SceneSpace.Add(child);
				}
				return;
			}
		}
		else
		{
			for (int j = this.SceneSpace.Count - 1; j >= 0; j--)
			{
				if (this.SceneSpace[j] == null)
				{
					this.SceneSpace.RemoveAt(j);
				}
			}
			for (int k = base.transform.childCount - 1; k >= 0; k--)
			{
				if (!this.SceneSpace.Contains(base.transform.GetChild(k)))
				{
					UnityEngine.Object.DestroyImmediate(base.transform.GetChild(k).gameObject);
				}
			}
			for (int l = 0; l < this.SceneSpace.Count; l++)
			{
				this.SceneSpace[l].name = base.transform.name + " Scene " + l.ToString();
			}
		}
	}

	// Token: 0x0600137E RID: 4990 RVA: 0x00073170 File Offset: 0x00071370
	public Transform GetScene(int index)
	{
		if (this.SceneSpace.Count > 0)
		{
			if (index > this.SceneSpace.Count - 1)
			{
				this.currentScene = index % this.SceneSpace.Count;
			}
			else
			{
				this.currentScene = index;
			}
			return this.SceneSpace[this.currentScene];
		}
		return base.transform;
	}

	// Token: 0x0600137F RID: 4991 RVA: 0x000731CF File Offset: 0x000713CF
	public void RemoveScene(int i)
	{
		UnityEngine.Object.DestroyImmediate(this.SceneSpace[i].gameObject);
		this.SceneSpace.RemoveAt(i);
		this.SetupTransforms();
	}

	// Token: 0x06001380 RID: 4992 RVA: 0x000731FC File Offset: 0x000713FC
	public void AddNewScene(Vector3 pos = default(Vector3), Quaternion rot = default(Quaternion))
	{
		if (rot.Equals(default(Quaternion)))
		{
			rot = Quaternion.identity;
		}
		GameObject gameObject = new GameObject();
		gameObject.transform.position = pos;
		gameObject.transform.rotation = rot;
		gameObject.transform.parent = base.transform;
		this.SceneSpace.Add(gameObject.transform);
		this.SetupTransforms();
		this.currentScene = this.SceneSpace.Count - 1;
	}

	// Token: 0x04000E5F RID: 3679
	public static DialogueScene currentDialogueScene;

	// Token: 0x04000E60 RID: 3680
	public List<Transform> SceneSpace = new List<Transform>();

	// Token: 0x04000E61 RID: 3681
	public int currentScene;
}

using System;
using PigeonCoopToolkit.Effects.Trails;
using UnityEngine;

// Token: 0x0200024A RID: 586
public class TankTranslator : MonoBehaviour
{
	// Token: 0x06000FE6 RID: 4070 RVA: 0x0005D63C File Offset: 0x0005B83C
	private void Update()
	{
		Vector3 vector = Vector3.zero;
		if (Input.GetKeyDown(KeyCode.A))
		{
			vector = base.transform.right * this.TranslateDistance;
		}
		else if (Input.GetKeyDown(KeyCode.D))
		{
			vector = -base.transform.right * this.TranslateDistance;
		}
		if (vector != Vector3.zero)
		{
			base.transform.Translate(vector);
			if (this.TrailTranslationEnabled)
			{
				TrailRenderer_Base[] componentsInChildren = base.GetComponentsInChildren<TrailRenderer_Base>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].Translate(vector);
				}
			}
		}
	}

	// Token: 0x04000BB9 RID: 3001
	public float TranslateDistance;

	// Token: 0x04000BBA RID: 3002
	public bool TrailTranslationEnabled;
}

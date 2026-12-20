using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000303 RID: 771
public class GrassToggle : MonoBehaviour
{
	// Token: 0x0600197A RID: 6522 RVA: 0x000A3184 File Offset: 0x000A1384
	private void Awake()
	{
		bool isMac = Platform.IsMac;
		Transform transform = base.transform.Find("_GrassParent");
		if (transform != null)
		{
			if (!isMac && Platform.IsDesktop)
			{
				transform.gameObject.AddComponent<GrassController>();
				using (List<Transform>.Enumerator enumerator = transform.transform.GetAllChildren().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Transform transform2 = enumerator.Current;
						transform2.gameObject.AddComponent<GrassReseed>();
					}
					goto IL_7F;
				}
			}
			UnityEngine.Object.Destroy(transform.gameObject);
		}
		IL_7F:
		Transform transform3 = base.transform.Find("_MobileGrassParent");
		if (transform3 != null)
		{
			if (!isMac && (Platform.IsMobile || transform == null))
			{
				transform3.gameObject.AddComponent<GrassController>();
				return;
			}
			UnityEngine.Object.Destroy(transform3.gameObject);
		}
	}
}

using System;
using System.Collections.Generic;
using Facebook.Unity;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x02000044 RID: 68
public class UIInputHelper : MonoBehaviour
{
	// Token: 0x17000034 RID: 52
	// (get) Token: 0x060001D2 RID: 466 RVA: 0x0000D3EA File Offset: 0x0000B5EA
	// (set) Token: 0x060001D3 RID: 467 RVA: 0x0000D3F2 File Offset: 0x0000B5F2
	private FBSDKEventBindingManager eventBindingManager { get; set; }

	// Token: 0x17000035 RID: 53
	// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000D3FB File Offset: 0x0000B5FB
	// (set) Token: 0x060001D5 RID: 469 RVA: 0x0000D403 File Offset: 0x0000B603
	private bool isOldEventSystem { get; set; }

	// Token: 0x060001D6 RID: 470 RVA: 0x0000D40C File Offset: 0x0000B60C
	private void Start()
	{
		EventSystem x = UnityEngine.Object.FindObjectOfType<EventSystem>();
		this.isOldEventSystem = !(x == null);
		if (!this.isOldEventSystem)
		{
			UnityEngine.Object.DontDestroyOnLoad(new GameObject("EventSystem", new Type[]
			{
				typeof(EventSystem),
				typeof(StandaloneInputModule)
			}));
		}
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x0000D468 File Offset: 0x0000B668
	private void Update()
	{
		if (this.isOldEventSystem && (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)))
		{
			try
			{
				if ((EventSystem.current.IsPointerOverGameObject() || (Input.touchCount > 0 && EventSystem.current.IsPointerOverGameObject(Input.touches[0].fingerId))) && null != EventSystem.current.currentSelectedGameObject)
				{
					string name = EventSystem.current.currentSelectedGameObject.name;
					GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
					if (null != currentSelectedGameObject.GetComponent<Button>() && this.eventBindingManager != null)
					{
						List<FBSDKEventBinding> eventBindings = this.eventBindingManager.eventBindings;
						FBSDKEventBinding fbsdkeventBinding = null;
						if (eventBindings != null)
						{
							foreach (FBSDKEventBinding fbsdkeventBinding2 in eventBindings)
							{
								if (FBSDKViewHiearchy.CheckGameObjectMatchPath(currentSelectedGameObject, fbsdkeventBinding2.path))
								{
									fbsdkeventBinding = fbsdkeventBinding2;
									break;
								}
							}
						}
						if (fbsdkeventBinding != null)
						{
							FB.LogAppEvent(fbsdkeventBinding.eventName, null, null);
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}
	}
}

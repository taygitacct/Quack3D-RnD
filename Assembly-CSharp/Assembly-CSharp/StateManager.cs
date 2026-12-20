using System;
using UnityEngine;

// Token: 0x02000597 RID: 1431
public class StateManager : MonoBehaviour
{
	// Token: 0x17000442 RID: 1090
	// (get) Token: 0x060023D8 RID: 9176 RVA: 0x000D4234 File Offset: 0x000D2434
	public static StateManager Instance
	{
		get
		{
			return StateManager._instance;
		}
	}

	// Token: 0x17000443 RID: 1091
	// (get) Token: 0x060023D9 RID: 9177 RVA: 0x000D423B File Offset: 0x000D243B
	public static State CurrentState
	{
		get
		{
			return StateManager.currentState;
		}
	}

	// Token: 0x060023DA RID: 9178 RVA: 0x000D4242 File Offset: 0x000D2442
	private void Awake()
	{
		if (StateManager._instance != null && StateManager._instance != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		StateManager._instance = this;
	}

	// Token: 0x060023DB RID: 9179 RVA: 0x000D4270 File Offset: 0x000D2470
	public void LoadState(string sceneName)
	{
		if (StateManager.currentState != null)
		{
			StateManager.currentState.Close();
			UnityEngine.Object.Destroy(StateManager.currentState.gameObject);
			StateManager.currentState = null;
			Resources.UnloadUnusedAssets();
		}
		Debug.Log("Switching State to :" + sceneName);
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(sceneName));
		gameObject.name = sceneName;
		StateManager.currentState = gameObject.GetComponent<State>();
		StateManager.currentState.Init();
	}

	// Token: 0x0400220E RID: 8718
	private static StateManager _instance;

	// Token: 0x0400220F RID: 8719
	public const string SCENE_LOGIN = "scene.login";

	// Token: 0x04002210 RID: 8720
	public const string SCENE_CHARSELECT = "scene.charselect";

	// Token: 0x04002211 RID: 8721
	public const string SCENE_CHARCREATE = "scene.charcreate";

	// Token: 0x04002212 RID: 8722
	public const string SCENE_SERVERSELECT = "scene.serverselect";

	// Token: 0x04002213 RID: 8723
	public const string SCENE_GAME = "scene.game";

	// Token: 0x04002214 RID: 8724
	public const string SCENE_INITIALIZE = "scene.initialize";

	// Token: 0x04002215 RID: 8725
	private static State currentState;
}

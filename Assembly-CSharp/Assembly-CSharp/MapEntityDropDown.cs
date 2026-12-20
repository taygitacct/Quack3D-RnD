using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x020005F0 RID: 1520
public class MapEntityDropDown : MonoBehaviour
{
	// Token: 0x06002636 RID: 9782 RVA: 0x000E0CEC File Offset: 0x000DEEEC
	public void OnButtonClick()
	{
		this.isOpen = !this.isOpen;
		foreach (GameObject gameObject in this.Contents)
		{
			gameObject.SetActive(this.isOpen);
		}
		this.UpdateIcons();
		this.Grid.Reposition();
	}

	// Token: 0x06002637 RID: 9783 RVA: 0x000E0D64 File Offset: 0x000DEF64
	public void Clear()
	{
		foreach (GameObject gameObject in this.Contents)
		{
			gameObject.SetActive(false);
			UnityEngine.Object.Destroy(gameObject.gameObject);
		}
		this.Contents.Clear();
		this.Grid.Reposition();
	}

	// Token: 0x06002638 RID: 9784 RVA: 0x000E0DD8 File Offset: 0x000DEFD8
	private void UpdateIcons()
	{
		this.PlusIcon.gameObject.SetActive(!this.isOpen);
		this.MinusIcon.gameObject.SetActive(this.isOpen);
	}

	// Token: 0x06002639 RID: 9785 RVA: 0x000E0E0C File Offset: 0x000DF00C
	private bool DoesNPCContainText(ComMapEntity entity, string text)
	{
		text = text.ToLower();
		string text2 = "";
		string text3 = "";
		if (!string.IsNullOrEmpty(entity.Data.Trim()))
		{
			object arg = JsonConvert.DeserializeObject<object>(entity.Data);
			if (MapEntityDropDown.<>o__11.<>p__2 == null)
			{
				MapEntityDropDown.<>o__11.<>p__2 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(MapEntityDropDown), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
				}));
			}
			Func<CallSite, object, bool> target = MapEntityDropDown.<>o__11.<>p__2.Target;
			CallSite <>p__ = MapEntityDropDown.<>o__11.<>p__2;
			if (MapEntityDropDown.<>o__11.<>p__1 == null)
			{
				MapEntityDropDown.<>o__11.<>p__1 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(MapEntityDropDown), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			Func<CallSite, object, object, object> target2 = MapEntityDropDown.<>o__11.<>p__1.Target;
			CallSite <>p__2 = MapEntityDropDown.<>o__11.<>p__1;
			if (MapEntityDropDown.<>o__11.<>p__0 == null)
			{
				MapEntityDropDown.<>o__11.<>p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(MapEntityDropDown), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			if (target(<>p__, target2(<>p__2, MapEntityDropDown.<>o__11.<>p__0.Target(MapEntityDropDown.<>o__11.<>p__0, arg, "MachineName"), null)))
			{
				if (MapEntityDropDown.<>o__11.<>p__4 == null)
				{
					MapEntityDropDown.<>o__11.<>p__4 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(MapEntityDropDown)));
				}
				Func<CallSite, object, string> target3 = MapEntityDropDown.<>o__11.<>p__4.Target;
				CallSite <>p__3 = MapEntityDropDown.<>o__11.<>p__4;
				if (MapEntityDropDown.<>o__11.<>p__3 == null)
				{
					MapEntityDropDown.<>o__11.<>p__3 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(MapEntityDropDown), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				text2 = target3(<>p__3, MapEntityDropDown.<>o__11.<>p__3.Target(MapEntityDropDown.<>o__11.<>p__3, arg, "MachineName")).ToLower();
			}
			if (MapEntityDropDown.<>o__11.<>p__7 == null)
			{
				MapEntityDropDown.<>o__11.<>p__7 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(MapEntityDropDown), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
				}));
			}
			Func<CallSite, object, bool> target4 = MapEntityDropDown.<>o__11.<>p__7.Target;
			CallSite <>p__4 = MapEntityDropDown.<>o__11.<>p__7;
			if (MapEntityDropDown.<>o__11.<>p__6 == null)
			{
				MapEntityDropDown.<>o__11.<>p__6 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(MapEntityDropDown), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			Func<CallSite, object, object, object> target5 = MapEntityDropDown.<>o__11.<>p__6.Target;
			CallSite <>p__5 = MapEntityDropDown.<>o__11.<>p__6;
			if (MapEntityDropDown.<>o__11.<>p__5 == null)
			{
				MapEntityDropDown.<>o__11.<>p__5 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(MapEntityDropDown), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			if (target4(<>p__4, target5(<>p__5, MapEntityDropDown.<>o__11.<>p__5.Target(MapEntityDropDown.<>o__11.<>p__5, arg, "MachineID"), null)))
			{
				if (MapEntityDropDown.<>o__11.<>p__9 == null)
				{
					MapEntityDropDown.<>o__11.<>p__9 = CallSite<Func<CallSite, object, int>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(int), typeof(MapEntityDropDown)));
				}
				Func<CallSite, object, int> target6 = MapEntityDropDown.<>o__11.<>p__9.Target;
				CallSite <>p__6 = MapEntityDropDown.<>o__11.<>p__9;
				if (MapEntityDropDown.<>o__11.<>p__8 == null)
				{
					MapEntityDropDown.<>o__11.<>p__8 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(MapEntityDropDown), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				text3 = target6(<>p__6, MapEntityDropDown.<>o__11.<>p__8.Target(MapEntityDropDown.<>o__11.<>p__8, arg, "MachineID")).ToString().ToLower();
			}
		}
		return entity.MapID.ToString().Contains(text) || entity.CellID.ToString().Contains(text) || text2.Contains(text) || text3.Contains(text);
	}

	// Token: 0x0600263A RID: 9786 RVA: 0x000E11AC File Offset: 0x000DF3AC
	public void BuildList(List<ComMapEntity> entities, string searchText, ComMapEntity selectedEntity = null)
	{
		if (entities != null)
		{
			if (!string.IsNullOrEmpty(searchText))
			{
				entities = (from x in entities
				where this.DoesNPCContainText(x, searchText)
				select x).ToList<ComMapEntity>();
			}
			foreach (ComMapEntity comMapEntity in entities)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.EntityPrefab, base.gameObject.transform.parent);
				gameObject.SetActive(true);
				gameObject.transform.SetSiblingIndex(base.transform.GetSiblingIndex() + 1);
				UIMapEntityItem component = gameObject.GetComponent<UIMapEntityItem>();
				component.Load(comMapEntity);
				this.Contents.Add(gameObject);
				UIMapEditor.Instance.checkIfEntityWasSelected(component);
				if (selectedEntity != null && selectedEntity == comMapEntity)
				{
					component.Highlight.SetActive(true);
				}
			}
		}
		this.Title.GetComponent<UILabel>().text = this.Type;
		this.Grid.Reposition();
	}

	// Token: 0x0400241A RID: 9242
	public UIGrid Grid;

	// Token: 0x0400241B RID: 9243
	public List<GameObject> Contents = new List<GameObject>();

	// Token: 0x0400241C RID: 9244
	public bool isOpen = true;

	// Token: 0x0400241D RID: 9245
	public GameObject PlusIcon;

	// Token: 0x0400241E RID: 9246
	public GameObject MinusIcon;

	// Token: 0x0400241F RID: 9247
	public GameObject EntityPrefab;

	// Token: 0x04002420 RID: 9248
	public GameObject Title;

	// Token: 0x04002421 RID: 9249
	public string Type;
}

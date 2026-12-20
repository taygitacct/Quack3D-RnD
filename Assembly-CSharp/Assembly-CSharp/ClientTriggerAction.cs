using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

// Token: 0x020000C5 RID: 197
public class ClientTriggerAction : MonoBehaviour
{
	// Token: 0x06000373 RID: 883 RVA: 0x00012C58 File Offset: 0x00010E58
	public void Execute()
	{
		float num = (this.MaxDelay <= this.MinDelay) ? this.MinDelay : ArtixRandom.Range(this.MinDelay, this.MaxDelay);
		if (num <= 0f)
		{
			this.OnExecute();
			return;
		}
		base.StartCoroutine(this.Wait(num));
	}

	// Token: 0x06000374 RID: 884 RVA: 0x00012CAA File Offset: 0x00010EAA
	protected virtual void OnExecute()
	{
		Debug.Log("ClientTriggerAction Executed.");
	}

	// Token: 0x06000375 RID: 885 RVA: 0x00012CB6 File Offset: 0x00010EB6
	private IEnumerator Wait(float delay)
	{
		yield return new WaitForSeconds(delay);
		this.OnExecute();
		yield break;
	}

	// Token: 0x06000376 RID: 886 RVA: 0x00012CCC File Offset: 0x00010ECC
	public static void CallFromString(string action)
	{
		if (string.IsNullOrEmpty(action))
		{
			return;
		}
		try
		{
			action = Regex.Replace(action, "\\s+", "");
			string[] array = action.Split('/', StringSplitOptions.None);
			string text = array[0];
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 1429657240U)
			{
				if (num <= 1394645255U)
				{
					if (num <= 569101312U)
					{
						if (num != 436458101U)
						{
							if (num == 569101312U)
							{
								if (text == "CTACompleteQuest")
								{
									int questID;
									int.TryParse(array[1], out questID);
									Game.Instance.SendQuestCompleteRequest(questID);
								}
							}
						}
						else if (text == "CTALoadClassUI")
						{
							int id;
							int.TryParse(array[1], out id);
							UICharClasses.LoadByID(id);
						}
					}
					else if (num != 1332139293U)
					{
						if (num == 1394645255U)
						{
							if (text == "CTADialogue")
							{
								int id2;
								int.TryParse(array[1], out id2);
								bool skipCompleteAction = false;
								if (array.Length > 2)
								{
									bool.TryParse(array[2], out skipCompleteAction);
								}
								DialogueSlotManager.Show(id2, null, skipCompleteAction, 0);
							}
						}
					}
					else if (text == "CTAQuestLoad")
					{
						List<int> list = new List<int>();
						List<int> list2 = new List<int>();
						string[] array2 = array[1].Split(',', StringSplitOptions.None);
						for (int i = 0; i < array2.Length; i++)
						{
							int item;
							if (int.TryParse(array2[i], out item))
							{
								list.Add(item);
							}
						}
						if (array.Length > 2)
						{
							string[] array3 = array[2].Split(',', StringSplitOptions.None);
							for (int j = 0; j < array3.Length; j++)
							{
								int item2;
								if (int.TryParse(array3[j], out item2))
								{
									list2.Add(item2);
								}
							}
						}
						UIQuest.ShowQuests(list, list2);
					}
				}
				else if (num <= 1407028436U)
				{
					if (num != 1398969435U)
					{
						if (num == 1407028436U)
						{
							if (text == "CTATransferMap")
							{
								int mapID;
								int.TryParse(array[1], out mapID);
								int cellID;
								int.TryParse(array[2], out cellID);
								int spawnID;
								int.TryParse(array[3], out spawnID);
								Game.Instance.SendTransferMapRequest(mapID, cellID, spawnID, false);
							}
						}
					}
					else if (text == "CTATutorial")
					{
						int num2;
						int.TryParse(array[1], out num2);
						Tutorial tutorial = (Tutorial)num2;
						if (!UITutorialPopup.Show(tutorial, null, -1f))
						{
							TutorialSequenceManager.Show(tutorial, null);
						}
					}
				}
				else if (num != 1422145684U)
				{
					if (num == 1429657240U)
					{
						if (!(text == "CTAVideo"))
						{
						}
					}
				}
				else if (text == "CTARandomDialogue")
				{
					string[] array4 = array[1].Split(',', StringSplitOptions.None);
					List<int> list3 = new List<int>();
					for (int k = 0; k < array4.Length; k++)
					{
						int item3;
						int.TryParse(array4[k], out item3);
						list3.Add(item3);
					}
					bool skipCompleteAction2;
					bool.TryParse(array[2], out skipCompleteAction2);
					DialogueSlotManager.Show(list3[UnityEngine.Random.Range(0, list3.Count)], null, skipCompleteAction2, 0);
				}
			}
			else if (num <= 2667871613U)
			{
				if (num <= 2299805306U)
				{
					if (num != 1519280036U)
					{
						if (num == 2299805306U)
						{
							if (text == "CTACinematic")
							{
								int id3;
								int.TryParse(array[1], out id3);
								DialogueSlotManager.Show(id3, null, false, 0);
							}
						}
					}
					else if (text == "CTASetBitFlag")
					{
						byte index;
						if (array.Length > 2 && byte.TryParse(array[2], out index))
						{
							Game.Instance.SendBitFlagUpdateRequest(array[1], index, true);
						}
					}
				}
				else if (num != 2345512577U)
				{
					if (num == 2667871613U)
					{
						if (text == "CTADungeonLoad")
						{
							List<int> list4 = new List<int>();
							string[] array5 = array[1].Split(',', StringSplitOptions.None);
							for (int l = 0; l < array5.Length; l++)
							{
								int item4;
								int.TryParse(array5[l], out item4);
								list4.Add(item4);
							}
							UIDungeons.Load(list4);
						}
					}
				}
				else if (text == "CTACraftShop")
				{
					int msid;
					int.TryParse(array[1], out msid);
					UIMerge.Load(msid);
				}
			}
			else if (num <= 3145305354U)
			{
				if (num != 3115262341U)
				{
					if (num == 3145305354U)
					{
						if (text == "CTATransfer")
						{
							Game.Instance.SendAreaJoinCommand(array[1]);
						}
					}
				}
				else if (text == "CTATransferRandom")
				{
					List<int> list5 = new List<int>();
					string[] array6 = array[1].Split(',', StringSplitOptions.None);
					for (int m = 0; m < array6.Length; m++)
					{
						int item5;
						int.TryParse(array6[m], out item5);
						list5.Add(item5);
					}
					int id4 = list5[UnityEngine.Random.Range(0, list5.Count)];
					Game.Instance.SendAreaJoinRequest(id4, false, false);
				}
			}
			else if (num != 3721940978U)
			{
				if (num == 3726205269U)
				{
					if (text == "CTAShop")
					{
						int shopID;
						int.TryParse(array[1], out shopID);
						UIShop.LoadShop(shopID, ShopType.Shop, 0);
					}
				}
			}
			else if (text == "CTAIAPStore")
			{
				UIIAPStore.Show(false);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	// Token: 0x040002E8 RID: 744
	public float MinDelay;

	// Token: 0x040002E9 RID: 745
	public float MaxDelay;
}

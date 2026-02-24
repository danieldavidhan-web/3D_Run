using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageCreate : MonoBehaviour
{
    const int stageTip_Size = 30;
    int currentTipIndex = 30;

    public Transform character;
    public GameObject[] stageTips;
    public int startTipIndex;
    public int preInstantiate;
    public List<GameObject> generatedStageList = new List<GameObject>();

    // Start is called before the first frame update
    void Start()
    {
        currentTipIndex = startTipIndex - 1;
        UpdateStage(preInstantiate);
    }

    // Update is called once per frame
    void Update()
    {
        int characPositionIndex = (int)(character.position.z / stageTip_Size);
        if (characPositionIndex + preInstantiate > currentTipIndex)
        {
            UpdateStage(characPositionIndex + preInstantiate);
        }
    }

    void UpdateStage(int toTipIndex)
    {
        if (toTipIndex <= currentTipIndex)
        {
            return;
        }

        for (int i = currentTipIndex + 1; i <= toTipIndex; i++)
        {
            GameObject stageObject = GenerateStage(i);
            generatedStageList.Add(stageObject);
        }

        while (generatedStageList.Count > preInstantiate + 2)
        {
            DestroyOldestStage();
        }
        currentTipIndex = toTipIndex;
    }

    GameObject GenerateStage(int tipIndex)
    {
        int nextStageTip = Random.Range(0, stageTips.Length);
        GameObject stageObject = (GameObject)Instantiate(stageTips[nextStageTip], new Vector3(0, 0, tipIndex * stageTip_Size), Quaternion.identity);

        return stageObject;
    }

    void DestroyOldestStage()
    {
        GameObject oldStage = generatedStageList[0];
        generatedStageList.RemoveAt(0);
        Destroy(oldStage);
    }
}

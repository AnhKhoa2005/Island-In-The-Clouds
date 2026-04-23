using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadLevelItem : OnClick
{
    [SerializeField] MapData mapData;

    protected override void OnButtonClick()
    {
        GameManager.Instance.LoadLevel(mapData);
    }
}

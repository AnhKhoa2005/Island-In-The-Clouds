using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundButton : OnClick
{
    protected override void OnButtonClick()
    {
        AudioManager.Instance.PlaySFX(SoundType.ButtonClick);
    }
}

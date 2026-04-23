using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public abstract class OnClick : LoadComponents
{
    [SerializeField] Button button;

    private void OnEnable()
    {
        button.onClick.RemoveListener(OnButtonClick);
        button.onClick.AddListener(OnButtonClick);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(OnButtonClick);
    }

    protected abstract void OnButtonClick();

    protected override void LoadComponent()
    {
        if (button == null)
            button = GetComponent<Button>();
    }

    protected override void LoadComponentRuntime()
    {
        if (button == null)
            button = GetComponent<Button>();
    }
}

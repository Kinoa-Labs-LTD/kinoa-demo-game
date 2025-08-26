using System;
using UnityEngine;

public class Dialog : MonoBehaviour
{
    public DialogType dialogType;

    private AnimatorStateInfo info;
    private bool isShowing;

    public Action<Dialog> onDialogClosed = delegate { };
    
    public virtual void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Close();
        }
    }

    public virtual void Show()
    {
        gameObject.SetActive(true);
    }

    public virtual void Close()
    {
        DoClose();
    }

    private void DoClose()
    {
        onDialogClosed.Invoke(this);
        Destroy(gameObject);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}

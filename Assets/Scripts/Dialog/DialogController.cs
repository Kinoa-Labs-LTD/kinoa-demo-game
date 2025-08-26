using UnityEngine;
using System.Collections.Generic;
using System;
using System.Text;
using Kinoa.Data.Messaging.InApp;
using Kinoa.Data.Messaging.InApp.Templates.Simple;
using Newtonsoft.Json;

public enum DialogType
{
    Notification
};

public class DialogController : MonoBehaviour
{
    public static DialogController Instance;

    [HideInInspector] public Dialog current;
    public Dialog[] baseDialogs;

    public Action onDialogsOpened;
    public Action onDialogsClosed;
    public Queue<Dialog> dialogs = new Queue<Dialog>();

    public void Awake()
    {
        Instance = this;
    }

    public Dialog GetDialog(DialogType type)
    {
        Dialog dialog = baseDialogs[(int) type];
        dialog.dialogType = type;
        var instance = Instantiate(dialog, transform.position, transform.rotation);
        instance.Hide();
        return instance;
    }

    public void ShowNotification(string message, string json)
    {
        var notification = (NotificationDialog) GetDialog(DialogType.Notification);
        notification.Setup(message, json);
        ShowDialog(notification);
    }
    
    public void ShowToast(string message)
    {
        var notification = (NotificationDialog) GetDialog(DialogType.Notification);
        notification.Setup(message, null, true);
        ShowDialog(notification);
    }

    private void ShowDialog(Dialog dialog)
    {
        dialogs.Enqueue(dialog);
        if (current != null)
        {
            return;
        }

        ShowDialogInternal(dialog);

        if (onDialogsOpened != null)
            onDialogsOpened();
    }

    private void ShowDialogOnClose(Dialog dialog)
    {
        if (dialog == null)
        {
            OnOneDialogClosed(dialog);
            return;
        }

        ShowDialogInternal(dialog);
    }
    
    private void ShowDialogInternal(Dialog dialog)
    {
        current = dialog;
        current.onDialogClosed += OnOneDialogClosed;
        current.Show();
    }

    private void OnOneDialogClosed(Dialog dialog)
    {
        if (current == dialog)
        {
            current.onDialogClosed -= OnOneDialogClosed;
            current = null;
            dialogs.Dequeue();
            if (onDialogsClosed != null && dialogs.Count == 0)
                onDialogsClosed();

            if (dialogs.Count > 0)
            {
                ShowDialogOnClose(dialogs.Peek());
            }
        }
    }

    // TODO: Fix this method to not freeze the UI, especially on the first time it's called, e.g when the apps are received
    public void Log(List<InAppMessage> inAppMessages, string message)
    {
        if (inAppMessages == null)
        {
            ShowToast(message);
        }
        else
        {
            foreach (var inAppData in inAppMessages)
            {
                var msgBuilder = new StringBuilder();
                msgBuilder.AppendFormat("In-app message received");
                msgBuilder.AppendFormat($"\n\nUuid: {inAppData.Uuid}");
                msgBuilder.AppendFormat($"\nMessageId: {inAppData.MessageId}");
                msgBuilder.AppendFormat("\nName: {0}", inAppData.Name);
                var json = JsonConvert.SerializeObject(inAppData, Formatting.Indented);
                ShowNotification(msgBuilder.ToString(), json);
            }
        }
    }
}
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using Utils.Helpers;

public class NotificationDialog : Dialog
{
    private bool _isClosed;
    private bool _isAutoClosable;
    private string _json;
    
    [Header("UI Content")] [SerializeField]
    private Text notificationTextUI;

    [Header("UI Content")] [SerializeField]
    private Button copyButton;
        
    public void Setup(string message, string json, bool isAutoClosable = false)
    {
        notificationTextUI.text = message;
        _isAutoClosable = isAutoClosable;
        _json = json;
        copyButton.gameObject.SetActive(!string.IsNullOrEmpty(_json));
    }

    public override async void Show()
    {
        base.Show();
        if (_isAutoClosable)
        {
            await Task.Delay(5000);
            AutoClose();
        }
    }

    public override void Close()
    {
        AutoClose();
    }

    public void CopyJson()
    {
        SystemHelper.SaveToClipBoard(_json);
    }

    private void AutoClose()
    {
        if (!_isClosed)
        {
            _isClosed = true;
            base.Close();
        }
    }
}
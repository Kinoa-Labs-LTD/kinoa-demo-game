using System.Collections.Generic;
using Core.Services;
using Kinoa.Data.Messaging.InApp;
using Kinoa.Data.State;
using UnityEngine;
using UnityEngine.UI;

public class ButtonsController : MonoBehaviour
{
    public Text logoSubTitle;
    public GameMaster gameMaster;
    
    private void Start()
    {
        logoSubTitle.text = Kinoa.SDK.Version;

        KinoaUiService.Instance.ShowNotification += OnShowNotification;
        KinoaMessagingService.Instance.LogNotifications += OnLogNotifications;
    }

    private void OnShowNotification(string log)
    {
        DialogController.Instance.ShowNotification(log, null);
    }
    
    private void OnLogNotifications(List<InAppMessage> inApps, string msg)
    {
        DialogController.Instance.Log(inApps, msg);
    }

    private void Awake()
    {
        if (GameMaster.instance == null && gameMaster != null)
            Instantiate(gameMaster);
    }

    public void OnLevelUpBtn()
    {
        var customParametersForEvent = new Dictionary<string, object>()
        {
            { "customNumberParam", 5 },
            { "customBoolParam", true },
            { "customStringParam", "customValue" },
        };
        KinoaGameEventsService.Instance.SendLevelUpEvent(customParametersForEvent);
    }
    
    public async void OnSyncLevelUpBtn()
    {
        var customParametersForEvent = new Dictionary<string, object>()
        {
            { "customNumberParam", 5 },
            { "customBoolParam", true },
            { "customStringParam", "customValue" },
        };
        await KinoaSyncGameEventsService.Instance.SendLevelUpEventAsync(customParametersForEvent);
    }
    
    public void OnPaymentBtn()
    {
        KinoaGameEventsService.Instance.SendPaymentEvent("custom_product_id", 9.99m, "USD");
    }
    
    public async void OnSyncPaymentBtn()
    {
        await KinoaSyncGameEventsService.Instance.SendPaymentEventAsync("custom_product_id", 9.99m, "USD");
    }
    
    public void OnCustomBtn()
    {
        var customParametersForEvent = new Dictionary<string, object>()
        {
            { "customNumberParam", 5 },
            { "customBoolParam", true },
            { "customStringParam", "customValue" },
        };
        KinoaGameEventsService.Instance.SendCustomEvent("back_to_lobby", customParametersForEvent);
    }
    
    public async void OnSyncCustomBtn()
    {
        var customParametersForEvent = new Dictionary<string, object>()
        {
            { "customNumberParam", 5 },
            { "customBoolParam", true },
            { "customStringParam", "customValue" },
        };
        await KinoaSyncGameEventsService.Instance.SendCustomEventAsync("back_to_lobby", customParametersForEvent);
    }
    
    public void OnCustom2Btn()
    {
        var customParametersForEvent = new Dictionary<string, object>()
        {
            { "customNumberParam", 5 },
            { "customBoolParam", true },
            { "customStringParam", "customValue" },
        };
        KinoaGameEventsService.Instance.SendCustomEvent("custom_game_event", customParametersForEvent);
    }
    
    public async void OnSyncCustom2Btn()
    {
        var customParametersForEvent = new Dictionary<string, object>()
        {
            { "customNumberParam", 5 },
            { "customBoolParam", true },
            { "customStringParam", "customValue" },
        };
        await KinoaSyncGameEventsService.Instance.SendCustomEventAsync("custom_game_event", customParametersForEvent);
    }

    public void OnGetInboxBtn()
    {
        KinoaMessagingService.Instance.GetInboxMessagesAsync();
    }
    
    public void OnDelInboxBtn()
    {
        KinoaMessagingService.Instance.DeleteAllInboxMessagesAsync();
    }
}
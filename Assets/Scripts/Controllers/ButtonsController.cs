using System.Collections.Generic;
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

        KinoaSyncGameEventsService<CustomPlayerState>.Instance.ShowNotification += OnShowNotification;
        // Use commented overload with KinoaGameControllerWithPlayerStateAsDictionary sample.
        // KinoaSyncGameEventsService<PlayerStateDictionary>.Instance.ShowNotification += OnShowNotification;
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
        KinoaGameEventsService<CustomPlayerState>.Instance.SendLevelUpEvent(customParametersForEvent);
        // Use commented overload with KinoaGameControllerWithPlayerStateAsDictionary sample.
        // KinoaGameEventsService<PlayerStateDictionary>.Instance.SendLevelUpEvent(customParametersForEvent);
    }
    
    public async void OnSyncLevelUpBtn()
    {
        var customParametersForEvent = new Dictionary<string, object>()
        {
            { "customNumberParam", 5 },
            { "customBoolParam", true },
            { "customStringParam", "customValue" },
        };
        await KinoaSyncGameEventsService<CustomPlayerState>.Instance.SendLevelUpEventAsync(customParametersForEvent);
    }
    
    public void OnPaymentBtn()
    {
        KinoaGameEventsService<CustomPlayerState>.Instance.SendPaymentEvent("custom_product_id", 9.99m, "USD");
        // Use commented overload with KinoaGameControllerWithPlayerStateAsDictionary sample.
        // KinoaGameEventsService<PlayerStateDictionary>.Instance.SendPaymentEvent("custom_product_id", 9.99m, "USD");
    }
    
    public async void OnSyncPaymentBtn()
    {
        await KinoaSyncGameEventsService<CustomPlayerState>.Instance.SendPaymentEventAsync("custom_product_id", 9.99m, "USD");
        // Use commented overload with KinoaGameControllerWithPlayerStateAsDictionary sample.
        // await KinoaSyncGameEventsService<PlayerStateDictionary>.Instance.SendPaymentEventAsync("custom_product_id", 9.99m, "USD");
    }
    
    public void OnCustomBtn()
    {
        var customParametersForEvent = new Dictionary<string, object>()
        {
            { "customNumberParam", 5 },
            { "customBoolParam", true },
            { "customStringParam", "customValue" },
        };
        KinoaGameEventsService<CustomPlayerState>.Instance.SendCustomEvent("back_to_lobby", customParametersForEvent);
        // Use commented overload with KinoaGameControllerWithPlayerStateAsDictionary sample.
        // KinoaGameEventsService<PlayerStateDictionary>.Instance.SendCustomEvent("back_to_lobby", customParametersForEvent);
    }
    
    public async void OnSyncCustomBtn()
    {
        var customParametersForEvent = new Dictionary<string, object>()
        {
            { "customNumberParam", 5 },
            { "customBoolParam", true },
            { "customStringParam", "customValue" },
        };
        await KinoaSyncGameEventsService<CustomPlayerState>.Instance.SendCustomEventAsync("back_to_lobby", customParametersForEvent);
        // Use commented overload with KinoaGameControllerWithPlayerStateAsDictionary sample.
        // await KinoaSyncGameEventsService<PlayerStateDictionary>.Instance.SendCustomEventAsync("back_to_lobby", customParametersForEvent);
    }
    
    public void OnCustom2Btn()
    {
        var customParametersForEvent = new Dictionary<string, object>()
        {
            { "customNumberParam", 5 },
            { "customBoolParam", true },
            { "customStringParam", "customValue" },
        };
        KinoaGameEventsService<CustomPlayerState>.Instance.SendCustomEvent("custom_game_event", customParametersForEvent);
        // Use commented overload with KinoaGameControllerWithPlayerStateAsDictionary sample.
        // KinoaGameEventsService<PlayerStateDictionary>.Instance.SendCustomEvent("custom_game_event", customParametersForEvent);
    }
    
    public async void OnSyncCustom2Btn()
    {
        var customParametersForEvent = new Dictionary<string, object>()
        {
            { "customNumberParam", 5 },
            { "customBoolParam", true },
            { "customStringParam", "customValue" },
        };
        await KinoaSyncGameEventsService<CustomPlayerState>.Instance.SendCustomEventAsync("custom_game_event", customParametersForEvent);
        // Use commented overload with KinoaGameControllerWithPlayerStateAsDictionary sample.
        // await KinoaSyncGameEventsService<PlayerStateDictionary>.Instance.SendCustomEventAsync("custom_game_event", customParametersForEvent);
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
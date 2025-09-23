using System.Threading.Tasks;
using Kinoa.Data;
using UnityEngine;

/// <summary>
///     The sample Game Session Controller used to manage the Game Session.
/// </summary>
public class KinoaGameControllerWithSyncSessionStart : MonoBehaviour
{
    // Loading overlay sample.
    public GameObject overlay;

    /// <summary>
    ///     On Start, initializes the Kinoa SDK, In-app Messaging, Push Notifications, and opens the Game Session.
    /// </summary>
    private async void Start()
    {
        if (KinoaSdkInitService.Instance.IsInitialized)
            return;

        using (new KinoaOverlay(overlay))
        {
            //Step 0 - Initialize the Kinoa SDK, and In-app Messaging services.
            await KinoaSdkInitService.Instance.InitializeAsync();
            await KinoaMessagingService.Instance.InitializeAsync();

            await LogInAndOpenSession();
        }
    }

    /// <summary>
    ///     Log in to the Player account and open Game Session.
    /// </summary>
    public async Task LogInAndOpenSession()
    {
        //Step 1 - Set Active Player ID (Log in).
        KinoaPlayerAccountService.Instance.LogInPlayer();

        //Step 2 - Get Player State of an Active Player.
        var playerState = await KinoaPlayerStateService.Instance.GetPlayerStateAsync();

        //Step 3 - Try opening the New Game Session with the Actual Player State.
        await OpenGameSessionAsync(playerState, new GameSessionData());
        
        //Step 4 - Ensure the game session is open and retry if needed in the background until success.
        EnsureGameSessionOpen();
    }

    /// <summary>
    ///     Ensures the game session is open and retry if needed in the background until success.
    ///     <remarks>
    ///     The method uses the <see cref="Kinoa.GameSession.ActiveSession"/> to retry the opening of the active Game Session
    ///     and save the same Session ID <see cref="GameSessionData.ID"/> for old and new Game Events.
    ///     </remarks>
    /// </summary>
    public async void EnsureGameSessionOpen()
    {
        var gameSession = Kinoa.GameSession.ActiveSession ?? new GameSessionData();
        if (gameSession.IsOpened)
        {
            Debug.Log("The active Game Session is already opened, no need to retry.");
            return;
        }

        Debug.Log("The active Game Session is not opened, need to retry.");
        await OpenGameSessionAsync(KinoaPlayerStateService.Instance.PlayerState, gameSession,
            useRetryNetworkConfiguration: true);
    }

    /// <summary>
    ///     Sends the Session Open SDK request.
    ///     Sends the Session Start Game Event.
    /// </summary>
    /// <param name="playerState">The Player State.</param>
    /// <param name="gameSessionData">The Game Session Data.</param>
    /// <param name="useRetryNetworkConfiguration">
    ///     The flag to use the custom network configuration of the Session Open request after the first failed try.
    /// </param>
    private async Task OpenGameSessionAsync(CustomPlayerState playerState, GameSessionData gameSessionData,
        bool useRetryNetworkConfiguration = false)
    {
        //Open the Game Session.
        var response = await KinoaGameSessionService.Instance.OpenSessionAsync(gameSessionData, playerState,
            useRetryNetworkConfiguration: useRetryNetworkConfiguration);
        if (response.IsSuccessful())
        {
            //Send the Session Start Game Event.
            await SendSessionStartEventAsync();
        }
    }

    /// <summary>
    ///     Sends the Session Start Game Event.
    ///     <remarks>
    ///     <see cref="Kinoa.SyncGameEvents.SendSessionStartEventAsync{TPlayerState}"/> (Sync API) - returns the In-app messages in the response.
    ///     <see cref="Kinoa.GameEvents.SendSessionStartEvent{TPlayerState}"/> (Async API) - returns the In-app messages asynchronously via Web Socket channel.
    ///     </remarks>
    /// </summary>
    private async Task SendSessionStartEventAsync()
    {
        //Send the Session Start Game Event using the Sync API.
        await KinoaSyncGameEventsService.Instance.SendSessionStartEventAsync();
    }
}
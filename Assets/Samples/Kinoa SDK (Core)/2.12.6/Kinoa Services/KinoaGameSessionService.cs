using System.Threading;
using System.Threading.Tasks;
using Kinoa.Core.Network.Retry;
using Kinoa.Data;
using Kinoa.Data.Network;
using Kinoa.Data.State;
using Kinoa.Data.WebModels;
using UnityEngine;

/// <summary>
///     The sample Game Session Service used to manage the Game Session.
/// </summary>
public class KinoaGameSessionService : KinoaSingleton<KinoaGameSessionService>
{
    /// <summary>
    ///     The network configuration of the Session Open first try request.
    ///     Attempts count is limited to 5. Returns the response with the error if the request fails.
    /// </summary>
    private readonly NetworkConfiguration firstTryNetworkConfig = new NetworkConfiguration(networkTimeout: 30,
        new RetryConfiguration(retryReason: RetryReason.AlwaysRetry,
            retryStrategy: RetryStrategy.Exponential,
            maxRetryAttempts: 1,
            maxRetryDelay: 1));

    /// <summary>
    ///     The network configuration of the Session Open request in case of the first try failure.
    ///     Always retry the request in the background until success with unlimited attempts count.
    /// </summary>
    private readonly NetworkConfiguration secondTryNetworkConfig = new NetworkConfiguration(networkTimeout: 30,
        new RetryConfiguration(retryReason: RetryReason.AlwaysRetry,
            retryStrategy: RetryStrategy.Exponential,
            maxRetryAttempts: int.MaxValue,
            maxRetryDelay: 15));

    /// <summary>
    ///     Opens a new Game Session asynchronously.
    ///     The provided Player State will merge with the server's Player State and return in the response.
    ///     If the provided Player State is null, the server's Player State will be applied to the active Player.
    /// <remarks>
    ///     The method doesn't sends the Session Start Game Event.
    ///     <see cref="Kinoa.GameEvents.SendSessionStartEvent{TPlayerState}"/> (Async API) ~or~
    ///     <see cref="Kinoa.SyncGameEvents.SendSessionStartEventAsync{TPlayerState}"/> (Sync API)
    ///     to trigger the Session Start Game Event.
    /// </remarks>
    /// </summary>
    /// <param name="gameSessionData">The Game Session Data.</param>
    /// <param name="playerState">The Player State.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="useRetryNetworkConfiguration">
    ///     The flag to use the custom network configuration of the Session Open request after the first failed try.
    /// </param>
    /// <typeparam name="TPlayerState">Type of the Player State object.</typeparam>
    /// <returns>The response of the Game Session Start request with the merged Player State.</returns>
    public async Task<Response<WebPlayerState<CustomPlayerState>>> OpenSessionAsync(
        GameSessionData gameSessionData, CustomPlayerState playerState = null,
        CancellationToken cancellationToken = default,
        bool useRetryNetworkConfiguration = false)
    {
        var gameSession = gameSessionData ?? new GameSessionData();
        var networkConfiguration =
            useRetryNetworkConfiguration ? secondTryNetworkConfig : firstTryNetworkConfig;

        var response = await Kinoa.GameSession.OpenSessionAsync(    
            gameSession, playerState, networkConfiguration, cancellationToken);
        if (response.IsSuccessful())
        {
            Log("The new Game Session is successfully opened.");
            if (response.Data != null)
            {
                Debug.Log("The Server Player State is successfully received.");
                KinoaPlayerStateService.Instance.PlayerState = response.Data.PlayerState;
            }
        }
        else
        {
            Log($"The new Game Session opening failed: {response.Error?.Code}. " +
                $"\nResponse status: {response.Status.ToString()}");
        }

        return response;
    }

    /// <summary>
    ///     The sample log method shows the messages in the console and the dialog.
    /// </summary>
    /// <param name="message">The message.</param>
    private void Log(string message)
    {
        Debug.Log(message);
    }
}
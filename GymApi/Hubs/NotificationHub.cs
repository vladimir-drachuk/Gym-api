using System.Security.Claims;
using GymApi.Extensions;
using GymApi.Model;
using GymApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace GymApi.Hubs
{
    [Authorize]
    public class NotificationHub(OnlineUserTrackingService onlineUserTrackingService) : Hub
    {
        private readonly OnlineUserTrackingService _onlineUserTrackingService = onlineUserTrackingService;

        /// <summary>
        /// Admin-only: send notification to targets (all / role / specific users).
        /// </summary>
        /// <param name="message">Notification text</param>
        /// <param name="targetType">"all", "role", or "users"</param>
        /// <param name="targetValues">Role name(s) or user id(s) depending on targetType; ignored for "all"</param>
        [Authorize(Roles = "Admin")]
        public async Task SendNotification(string message, string targetType, string[]? targetValues)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                throw new HubException("Message cannot be empty");
            }

            var payload = new NotificationPayload
            {
                Message = message.Trim(),
                Timestamp = DateTime.UtcNow,
            };

            switch (targetType)
            {
                case "all":
                    await Clients.All.SendAsync("ReceiveNotification", payload);
                    break;

                case "role":
                {
                    if (targetValues == null || targetValues.Length == 0)
                    {
                        throw new HubException("Role must be specified");
                    }

                    var groupName = $"role:{targetValues[0]}";
                    await Clients.Group(groupName)
                        .SendAsync("ReceiveNotification", payload);
                    break;
                }

                case "users":
                {
                    if (targetValues == null || targetValues.Length == 0)
                    {
                        throw new HubException("At least one user must be specified");
                    }

                    var targetConnections = _onlineUserTrackingService
                        .GetConnectionIdsForUsers(targetValues)
                        .ToList();

                    if (targetConnections.Count > 0)
                    {
                        await Clients.Clients(targetConnections)
                            .SendAsync("ReceiveNotification", payload);
                    }

                    break;
                }

                default:
                    throw new HubException(
                        $"Invalid targetType \"{targetType}\". Use \"all\", \"role\", or \"users\".");
            }
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.GetUserId()?.ToString();
            if (userId != null)
            {
                _onlineUserTrackingService.UserConnected(Context.ConnectionId, userId);
            }

            var role = Context.User?.FindFirst(ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(role))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"role:{role}");
            }

            await base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            _onlineUserTrackingService.UserDisconnected(Context.ConnectionId);
            return base.OnDisconnectedAsync(exception);
        }
    }
}

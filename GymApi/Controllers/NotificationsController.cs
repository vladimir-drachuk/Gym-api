using DataLayer.Enums;
using DataLayer.Interfaces;
using GymApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymApi.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    public class NotificationsController(
        OnlineUserTrackingService onlineUserTrackingService,
        IUserRepository userRepository
    ) : ControllerBase
    {
        private readonly OnlineUserTrackingService _onlineUserTrackingService = onlineUserTrackingService;
        private readonly IUserRepository _userRepository = userRepository;

        /// <summary>
        /// Get the number of currently online users
        /// </summary>
        [HttpGet("online-count")]
        [ProducesResponseType(typeof(OnlineCountResponse), 200)]
        public ActionResult<OnlineCountResponse> GetOnlineCount()
        {
            return Ok(new OnlineCountResponse { Count = _onlineUserTrackingService.GetOnlineCount() });
        }

        /// <summary>
        /// Get all users for the admin notification target picker
        /// </summary>
        [HttpGet("users")]
        [ProducesResponseType(typeof(UserListItem[]), 200)]
        public async Task<ActionResult<UserListItem[]>> GetUsers()
        {
            var entities = await _userRepository.GetAllAsync();
            var items = entities.Select(u => new UserListItem
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Role = u.Role,
            }).ToArray();

            return Ok(items);
        }
    }

    public record OnlineCountResponse
    {
        public int Count { get; init; }
    }

    public record UserListItem
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public UserRole Role { get; init; }
    }
}

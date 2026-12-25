using FairShift.WebAPI.Extensions;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Service.Services.Notifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FairShift.WebAPI.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationInboxService _notificationInboxService;

    public NotificationsController(INotificationInboxService notificationInboxService)
    {
        _notificationInboxService = notificationInboxService;
    }

    [HttpGet("me")]
    public Task<IReadOnlyList<NotificationResponse>> GetMyNotifications()
    {
        return _notificationInboxService.GetMyNotificationsAsync(User.GetUserId());
    }

    [HttpGet("me/unread-count")]
    public Task<UnreadCountResponse> CountMyUnread()
    {
        return _notificationInboxService.CountMyUnreadAsync(User.GetUserId());
    }

    [HttpPut("{notificationId:int}/read")]
    public async Task<IActionResult> MarkAsRead(int notificationId)
    {
        await _notificationInboxService.MarkAsReadAsync(notificationId, User.GetUserId());
        return NoContent();
    }
}

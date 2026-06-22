using LeaveManagement.API.Configuration;
using LeaveManagement.API.Interfaces;
using LeaveManagement.API.Models;
using Microsoft.Extensions.Options;

namespace LeaveManagement.API.Services;

public class LeaveEmailNotificationService
    : ILeaveEmailNotificationService
{
    private readonly IEmailService _emailService;
    private readonly IGenericRepository<User> _userRepository;
    private readonly EmailSettings _settings;
    private readonly ILogger<LeaveEmailNotificationService> _logger;

    public LeaveEmailNotificationService(
        IEmailService emailService,
        IGenericRepository<User> userRepository,
        IOptions<EmailSettings> settings,
        ILogger<LeaveEmailNotificationService> logger)
    {
        _emailService = emailService;
        _userRepository = userRepository;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task NotifyLeaveSubmittedAsync(
        LeaveRequest request,
        User employee,
        LeaveType leaveType)
    {
        try
        {
            var employeeName = FormatName(employee);
            var dateRange = FormatDateRange(
                request.StartDate,
                request.EndDate);

            await SendSafeAsync(
                employee.Email,
                "Leave Request Submitted",
                BuildTemplate(
                    "Leave Request Submitted",
                    $"""
                    <p>Hi {employeeName},</p>
                    <p>Your leave request has been submitted successfully and is pending approval.</p>
                    {BuildLeaveDetails(leaveType.Name, dateRange, request.Reason)}
                    <p>You will receive another email once a decision has been made.</p>
                    """));

            if (request.RequiresHrApproval)
            {
                await NotifyHrAdminsAsync(
                    "Manager Leave Request Submitted",
                    $"""
                    <p>A manager has submitted a leave request that requires HR approval.</p>
                    {BuildLeaveDetails(leaveType.Name, dateRange, request.Reason)}
                    <p><strong>Manager:</strong> {employeeName}</p>
                    """,
                    "/hr-requests");

                return;
            }

            if (employee.ManagerId == null)
                return;

            var manager =
                await _userRepository.GetByIdAsync(
                    employee.ManagerId.Value);

            if (manager == null || !manager.IsActive)
                return;

            await SendSafeAsync(
                manager.Email,
                "New Leave Request Assigned",
                BuildTemplate(
                    "New Leave Request Assigned",
                    $"""
                    <p>Hi {FormatName(manager)},</p>
                    <p>A new leave request from your team member requires your review.</p>
                    <p><strong>Employee:</strong> {employeeName}</p>
                    {BuildLeaveDetails(leaveType.Name, dateRange, request.Reason)}
                    """,
                    "/team-requests"));
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Failed to send leave submitted notifications for request {RequestId}",
                request.Id);
        }
    }

    public async Task NotifyLeaveApprovedAsync(
        LeaveRequest request,
        User employee,
        LeaveType leaveType,
        User approver)
    {
        try
        {
            var dateRange = FormatDateRange(
                request.StartDate,
                request.EndDate);

            await SendSafeAsync(
                employee.Email,
                "Leave Request Approved",
                BuildTemplate(
                    "Leave Request Approved",
                    $"""
                    <p>Hi {FormatName(employee)},</p>
                    <p>Your leave request has been <strong>approved</strong>.</p>
                    {BuildLeaveDetails(leaveType.Name, dateRange, request.Reason)}
                    <p><strong>Approved by:</strong> {FormatName(approver)}</p>
                    """,
                    "/my-leaves"));
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Failed to send leave approved notification for request {RequestId}",
                request.Id);
        }
    }

    public async Task NotifyLeaveRejectedAsync(
        LeaveRequest request,
        User employee,
        LeaveType leaveType,
        User approver)
    {
        try
        {
            var dateRange = FormatDateRange(
                request.StartDate,
                request.EndDate);

            await SendSafeAsync(
                employee.Email,
                "Leave Request Rejected",
                BuildTemplate(
                    "Leave Request Rejected",
                    $"""
                    <p>Hi {FormatName(employee)},</p>
                    <p>Your leave request has been <strong>rejected</strong>.</p>
                    {BuildLeaveDetails(leaveType.Name, dateRange, request.Reason)}
                    <p><strong>Reviewed by:</strong> {FormatName(approver)}</p>
                    <p>Please contact your manager or HR if you need more information.</p>
                    """,
                    "/my-leaves"));
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Failed to send leave rejected notification for request {RequestId}",
                request.Id);
        }
    }

    private async Task NotifyHrAdminsAsync(
        string subject,
        string bodyHtml,
        string path)
    {
        var hrAdmins =
            await _userRepository.FindAllAsync(
                x => x.RoleId == RoleIds.HRAdmin
                    && x.IsActive);

        foreach (var hrAdmin in hrAdmins)
        {
            await SendSafeAsync(
                hrAdmin.Email,
                subject,
                BuildTemplate(
                    subject,
                    $"""
                    <p>Hi {FormatName(hrAdmin)},</p>
                    {bodyHtml}
                    """,
                    path));
        }
    }

    private async Task SendSafeAsync(
        string to,
        string subject,
        string htmlBody)
    {
        try
        {
            await _emailService.SendAsync(
                to,
                subject,
                htmlBody);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Failed to send email to {Recipient}: {Subject}",
                to,
                subject);
        }
    }

    private string BuildTemplate(
        string title,
        string bodyHtml,
        string path = "/dashboard")
    {
        var link = $"{_settings.FrontendBaseUrl.TrimEnd('/')}{path}";

        return $"""
            <html>
            <body style="font-family: Arial, sans-serif; color: #212529;">
              <h2 style="color: #0d6efd;">{title}</h2>
              {bodyHtml}
              <p style="margin-top: 24px;">
                <a href="{link}" style="color: #0d6efd;">Open Leave Management System</a>
              </p>
              <hr />
              <p style="font-size: 12px; color: #6c757d;">
                This is an automated message from Leave Management System.
              </p>
            </body>
            </html>
            """;
    }

    private static string BuildLeaveDetails(
        string leaveType,
        string dateRange,
        string reason)
    {
        return $"""
            <ul>
              <li><strong>Leave type:</strong> {leaveType}</li>
              <li><strong>Dates:</strong> {dateRange}</li>
              <li><strong>Reason:</strong> {reason}</li>
            </ul>
            """;
    }

    private static string FormatName(User user)
    {
        return $"{user.FirstName} {user.LastName}".Trim();
    }

    private static string FormatDateRange(
        DateTime startDate,
        DateTime endDate)
    {
        return $"{startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}";
    }
}

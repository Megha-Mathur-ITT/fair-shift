namespace FairShift.WebAPI.Service.Services.Assignments;

internal interface IPendingAssignmentExpiry
{
    Task ExpireOverdueAsync();
}

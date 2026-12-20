using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record EventMembershipResponse(
    int EventId, 
    string EventTitle, 
    EventRole Role
);

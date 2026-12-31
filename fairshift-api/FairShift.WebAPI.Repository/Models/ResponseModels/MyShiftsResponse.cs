namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record MyShiftsResponse(double HoursThisWeek, IReadOnlyList<MyShiftResponse> Shifts);

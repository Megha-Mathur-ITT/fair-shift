import { EventStatus } from './event.models';

export interface ShiftCoverage {
  shiftId: number;
  title: string;
  startTime: string;
  endTime: string;
  requiredSkillName: string | null;
  headcount: number;
  filledCount: number;
  confirmedCount: number;
  pendingCount: number;
  isUnderstaffed: boolean;
}

export interface EventCoverage {
  eventId: number;
  eventTitle: string;
  requiredPlaces: number;
  filledPlaces: number;
  understaffedShiftCount: number;
  shifts: ShiftCoverage[];
}

export interface VolunteerHours {
  volunteerId: number;
  volunteerName: string;
  confirmedHours: number;
  pendingHours: number;
  totalHours: number;
}

export interface HoursReport {
  eventId: number;
  eventTitle: string;
  totalHours: number;
  averageHours: number;
  volunteers: VolunteerHours[];
}

export interface EventReportSummary {
  eventId: number;
  title: string;
  status: EventStatus;
  requiredPlaces: number;
  filledPlaces: number;
  understaffedShiftCount: number;
  volunteers: VolunteerHours[];
}

export interface CrossEventReport {
  events: EventReportSummary[];
}

import { Shift } from './shift.models';

export type AssignmentStatus = 'Pending' | 'Confirmed' | 'Declined' | 'Expired' | 'Removed';

export interface Assignment {
  assignmentId: number;
  shiftId: number;
  volunteerId: number;
  volunteerName: string;
  status: AssignmentStatus;
  /** UTC timestamps (ISO strings ending in "Z"). */
  createdAt: string;
  responseDeadline: string | null;
}

export interface ShiftDetail {
  shift: Shift;
  eventTitle: string;
  /** False once the shift is cancelled or started, or the event is read-only. */
  acceptsVolunteerChanges: boolean;
  assignments: Assignment[];
}

export interface AssignmentCandidate {
  volunteerId: number;
  name: string;
  skillNames: string[];
  canBeAssigned: boolean;
  /** Every failing assignment rule; empty when the volunteer can be assigned. */
  reasons: string[];
}

export interface MyShift {
  assignmentId: number;
  shiftId: number;
  eventId: number;
  eventTitle: string;
  title: string;
  startTime: string;
  endTime: string;
  requiredSkillName: string | null;
  status: AssignmentStatus;
  responseDeadline: string | null;
  hours: number;
}

export interface MyShifts {
  hoursThisWeek: number;
  shifts: MyShift[];
}

export interface AutoAssignFailure {
  shiftId: number;
  shiftTitle: string;
  volunteerId: number;
  volunteerName: string;
  reasons: string[];
}

export interface UnfilledShift {
  shiftId: number;
  title: string;
  openPlaces: number;
}

export interface AutoAssignResult {
  assigned: number;
  rejected: number;
  unfilledShifts: number;
  unfilled: UnfilledShift[];
  failures: AutoAssignFailure[];
}

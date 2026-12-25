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

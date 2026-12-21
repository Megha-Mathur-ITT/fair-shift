/** Shift times are event-local wall-clock values, "YYYY-MM-DDTHH:mm:ss" without a time zone. */
export interface Shift {
  shiftId: number;
  eventId: number;
  title: string;
  startTime: string;
  endTime: string;
  requiredSkillId: number | null;
  requiredSkillName: string | null;
  headcount: number;
  confirmedCount: number;
  pendingCount: number;
  isCancelled: boolean;
}

export interface SaveShiftRequest {
  title: string;
  startTime: string;
  endTime: string;
  requiredSkillId: number | null;
  headcount: number;
}

export interface ShiftUpdateResponse {
  shift: Shift;
  assignmentConflicts: string[];
}

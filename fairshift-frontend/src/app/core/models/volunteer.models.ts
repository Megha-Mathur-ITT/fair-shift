export type DayOfWeek = 'Monday' | 'Tuesday' | 'Wednesday' | 'Thursday' | 'Friday' | 'Saturday' | 'Sunday';

export interface AvailabilityWindow {
  dayOfWeek: DayOfWeek;
  startTime: string;
  endTime: string;
}

export interface OpenShift {
  shiftId: number;
  eventId: number;
  eventTitle: string;
  title: string;
  startTime: string;
  endTime: string;
  requiredSkillName: string | null;
  headcount: number;
  openPlaces: number;
}

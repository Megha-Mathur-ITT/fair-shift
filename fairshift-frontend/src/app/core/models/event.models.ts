export type EventStatus = 'Scheduled' | 'InProgress' | 'Completed' | 'Closed';

export interface EventSummary {
  eventId: number;
  title: string;
  startDate: string;
  endDate: string;
  status: EventStatus;
}

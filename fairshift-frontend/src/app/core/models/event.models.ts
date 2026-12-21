export type EventStatus = 'Scheduled' | 'InProgress' | 'Completed' | 'Closed';

export type MatchingStrategy = 'LeastLoaded' | 'SkillPriority' | 'FairnessBalanced';

export interface EventDetails {
  eventId: number;
  title: string;
  venue: string;
  /** Calendar date, "YYYY-MM-DD". */
  startDate: string;
  endDate: string;
  matchingStrategy: MatchingStrategy;
  status: EventStatus;
  acceptsChanges: boolean;
}

export interface UpdateEventRequest {
  title: string;
  venue: string;
  startDate: string;
  endDate: string;
}

export interface CreateEventRequest extends UpdateEventRequest {
  matchingStrategy: MatchingStrategy;
}

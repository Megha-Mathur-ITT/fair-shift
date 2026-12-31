import { EventStatus, MatchingStrategy } from '../models/event.models';

export const MATCHING_STRATEGY_LABELS: Record<MatchingStrategy, string> = {
  LeastLoaded: 'Least loaded',
  SkillPriority: 'Skill priority',
  FairnessBalanced: 'Fairness balanced'
};

export const MATCHING_STRATEGIES = Object.keys(MATCHING_STRATEGY_LABELS) as MatchingStrategy[];

export const EVENT_STATUS_LABELS: Record<EventStatus, string> = {
  Scheduled: 'Scheduled',
  InProgress: 'In progress',
  Completed: 'Completed',
  Closed: 'Closed'
};

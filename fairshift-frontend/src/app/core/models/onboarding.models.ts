import { CreateEventRequest, MatchingStrategy } from './event.models';
import { ReviewStatus } from './review.models';

export interface Requester {
  userId: number;
  name: string;
  email: string;
  skillNames: string[];
}

export interface EventProposal {
  proposalId: number;
  requester: Requester;
  title: string;
  venue: string;
  /** Calendar date, "YYYY-MM-DD". */
  startDate: string;
  endDate: string;
  matchingStrategy: MatchingStrategy;
  message: string | null;
  status: ReviewStatus;
  createdAt: string;
  reviewedAt: string | null;
  reviewNote: string | null;
  createdEventId: number | null;
}

export interface SubmitEventProposalRequest extends CreateEventRequest {
  message?: string;
}

export interface EventJoinRequest {
  requestId: number;
  eventId: number;
  eventTitle: string;
  requester: Requester;
  message: string | null;
  status: ReviewStatus;
  createdAt: string;
  reviewedAt: string | null;
  reviewNote: string | null;
}

export interface SubmitEventJoinRequest {
  message?: string;
}

export type ReviewStatus = 'Pending' | 'Approved' | 'Rejected';

export interface ReviewDecisionRequest {
  reviewNote?: string;
}

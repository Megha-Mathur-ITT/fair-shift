export type ReactivationRequestStatus = 'Pending' | 'Approved' | 'Rejected';

export interface ReactivationRequest {
  requestId: number;
  userId: number;
  userName: string;
  userEmail: string;
  message: string | null;
  status: ReactivationRequestStatus;
  createdAt: string;
  reviewedAt: string | null;
  adminNote: string | null;
}

export interface SubmitReactivationRequest {
  email: string;
  password: string;
  message?: string;
}

export interface ReactivationSubmittedResponse {
  message: string;
}

export interface ReactivationRequestNavigationState {
  email?: string;
}

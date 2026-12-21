import { AccountStatus, EventMembership, EventRole } from './auth.models';

export interface UserSummary {
  userId: number;
  name: string;
  email: string;
  isPlatformAdmin: boolean;
  accountStatus: AccountStatus;
  lastLoginAt: string | null;
  createdAt: string;
  eventMemberships: EventMembership[];
}

export interface GrantEventMembershipRequest {
  role: EventRole;
}

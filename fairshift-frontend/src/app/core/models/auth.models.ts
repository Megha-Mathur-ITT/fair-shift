export type AppRole = 'admin' | 'coordinator' | 'volunteer';

export type EventRole = 'Coordinator' | 'Volunteer';

export type AccountStatus = 'Active' | 'Inactive';

export interface EventMembership {
  eventId: number;
  eventTitle: string;
  role: EventRole;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  name: string;
  email: string;
  password: string;
}

export interface RegisterResponse {
  message: string;
}

export interface LoginResponse {
  token: string;
  expiresAt: string;
  userId: number;
  name: string;
  isPlatformAdmin: boolean;
  eventMemberships: EventMembership[];
}

export interface CurrentUser {
  userId: number;
  name: string;
  email: string;
  isPlatformAdmin: boolean;
  accountStatus: AccountStatus;
  eventMemberships: EventMembership[];
}

export type AuthSession = LoginResponse;

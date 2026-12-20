import { AuthSession, EventMembership } from '../models/auth.models';
import { homePathFor, rolesOf } from './app-role';

describe('app-role', () => {
  it('sends a platform admin to the admin dashboard', () => {
    const anita = sessionWith({ isPlatformAdmin: true });

    expect(homePathFor(anita)).toBe('/admin');
  });

  it('gives a dual-role member both coordinator and volunteer roles, coordinator first', () => {
    const karan = sessionWith({
      eventMemberships: [membership('Volunteer', 'Charity Drive'), membership('Coordinator', 'Tech Fest 2027')]
    });

    expect(rolesOf(karan)).toEqual(['coordinator', 'volunteer']);
    expect(homePathFor(karan)).toBe('/coordinator');
  });

  it('sends a volunteer-only member to the volunteer dashboard', () => {
    const rahul = sessionWith({ eventMemberships: [membership('Volunteer', 'Tech Fest 2027')] });

    expect(homePathFor(rahul)).toBe('/volunteer');
  });

  it('sends a member without event roles to the welcome page', () => {
    const newSignUp = sessionWith({});

    expect(rolesOf(newSignUp)).toEqual([]);
    expect(homePathFor(newSignUp)).toBe('/welcome');
  });
});

function sessionWith(overrides: Partial<AuthSession>): AuthSession {
  return {
    token: 'token',
    expiresAt: new Date(Date.now() + 60_000).toISOString(),
    userId: 1,
    name: 'Test User',
    isPlatformAdmin: false,
    eventMemberships: [],
    ...overrides
  };
}

function membership(role: EventMembership['role'], eventTitle: string): EventMembership {
  return { eventId: 1, eventTitle, role };
}

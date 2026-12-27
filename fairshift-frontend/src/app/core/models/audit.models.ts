export type AuditAction =
  | 'AssignmentCreated'
  | 'AssignmentRemoved'
  | 'ShiftApplied'
  | 'AssignmentAccepted'
  | 'AssignmentDeclined';

export interface AuditLog {
  auditLogId: number;
  createdAt: string;
  actorUserId: number | null;
  actorName: string | null;
  action: string;
  entityType: string;
  entityId: string;
  details: string | null;
}

export interface AuditLogFilters {
  action?: string;
  entityType?: string;
  actorUserId?: number;
  from?: string;
  to?: string;
}

export const AUDIT_ACTIONS: readonly AuditAction[] = [
  'AssignmentCreated',
  'AssignmentRemoved',
  'ShiftApplied',
  'AssignmentAccepted',
  'AssignmentDeclined'
];

export const AUDIT_ACTION_LABELS: Record<AuditAction, string> = {
  AssignmentCreated: 'Assigned',
  AssignmentRemoved: 'Removed',
  ShiftApplied: 'Applied',
  AssignmentAccepted: 'Accepted',
  AssignmentDeclined: 'Declined'
};

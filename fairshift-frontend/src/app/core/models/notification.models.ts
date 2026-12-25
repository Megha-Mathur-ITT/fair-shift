export type NotificationType =
  | 'AssignmentCreated'
  | 'ShiftReminder'
  | 'UnderstaffedAlert'
  | 'DeclinedOrRemoved'
  | 'AssignmentExpired';

export interface AppNotification {
  notificationId: number;
  type: NotificationType;
  title: string;
  body: string;
  isRead: boolean;
  createdAt: string;
}

export interface UnreadCount {
  unreadCount: number;
}

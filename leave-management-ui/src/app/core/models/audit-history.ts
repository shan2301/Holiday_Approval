export interface AuditHistoryEntry {
  id: number;
  performedByUserId?: number;
  performedByName: string;
  action: string;
  actionLabel: string;
  entityType: string;
  entityId?: number;
  details: string;
  createdDate: string;
}

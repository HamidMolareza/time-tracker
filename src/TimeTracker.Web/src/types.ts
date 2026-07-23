export type WorklogKind = 'Ordinary' | 'Overtime';
export type ReportingStatus = 'Unreported' | 'Reported';
export type ReportKind = 'Summary' | 'Detailed' | 'Unreported';

export interface Rate {
  ordinaryHourlyRate: number;
  overtimeMultiplier: number;
  effectivePeriodStart: string;
}

export interface Company {
  id: string;
  name: string;
  reportingPeriodStartDay: number;
  usesExternalReporting: boolean;
  externalReportingLabel?: string;
  isActive: boolean;
  rate?: Rate;
}

export interface Worklog {
  id: string;
  companyId: string;
  companyName?: string;
  workDate: string;
  taskTitle: string;
  externalTaskId?: string;
  durationMinutes: number;
  kind: WorklogKind;
  note?: string;
  reportingStatus: ReportingStatus;
  reportedAtUtc?: string;
  reportReference?: string;
  estimatedPay: number;
}

export interface CompanyDashboard {
  id: string;
  name: string;
  startDate: string;
  endDate: string;
  totalMinutes: number;
  ordinaryMinutes: number;
  overtimeMinutes: number;
  estimatedPay: number;
  unreportedCount: number;
  status: 'Open' | 'Settled';
  actualPaidAmount?: number;
  paidOn?: string;
}

export interface Dashboard {
  referenceDate: string;
  companies: CompanyDashboard[];
}

export interface ReportDocument {
  kind: ReportKind;
  title: string;
  columns: string[];
  rows: Array<{ values: Record<string, string> }>;
  totalMinutes: number;
  totalEstimatedPay: number;
}

import type { Company, Dashboard, ReportDocument, ReportKind, ReportingStatus, Worklog, WorklogKind } from './types';

const jsonHeaders = { 'Content-Type': 'application/json' };

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(path, init);
  if (!response.ok) {
    const payload = await response.json().catch(() => undefined) as { detail?: string; title?: string; message?: string } | undefined;
    throw new Error(payload?.message ?? payload?.detail ?? payload?.title ?? `Request failed (${response.status})`);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return response.json() as Promise<T>;
}

export const api = {
  getCompanies: () => request<Company[]>('/api/companies'),
  updateCompany: (companyId: string, body: Omit<Company, 'id' | 'rate'>) => request<void>(`/api/companies/${companyId}`, { method: 'PUT', headers: jsonHeaders, body: JSON.stringify(body) }),
  setRate: (companyId: string, ordinaryHourlyRate: number, overtimeMultiplier: number) => request<void>(`/api/companies/${companyId}/rate`, { method: 'PUT', headers: jsonHeaders, body: JSON.stringify({ ordinaryHourlyRate, overtimeMultiplier }) }),
  getDashboard: (companyId: string | undefined, date: string) => {
    const query = new URLSearchParams({ referenceDate: date });
    if (companyId) query.set('companyId', companyId);
    return request<Dashboard>(`/api/dashboard?${query.toString()}`);
  },
  getWorklogs: (companyId: string, from: string, to: string, reportingStatus?: ReportingStatus) => {
    const status = reportingStatus ? `&reportingStatus=${reportingStatus}` : '';
    return request<Worklog[]>(`/api/worklogs?companyId=${companyId}&from=${from}&to=${to}${status}`);
  },
  createWorklog: (body: { companyId: string; workDate: string; taskTitle: string; externalTaskId?: string; durationMinutes: number; kind: WorklogKind; note?: string }) => request<void>('/api/worklogs', { method: 'POST', headers: jsonHeaders, body: JSON.stringify(body) }),
  deleteWorklog: (worklogId: string) => request<void>(`/api/worklogs/${worklogId}`, { method: 'DELETE' }),
  markReported: (worklogIds: string[], reference?: string) => request<void>('/api/worklogs/mark-reported', { method: 'POST', headers: jsonHeaders, body: JSON.stringify({ worklogIds, reference }) }),
  getReport: (companyId: string, from: string, to: string, kind: ReportKind) => request<ReportDocument>(`/api/reports?companyId=${companyId}&from=${from}&to=${to}&kind=${kind}`),
  settlePeriod: (companyId: string, workDate: string, paidOn: string, actualPaidAmount?: number, note?: string) => request<void>('/api/periods/settle', { method: 'POST', headers: jsonHeaders, body: JSON.stringify({ companyId, workDate, paidOn, actualPaidAmount, note }) })
};

export function csvUrl(companyId: string, from: string, to: string, kind: ReportKind): string {
  return `/api/reports/csv?companyId=${companyId}&from=${from}&to=${to}&kind=${kind}`;
}

import { useCallback, useEffect, useMemo, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { AdapterDateFnsJalali } from '@mui/x-date-pickers/AdapterDateFnsJalali';
import { DatePicker, LocalizationProvider } from '@mui/x-date-pickers';
import { Alert, AppBar, Box, Button, Card, CardContent, Checkbox, Chip, CssBaseline, Divider, FormControlLabel, MenuItem, Paper, Select, Snackbar, Stack, Tab, Tabs, TextField, ThemeProvider, Toolbar, Typography, createTheme } from '@mui/material';
import { format as formatJalali } from 'date-fns-jalali';
import { api, csvUrl } from './api';
import type { Company, CompanyDashboard, Dashboard, ReportDocument, ReportKind, Worklog, WorklogKind } from './types';

function toApiDate(date: Date): string {
  const year = date.getFullYear();
  const month = `${date.getMonth() + 1}`.padStart(2, '0');
  const day = `${date.getDate()}`.padStart(2, '0');
  return `${year}-${month}-${day}`;
}

function fromApiDate(value: string): Date {
  return new Date(`${value}T12:00:00`);
}

function formatDisplayDate(value: string): string {
  return formatJalali(fromApiDate(value), 'yyyy/MM/dd');
}

function formatDuration(minutes: number): string {
  return `${Math.floor(minutes / 60)}h ${minutes % 60}m`;
}

function App() {
  const { t, i18n } = useTranslation();
  const [companies, setCompanies] = useState<Company[]>([]);
  const [companyId, setCompanyId] = useState('');
  const [referenceDate, setReferenceDate] = useState(new Date());
  const [dashboard, setDashboard] = useState<Dashboard>();
  const [worklogs, setWorklogs] = useState<Worklog[]>([]);
  const [view, setView] = useState(0);
  const [loading, setLoading] = useState(true);
  const [message, setMessage] = useState<string>();
  const isRtl = i18n.resolvedLanguage !== 'en';

  const theme = useMemo(() => createTheme({
    direction: isRtl ? 'rtl' : 'ltr',
    palette: { primary: { main: '#0f766e' }, background: { default: '#f8fafc' } },
    typography: { fontFamily: isRtl ? 'Vazirmatn, Tahoma, sans-serif' : 'Inter, system-ui, sans-serif' }
  }), [isRtl]);

  const selectedCompany = companies.find((company) => company.id === companyId);
  const selectedSummary = companyId === 'all' ? undefined : dashboard?.companies[0];

  const loadCompanies = useCallback(async () => {
    const loaded = await api.getCompanies();
    setCompanies(loaded);
    setCompanyId((current) => current || loaded.find((company) => company.isActive)?.id || '');
  }, []);

  const loadPeriodData = useCallback(async () => {
    if (!companyId) {
      return;
    }

    setLoading(true);
    try {
      const currentDashboard = await api.getDashboard(companyId === 'all' ? undefined : companyId, toApiDate(referenceDate));
      setDashboard(currentDashboard);
      const summary = currentDashboard.companies[0];
      setWorklogs(summary && companyId !== 'all' ? await api.getWorklogs(companyId, summary.startDate, summary.endDate) : []);
    } catch (error) {
      setMessage(error instanceof Error ? error.message : t('error'));
    } finally {
      setLoading(false);
    }
  }, [companyId, referenceDate, t]);

  useEffect(() => {
    void loadCompanies().catch((error: unknown) => setMessage(error instanceof Error ? error.message : t('error')));
  }, [loadCompanies, t]);

  useEffect(() => {
    void loadPeriodData();
  }, [loadPeriodData]);

  useEffect(() => {
    document.documentElement.lang = isRtl ? 'fa' : 'en';
    document.documentElement.dir = isRtl ? 'rtl' : 'ltr';
  }, [isRtl]);

  const changeLanguage = () => {
    const nextLanguage = isRtl ? 'en' : 'fa';
    localStorage.setItem('time-tracker-language', nextLanguage);
    void i18n.changeLanguage(nextLanguage);
  };

  const formatMoney = (amount: number) => `${new Intl.NumberFormat(isRtl ? 'fa-IR' : 'en-US', { maximumFractionDigits: 0 }).format(amount)} ${t('toman')}`;

  const refreshAll = async () => {
    await loadCompanies();
    await loadPeriodData();
  };

  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <LocalizationProvider dateAdapter={AdapterDateFnsJalali}>
        <Box dir={isRtl ? 'rtl' : 'ltr'} minHeight="100vh">
          <AppBar position="static" elevation={0}>
            <Toolbar sx={{ gap: 2, justifyContent: 'space-between' }}>
              <Typography variant="h6" fontWeight={800}>{t('appName')}</Typography>
              <Stack direction="row" spacing={1} alignItems="center">
                <Button color="inherit" onClick={refreshAll}>{t('refresh')}</Button>
                <Button color="inherit" onClick={changeLanguage}>{isRtl ? 'English' : 'فارسی'}</Button>
              </Stack>
            </Toolbar>
          </AppBar>
          <Box maxWidth="1200px" mx="auto" p={{ xs: 2, md: 3 }}>
            <Stack direction={{ xs: 'column', md: 'row' }} spacing={2} mb={3} alignItems={{ md: 'center' }}>
              <Select value={companyId} onChange={(event) => setCompanyId(event.target.value)} fullWidth>
                <MenuItem value="all">{t('allCompanies')}</MenuItem>
                {companies.filter((company) => company.isActive).map((company) => <MenuItem key={company.id} value={company.id}>{company.name}</MenuItem>)}
              </Select>
              <DatePicker label={t('date')} value={referenceDate} onChange={(value) => value && setReferenceDate(value)} slotProps={{ textField: { fullWidth: true } }} />
            </Stack>
            <Paper sx={{ mb: 3 }}>
              <Tabs value={view} onChange={(_, value: number) => setView(value)} variant="scrollable" scrollButtons="auto">
                <Tab label={t('dashboard')} />
                <Tab label={t('worklogs')} />
                <Tab label={t('reports')} />
                <Tab label={t('settings')} />
              </Tabs>
            </Paper>
            {loading ? <Typography>{t('loading')}</Typography> : <>
              {view === 0 && <DashboardView summaries={dashboard?.companies ?? []} formatMoney={formatMoney} t={t} />}
              {view === 1 && selectedCompany && selectedSummary && <WorklogView company={selectedCompany} summary={selectedSummary} worklogs={worklogs} referenceDate={referenceDate} onRefresh={loadPeriodData} onMessage={setMessage} t={t} />}
              {view === 2 && selectedCompany && selectedSummary && <ReportView company={selectedCompany} summary={selectedSummary} formatMoney={formatMoney} t={t} onMessage={setMessage} />}
              {view === 3 && selectedCompany && <SettingsView company={selectedCompany} onRefresh={refreshAll} onMessage={setMessage} t={t} />}
              {view > 0 && !selectedCompany && <Typography>{t('selectCompany')}</Typography>}
            </>}
          </Box>
          <Snackbar open={Boolean(message)} autoHideDuration={5000} onClose={() => setMessage(undefined)}><Alert severity="info" onClose={() => setMessage(undefined)}>{message}</Alert></Snackbar>
        </Box>
      </LocalizationProvider>
    </ThemeProvider>
  );
}

function DashboardView({ summaries, formatMoney, t }: { summaries: CompanyDashboard[]; formatMoney: (amount: number) => string; t: (key: string) => string }) {
  if (summaries.length === 0) return <Typography>{t('empty')}</Typography>;
  const summary = summaries.length === 1 ? summaries[0] : {
    startDate: t('allCompanies'), endDate: '', totalMinutes: summaries.reduce((total, item) => total + item.totalMinutes, 0), ordinaryMinutes: summaries.reduce((total, item) => total + item.ordinaryMinutes, 0), overtimeMinutes: summaries.reduce((total, item) => total + item.overtimeMinutes, 0), estimatedPay: summaries.reduce((total, item) => total + item.estimatedPay, 0), unreportedCount: summaries.reduce((total, item) => total + item.unreportedCount, 0), actualPaidAmount: summaries.reduce((total, item) => total + (item.actualPaidAmount ?? 0), 0), status: 'Open' as const
  };
  const cards = [
    [t('currentPeriod'), summary.endDate ? `${formatDisplayDate(summary.startDate)} — ${formatDisplayDate(summary.endDate)}` : summary.startDate],
    [t('totalTime'), formatDuration(summary.totalMinutes)],
    [t('ordinary'), formatDuration(summary.ordinaryMinutes)],
    [t('overtime'), formatDuration(summary.overtimeMinutes)],
    [t('estimatedPay'), formatMoney(summary.estimatedPay)],
    [t('unreported'), `${summary.unreportedCount}`],
    [t('receivedPay'), summary.actualPaidAmount === undefined ? '—' : formatMoney(summary.actualPaidAmount)]
  ];
  return <Box display="grid" gridTemplateColumns="repeat(auto-fit, minmax(190px, 1fr))" gap={2}>{cards.map(([label, value]) => <Card key={label}><CardContent><Typography color="text.secondary">{label}</Typography><Typography variant="h6" mt={1}>{value}</Typography></CardContent></Card>)}</Box>;
}

function WorklogView({ company, summary, worklogs, referenceDate, onRefresh, onMessage, t }: { company: Company; summary: CompanyDashboard; worklogs: Worklog[]; referenceDate: Date; onRefresh: () => Promise<void>; onMessage: (message: string) => void; t: (key: string) => string }) {
  const [taskTitle, setTaskTitle] = useState('');
  const [taskId, setTaskId] = useState('');
  const [duration, setDuration] = useState('60');
  const [note, setNote] = useState('');
  const [kind, setKind] = useState<WorklogKind>('Ordinary');
  const [workDate, setWorkDate] = useState(referenceDate);
  const [selectedIds, setSelectedIds] = useState<string[]>([]);
  const [reference, setReference] = useState('');

  const submit = async () => {
    try {
      await api.createWorklog({ companyId: company.id, workDate: toApiDate(workDate), taskTitle, externalTaskId: taskId || undefined, durationMinutes: Number(duration), kind, note: note || undefined });
      setTaskTitle(''); setTaskId(''); setDuration('60'); setNote('');
      await onRefresh(); onMessage(t('success'));
    } catch (error) { onMessage(error instanceof Error ? error.message : t('error')); }
  };

  const markReported = async () => {
    try { await api.markReported(selectedIds, reference || undefined); setSelectedIds([]); setReference(''); await onRefresh(); onMessage(t('success')); }
    catch (error) { onMessage(error instanceof Error ? error.message : t('error')); }
  };

  const remove = async (worklogId: string) => {
    try { await api.deleteWorklog(worklogId); await onRefresh(); onMessage(t('success')); }
    catch (error) { onMessage(error instanceof Error ? error.message : t('error')); }
  };

  return <Stack spacing={3}>
    <Card><CardContent><Typography variant="h6" mb={2}>{t('addWorklog')}</Typography><Box display="grid" gridTemplateColumns="repeat(auto-fit, minmax(180px, 1fr))" gap={2}>
      <TextField label={t('taskTitle')} value={taskTitle} onChange={(event) => setTaskTitle(event.target.value)} required />
      <TextField label={t('taskId')} value={taskId} onChange={(event) => setTaskId(event.target.value)} />
      <TextField label={t('duration')} value={duration} type="number" inputProps={{ min: 1, max: 1440 }} onChange={(event) => setDuration(event.target.value)} />
      <Select value={kind} onChange={(event) => setKind(event.target.value as WorklogKind)}><MenuItem value="Ordinary">{t('ordinary')}</MenuItem><MenuItem value="Overtime">{t('overtime')}</MenuItem></Select>
      <DatePicker label={t('date')} value={workDate} onChange={(value) => value && setWorkDate(value)} />
      <TextField label={t('note')} value={note} onChange={(event) => setNote(event.target.value)} />
    </Box><Button sx={{ mt: 2 }} variant="contained" onClick={submit}>{t('save')}</Button></CardContent></Card>
    <Card><CardContent><Stack direction={{ xs: 'column', md: 'row' }} spacing={2} alignItems={{ md: 'center' }} mb={2}>
      <Typography variant="h6" flexGrow={1}>{t('worklogs')} ({formatDisplayDate(summary.startDate)} — {formatDisplayDate(summary.endDate)})</Typography>
      <TextField size="small" label={t('reportReference')} value={reference} onChange={(event) => setReference(event.target.value)} />
      <Button disabled={selectedIds.length === 0} variant="outlined" onClick={markReported}>{t('markReported')}</Button>
    </Stack>
    {worklogs.length === 0 ? <Typography>{t('empty')}</Typography> : <Stack divider={<Divider flexItem />}>{worklogs.map((worklog) => <Stack key={worklog.id} direction={{ xs: 'column', md: 'row' }} spacing={1} py={1} alignItems={{ md: 'center' }}>
      <Checkbox checked={selectedIds.includes(worklog.id)} onChange={(_, checked) => setSelectedIds((items) => checked ? [...items, worklog.id] : items.filter((item) => item !== worklog.id))} disabled={worklog.reportingStatus === 'Reported'} />
      <Box flexGrow={1}><Typography fontWeight={700}>{worklog.externalTaskId ? `${worklog.externalTaskId} — ` : ''}{worklog.taskTitle}</Typography><Typography variant="body2" color="text.secondary">{formatDisplayDate(worklog.workDate)} · {formatDuration(worklog.durationMinutes)} · {worklog.kind === 'Overtime' ? t('overtime') : t('ordinary')}{worklog.note ? ` · ${worklog.note}` : ''}</Typography></Box>
      <Chip size="small" color={worklog.reportingStatus === 'Reported' ? 'success' : 'warning'} label={worklog.reportingStatus === 'Reported' ? t('markReported') : t('unreported')} />
      <Button color="error" size="small" onClick={() => remove(worklog.id)}>{t('delete')}</Button>
    </Stack>)}</Stack>}</CardContent></Card>
  </Stack>;
}

function ReportView({ company, summary, formatMoney, t, onMessage }: { company: Company; summary: CompanyDashboard; formatMoney: (amount: number) => string; t: (key: string) => string; onMessage: (message: string) => void }) {
  const [kind, setKind] = useState<ReportKind>('Summary');
  const [report, setReport] = useState<ReportDocument>();
  const [actualPaid, setActualPaid] = useState('');
  const [paidOn, setPaidOn] = useState(new Date());
  const generate = async () => { try { setReport(await api.getReport(company.id, summary.startDate, summary.endDate, kind)); } catch (error) { onMessage(error instanceof Error ? error.message : t('error')); } };
  const settle = async () => { try { await api.settlePeriod(company.id, summary.startDate, toApiDate(paidOn), actualPaid ? Number(actualPaid) : undefined); onMessage(t('success')); } catch (error) { onMessage(error instanceof Error ? error.message : t('error')); } };
  const columnLabel = (column: string) => ({ taskId: t('taskId'), taskTitle: t('taskTitle'), ordinaryMinutes: t('ordinary'), overtimeMinutes: t('overtime'), totalMinutes: t('totalTime'), estimatedPay: t('estimatedPay'), date: t('date'), kind: t('kind'), minutes: t('duration'), note: t('note'), reported: t('status') }[column] ?? column);
  return <Stack spacing={3}>
    <Card><CardContent><Stack direction={{ xs: 'column', md: 'row' }} spacing={2} alignItems={{ md: 'center' }}><Select value={kind} onChange={(event) => setKind(event.target.value as ReportKind)}><MenuItem value="Summary">{t('summary')}</MenuItem><MenuItem value="Detailed">{t('detailed')}</MenuItem><MenuItem value="Unreported">{t('pending')}</MenuItem></Select><Button variant="contained" onClick={generate}>{t('generate')}</Button><Button component="a" href={csvUrl(company.id, summary.startDate, summary.endDate, kind)}>{t('exportCsv')}</Button><Typography flexGrow={1}>{formatDisplayDate(summary.startDate)} — {formatDisplayDate(summary.endDate)}</Typography></Stack></CardContent></Card>
    {report && <Card><CardContent><Typography variant="h6">{report.title}</Typography><Typography color="text.secondary" mb={2}>{t('total')}: {formatDuration(report.totalMinutes)} · {formatMoney(report.totalEstimatedPay)}</Typography><Box overflow="auto"><table><thead><tr>{report.columns.map((column) => <th key={column}>{columnLabel(column)}</th>)}</tr></thead><tbody>{report.rows.map((row, index) => <tr key={index}>{report.columns.map((column) => <td key={column}>{row.values[column]}</td>)}</tr>)}</tbody></table></Box></CardContent></Card>}
    <Card><CardContent><Typography variant="h6" mb={2}>{t('settle')}</Typography><Stack direction={{ xs: 'column', md: 'row' }} spacing={2}><TextField label={t('actualPaid')} type="number" value={actualPaid} onChange={(event) => setActualPaid(event.target.value)} /><DatePicker label={t('paidOn')} value={paidOn} onChange={(value) => value && setPaidOn(value)} /><Button color="success" variant="contained" onClick={settle}>{t('close')}</Button></Stack></CardContent></Card>
  </Stack>;
}

function SettingsView({ company, onRefresh, onMessage, t }: { company: Company; onRefresh: () => Promise<void>; onMessage: (message: string) => void; t: (key: string) => string }) {
  const [name, setName] = useState(company.name);
  const [startDay, setStartDay] = useState(`${company.reportingPeriodStartDay}`);
  const [usesExternal, setUsesExternal] = useState(company.usesExternalReporting);
  const [externalLabel, setExternalLabel] = useState(company.externalReportingLabel ?? '');
  const [rate, setRate] = useState(`${company.rate?.ordinaryHourlyRate ?? 0}`);
  const [multiplier, setMultiplier] = useState(`${company.rate?.overtimeMultiplier ?? 1.4}`);
  useEffect(() => { setName(company.name); setStartDay(`${company.reportingPeriodStartDay}`); setUsesExternal(company.usesExternalReporting); setExternalLabel(company.externalReportingLabel ?? ''); setRate(`${company.rate?.ordinaryHourlyRate ?? 0}`); setMultiplier(`${company.rate?.overtimeMultiplier ?? 1.4}`); }, [company]);
  const saveCompany = async () => { try { await api.updateCompany(company.id, { name, reportingPeriodStartDay: Number(startDay), usesExternalReporting: usesExternal, externalReportingLabel: externalLabel || undefined, isActive: company.isActive }); await onRefresh(); onMessage(t('success')); } catch (error) { onMessage(error instanceof Error ? error.message : t('error')); } };
  const saveRate = async () => { try { await api.setRate(company.id, Number(rate), Number(multiplier)); await onRefresh(); onMessage(t('success')); } catch (error) { onMessage(error instanceof Error ? error.message : t('error')); } };
  return <Stack spacing={3}><Card><CardContent><Typography variant="h6" mb={2}>{t('company')}</Typography><Stack spacing={2}><TextField label={t('company')} value={name} onChange={(event) => setName(event.target.value)} /><TextField label={t('periodStartDay')} type="number" value={startDay} onChange={(event) => setStartDay(event.target.value)} inputProps={{ min: 1, max: 31 }} /><FormControlLabel control={<Checkbox checked={usesExternal} onChange={(event) => setUsesExternal(event.target.checked)} />} label={t('externalReporting')} /><TextField label={t('externalLabel')} value={externalLabel} onChange={(event) => setExternalLabel(event.target.value)} disabled={!usesExternal} /><Button variant="contained" onClick={saveCompany}>{t('save')}</Button></Stack></CardContent></Card><Card><CardContent><Typography variant="h6" mb={2}>{t('rate')}</Typography><Stack direction={{ xs: 'column', md: 'row' }} spacing={2}><TextField label={t('rate')} type="number" value={rate} onChange={(event) => setRate(event.target.value)} /><TextField label={t('multiplier')} type="number" inputProps={{ step: 0.01 }} value={multiplier} onChange={(event) => setMultiplier(event.target.value)} /><Button variant="contained" onClick={saveRate}>{t('saveRate')}</Button></Stack></CardContent></Card></Stack>;
}

export default App;

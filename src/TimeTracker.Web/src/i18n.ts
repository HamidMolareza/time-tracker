import i18n from 'i18next';
import { initReactI18next } from 'react-i18next';

const resources = {
  fa: {
    translation: {
      appName: 'ثبت ساعت شخصی', dashboard: 'داشبورد', worklogs: 'ثبت‌ها', reports: 'گزارش‌ها', settings: 'تنظیمات',
      currentPeriod: 'دوره جاری', totalTime: 'کل زمان', ordinary: 'عادی', overtime: 'اضافه‌کار', estimatedPay: 'دستمزد تخمینی',
      unreported: 'گزارش‌نشده', addWorklog: 'ثبت ساعت', company: 'شرکت', date: 'تاریخ', taskTitle: 'عنوان تسک', taskId: 'شناسه تسک',
      duration: 'مدت (دقیقه)', note: 'توضیح', save: 'ذخیره', delete: 'حذف', markReported: 'علامت‌گذاری گزارش‌شده', reportReference: 'مرجع گزارش / Jira',
      summary: 'خلاصه', detailed: 'تفصیلی', pending: 'گزارش‌نشده‌ها', exportCsv: 'دریافت CSV', generate: 'ساخت گزارش',
      rate: 'نرخ ساعتی', multiplier: 'ضریب اضافه‌کار', saveRate: 'ذخیره نرخ', periodStartDay: 'روز شروع دوره', externalReporting: 'گزارش خارجی',
      externalLabel: 'نام سامانه خارجی', language: 'زبان', settle: 'ثبت پرداخت و بستن دوره', actualPaid: 'مبلغ واقعی دریافت‌شده', paidOn: 'تاریخ پرداخت',
      loading: 'در حال دریافت...', empty: 'موردی ثبت نشده است', normal: 'عادی', error: 'خطا', refresh: 'به‌روزرسانی', toman: 'تومان', allCompanies: 'همه شرکت‌ها', selectCompany: 'برای این بخش یک شرکت را انتخاب کنید', receivedPay: 'مبلغ دریافت‌شده',
      kind: 'نوع', status: 'وضعیت', action: 'عملیات', total: 'جمع', close: 'بستن', success: 'عملیات با موفقیت انجام شد'
    }
  },
  en: {
    translation: {
      appName: 'Personal Time Tracker', dashboard: 'Dashboard', worklogs: 'Worklogs', reports: 'Reports', settings: 'Settings',
      currentPeriod: 'Current period', totalTime: 'Total time', ordinary: 'Ordinary', overtime: 'Overtime', estimatedPay: 'Estimated pay',
      unreported: 'Unreported', addWorklog: 'Add worklog', company: 'Company', date: 'Date', taskTitle: 'Task title', taskId: 'Task ID',
      duration: 'Duration (minutes)', note: 'Note', save: 'Save', delete: 'Delete', markReported: 'Mark reported', reportReference: 'Report / Jira reference',
      summary: 'Summary', detailed: 'Detailed', pending: 'Unreported', exportCsv: 'Download CSV', generate: 'Generate report',
      rate: 'Hourly rate', multiplier: 'Overtime multiplier', saveRate: 'Save rate', periodStartDay: 'Period start day', externalReporting: 'External reporting',
      externalLabel: 'External system', language: 'Language', settle: 'Record payment and settle', actualPaid: 'Actual paid amount', paidOn: 'Payment date',
      loading: 'Loading...', empty: 'No entries yet', normal: 'Ordinary', error: 'Error', refresh: 'Refresh', toman: 'toman', allCompanies: 'All companies', selectCompany: 'Choose a company for this section', receivedPay: 'Received pay',
      kind: 'Kind', status: 'Status', action: 'Actions', total: 'Total', close: 'Close', success: 'Completed successfully'
    }
  }
} as const;

i18n.use(initReactI18next).init({
  resources,
  lng: localStorage.getItem('time-tracker-language') ?? 'fa',
  fallbackLng: 'en',
  interpolation: { escapeValue: false }
});

export default i18n;

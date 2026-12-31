import { useEffect, useState, useCallback } from 'react';
import { Database, Ticket as TicketIcon, Copy, Check } from 'lucide-react';
import { api } from '../api';
import { StatusPill } from '../components/Badges';

interface Stats {
  total: number;
  new: number;
  assigned: number;
  inProgress: number;
  resolved: number;
  closed: number;
  failed: number;
}

interface AuditLog {
  id: string;
  ticketId: string;
  eventName: string;
  payload: string;
  occurredAtUtc: string;
}

export default function AdminDashboard() {
  const [stats, setStats] = useState<Stats | null>(null);
  const [auditLogs, setAuditLogs] = useState<AuditLog[]>([]);
  const [lastUpdated, setLastUpdated] = useState('');
  const [copiedId, setCopiedId] = useState<string | null>(null);

  const loadData = useCallback(async () => {
    try {
      const [statsRes, auditRes] = await Promise.all([
        api.get<Stats>('/api/admin/stats'),
        api.get<AuditLog[]>('/api/admin/audit-logs'),
      ]);
      setStats(statsRes.data);
      setAuditLogs(auditRes.data);
      setLastUpdated(new Date().toLocaleTimeString());
    } catch (err) {
      console.error(err);
    }
  }, []);

  useEffect(() => {
    loadData();
    const timer = setInterval(loadData, 5000);
    return () => clearInterval(timer);
  }, [loadData]);

  const handleCopy = (id: string) => {
    navigator.clipboard?.writeText(id);
    setCopiedId(id);
    setTimeout(() => setCopiedId(null), 1500);
  };

  if (!stats) return <p className="text-sm text-[#64748B]">Loading dashboard...</p>;

  return (
    <div className="space-y-6">
      <div className="bg-[#FFFFFF] border border-[#E2E8F0] rounded-[12px] p-6 shadow-sm space-y-5">
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-2">
          <div>
            <h1 className="text-2xl font-bold tracking-tight text-[#0F172A]">Admin Tickets Dashboard</h1>
            <p className="text-sm text-[#64748B] mt-0.5">Live operational telemetry across all ticket states.</p>
          </div>
          <div className="inline-flex items-center gap-2 px-3 py-1.5 rounded-[24px] bg-[#F8FAFC] border border-[#E2E8F0] text-xs font-medium text-[#64748B] self-start sm:self-auto">
            <span className="w-2 h-2 rounded-full bg-emerald-500 animate-pulse" />
            Auto-refreshes every 5s • Last: {lastUpdated}
          </div>
        </div>

        <div className="grid grid-cols-1 lg:grid-cols-12 gap-4">
          <div className="lg:col-span-3 rounded-[12px] p-5 bg-[#EFF6FF] border border-[#BFDBFE] flex flex-col justify-between">
            <div className="flex items-center justify-between">
              <span className="text-xs font-semibold uppercase tracking-wider text-[#1D4ED8]">Total</span>
              <TicketIcon className="w-4 h-4 text-[#2563EB]" />
            </div>
            <div className="mt-4">
              <div className="text-4xl font-bold tracking-tight text-[#0F172A]">{stats.total}</div>
              <div className="text-xs text-[#1D4ED8]/80 mt-1 font-medium">All time tickets</div>
            </div>
          </div>

          <div className="lg:col-span-9 grid grid-cols-2 sm:grid-cols-3 gap-4">
            {[
              { label: 'New', value: stats.new, bg: 'bg-[#F8FAFC]', border: 'border-[#E2E8F0]', accent: 'text-[#2563EB]' },
              { label: 'Assigned', value: stats.assigned, bg: 'bg-[#FFFBEB]', border: 'border-[#FDE68A]', accent: 'text-[#B45309]' },
              { label: 'In Progress', value: stats.inProgress, bg: 'bg-[#F5F3FF]', border: 'border-[#DDD6FE]', accent: 'text-[#6D28D9]' },
              { label: 'Resolved', value: stats.resolved, bg: 'bg-[#ECFDF5]', border: 'border-[#A7F3D0]', accent: 'text-[#047857]' },
              { label: 'Closed', value: stats.closed, bg: 'bg-[#F1F5F9]', border: 'border-[#CBD5E1]', accent: 'text-[#475569]' },
              { label: 'Failed', value: stats.failed, bg: 'bg-[#FEF2F2]', border: 'border-[#FECACA]', accent: 'text-[#B91C1C]' },
            ].map(kpi => (
              <div
                key={kpi.label}
                className={`${kpi.bg} border ${kpi.border} rounded-[12px] p-4 flex flex-col justify-between transition hover:shadow-sm`}
              >
                <span className={`text-xs font-semibold uppercase tracking-wider ${kpi.accent}`}>{kpi.label}</span>
                <div className="text-3xl font-bold tracking-tight text-[#0F172A] mt-3">{kpi.value}</div>
              </div>
            ))}
          </div>
        </div>
      </div>

      <div className="bg-[#FFFFFF] border border-[#E2E8F0] rounded-[12px] shadow-sm overflow-hidden">
        <div className="p-5 border-b border-[#E2E8F0] flex items-center justify-between">
          <div className="flex items-center gap-2.5">
            <Database className="w-4 h-4 text-[#2563EB]" />
            <h2 className="text-base font-bold text-[#0F172A]">Recent Audit Logs (PostgreSQL)</h2>
          </div>
          <span className="text-xs font-mono text-[#64748B]" style={{ fontFamily: "'JetBrains Mono', monospace" }}>
            smartopsdb.audit_logs
          </span>
        </div>

        <div className="overflow-x-auto">
          <table className="w-full text-left border-collapse">
            <thead>
              <tr className="bg-[#F8FAFC] border-b border-[#E2E8F0] text-xs font-semibold text-[#64748B] uppercase tracking-wider">
                <th className="py-3 px-5">Time</th>
                <th className="py-3 px-5">Event</th>
                <th className="py-3 px-5">Ticket ID</th>
                <th className="py-3 px-5">Payload</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-[#E2E8F0] text-xs">
              {auditLogs.length === 0 ? (
                <tr>
                  <td colSpan={4} className="py-10 text-center text-[#64748B]">
                    No audit logs yet. Create or update a ticket.
                  </td>
                </tr>
              ) : (
                auditLogs.map(log => (
                  <tr key={log.id} className="hover:bg-[#F8FAFC] transition-colors">
                    <td className="py-3.5 px-5 text-[#475569] whitespace-nowrap">
                      {new Date(log.occurredAtUtc).toLocaleString()}
                    </td>
                    <td className="py-3.5 px-5 whitespace-nowrap">
                      <StatusPill status={log.eventName} />
                    </td>
                    <td className="py-3.5 px-5 whitespace-nowrap">
                      <button
                        onClick={() => handleCopy(log.ticketId)}
                        className="inline-flex items-center gap-1.5 text-[#0F172A] hover:text-[#2563EB] transition cursor-pointer"
                        style={{ fontFamily: "'JetBrains Mono', monospace" }}
                        title="Copy Ticket ID"
                      >
                        <span>{log.ticketId}</span>
                        {copiedId === log.ticketId ? (
                          <Check className="w-3 h-3 text-emerald-600" />
                        ) : (
                          <Copy className="w-3 h-3 text-[#94A3B8]" />
                        )}
                      </button>
                    </td>
                    <td className="py-3.5 px-5">
                      <code
                        className="block max-w-md truncate bg-[#F8FAFC] border border-[#E2E8F0] px-2.5 py-1 rounded-[6px] text-[#334155]"
                        style={{ fontFamily: "'JetBrains Mono', monospace" }}
                        title={log.payload}
                      >
                        {log.payload}
                      </code>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}
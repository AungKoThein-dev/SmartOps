import { useEffect, useState, useCallback } from 'react';
import { useParams, Link } from 'react-router-dom';
import { ArrowLeft, Copy, Check } from 'lucide-react';
import { api } from '../api';
import type { Ticket } from '../api';
import { StatusPill, PriorityBadge } from '../components/Badges';

export default function TicketDetail() {
  const { id } = useParams<{ id: string }>();
  const [ticket, setTicket] = useState<Ticket | null>(null);
  const [loading, setLoading] = useState(true);
  const [busy, setBusy] = useState(false);
  const [copied, setCopied] = useState(false);

  const load = useCallback(() => {
    if (!id) return;
    api.get<Ticket>(`/api/tickets/${id}`)
      .then(res => setTicket(res.data))
      .catch(err => console.error(err))
      .finally(() => setLoading(false));
  }, [id]);

  useEffect(() => { load(); }, [load]);

  const action = async (path: string, body?: unknown) => {
    setBusy(true);
    try {
      await api.post(`/api/tickets/${id}/${path}`, body ?? {});
      load();
    } catch (err: any) {
      alert(err?.response?.data?.error ?? 'Action failed');
    } finally {
      setBusy(false);
    }
  };

  const copyId = () => {
    if (!ticket) return;
    navigator.clipboard?.writeText(ticket.id);
    setCopied(true);
    setTimeout(() => setCopied(false), 1500);
  };

  if (loading) return <p className="text-sm text-[#64748B]">Loading ticket...</p>;
  if (!ticket) return <p className="text-sm text-[#B91C1C]">Ticket not found.</p>;

  return (
    <div className="max-w-3xl mx-auto space-y-5">
      <Link to="/" className="inline-flex items-center gap-1.5 text-sm font-medium text-[#64748B] hover:text-[#0F172A] transition">
        <ArrowLeft className="w-4 h-4" />
        Back to Tickets
      </Link>

      <div className="bg-[#FFFFFF] border border-[#E2E8F0] rounded-[12px] p-6 sm:p-8 shadow-sm space-y-5">
        <div className="flex flex-col sm:flex-row sm:items-start justify-between gap-4">
          <div>
            <div className="flex items-center gap-2 mb-2">
              <StatusPill status={ticket.status} />
              <PriorityBadge priority={ticket.priority ?? 'Medium'} />
              <span className="text-xs text-[#64748B] bg-[#F8FAFC] border border-[#E2E8F0] px-2.5 py-0.5 rounded-[6px]">
                {ticket.category ?? 'Operations'}
              </span>
            </div>
            <h1 className="text-2xl font-bold tracking-tight text-[#0F172A]">{ticket.title}</h1>
          </div>
          <button
            onClick={copyId}
            className="inline-flex items-center gap-1.5 text-xs font-mono text-[#64748B] hover:text-[#0F172A] bg-[#F8FAFC] border border-[#E2E8F0] px-2.5 py-1.5 rounded-[8px] transition self-start"
            style={{ fontFamily: "'JetBrains Mono', monospace" }}
          >
            {ticket.id.slice(0, 8)}...
            {copied ? <Check className="w-3.5 h-3.5 text-emerald-600" /> : <Copy className="w-3.5 h-3.5" />}
          </button>
        </div>

        <p className="text-sm text-[#475569] leading-relaxed bg-[#F8FAFC] p-4 rounded-[8px] border border-[#E2E8F0]">
          {ticket.description || 'No description provided.'}
        </p>

        {ticket.failureReason && (
          <div className="text-sm text-[#B91C1C] bg-[#FEF2F2] border border-[#FECACA] rounded-[8px] p-3.5">
            <strong>Failure reason:</strong> {ticket.failureReason}
          </div>
        )}

        <div className="grid grid-cols-2 sm:grid-cols-3 gap-4 text-xs pt-2 border-t border-[#E2E8F0]">
          <div>
            <div className="text-[#64748B]">Created</div>
            <div className="text-[#0F172A] font-medium mt-0.5">{new Date(ticket.createdAtUtc).toLocaleString()}</div>
          </div>
          <div>
            <div className="text-[#64748B]">Updated</div>
            <div className="text-[#0F172A] font-medium mt-0.5">{new Date(ticket.updatedAtUtc).toLocaleString()}</div>
          </div>
          <div>
            <div className="text-[#64748B]">Technician</div>
            <div className="text-[#0F172A] font-medium mt-0.5 font-mono truncate">
              {ticket.assignedTechnicianId ?? 'Unassigned'}
            </div>
          </div>
        </div>

        <div className="flex flex-wrap gap-2 pt-3 border-t border-[#E2E8F0]">
          {ticket.status === 'New' && (
            <button
              disabled={busy}
              className="px-4 py-2 text-sm font-medium text-white bg-[#2563EB] hover:bg-[#1D4ED8] disabled:opacity-60 rounded-[8px] transition cursor-pointer"
              onClick={() => action('assign', { technicianId: '11111111-1111-1111-1111-111111111111' })}
            >
              Assign Technician
            </button>
          )}
          {ticket.status === 'Assigned' && (
            <button
              disabled={busy}
              className="px-4 py-2 text-sm font-medium text-white bg-[#2563EB] hover:bg-[#1D4ED8] disabled:opacity-60 rounded-[8px] transition cursor-pointer"
              onClick={() => action('start')}
            >
              Start Work
            </button>
          )}
          {ticket.status === 'InProgress' && (
            <button
              disabled={busy}
              className="px-4 py-2 text-sm font-medium text-white bg-[#2563EB] hover:bg-[#1D4ED8] disabled:opacity-60 rounded-[8px] transition cursor-pointer"
              onClick={() => action('resolve')}
            >
              Resolve
            </button>
          )}
          {ticket.status === 'Resolved' && (
            <button
              disabled={busy}
              className="px-4 py-2 text-sm font-medium text-white bg-[#2563EB] hover:bg-[#1D4ED8] disabled:opacity-60 rounded-[8px] transition cursor-pointer"
              onClick={() => action('close')}
            >
              Close Ticket
            </button>
          )}
          {ticket.status !== 'Closed' && (
            <button
              disabled={busy}
              className="px-4 py-2 text-sm font-medium text-[#B91C1C] bg-[#FEF2F2] hover:bg-[#FECACA] border border-[#FECACA] disabled:opacity-60 rounded-[8px] transition cursor-pointer"
              onClick={() => action('fail', { reason: 'Manual failure' })}
            >
              Mark Failed
            </button>
          )}
          {ticket.status === 'Failed' && (
            <button
              disabled={busy}
              className="px-4 py-2 text-sm font-medium text-white bg-[#2563EB] hover:bg-[#1D4ED8] disabled:opacity-60 rounded-[8px] transition cursor-pointer"
              onClick={() => action('retry')}
            >
              Retry
            </button>
          )}
        </div>
      </div>
    </div>
  );
}
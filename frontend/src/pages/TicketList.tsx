import { useEffect, useState, useMemo, useCallback } from 'react';
import { Link } from 'react-router-dom';
import { Plus, Search, RefreshCw, ChevronRight } from 'lucide-react';
import { api } from '../api';
import type { Ticket } from '../api';
import { StatusPill, PriorityBadge } from '../components/Badges';
import { useAuth } from '../auth';

export default function TicketList() {
  const { user } = useAuth();
  const [tickets, setTickets] = useState<Ticket[]>([]);
  const [statusFilter, setStatusFilter] = useState('All');
  const [searchQuery, setSearchQuery] = useState('');
  const [loading, setLoading] = useState(true);
  const [isRefreshing, setIsRefreshing] = useState(false);

  const load = useCallback((silent = false) => {
    if (silent) setIsRefreshing(true);
    else setLoading(true);
    api.get<Ticket[]>('/api/tickets')
      .then(res => setTickets(res.data))
      .catch(err => console.error(err))
      .finally(() => {
        setLoading(false);
        if (silent) setTimeout(() => setIsRefreshing(false), 350);
      });
  }, []);

  useEffect(() => { load(); }, [load]);

  const filteredTickets = useMemo(() => {
    return tickets.filter(t => {
      const matchesStatus = statusFilter === 'All' || t.status === statusFilter;
      const q = searchQuery.toLowerCase();
      const matchesSearch =
        t.title.toLowerCase().includes(q) ||
        (t.category ?? '').toLowerCase().includes(q) ||
        t.id.toLowerCase().includes(q);
      return matchesStatus && matchesSearch;
    });
  }, [tickets, statusFilter, searchQuery]);

  return (
    <div className="space-y-5">
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
        <div>
          <h1 className="text-2xl font-bold tracking-tight text-[#0F172A]">Tickets</h1>
          <p className="text-sm text-[#64748B] mt-0.5">
            {user?.role === 'Admin'
              ? 'Manage and triage all operational tickets across the platform.'
              : 'View your submitted tickets and report new operational issues.'}
          </p>
        </div>
        <div className="flex items-center gap-2.5">
          <button
            onClick={() => load(true)}
            className="inline-flex items-center gap-1.5 px-3.5 py-2 text-sm font-medium text-[#0F172A] bg-[#FFFFFF] hover:bg-[#F8FAFC] border border-[#E2E8F0] rounded-[8px] transition cursor-pointer"
          >
            <RefreshCw className={`w-4 h-4 text-[#64748B] ${isRefreshing ? 'animate-spin' : ''}`} />
            Refresh
          </button>
          <Link
            to="/tickets/new"
            className="inline-flex items-center gap-1.5 px-4 py-2 text-sm font-medium text-white bg-[#2563EB] hover:bg-[#1D4ED8] rounded-[8px] shadow-sm transition"
          >
            <Plus className="w-4 h-4" />
            Create Ticket
          </Link>
        </div>
      </div>

      <div className="bg-[#FFFFFF] border border-[#E2E8F0] rounded-[12px] shadow-sm overflow-hidden">
        <div className="p-4 border-b border-[#E2E8F0] flex flex-col lg:flex-row lg:items-center justify-between gap-4">
          <div className="flex items-center gap-1 overflow-x-auto pb-1 lg:pb-0">
            {['All', 'New', 'Assigned', 'InProgress', 'Resolved', 'Closed', 'Failed'].map(tab => (
              <button
                key={tab}
                onClick={() => setStatusFilter(tab)}
                className={`px-3 py-1.5 rounded-[8px] text-xs font-medium whitespace-nowrap transition cursor-pointer ${
                  statusFilter === tab
                    ? 'bg-[#0F172A] text-white'
                    : 'text-[#64748B] hover:bg-[#F1F5F9] hover:text-[#0F172A]'
                }`}
              >
                {tab === 'InProgress' ? 'In Progress' : tab}
              </button>
            ))}
          </div>
          <div className="relative w-full lg:w-72">
            <Search className="w-4 h-4 text-[#64748B] absolute left-3 top-1/2 -translate-y-1/2" />
            <input
              type="text"
              value={searchQuery}
              onChange={e => setSearchQuery(e.target.value)}
              placeholder="Search title, category, or ID..."
              className="w-full pl-9 pr-3 py-2 text-sm bg-[#F8FAFC] border border-[#E2E8F0] rounded-[8px] text-[#0F172A] placeholder:text-[#94A3B8] focus:bg-white focus:outline-none focus:ring-2 focus:ring-[#2563EB]/20 focus:border-[#2563EB] transition"
            />
          </div>
        </div>

        <div className="overflow-x-auto">
          {loading ? (
            <p className="p-8 text-center text-sm text-[#64748B]">Loading tickets...</p>
          ) : (
            <table className="w-full text-left border-collapse">
              <thead>
                <tr className="bg-[#F8FAFC] border-b border-[#E2E8F0] text-xs font-semibold text-[#64748B] uppercase tracking-wider">
                  <th className="py-3 px-5">Title</th>
                  <th className="py-3 px-5">Status</th>
                  <th className="py-3 px-5">Priority</th>
                  <th className="py-3 px-5">Created</th>
                  <th className="py-3 px-5 text-right">Action</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-[#E2E8F0] text-sm">
                {filteredTickets.length === 0 ? (
                  <tr>
                    <td colSpan={5} className="py-12 text-center text-[#64748B]">
                      No tickets match your current filter criteria.
                    </td>
                  </tr>
                ) : (
                  filteredTickets.map(ticket => (
                    <tr key={ticket.id} className="hover:bg-[#F8FAFC] transition-colors group">
                      <td className="py-3.5 px-5">
                        <div className="font-medium text-[#0F172A]">{ticket.title}</div>
                        <div className="text-xs text-[#64748B] mt-0.5 flex items-center gap-2">
                          <span>{ticket.category ?? 'Operations'}</span>
                          <span>•</span>
                          <span style={{ fontFamily: "'JetBrains Mono', monospace" }} className="text-[11px]">
                            {ticket.id.slice(0, 8)}
                          </span>
                        </div>
                      </td>
                      <td className="py-3.5 px-5 whitespace-nowrap">
                        <StatusPill status={ticket.status} />
                      </td>
                      <td className="py-3.5 px-5 whitespace-nowrap">
                        <PriorityBadge priority={ticket.priority ?? 'Medium'} />
                      </td>
                      <td className="py-3.5 px-5 text-[#64748B] whitespace-nowrap text-xs">
                        {new Date(ticket.createdAtUtc).toLocaleString()}
                      </td>
                      <td className="py-3.5 px-5 text-right whitespace-nowrap">
                        <Link
                          to={`/tickets/${ticket.id}`}
                          className="inline-flex items-center gap-1 px-3 py-1.5 text-xs font-medium text-[#0F172A] bg-white hover:bg-[#EFF6FF] hover:text-[#2563EB] hover:border-[#BFDBFE] border border-[#E2E8F0] rounded-[8px] transition"
                        >
                          Open
                          <ChevronRight className="w-3.5 h-3.5" />
                        </Link>
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          )}
        </div>
      </div>
    </div>
  );
}
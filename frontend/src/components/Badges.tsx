export function StatusPill({ status }: { status: string }) {
  const styles: Record<string, string> = {
    New: 'bg-[#EFF6FF] text-[#1D4ED8] border-[#BFDBFE]',
    Assigned: 'bg-[#FFFBEB] text-[#B45309] border-[#FDE68A]',
    InProgress: 'bg-[#F5F3FF] text-[#6D28D9] border-[#DDD6FE]',
    'In Progress': 'bg-[#F5F3FF] text-[#6D28D9] border-[#DDD6FE]',
    Resolved: 'bg-[#ECFDF5] text-[#047857] border-[#A7F3D0]',
    Closed: 'bg-[#F1F5F9] text-[#475569] border-[#CBD5E1]',
    Failed: 'bg-[#FEF2F2] text-[#B91C1C] border-[#FECACA]',
    Healthy: 'bg-[#ECFDF5] text-[#047857] border-[#A7F3D0]',
    Running: 'bg-[#ECFDF5] text-[#047857] border-[#A7F3D0]',
    TicketAssigned: 'bg-[#EFF6FF] text-[#1D4ED8] border-[#BFDBFE]',
    TicketStarted: 'bg-[#F5F3FF] text-[#6D28D9] border-[#DDD6FE]',
    TicketResolved: 'bg-[#ECFDF5] text-[#047857] border-[#A7F3D0]',
    TicketClosed: 'bg-[#F1F5F9] text-[#475569] border-[#CBD5E1]',
    TicketFailed: 'bg-[#FEF2F2] text-[#B91C1C] border-[#FECACA]',
    TicketRetried: 'bg-[#FFFBEB] text-[#B45309] border-[#FDE68A]',
    TicketCreated: 'bg-[#F5F3FF] text-[#6D28D9] border-[#DDD6FE]',
  };

  const isGlowingGreen = status === 'Healthy' || status === 'Running';

  return (
    <span
      className={`inline-flex items-center gap-1.5 px-2.5 py-0.5 rounded-[24px] text-xs font-medium border ${
        styles[status] || styles.Closed
      }`}
    >
      {isGlowingGreen && (
        <span className="relative flex h-2 w-2">
          <span className="animate-ping absolute inline-flex h-full w-full rounded-full bg-emerald-400 opacity-75" />
          <span className="relative inline-flex rounded-full h-2 w-2 bg-emerald-500" />
        </span>
      )}
      {status}
    </span>
  );
}

export function PriorityBadge({ priority }: { priority: string }) {
  const styles: Record<string, string> = {
    High: 'text-[#DC2626] bg-[#FEF2F2]',
    Medium: 'text-[#D97706] bg-[#FFFBEB]',
    Low: 'text-[#64748B] bg-[#F1F5F9]',
  };
  return (
    <span className={`inline-flex items-center px-2 py-0.5 rounded-[6px] text-xs font-medium ${styles[priority] || styles.Low}`}>
      {priority}
    </span>
  );
}
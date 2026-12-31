import { useEffect, useState, useCallback } from 'react';
import { Database, Server, Activity, Bell, FileText, Cpu, CheckCircle2 } from 'lucide-react';
import { api } from '../api';
import { StatusPill } from '../components/Badges';

interface HealthCheck {
  status: string;
  queue?: string;
}

interface Health {
  postgres: HealthCheck;
  redis: HealthCheck;
  rabbitmq: HealthCheck;
  workers: {
    notification: HealthCheck;
    audit: HealthCheck;
    ai: HealthCheck;
  };
}

export default function SystemHealth() {
  const [health, setHealth] = useState<Health | null>(null);
  const [lastUpdated, setLastUpdated] = useState('');

  const loadData = useCallback(async () => {
    try {
      const res = await api.get<Health>('/api/admin/health');
      setHealth(res.data);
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

  if (!health) return <p className="text-sm text-[#64748B]">Loading health...</p>;

  const components = [
    { name: 'PostgreSQL', status: health.postgres.status, detail: 'smartopsdb', icon: Database },
    { name: 'Redis', status: health.redis.status, detail: 'Cache', icon: Server },
    { name: 'RabbitMQ', status: health.rabbitmq.status, detail: 'Exchange: smartops.events', icon: Activity },
    { name: 'Notification Worker', status: health.workers.notification.status, detail: health.workers.notification.queue ?? 'notification.ticket-events', icon: Bell },
    { name: 'Audit Worker', status: health.workers.audit.status, detail: health.workers.audit.queue ?? 'audit.ticket-events', icon: FileText },
    { name: 'AI Worker (Stub)', status: health.workers.ai.status, detail: health.workers.ai.queue ?? 'ai.ticket-events', icon: Cpu },
  ];

  return (
    <div className="space-y-5">
      <div className="bg-[#FFFFFF] border border-[#E2E8F0] rounded-[12px] shadow-sm overflow-hidden">
        <div className="p-6 border-b border-[#E2E8F0] flex flex-col sm:flex-row sm:items-center justify-between gap-3">
          <div>
            <h1 className="text-2xl font-bold tracking-tight text-[#0F172A]">Infrastructure &amp; Worker Health</h1>
            <p className="text-sm text-[#64748B] mt-0.5">
              Real-time status of core databases, message brokers, and background consumers.
            </p>
          </div>
          <div className="inline-flex items-center gap-2 px-3 py-1.5 rounded-[24px] bg-[#ECFDF5] border border-[#A7F3D0] text-xs font-medium text-[#047857] self-start sm:self-auto">
            <CheckCircle2 className="w-3.5 h-3.5" />
            All Systems Operational • Last: {lastUpdated}
          </div>
        </div>

        <div className="overflow-x-auto">
          <table className="w-full text-left border-collapse">
            <thead>
              <tr className="bg-[#F8FAFC] border-b border-[#E2E8F0] text-xs font-semibold text-[#64748B] uppercase tracking-wider">
                <th className="py-3.5 px-6">Component</th>
                <th className="py-3.5 px-6">Status</th>
                <th className="py-3.5 px-6">Queue / Details</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-[#E2E8F0] text-sm">
              {components.map(comp => {
                const Icon = comp.icon;
                return (
                  <tr key={comp.name} className="hover:bg-[#F8FAFC] transition-colors">
                    <td className="py-4 px-6">
                      <div className="flex items-center gap-3">
                        <div className="w-8 h-8 rounded-[8px] bg-[#F1F5F9] border border-[#E2E8F0] flex items-center justify-center text-[#0F172A]">
                          <Icon className="w-4 h-4" />
                        </div>
                        <span className="font-medium text-[#0F172A]">{comp.name}</span>
                      </div>
                    </td>
                    <td className="py-4 px-6 whitespace-nowrap">
                      <StatusPill status={comp.status} />
                    </td>
                    <td className="py-4 px-6">
                      <span
                        className="text-xs text-[#475569] bg-[#F8FAFC] px-2.5 py-1 rounded-[6px] border border-[#E2E8F0]"
                        style={{ fontFamily: "'JetBrains Mono', monospace" }}
                      >
                        {comp.detail}
                      </span>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}
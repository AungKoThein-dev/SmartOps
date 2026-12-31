import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { Lock, Mail, Sparkles } from 'lucide-react';
import { useAuth } from '../auth';

export default function Register() {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [role, setRole] = useState('Employee');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const { register, login } = useAuth();
  const navigate = useNavigate();

  const submit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setLoading(true);
    try {
      await register(email, password, role);
      await login(email, password);
      navigate('/');
    } catch (err: any) {
      const msg =
        err?.response?.data?.error ||
        err?.response?.data?.errors?.join(', ') ||
        err?.message ||
        'Registration failed.';
      setError(msg);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="min-h-screen w-full flex flex-col lg:flex-row bg-[#F8FAFC] text-[#0F172A]">
      <div className="hidden lg:flex lg:w-[46%] bg-[#0F172A] text-white p-12 flex-col justify-between relative overflow-hidden">
        <div className="absolute inset-0 bg-[radial-gradient(circle_at_top_right,#1E3A8A_0%,transparent_55%)] opacity-60 pointer-events-none" />
        <div className="relative z-10 flex items-center gap-3">
          <div className="w-9 h-9 rounded-[8px] bg-[#2563EB] flex items-center justify-center shadow-lg shadow-blue-900/40">
            <Sparkles className="w-5 h-5 text-white" />
          </div>
          <div>
            <div className="text-lg font-semibold tracking-tight leading-none">SmartOps</div>
            <div className="text-xs text-slate-400 mt-0.5">Operations Platform</div>
          </div>
        </div>

        <div className="relative z-10 max-w-md space-y-6">
          <h1 className="text-3xl font-bold tracking-tight leading-tight">
            Streamline incidents, automate workflows, and monitor cluster health.
          </h1>
          <p className="text-slate-300 text-sm leading-relaxed">
            Role-based operational ticketing powered by event-driven workers, real-time PostgreSQL audit trails, and RabbitMQ routing.
          </p>
        </div>

        <div className="relative z-10 flex items-center justify-between text-xs text-slate-400">
          <span>© 2027 SmartOps Platform</span>
          <span className="font-mono">v2.4.0-rc1</span>
        </div>
      </div>

      <div className="flex-1 flex flex-col items-center justify-center p-6 sm:p-12">
        <div className="w-full max-w-[420px]">
          <div className="bg-[#FFFFFF] border border-[#E2E8F0] rounded-[12px] p-8 shadow-sm">
            <h2 className="text-2xl font-bold tracking-tight text-[#0F172A]">Register</h2>
            <p className="text-sm text-[#64748B] mt-1.5 mb-6">
              Create a new account and select your platform role.
            </p>

            {error && (
              <p className="text-sm text-[#B91C1C] bg-[#FEF2F2] border border-[#FECACA] rounded-[8px] p-2.5 mb-4">
                {error}
              </p>
            )}

            <form onSubmit={submit} className="space-y-4">
              <div>
                <label className="block text-xs font-medium text-[#0F172A] mb-1.5">Email</label>
                <div className="relative">
                  <Mail className="w-4 h-4 text-[#64748B] absolute left-3 top-1/2 -translate-y-1/2" />
                  <input
                    type="email"
                    value={email}
                    onChange={e => setEmail(e.target.value)}
                    required
                    disabled={loading}
                    placeholder="name@company.com"
                    className="w-full pl-9 pr-3 py-2.5 text-sm bg-white border border-[#E2E8F0] rounded-[8px] text-[#0F172A] placeholder:text-[#94A3B8] focus:outline-none focus:ring-2 focus:ring-[#2563EB]/20 focus:border-[#2563EB] transition"
                  />
                </div>
              </div>

              <div>
                <label className="block text-xs font-medium text-[#0F172A] mb-1.5">Password (min 6 chars)</label>
                <div className="relative">
                  <Lock className="w-4 h-4 text-[#64748B] absolute left-3 top-1/2 -translate-y-1/2" />
                  <input
                    type="password"
                    value={password}
                    onChange={e => setPassword(e.target.value)}
                    minLength={6}
                    required
                    disabled={loading}
                    placeholder="Enter your password"
                    className="w-full pl-9 pr-3 py-2.5 text-sm bg-white border border-[#E2E8F0] rounded-[8px] text-[#0F172A] placeholder:text-[#94A3B8] focus:outline-none focus:ring-2 focus:ring-[#2563EB]/20 focus:border-[#2563EB] transition"
                  />
                </div>
              </div>

              <div>
                <label className="block text-xs font-medium text-[#0F172A] mb-1.5">Role</label>
                <select
                  value={role}
                  onChange={e => setRole(e.target.value)}
                  disabled={loading}
                  className="w-full px-3 py-2.5 text-sm bg-white border border-[#E2E8F0] rounded-[8px] text-[#0F172A] focus:outline-none focus:ring-2 focus:ring-[#2563EB]/20 focus:border-[#2563EB] transition"
                >
                  <option value="Employee">Employee</option>
                  <option value="Technician">Technician</option>
                  <option value="Admin">Admin</option>
                </select>
              </div>

              <div className="flex items-center gap-3 pt-2">
                <button
                  type="submit"
                  disabled={loading}
                  className="flex-1 bg-[#2563EB] hover:bg-[#1D4ED8] disabled:opacity-60 text-white text-sm font-medium py-2.5 px-4 rounded-[8px] transition shadow-sm cursor-pointer"
                >
                  {loading ? 'Registering...' : 'Register'}
                </button>
                <Link
                  to="/login"
                  className="bg-white hover:bg-[#F8FAFC] text-[#0F172A] border border-[#E2E8F0] text-sm font-medium py-2.5 px-4 rounded-[8px] transition text-center"
                >
                  Back to Login
                </Link>
              </div>
            </form>
          </div>
        </div>
      </div>
    </div>
  );
}
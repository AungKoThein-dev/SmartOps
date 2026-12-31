import type { ReactNode } from 'react';
import { Routes, Route, NavLink, Navigate, useNavigate, useLocation } from 'react-router-dom';
import { Ticket, LayoutDashboard, Activity, LogOut, Sparkles } from 'lucide-react';
import TicketList from './pages/TicketList';
import CreateTicket from './pages/CreateTicket';
import TicketDetail from './pages/TicketDetail';
import AdminDashboard from './pages/AdminDashboard';
import SystemHealth from './pages/SystemHealth';
import Login from './pages/Login';
import Register from './pages/Register';
import { useAuth } from './auth';

function RequireAuth({ children }: { children: ReactNode }) {
  const { user } = useAuth();
  if (!user) return <Navigate to="/login" replace />;
  return <>{children}</>;
}

function RequireAdmin({ children }: { children: ReactNode }) {
  const { user } = useAuth();
  if (!user) return <Navigate to="/login" replace />;
  if (user.role !== 'Admin') return <Navigate to="/" replace />;
  return <>{children}</>;
}

function AppShell({ children }: { children: ReactNode }) {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login', { replace: true });
  };

  const navItems = [
    { to: '/', label: 'Tickets', icon: Ticket, roles: ['Admin', 'Employee', 'Technician'] },
    { to: '/admin', label: 'Admin Dashboard', icon: LayoutDashboard, roles: ['Admin'] },
    { to: '/health', label: 'System Health', icon: Activity, roles: ['Admin'] },
  ];

  const visibleNav = user ? navItems.filter(item => item.roles.includes(user.role)) : [];

  return (
    <div className="min-h-screen flex bg-[#F8FAFC] text-[#0F172A]">
      {/* Sidebar */}
      <aside className="hidden md:flex md:w-[240px] md:flex-col md:fixed md:inset-y-0 bg-[#FFFFFF] border-r border-[#E2E8F0] z-20">
        <div className="h-[64px] px-5 flex items-center gap-2.5 border-b border-[#E2E8F0]">
          <div className="w-8 h-8 rounded-[8px] bg-[#2563EB] flex items-center justify-center shrink-0">
            <Sparkles className="w-4 h-4 text-white" />
          </div>
          <div className="min-w-0">
            <div className="text-sm font-bold tracking-tight text-[#0F172A] truncate">SmartOps</div>
            <div className="text-[11px] text-[#64748B] truncate">Operations Platform</div>
          </div>
        </div>

        <nav className="flex-1 px-3 py-4 space-y-1">
          <div className="px-3 mb-2 text-[11px] font-semibold uppercase tracking-wider text-[#64748B]">
            Workspace
          </div>
          {visibleNav.map(item => {
            const Icon = item.icon;
            return (
              <NavLink
                key={item.to}
                to={item.to}
                end={item.to === '/'}
                className={({ isActive }) =>
                  `w-full flex items-center gap-2.5 px-3 py-2 rounded-[8px] text-sm font-medium transition ${
                    isActive
                      ? 'bg-[#EFF6FF] text-[#2563EB]'
                      : 'text-[#64748B] hover:bg-[#F8FAFC] hover:text-[#0F172A]'
                  }`
                }
              >
                <Icon className="w-4 h-4 shrink-0" />
                <span>{item.label}</span>
              </NavLink>
            );
          })}
        </nav>

        {user && (
          <div className="p-3 border-t border-[#E2E8F0]">
            <div className="flex items-center gap-2.5 px-2.5 py-2 rounded-[8px] bg-[#F8FAFC] border border-[#E2E8F0]">
              <div className="w-7 h-7 rounded-full bg-[#2563EB] text-white text-xs font-semibold flex items-center justify-center shrink-0">
                {user.email[0]?.toUpperCase()}
              </div>
              <div className="min-w-0 flex-1">
                <div className="text-xs font-medium text-[#0F172A] truncate">{user.email}</div>
                <div className="text-[11px] text-[#64748B]">{user.role}</div>
              </div>
            </div>
          </div>
        )}
      </aside>

      {/* Main Content */}
      <div className="flex-1 md:pl-[240px] flex flex-col min-w-0">
        <header className="h-[64px] sticky top-0 z-10 bg-[#FFFFFF]/90 backdrop-blur-md border-b border-[#E2E8F0] px-4 sm:px-8 flex items-center justify-between gap-4">
          <span className="text-base font-semibold text-[#0F172A] truncate">SmartOps Operations</span>
          <button
            onClick={handleLogout}
            className="inline-flex items-center gap-1.5 px-3 py-1.5 text-xs font-medium text-[#64748B] hover:text-[#0F172A] bg-white border border-[#E2E8F0] hover:bg-[#F8FAFC] rounded-[8px] transition cursor-pointer"
          >
            <LogOut className="w-3.5 h-3.5" />
            <span>Logout</span>
          </button>
        </header>

        {/* Mobile Nav */}
        <div className="flex md:hidden items-center gap-2 px-4 py-2.5 bg-white border-b border-[#E2E8F0] overflow-x-auto">
          {visibleNav.map(item => {
            const Icon = item.icon;
            return (
              <NavLink
                key={item.to}
                to={item.to}
                end={item.to === '/'}
                className={({ isActive }) =>
                  `inline-flex items-center gap-1.5 px-3 py-1.5 rounded-[8px] text-xs font-medium whitespace-nowrap ${
                    isActive ? 'bg-[#EFF6FF] text-[#2563EB]' : 'text-[#64748B] bg-[#F8FAFC]'
                  }`
                }
              >
                <Icon className="w-3.5 h-3.5" />
                {item.label}
              </NavLink>
            );
          })}
        </div>

        <main className="flex-1 p-4 sm:p-8 max-w-[1280px] w-full mx-auto">{children}</main>
      </div>
    </div>
  );
}

export default function App() {
  const { user } = useAuth();
  const location = useLocation();
  const isAuthPage = location.pathname === '/login' || location.pathname === '/register';

  if (isAuthPage) {
    return (
      <Routes>
        <Route path="/login" element={user ? <Navigate to="/" replace /> : <Login />} />
        <Route path="/register" element={user ? <Navigate to="/" replace /> : <Register />} />
      </Routes>
    );
  }

  return (
    <AppShell>
      <Routes>
        <Route path="/" element={<RequireAuth><TicketList /></RequireAuth>} />
        <Route path="/tickets/new" element={<RequireAuth><CreateTicket /></RequireAuth>} />
        <Route path="/tickets/:id" element={<RequireAuth><TicketDetail /></RequireAuth>} />
        <Route path="/admin" element={<RequireAdmin><AdminDashboard /></RequireAdmin>} />
        <Route path="/health" element={<RequireAdmin><SystemHealth /></RequireAdmin>} />
        <Route path="*" element={<Navigate to={user ? '/' : '/login'} replace />} />
      </Routes>
    </AppShell>
  );
}
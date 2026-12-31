import { createContext, useContext, useState, useEffect } from 'react';
import type { ReactNode } from 'react';
import { api } from './api';

interface User {
  email: string;
  role: string;
}

interface AuthContextType {
  user: User | null;
  login: (email: string, password: string) => Promise<void>;
  register: (email: string, password: string, role?: string) => Promise<void>;
  logout: () => void;
}

const AuthContext = createContext<AuthContextType | null>(null);
const IDENTITY_URL = import.meta.env.VITE_IDENTITY_URL ?? 'https://localhost:17923';

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(null);

  useEffect(() => {
    const token = localStorage.getItem('smartops_token');
    const email = localStorage.getItem('smartops_email');
    const role = localStorage.getItem('smartops_role');
    if (token && email && role) {
      setUser({ email, role });
      api.defaults.headers.common['Authorization'] = `Bearer ${token}`;
    }

    const interceptor = api.interceptors.response.use(
      res => res,
      err => {
        if (err?.response?.status === 401) {
          localStorage.removeItem('smartops_token');
          localStorage.removeItem('smartops_email');
          localStorage.removeItem('smartops_role');
          delete api.defaults.headers.common['Authorization'];
          setUser(null);
        }
        return Promise.reject(err);
      }
    );

    return () => api.interceptors.response.eject(interceptor);
  }, []);

  const login = async (email: string, password: string) => {
    const res = await api.post('/api/auth/login', { email, password }, { baseURL: IDENTITY_URL });
    const { accessToken, role } = res.data;
    localStorage.setItem('smartops_token', accessToken);
    localStorage.setItem('smartops_email', email);
    localStorage.setItem('smartops_role', role);
    api.defaults.headers.common['Authorization'] = `Bearer ${accessToken}`;
    setUser({ email, role });
  };

  const register = async (email: string, password: string, role = 'Employee') => {
    await api.post('/api/auth/register', { email, password, role }, { baseURL: IDENTITY_URL });
  };

 const logout = () => {
  localStorage.removeItem('smartops_token');
  localStorage.removeItem('smartops_email');
  localStorage.removeItem('smartops_role');
  delete api.defaults.headers.common['Authorization'];
  setUser(null);
};

  return (
    <AuthContext.Provider value={{ user, login, register, logout }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth must be used inside AuthProvider');
  return ctx;
}
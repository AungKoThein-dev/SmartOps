import axios from 'axios';

export const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? 'https://localhost:7036',
  headers: { 'Content-Type': 'application/json' },
});

export interface Ticket {
  id: string;
  title: string;
  description: string;
  status: string;
  priority: string;
  category: string;
  assignedTechnicianId: string | null;
  createdAtUtc: string;
  updatedAtUtc: string;
  failureReason: string | null;
}
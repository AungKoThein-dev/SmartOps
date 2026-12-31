import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { ArrowLeft } from 'lucide-react';
import { api } from '../api';

export default function CreateTicket() {
  const [title, setTitle] = useState('');
  const [category, setCategory] = useState('Infrastructure');
  const [priority, setPriority] = useState('Medium');
  const [description, setDescription] = useState('');
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  const submit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.post('/api/tickets', { title, description, priority, category });
      navigate('/');
    } catch (err: any) {
      alert(err?.response?.data?.error ?? 'Failed to create ticket');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="max-w-2xl mx-auto space-y-5">
      <Link to="/" className="inline-flex items-center gap-1.5 text-sm font-medium text-[#64748B] hover:text-[#0F172A] transition">
        <ArrowLeft className="w-4 h-4" />
        Back to Tickets
      </Link>

      <div className="bg-[#FFFFFF] border border-[#E2E8F0] rounded-[12px] p-6 sm:p-8 shadow-sm">
        <h1 className="text-2xl font-bold tracking-tight text-[#0F172A]">Create Ticket</h1>
        <p className="text-sm text-[#64748B] mt-1 mb-6">
          Submit a new operational issue. Events will automatically dispatch to RabbitMQ workers.
        </p>

        <form onSubmit={submit} className="space-y-5">
          <div>
            <label className="block text-xs font-semibold text-[#0F172A] mb-1.5">Title</label>
            <input
              type="text"
              required
              value={title}
              onChange={e => setTitle(e.target.value)}
              placeholder="e.g. Printer broken on 3rd floor"
              className="w-full px-3.5 py-2.5 text-sm bg-white border border-[#E2E8F0] rounded-[8px] text-[#0F172A] placeholder:text-[#94A3B8] focus:outline-none focus:ring-2 focus:ring-[#2563EB]/20 focus:border-[#2563EB] transition"
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-semibold text-[#0F172A] mb-1.5">Category</label>
              <select
                value={category}
                onChange={e => setCategory(e.target.value)}
                className="w-full px-3.5 py-2.5 text-sm bg-white border border-[#E2E8F0] rounded-[8px] text-[#0F172A] focus:outline-none focus:ring-2 focus:ring-[#2563EB]/20 focus:border-[#2563EB] transition"
              >
                <option value="Infrastructure">Infrastructure</option>
                <option value="Access Control">Access Control</option>
                <option value="Database">Database</option>
                <option value="Hardware">Hardware</option>
                <option value="Operations">Operations</option>
              </select>
            </div>
            <div>
              <label className="block text-xs font-semibold text-[#0F172A] mb-1.5">Priority</label>
              <select
                value={priority}
                onChange={e => setPriority(e.target.value)}
                className="w-full px-3.5 py-2.5 text-sm bg-white border border-[#E2E8F0] rounded-[8px] text-[#0F172A] focus:outline-none focus:ring-2 focus:ring-[#2563EB]/20 focus:border-[#2563EB] transition"
              >
                <option value="Low">Low</option>
                <option value="Medium">Medium</option>
                <option value="High">High</option>
              </select>
            </div>
          </div>

          <div>
            <label className="block text-xs font-semibold text-[#0F172A] mb-1.5">Description</label>
            <textarea
              rows={5}
              value={description}
              onChange={e => setDescription(e.target.value)}
              placeholder="Describe the issue..."
              className="w-full px-3.5 py-2.5 text-sm bg-white border border-[#E2E8F0] rounded-[8px] text-[#0F172A] placeholder:text-[#94A3B8] focus:outline-none focus:ring-2 focus:ring-[#2563EB]/20 focus:border-[#2563EB] transition resize-y"
            />
          </div>

          <div className="flex items-center gap-3 pt-2">
            <button
              type="submit"
              disabled={loading}
              className="px-5 py-2.5 text-sm font-medium text-white bg-[#2563EB] hover:bg-[#1D4ED8] disabled:opacity-60 rounded-[8px] shadow-sm transition cursor-pointer"
            >
              {loading ? 'Submitting...' : 'Submit'}
            </button>
            <Link
              to="/"
              className="px-5 py-2.5 text-sm font-medium text-[#0F172A] bg-white hover:bg-[#F8FAFC] border border-[#E2E8F0] rounded-[8px] transition"
            >
              Cancel
            </Link>
          </div>
        </form>
      </div>
    </div>
  );
}
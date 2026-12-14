import type { Dashboard, Session, Ticket, TicketFormData, TicketStatus } from '../types';

const TOKEN_KEY = 'support-ticket-session';

export function loadSession(): Session | null {
  try {
    const raw = localStorage.getItem(TOKEN_KEY);
    return raw ? (JSON.parse(raw) as Session) : null;
  } catch {
    return null;
  }
}

export function saveSession(session: Session | null): void {
  if (session) localStorage.setItem(TOKEN_KEY, JSON.stringify(session));
  else localStorage.removeItem(TOKEN_KEY);
}

async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
  const session = loadSession();
  const response = await fetch(path, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...(session ? { Authorization: `Bearer ${session.token}` } : {}),
      ...options.headers
    }
  });

  if (response.status === 204) return undefined as T;

  const data = await response.json().catch(() => null);
  if (!response.ok) {
    const errors = data?.errors
      ? Object.values(data.errors as Record<string, string[]>).flat().join(' ')
      : '';
    throw new Error(errors || data?.message || 'Erro ao comunicar com o servidor.');
  }
  return data as T;
}

export const api = {
  login: (email: string, password: string) =>
    request<Session>('/api/auth/login', {
      method: 'POST',
      body: JSON.stringify({ email, password })
    }),

  dashboard: () => request<Dashboard>('/api/dashboard'),

  listTickets: (filters: { status?: string; priority?: string; search?: string }) => {
    const params = new URLSearchParams();
    if (filters.status) params.set('status', filters.status);
    if (filters.priority) params.set('priority', filters.priority);
    if (filters.search) params.set('search', filters.search);
    const query = params.toString();
    return request<Ticket[]>(`/api/tickets${query ? `?${query}` : ''}`);
  },

  getTicket: (id: number) => request<Ticket>(`/api/tickets/${id}`),

  createTicket: (data: TicketFormData) =>
    request<Ticket>('/api/tickets', {
      method: 'POST',
      body: JSON.stringify({ ...data, assignee: data.assignee || null })
    }),

  updateTicket: (id: number, data: TicketFormData) =>
    request<Ticket>(`/api/tickets/${id}`, {
      method: 'PUT',
      body: JSON.stringify({ ...data, assignee: data.assignee || null })
    }),

  changeStatus: (id: number, status: TicketStatus) =>
    request<Ticket>(`/api/tickets/${id}/status`, {
      method: 'PATCH',
      body: JSON.stringify({ status })
    }),

  deleteTicket: (id: number) =>
    request<void>(`/api/tickets/${id}`, { method: 'DELETE' }),

  addComment: (id: number, message: string) =>
    request(`/api/tickets/${id}/comments`, {
      method: 'POST',
      body: JSON.stringify({ message })
    })
};

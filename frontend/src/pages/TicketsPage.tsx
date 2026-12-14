import { useCallback, useEffect, useState } from 'react';
import DashboardCards from '../components/DashboardCards';
import TicketDetail from '../components/TicketDetail';
import TicketForm from '../components/TicketForm';
import { api } from '../services/api';
import type { Dashboard, Session, Ticket, TicketFormData, TicketStatus } from '../types';
import { formatDate, PRIORITIES, PRIORITY_LABELS, STATUSES, STATUS_LABELS } from '../types';

interface Props {
  session: Session;
  onLogout: () => void;
}

type View =
  | { kind: 'list' }
  | { kind: 'create' }
  | { kind: 'detail'; ticket: Ticket }
  | { kind: 'edit'; ticket: Ticket };

export default function TicketsPage({ session, onLogout }: Props) {
  const [dashboard, setDashboard] = useState<Dashboard | null>(null);
  const [tickets, setTickets] = useState<Ticket[]>([]);
  const [view, setView] = useState<View>({ kind: 'list' });
  const [statusFilter, setStatusFilter] = useState('');
  const [priorityFilter, setPriorityFilter] = useState('');
  const [search, setSearch] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(true);

  const load = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const [dashboardData, ticketData] = await Promise.all([
        api.dashboard(),
        api.listTickets({ status: statusFilter, priority: priorityFilter, search })
      ]);
      setDashboard(dashboardData);
      setTickets(ticketData);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Erro ao carregar os chamados.');
    } finally {
      setLoading(false);
    }
  }, [statusFilter, priorityFilter, search]);

  useEffect(() => {
    const timer = setTimeout(load, 250);
    return () => clearTimeout(timer);
  }, [load]);

  async function refreshDetail(id: number) {
    const ticket = await api.getTicket(id);
    setView({ kind: 'detail', ticket });
    await load();
  }

  async function handleCreate(data: TicketFormData) {
    const created = await api.createTicket(data);
    await refreshDetail(created.id);
  }

  async function handleUpdate(id: number, data: TicketFormData) {
    await api.updateTicket(id, data);
    await refreshDetail(id);
  }

  return (
    <main className="page">
      <header className="topbar">
        <div>
          <h1>Chamados de Suporte de TI</h1>
          <p className="muted">Olá, {session.name} ({session.email})</p>
        </div>
        <button type="button" className="secondary" onClick={onLogout}>Sair</button>
      </header>

      {dashboard && view.kind === 'list' && <DashboardCards dashboard={dashboard} />}
      {error && <p className="error">{error}</p>}

      {view.kind === 'create' && (
        <TicketForm onSubmit={handleCreate} onCancel={() => setView({ kind: 'list' })} />
      )}

      {view.kind === 'edit' && (
        <TicketForm
          initial={view.ticket}
          onSubmit={(data) => handleUpdate(view.ticket.id, data)}
          onCancel={() => setView({ kind: 'detail', ticket: view.ticket })}
        />
      )}

      {view.kind === 'detail' && (
        <TicketDetail
          ticket={view.ticket}
          onBack={() => setView({ kind: 'list' })}
          onEdit={() => setView({ kind: 'edit', ticket: view.ticket })}
          onDelete={async () => {
            await api.deleteTicket(view.ticket.id);
            setView({ kind: 'list' });
            await load();
          }}
          onChangeStatus={async (status: TicketStatus) => {
            await api.changeStatus(view.ticket.id, status);
            await refreshDetail(view.ticket.id);
          }}
          onAddComment={async (message) => {
            await api.addComment(view.ticket.id, message);
            await refreshDetail(view.ticket.id);
          }}
        />
      )}

      {view.kind === 'list' && (
        <section className="card">
          <div className="list-header">
            <h2>Chamados</h2>
            <button type="button" onClick={() => setView({ kind: 'create' })}>Novo chamado</button>
          </div>

          <div className="filters">
            <label>
              Buscar
              <input
                value={search}
                onChange={(e) => setSearch(e.target.value)}
                placeholder="Título, descrição ou solicitante"
              />
            </label>
            <label>
              Status
              <select value={statusFilter} onChange={(e) => setStatusFilter(e.target.value)}>
                <option value="">Todos</option>
                {STATUSES.map((status) => (
                  <option key={status} value={status}>{STATUS_LABELS[status]}</option>
                ))}
              </select>
            </label>
            <label>
              Prioridade
              <select value={priorityFilter} onChange={(e) => setPriorityFilter(e.target.value)}>
                <option value="">Todas</option>
                {PRIORITIES.map((priority) => (
                  <option key={priority} value={priority}>{PRIORITY_LABELS[priority]}</option>
                ))}
              </select>
            </label>
          </div>

          {loading ? (
            <p className="muted">Carregando…</p>
          ) : tickets.length === 0 ? (
            <p className="muted">Nenhum chamado encontrado com esses filtros.</p>
          ) : (
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>#</th>
                    <th>Título</th>
                    <th>Solicitante</th>
                    <th>Categoria</th>
                    <th>Prioridade</th>
                    <th>Status</th>
                    <th>Comentários</th>
                    <th>Atualizado</th>
                  </tr>
                </thead>
                <tbody>
                  {tickets.map((ticket) => (
                    <tr key={ticket.id} onClick={() => refreshDetail(ticket.id)}>
                      <td>{ticket.id}</td>
                      <td>{ticket.title}</td>
                      <td>{ticket.requester}</td>
                      <td>{ticket.category}</td>
                      <td><span className={`badge priority-${ticket.priority.toLowerCase()}`}>{PRIORITY_LABELS[ticket.priority]}</span></td>
                      <td><span className="badge">{STATUS_LABELS[ticket.status]}</span></td>
                      <td>{ticket.commentsCount}</td>
                      <td>{formatDate(ticket.updatedAt)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </section>
      )}
    </main>
  );
}
